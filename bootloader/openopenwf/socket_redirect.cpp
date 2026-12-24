#include "openwf.h"
#include "minhook/MinHook.h"
#include <map>
#include <vector>
#include <cstring>

static decltype(&connect) originalConnect;
static decltype(&WSAConnect) originalWSAConnect;
static decltype(&sendto) originalSendTo;
static decltype(&recvfrom) originalRecvFrom;
static decltype(&getpeername) originalGetPeerName;
static decltype(&closesocket) originalCloseSocket;
static std::vector<sockaddr_storage> tcpAddresses, udpAddresses;

struct SocketRoute {
    sockaddr_storage logical, physical;
    int length;
};
static CriticalSectionOwner routesLock;
static std::map<SOCKET, std::vector<SocketRoute>> socketRoutes;

static int AddressSize(int family)
{
    return family == AF_INET ? sizeof(sockaddr_in) : family == AF_INET6 ? sizeof(sockaddr_in6) : 0;
}

static bool SameAddress(const sockaddr* a, const sockaddr_storage& storage, bool port = false)
{
    auto b = reinterpret_cast<const sockaddr*>(&storage);
    if (a->sa_family != b->sa_family)
        return false;
    if (a->sa_family == AF_INET)
    {
        auto x = reinterpret_cast<const sockaddr_in*>(a);
        auto y = reinterpret_cast<const sockaddr_in*>(b);
        return x->sin_addr.s_addr == y->sin_addr.s_addr && (!port || x->sin_port == y->sin_port);
    }
    if (a->sa_family == AF_INET6)
    {
        auto x = reinterpret_cast<const sockaddr_in6*>(a);
        auto y = reinterpret_cast<const sockaddr_in6*>(b);
        return !memcmp(&x->sin6_addr, &y->sin6_addr, sizeof(in6_addr)) &&
            x->sin6_scope_id == y->sin6_scope_id && (!port || x->sin6_port == y->sin6_port);
    }
    return false;
}

static std::vector<sockaddr_storage> ResolveServer(const std::string& host, int type)
{
    ADDRINFOA hints{};
    hints.ai_family = AF_UNSPEC;
    hints.ai_socktype = type;
    PADDRINFOA addresses = nullptr;
    int error = getaddrinfo(host.c_str(), nullptr, &hints, &addresses);
    if (error)
        FATAL_EXIT(std::format("Cannot resolve server {} (Winsock error {})", host, error));
    std::vector<sockaddr_storage> resolved;
    for (auto a = addresses; a; a = a->ai_next)
    {
        if (AddressSize(a->ai_family) && a->ai_addrlen <= sizeof(sockaddr_storage))
        {
            sockaddr_storage address{};
            memcpy(&address, a->ai_addr, a->ai_addrlen);
            resolved.push_back(address);
        }
    }
    freeaddrinfo(addresses);
    if (resolved.empty())
        FATAL_EXIT(std::format("Server {} has no IPv4 or IPv6 address", host));
    return resolved;
}


static int RouteDestination(SOCKET socket, const sockaddr* name, int length, sockaddr_storage& routed)
{
    if (!name || length < sizeof(ADDRESS_FAMILY))
        return 0;
    int size = AddressSize(name->sa_family);
    if (!size || length < size)
        return 0;
    int type = 0, typeLength = sizeof(type);
    int previousError = WSAGetLastError();
    int status = getsockopt(socket, SOL_SOCKET, SO_TYPE, reinterpret_cast<char*>(&type), &typeLength);
    WSASetLastError(previousError);
    if (status || (type != SOCK_STREAM && type != SOCK_DGRAM))
        return 0;
    const auto& target = type == SOCK_DGRAM ? udpAddresses : tcpAddresses;
    const auto& other = type == SOCK_DGRAM ? tcpAddresses : udpAddresses;
    for (const auto& address : target)
        if (SameAddress(name, address))
        {
            auto lock = routesLock.Acquire();
            auto found = socketRoutes.find(socket);
            if (found != socketRoutes.end())
            {
                auto& routes = found->second;
                for (auto i = routes.begin(); i != routes.end();)
                    if (SameAddress(name, i->physical, true)) i = routes.erase(i);
                    else ++i;
                if (routes.empty()) socketRoutes.erase(found);
            }
            return 0;
        }
    bool known = false;
    for (const auto& address : other)
        known |= SameAddress(name, address);
    if (!known)
        return 0; // Leave other servers and P2P destinations alone.
    for (const auto& address : target)
    {
        if (address.ss_family != name->sa_family)
            continue;
        memcpy(&routed, name, size);
        if (name->sa_family == AF_INET)
            reinterpret_cast<sockaddr_in*>(&routed)->sin_addr = reinterpret_cast<const sockaddr_in*>(&address)->sin_addr;
        else
        {
            auto output = reinterpret_cast<sockaddr_in6*>(&routed);
            auto input = reinterpret_cast<const sockaddr_in6*>(&address);
            output->sin6_addr = input->sin6_addr;
            output->sin6_scope_id = input->sin6_scope_id;
        }
        SocketRoute route{};
        memcpy(&route.logical, name, size);
        route.physical = routed;
        route.length = size;
        auto lock = routesLock.Acquire();
        auto& routes = socketRoutes[socket];
        for (auto& existing : routes)
            if (SameAddress(reinterpret_cast<const sockaddr*>(&routed), existing.physical, true))
            {
                existing = route;
                return 1;
            }
        routes.push_back(route);
        return 1;
    }
    WSASetLastError(WSAEAFNOSUPPORT);
    return -1;
}

