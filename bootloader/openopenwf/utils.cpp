#include "openwf.h"

__declspec(noreturn) void OpenWFFatalExit(const std::string& reason, const std::string& func, const std::string& file, int line)
{
	std::string msg = std::format("{}\n-------------------------------------------------\nIn: {}\n({}:{})", reason, func, file, line);
	MessageBoxA(nullptr, msg.c_str(), "Amazing Eternals Redirector - Fatal Error", MB_OK | MB_ICONERROR);

	ExitProcess(1);
}
