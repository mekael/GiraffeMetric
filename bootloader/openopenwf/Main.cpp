#include "openwf.h"

#include <shlwapi.h>

 
static unsigned char entryPointOverwriteBytes[] = { 0x48, 0xB8, 0xDD, 0xDD, 0xCC, 0xCC, 0xBB, 0xBB, 0xAA, 0xAA, 0xFF, 0xE0 };

 
static unsigned char entryPointTrampoline[] = { 0x48, 0x83, 0xEC, 0x28, 0x48, 0xB8, 0xDD, 0xCC, 0xBB, 0xAA, 0xDD, 0xCC, 0xBB, 0xAA, 0xFF, 0xD0, 0x48, 0x83, 0xC4, 0x28, 0x48, 0xB8, 0xDD, 0xCC, 0xBB, 0xAA, 0xDD, 0xCC, 0xBB, 0xAA, 0xFF, 0xE0 };

static unsigned char entryPointOriginalBytes[sizeof(entryPointOverwriteBytes)];

static void HookedEntryPoint()
{
	OWFLog("Amazing Eternals DNS Redirector");

	LoadConfig();
	g_Config.PrintToConsole();

	PlaceHooks();

 	memcpy(g_entryPointAddress, entryPointOriginalBytes, sizeof(entryPointOriginalBytes));
	VirtualProtect(g_entryPointAddress, sizeof(entryPointOriginalBytes), g_entryPointOldProtect, &g_entryPointOldProtect);
	FlushInstructionCache(GetCurrentProcess(), g_entryPointAddress, sizeof(entryPointOriginalBytes));
}

static void HookEntryPoint()
{
	DWORD unused;

	PIMAGE_DOS_HEADER hdr = (PIMAGE_DOS_HEADER)GetModuleHandleA(nullptr);
	PIMAGE_NT_HEADERS64 nt = (PIMAGE_NT_HEADERS64)((char*)hdr + hdr->e_lfanew);

	g_entryPointAddress = (char*)hdr + nt->OptionalHeader.AddressOfEntryPoint;

	*(PULONG_PTR)(entryPointOverwriteBytes + 2) = (ULONG_PTR)entryPointTrampoline;
	*(PULONG_PTR)(entryPointTrampoline + 6) = (ULONG_PTR)(void*)&HookedEntryPoint;
	*(PULONG_PTR)(entryPointTrampoline + 0x16) = (ULONG_PTR)g_entryPointAddress;
	VirtualProtect(g_entryPointAddress, sizeof(entryPointOverwriteBytes), PAGE_EXECUTE_READWRITE, &g_entryPointOldProtect);
	VirtualProtect(entryPointTrampoline, sizeof(entryPointTrampoline), PAGE_EXECUTE_READWRITE, &unused);

	memcpy(entryPointOriginalBytes, g_entryPointAddress, sizeof(entryPointOriginalBytes));
	memcpy(g_entryPointAddress, entryPointOverwriteBytes, sizeof(entryPointOverwriteBytes));
	FlushInstructionCache(GetCurrentProcess(), entryPointTrampoline, sizeof(entryPointTrampoline));
	FlushInstructionCache(GetCurrentProcess(), g_entryPointAddress, sizeof(entryPointOverwriteBytes));
}

BOOL WINAPI DllMain(HINSTANCE hinstDLL, DWORD fdwReason, LPVOID lpvReserved)
{
	if (fdwReason == DLL_PROCESS_ATTACH)
	{
		BOOL allocConsoleResult = AllocConsole();

 		wchar_t processName[MAX_PATH];
		DWORD processNameSize = std::size(processName);
		if (!QueryFullProcessImageNameW(GetCurrentProcess(), 0, processName, &processNameSize) ||
			_wcsicmp(PathFindFileNameW(processName), L"AmazingEternals.x64.exe") != 0)
		{
			if (allocConsoleResult)
				FreeConsole();
			return FALSE;
		}
		g_gameExeDirectory = std::wstring(processName, PathFindFileNameW(processName) - processName);

		HookEntryPoint();  
	}

	return TRUE;
}