static void RestoreLogicalAddress(SOCKET socket, sockaddr* address, int* length, int capacity)
{
    if (!address || !length || *length < sizeof(ADDRESS_FAMILY) || *length > capacity)
        return;
    int size = AddressSize(address->sa_family);
    if (!size || *length < size)
        return;
    auto lock = routesLock.Acquire();
    auto found = socketRoutes.find(socket);
    if (found == socketRoutes.end())
        return;
    for (const auto& route : found->second)
        if (capacity >= route.length && SameAddress(address, route.physical, true))
        {
            memcpy(address, &route.logical, route.length);
            *length = route.length;
            return;
        }
}

static int WSAAPI RedirectConnect(SOCKET socket, const sockaddr* name, int length)
{
    sockaddr_storage routed{};
    int route = RouteDestination(socket, name, length, routed);
    if (route < 0) return SOCKET_ERROR;
    return originalConnect(socket, route ? reinterpret_cast<sockaddr*>(&routed) : name,
        route ? AddressSize(routed.ss_family) : length);
}

static int WSAAPI RedirectWSAConnect(SOCKET socket, const sockaddr* name, int length,
    LPWSABUF caller, LPWSABUF callee, LPQOS sqos, LPQOS gqos)
{
    sockaddr_storage routed{};
    int route = RouteDestination(socket, name, length, routed);
    if (route < 0) return SOCKET_ERROR;
    return originalWSAConnect(socket, route ? reinterpret_cast<sockaddr*>(&routed) : name,
        route ? AddressSize(routed.ss_family) : length, caller, callee, sqos, gqos);
}

static int WSAAPI RedirectSendTo(SOCKET socket, const char* data, int size, int flags, const sockaddr* to, int length)
{
    sockaddr_storage routed{};
    int route = RouteDestination(socket, to, length, routed);
    if (route < 0) return SOCKET_ERROR;
    return originalSendTo(socket, data, size, flags, route ? reinterpret_cast<sockaddr*>(&routed) : to,
        route ? AddressSize(routed.ss_family) : length);
}

static int WSAAPI RedirectRecvFrom(SOCKET socket, char* data, int size, int flags, sockaddr* from, int* length)
{
    int capacity = from && length ? *length : 0;
    int result = originalRecvFrom(socket, data, size, flags, from, length);
    if (result >= 0 || WSAGetLastError() == WSAEMSGSIZE)
    {
        int error = WSAGetLastError();
        RestoreLogicalAddress(socket, from, length, capacity);
        WSASetLastError(error);
    }
    return result;
}

static int WSAAPI RedirectGetPeerName(SOCKET socket, sockaddr* name, int* length)
{
    int capacity = name && length ? *length : 0;
    int result = originalGetPeerName(socket, name, length);
    if (!result)
    {
        int error = WSAGetLastError();
        RestoreLogicalAddress(socket, name, length, capacity);
        WSASetLastError(error);
    }
    return result;
}

static int WSAAPI RedirectCloseSocket(SOCKET socket)
{
    int result = originalCloseSocket(socket);
    if (!result)
    {
        int error = WSAGetLastError();
        { auto lock = routesLock.Acquire(); socketRoutes.erase(socket); }
        WSASetLastError(error);
    }
    return result;
}

void InitSocketRedirects()
{
    WSADATA wsa{};
    if (WSAStartup(MAKEWORD(2, 2), &wsa))
        FATAL_EXIT("Cannot initialize Winsock for server resolution");
    tcpAddresses = ResolveServer(g_Config.TcpHost(), SOCK_STREAM);
    udpAddresses = ResolveServer(g_Config.UdpHost(), SOCK_DGRAM);
    WSACleanup();
    if (MH_CreateHookApi(L"ws2_32.dll", "connect", RedirectConnect, reinterpret_cast<LPVOID*>(&originalConnect)) != MH_OK ||
        MH_CreateHookApi(L"ws2_32.dll", "WSAConnect", RedirectWSAConnect, reinterpret_cast<LPVOID*>(&originalWSAConnect)) != MH_OK ||
        MH_CreateHookApi(L"ws2_32.dll", "sendto", RedirectSendTo, reinterpret_cast<LPVOID*>(&originalSendTo)) != MH_OK ||
        MH_CreateHookApi(L"ws2_32.dll", "recvfrom", RedirectRecvFrom, reinterpret_cast<LPVOID*>(&originalRecvFrom)) != MH_OK ||
        MH_CreateHookApi(L"ws2_32.dll", "getpeername", RedirectGetPeerName, reinterpret_cast<LPVOID*>(&originalGetPeerName)) != MH_OK ||
        MH_CreateHookApi(L"ws2_32.dll", "closesocket", RedirectCloseSocket, reinterpret_cast<LPVOID*>(&originalCloseSocket)) != MH_OK)
        FATAL_EXIT("Cannot install TCP/UDP socket redirection");
}
