// injector/main.cpp
#include <windows.h>
#include <tlhelp32.h>
#include <cstdio>
#include <fstream>
#include <iostream>
#include <sstream>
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

std::string read_file_text(const std::string& path) {
    std::ifstream f(path);
    if (!f) return {};
    std::ostringstream ss;
    ss << f.rdbuf();
    return ss.str();
}

std::string json_get_string(const std::string& json, const std::string& key) {
    std::string pattern = "\"" + key + "\"";
    size_t pos = json.find(pattern);
    if (pos == std::string::npos) return {};
    pos = json.find(':', pos + pattern.size());
    if (pos == std::string::npos) return {};
    size_t q1 = json.find('"', pos + 1);
    if (q1 == std::string::npos) return {};
    size_t q2 = json.find('"', q1 + 1);
    if (q2 == std::string::npos) return {};
    return json.substr(q1 + 1, q2 - q1 - 1);
}

void save_config_game_path(const std::string& config_path, const std::string& game_path) {
    std::string content = read_file_text(config_path);
    std::string escaped;
    for (char c : game_path) {
        if (c == '\\') escaped += "\\\\";
        else escaped += c;
    }

    if (content.empty()) {
        std::ofstream out(config_path);
        out << "{\n"
            << "  \"game_path\": \"" << escaped << "\",\n"
            << "  \"dll_path\": \"genshin_overlay.dll\",\n"
            << "  \"esp\": true,\n"
            << "  \"show_distance\": true,\n"
            << "  \"max_distance\": 350.0,\n"
            << "  \"show_tracers\": false,\n"
            << "  \"glow_outline\": true\n"
            << "}\n";
        return;
    }

    size_t key_pos = content.find("\"game_path\"");
    if (key_pos != std::string::npos) {
        size_t colon = content.find(':', key_pos);
        size_t q1 = content.find('"', colon + 1);
        size_t q2 = content.find('"', q1 + 1);
        if (q1 != std::string::npos && q2 != std::string::npos) {
            content.replace(q1 + 1, q2 - q1 - 1, escaped);
            std::ofstream out(config_path);
            out << content;
        }
    }
}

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
    std::string input_key;
    std::cout << "Enter access key: ";
    std::getline(std::cin, input_key);
    if (input_key != "naomikunikovk") {
        std::cout << "Invalid key.\n";
        return 1;
    }

    const std::string config_path = "config.json";
    std::string cfg_text = read_file_text(config_path);
    std::string game_path = json_get_string(cfg_text, "game_path");
    std::string dll_cfg = json_get_string(cfg_text, "dll_path");

    if (game_path.empty() && argc < 2) {
        std::cout << "Enter full path to GenshinImpact.exe: ";
        std::getline(std::cin, game_path);
        if (!game_path.empty() && game_path.front() == '"' && game_path.back() == '"') {
            game_path = game_path.substr(1, game_path.size() - 2);
        }
        if (!game_path.empty()) {
            save_config_game_path(config_path, game_path);
            std::cout << "Saved game_path to config.json\n";
        }
    }

    const wchar_t* target_proc = (argc >= 2) ? argv[1] : L"GenshinImpact.exe";
    std::wstring rel_dll_w = L"genshin_overlay.dll";
    if (argc >= 3) {
        rel_dll_w = argv[2];
    } else if (!dll_cfg.empty()) {
        rel_dll_w = std::wstring(dll_cfg.begin(), dll_cfg.end());
    }

    wchar_t full_path[MAX_PATH]{};
    if (!GetFullPathNameW(rel_dll_w.c_str(), MAX_PATH, full_path, nullptr)) {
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
