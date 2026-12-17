// TrayHook: native DLL loaded into explorer.exe to patch notification-area icons.
// Scaffold only; hook logic lands in later tasks.
#include <windows.h>

BOOL APIENTRY DllMain(HMODULE module, DWORD reason, LPVOID /*reserved*/)
{
    if (reason == DLL_PROCESS_ATTACH)
    {
        DisableThreadLibraryCalls(module);
    }
    return TRUE;
}
