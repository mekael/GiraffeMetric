#include "openwf.h"
#include "minhook/MinHook.h"
#include <shellapi.h>

static decltype(&getaddrinfo) OLD_getaddrinfo;
static decltype(&gethostbyname) OLD_gethostbyname;
static decltype(&GetAddrInfoExW) OLD_GetAddrInfoExW;
static std::wstring tcpHostWide, udpHostWide;

static std::string gameLaunchArguments;

static bool HasClusterArgument(const wchar_t* commandLine)
{
    int argc = 0;
    auto argv = CommandLineToArgvW(commandLine, &argc);
    if (!argv)
        FATAL_EXIT("Cannot read game launch arguments");
    bool found = false;
    for (int i = 1; i < argc; ++i)
    {
        if (_wcsicmp(argv[i], L"-cluster") == 0 || _wcsnicmp(argv[i], L"-cluster:", 9) == 0)
        {
            found = true;
            break;
        }
    }
    LocalFree(argv);
    return found;
}

static char* __cdecl GameWinMainArguments()
{
    return gameLaunchArguments.data();
}

static void PrepareGameLaunchArguments()
{
 
    if (HasClusterArgument(GetCommandLineW()))
        return;
    HMODULE runtime = GetModuleHandleW(L"ucrtbase.dll");
    if (!runtime) 
        return;
    using ArgumentsFn = char* (__cdecl*)();
    auto arguments = reinterpret_cast<ArgumentsFn>(GetProcAddress(runtime, "_get_narrow_winmain_command_line"));
    if (!arguments)
        FATAL_EXIT("Cannot find the game runtime's launch argument provider");
    gameLaunchArguments = arguments();
    if (!gameLaunchArguments.empty())
        gameLaunchArguments += ' ';
    gameLaunchArguments += "-cluster:public";
    if (MH_CreateHook(reinterpret_cast<LPVOID>(arguments), GameWinMainArguments, nullptr) != MH_OK)
        FATAL_EXIT("Cannot supply the default game cluster");
    OWFLog("Supplying launcher default: -cluster:public");
}

 
static bool IsAmazingEternalsHost(std::string host)
{
	for (auto& c : host)
		c = static_cast<char>(std::tolower(static_cast<unsigned char>(c)));
	if (host.ends_with('.'))
		host.pop_back();
	return host == "amazingeternals.com" || host.ends_with(".amazingeternals.com");
}

static hostent* WSAAPI NEW_gethostbyname(const char* name)
{
	return OLD_gethostbyname(name && IsAmazingEternalsHost(name) ? g_Config.TcpHost().c_str() : name);
}

static INT WSAAPI NEW_getaddrinfo(PCSTR name, PCSTR service, const ADDRINFOA* hints, PADDRINFOA* result)
{
	const auto& host = hints && (hints->ai_socktype == SOCK_DGRAM || hints->ai_protocol == IPPROTO_UDP)
		? g_Config.UdpHost() : g_Config.TcpHost();
	return OLD_getaddrinfo(name && IsAmazingEternalsHost(name) ? host.c_str() : name,
		service, hints, result);
}

static INT WSAAPI NEW_GetAddrInfoExW(PCWSTR name, PCWSTR service, DWORD nameSpace, LPGUID nspId,
	const ADDRINFOEXW* hints, PADDRINFOEXW* result, timeval* timeout, LPOVERLAPPED overlapped,
	LPLOOKUPSERVICE_COMPLETION_ROUTINE completionRoutine, LPHANDLE handle)
{
	const auto& host = hints && (hints->ai_socktype == SOCK_DGRAM || hints->ai_protocol == IPPROTO_UDP)
		? udpHostWide : tcpHostWide;
	return OLD_GetAddrInfoExW(name && IsAmazingEternalsHost(WideToUTF8(name)) ? host.c_str() : name,
		service, nameSpace, nspId, hints, result, timeout, overlapped, completionRoutine, handle);
}

void PlaceHooks()
{
	if (g_Config.TcpHost().empty() || g_Config.UdpHost().empty() ||
		IsAmazingEternalsHost(g_Config.TcpHost()) || IsAmazingEternalsHost(g_Config.UdpHost()))
		FATAL_EXIT("Server hosts must be IP addresses or hostnames outside amazingeternals.com");
	tcpHostWide = UTF8ToWide(g_Config.TcpHost());
	udpHostWide = UTF8ToWide(g_Config.UdpHost());

	if (!LoadLibraryW(L"ws2_32.dll") || MH_Initialize() != MH_OK)
		FATAL_EXIT("Cannot initialize Amazing Eternals DNS redirection");

	PrepareGameLaunchArguments();
	InitSocketRedirects();

	if (MH_CreateHookApi(L"ws2_32.dll", "getaddrinfo", NEW_getaddrinfo, (LPVOID*)&OLD_getaddrinfo) != MH_OK ||
		MH_CreateHookApi(L"ws2_32.dll", "gethostbyname", NEW_gethostbyname, (LPVOID*)&OLD_gethostbyname) != MH_OK ||
		MH_CreateHookApi(L"ws2_32.dll", "GetAddrInfoExW", NEW_GetAddrInfoExW, (LPVOID*)&OLD_GetAddrInfoExW) != MH_OK ||
		MH_EnableHook(MH_ALL_HOOKS) != MH_OK)
		FATAL_EXIT("Cannot install Amazing Eternals DNS redirection");

	OWFLog("Redirecting Amazing Eternals: TCP {}, UDP {}", g_Config.TcpHost(), g_Config.UdpHost());
}
