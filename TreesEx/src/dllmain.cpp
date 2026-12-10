// TreesEx/src/dllmain.cpp
#include "hook.hpp"

#include <windows.h>

namespace {

HMODULE g_module = nullptr;

DWORD WINAPI main_thread(LPVOID) {
    if (!hook::initialize()) {
        FreeLibraryAndExitThread(g_module, 1);
        return 1;
    }

    while (!(GetAsyncKeyState(VK_END) & 1)) {
        Sleep(50);
    }

    hook::shutdown();
    FreeLibraryAndExitThread(g_module, 0);
    return 0;
}

} // namespace

BOOL APIENTRY DllMain(HMODULE hmodule, DWORD reason, LPVOID) {
    if (reason == DLL_PROCESS_ATTACH) {
        g_module = hmodule;
        DisableThreadLibraryCalls(hmodule);
        HANDLE thread = CreateThread(nullptr, 0, main_thread, nullptr, 0, nullptr);
        if (thread) {
            CloseHandle(thread);
        }
    }
    return TRUE;
}
