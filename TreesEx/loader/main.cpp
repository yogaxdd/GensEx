// TreesEx/loader/main.cpp
#include <windows.h>
#include <tlhelp32.h>
#include <cstdio>
#include <string>

namespace {

struct HandleGuard {
    HANDLE h = nullptr;
    ~HandleGuard() {
        if (h && h != INVALID_HANDLE_VALUE) {
            CloseHandle(h);
        }
    }
};

DWORD find_process_id(const wchar_t* process_name) {
    HandleGuard snap{CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0)};
    if (snap.h == INVALID_HANDLE_VALUE) {
        return 0;
    }

    PROCESSENTRY32W entry{};
    entry.dwSize = sizeof(entry);
    if (!Process32FirstW(snap.h, &entry)) {
        return 0;
    }

    do {
        if (_wcsicmp(entry.szExeFile, process_name) == 0) {
            return entry.th32ProcessID;
        }
    } while (Process32NextW(snap.h, &entry));

    return 0;
}

bool load_dll(DWORD pid, const std::wstring& dll_path) {
    HandleGuard proc{OpenProcess(PROCESS_CREATE_THREAD | PROCESS_QUERY_INFORMATION | PROCESS_VM_OPERATION | PROCESS_VM_WRITE | PROCESS_VM_READ, FALSE, pid)};
    if (!proc.h) {
        std::printf("OpenProcess failed: %lu\n", GetLastError());
        return false;
    }

    size_t bytes = (dll_path.size() + 1) * sizeof(wchar_t);
    void* remote_mem = VirtualAllocEx(proc.h, nullptr, bytes, MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE);
    if (!remote_mem) {
        std::printf("VirtualAllocEx failed: %lu\n", GetLastError());
        return false;
    }

    if (!WriteProcessMemory(proc.h, remote_mem, dll_path.c_str(), bytes, nullptr)) {
        std::printf("WriteProcessMemory failed: %lu\n", GetLastError());
        VirtualFreeEx(proc.h, remote_mem, 0, MEM_RELEASE);
        return false;
    }

    HMODULE kernel32 = GetModuleHandleW(L"kernel32.dll");
    auto load_lib = reinterpret_cast<LPTHREAD_START_ROUTINE>(GetProcAddress(kernel32, "LoadLibraryW"));
    if (!load_lib) {
        VirtualFreeEx(proc.h, remote_mem, 0, MEM_RELEASE);
        return false;
    }

    HandleGuard thread{CreateRemoteThread(proc.h, nullptr, 0, load_lib, remote_mem, 0, nullptr)};
    if (!thread.h) {
        std::printf("CreateRemoteThread failed: %lu\n", GetLastError());
        VirtualFreeEx(proc.h, remote_mem, 0, MEM_RELEASE);
        return false;
    }

    WaitForSingleObject(thread.h, INFINITE);
    VirtualFreeEx(proc.h, remote_mem, 0, MEM_RELEASE);
    return true;
}

} // namespace

int wmain(int argc, wchar_t* argv[]) {
    const wchar_t* target_proc = (argc >= 2) ? argv[1] : L"Trees Hate You.exe";
    const wchar_t* rel_dll = (argc >= 3) ? argv[2] : L"trees_overlay.dll";

    wchar_t full_path[MAX_PATH]{};
    if (!GetFullPathNameW(rel_dll, MAX_PATH, full_path, nullptr)) {
        std::printf("GetFullPathNameW failed: %lu\n", GetLastError());
        return 1;
    }

    DWORD pid = find_process_id(target_proc);
    if (!pid) {
        std::wprintf(L"Process not found: %ls\n", target_proc);
        return 1;
    }

    if (!load_dll(pid, full_path)) {
        return 1;
    }

    std::wprintf(L"Loaded %ls into %ls (PID %lu)\n", full_path, target_proc, pid);
    return 0;
}
