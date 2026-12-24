#include "openwf.h"
#include <WtsApi32.h>

static INIT_ONCE systemWtsInit = INIT_ONCE_STATIC_INIT;
static decltype(&WTSRegisterSessionNotification) systemRegister;
static decltype(&WTSUnRegisterSessionNotification) systemUnregister;

static BOOL CALLBACK LoadSystemWts(PINIT_ONCE, PVOID, PVOID*)
{
    wchar_t directory[MAX_PATH];
    UINT length = GetSystemDirectoryW(directory, MAX_PATH);
    if (!length || length >= MAX_PATH)
        return FALSE;

     std::wstring path = std::wstring(directory, length) + L"\\wtsapi32.dll";
    HMODULE module = LoadLibraryExW(path.c_str(), nullptr, LOAD_LIBRARY_SEARCH_SYSTEM32);
    if (!module)
        return FALSE;

    systemRegister = reinterpret_cast<decltype(systemRegister)>(GetProcAddress(module, "WTSRegisterSessionNotification"));
    systemUnregister = reinterpret_cast<decltype(systemUnregister)>(GetProcAddress(module, "WTSUnRegisterSessionNotification"));
    if (!systemRegister || !systemUnregister)
    {
        FreeLibrary(module);
        SetLastError(ERROR_PROC_NOT_FOUND);
        return FALSE;
    }
     return TRUE;
}

extern "C" BOOL WINAPI ProxyWTSRegisterSessionNotification(HWND window, DWORD flags)
{
    if (!InitOnceExecuteOnce(&systemWtsInit, LoadSystemWts, nullptr, nullptr))
        return FALSE;
    return systemRegister(window, flags);
}

extern "C" BOOL WINAPI ProxyWTSUnRegisterSessionNotification(HWND window)
{
    if (!InitOnceExecuteOnce(&systemWtsInit, LoadSystemWts, nullptr, nullptr))
        return FALSE;
    return systemUnregister(window);
}
