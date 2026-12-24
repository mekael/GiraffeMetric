#pragma once

#include <WinSock2.h>
#include <WS2tcpip.h>
#include <Windows.h>
#include <string>
#include <cctype>
#include <iterator>

#include "logger.h"
#include "utils/auto_cs.h"

inline char* g_entryPointAddress;
inline DWORD g_entryPointOldProtect;
inline std::wstring g_gameExeDirectory;

struct OpenWFConfig {
	std::string serverHost = "127.0.0.1";
	std::string tcpServerHost;
	std::string udpServerHost;
	const std::string& TcpHost() const { return tcpServerHost.empty() ? serverHost : tcpServerHost; }
	const std::string& UdpHost() const { return udpServerHost.empty() ? serverHost : udpServerHost; }
	void PrintToConsole();
};

inline OpenWFConfig g_Config;

void LoadConfig();
void PlaceHooks();
void InitSocketRedirects();

__declspec(noreturn) void OpenWFFatalExit(const std::string& reason, const std::string& func, const std::string& file, int line);
#define FATAL_EXIT(s) OpenWFFatalExit(s, __FUNCTION__, __FILE__, __LINE__)

inline std::wstring UTF8ToWide(const std::string& s)
{
	int wideLen = MultiByteToWideChar(CP_UTF8, 0, s.c_str(), (int)s.size(), nullptr, 0);
	if (wideLen == 0)
		return L"";
	std::wstring wide(wideLen, 0);
	MultiByteToWideChar(CP_UTF8, 0, s.c_str(), (int)s.size(), wide.data(), wideLen);
	return wide;
}

inline std::string WideToUTF8(const std::wstring& s)
{
	int mbLen = WideCharToMultiByte(CP_UTF8, 0, s.c_str(), (int)s.size(), nullptr, 0, nullptr, nullptr);
	if (mbLen == 0)
		return "";
	std::string multibyte(mbLen, 0);
	WideCharToMultiByte(CP_UTF8, 0, s.c_str(), (int)s.size(), multibyte.data(), mbLen, nullptr, nullptr);
	return multibyte;
}
