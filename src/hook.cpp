// src/hook.cpp
#include "hook.hpp"
#include "overlay.hpp"

#include <MinHook.h>
#include <windows.h>

namespace {

hook::PresentFn g_orig_present = nullptr;
hook::ResizeBuffersFn g_orig_resize = nullptr;
void* g_present_target = nullptr;
void* g_resize_target = nullptr;

HRESULT __stdcall hooked_present(IDXGISwapChain* swap_chain, UINT sync_interval, UINT flags) {
    overlay::on_present(swap_chain);
    return g_orig_present(swap_chain, sync_interval, flags);
}

HRESULT __stdcall hooked_resize_buffers(IDXGISwapChain* swap_chain, UINT buffer_count, UINT width, UINT height, DXGI_FORMAT new_format, UINT swap_chain_flags) {
    overlay::on_pre_resize();
    HRESULT hr = g_orig_resize(swap_chain, buffer_count, width, height, new_format, swap_chain_flags);
    overlay::on_post_resize(swap_chain);
    return hr;
}

bool get_swapchain_vtable(void** out_vtable, size_t count) {
    WNDCLASSEXW wc{};
    wc.cbSize = sizeof(wc);
    wc.lpfnWndProc = DefWindowProcW;
    wc.hInstance = GetModuleHandleW(nullptr);
    wc.lpszClassName = L"DummyDX11Class";
    RegisterClassExW(&wc);

    HWND hwnd = CreateWindowExW(
        0, wc.lpszClassName, L"", WS_OVERLAPPEDWINDOW,
        0, 0, 100, 100, nullptr, nullptr, wc.hInstance, nullptr
    );
    if (!hwnd) {
        UnregisterClassW(wc.lpszClassName, wc.hInstance);
        return false;
    }

    DXGI_SWAP_CHAIN_DESC sd{};
    sd.BufferCount = 1;
    sd.BufferDesc.Format = DXGI_FORMAT_R8G8B8A8_UNORM;
    sd.BufferUsage = DXGI_USAGE_RENDER_TARGET_OUTPUT;
    sd.OutputWindow = hwnd;
    sd.SampleDesc.Count = 1;
    sd.Windowed = TRUE;
    sd.SwapEffect = DXGI_SWAP_EFFECT_DISCARD;

    IDXGISwapChain* swap_chain = nullptr;
    ID3D11Device* device = nullptr;
    ID3D11DeviceContext* context = nullptr;
    D3D_FEATURE_LEVEL feature_level{};

    HRESULT hr = D3D11CreateDeviceAndSwapChain(
        nullptr, D3D_DRIVER_TYPE_HARDWARE, nullptr, 0,
        nullptr, 0, D3D11_SDK_VERSION, &sd,
        &swap_chain, &device, &feature_level, &context
    );

    bool ok = false;
    if (SUCCEEDED(hr) && swap_chain) {
        void** vtable = *reinterpret_cast<void***>(swap_chain);
        for (size_t i = 0; i < count; ++i) {
            out_vtable[i] = vtable[i];
        }
        ok = true;
    }

    if (context) context->Release();
    if (device) device->Release();
    if (swap_chain) swap_chain->Release();
    DestroyWindow(hwnd);
    UnregisterClassW(wc.lpszClassName, wc.hInstance);
    return ok;
}

} // namespace

namespace hook {

bool initialize() {
    void* vtable[18]{};
    if (!get_swapchain_vtable(vtable, 18)) {
        return false;
    }

    g_present_target = vtable[8];
    g_resize_target = vtable[13];

    if (MH_Initialize() != MH_OK) {
        return false;
    }

    if (MH_CreateHook(g_present_target, reinterpret_cast<void*>(&hooked_present), reinterpret_cast<void**>(&g_orig_present)) != MH_OK) {
        MH_Uninitialize();
        return false;
    }

    if (MH_CreateHook(g_resize_target, reinterpret_cast<void*>(&hooked_resize_buffers), reinterpret_cast<void**>(&g_orig_resize)) != MH_OK) {
        MH_RemoveHook(g_present_target);
        MH_Uninitialize();
        return false;
    }

    if (MH_EnableHook(MH_ALL_HOOKS) != MH_OK) {
        MH_RemoveHook(g_resize_target);
        MH_RemoveHook(g_present_target);
        MH_Uninitialize();
        return false;
    }

    return true;
}

void shutdown() {
    MH_DisableHook(MH_ALL_HOOKS);
    if (g_present_target) MH_RemoveHook(g_present_target);
    if (g_resize_target) MH_RemoveHook(g_resize_target);
    MH_Uninitialize();
    overlay::shutdown();
}

PresentFn original_present() {
    return g_orig_present;
}

ResizeBuffersFn original_resize_buffers() {
    return g_orig_resize;
}

} // namespace hook
