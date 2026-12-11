// TreesEx/src/overlay.cpp
#include "overlay.hpp"
#include "mono_bridge.hpp"

#include <imgui.h>
#include <imgui_impl_dx11.h>
#include <imgui_impl_win32.h>
#include <windows.h>

extern IMGUI_IMPL_API LRESULT ImGui_ImplWin32_WndProcHandler(HWND hWnd, UINT msg, WPARAM wParam, LPARAM lParam);

namespace {

bool g_initialized = false;
bool g_menu_open = true;
HWND g_hwnd = nullptr;
WNDPROC g_orig_wndproc = nullptr;

ID3D11Device* g_device = nullptr;
ID3D11DeviceContext* g_context = nullptr;
ID3D11RenderTargetView* g_rtv = nullptr;

void create_render_target(IDXGISwapChain* swap_chain) {
    ID3D11Texture2D* back_buffer = nullptr;
    if (SUCCEEDED(swap_chain->GetBuffer(0, __uuidof(ID3D11Texture2D), reinterpret_cast<void**>(&back_buffer))) && back_buffer) {
        g_device->CreateRenderTargetView(back_buffer, nullptr, &g_rtv);
        back_buffer->Release();
    }
}

void cleanup_render_target() {
    if (g_rtv) {
        g_rtv->Release();
        g_rtv = nullptr;
    }
}

LRESULT CALLBACK hooked_wndproc(HWND hwnd, UINT msg, WPARAM wparam, LPARAM lparam) {
    if (msg == WM_KEYDOWN && wparam == VK_F7 && !(lparam & 0x40000000)) {
        g_menu_open = !g_menu_open;
    }

    if (g_menu_open) {
        if (ImGui_ImplWin32_WndProcHandler(hwnd, msg, wparam, lparam)) {
            return TRUE;
        }
    }

    return CallWindowProcW(g_orig_wndproc, hwnd, msg, wparam, lparam);
}

bool init_imgui(IDXGISwapChain* swap_chain) {
    if (FAILED(swap_chain->GetDevice(__uuidof(ID3D11Device), reinterpret_cast<void**>(&g_device))) || !g_device) {
        return false;
    }
    g_device->GetImmediateContext(&g_context);

    DXGI_SWAP_CHAIN_DESC sd{};
    swap_chain->GetDesc(&sd);
    g_hwnd = sd.OutputWindow;

    create_render_target(swap_chain);

    IMGUI_CHECKVERSION();
    ImGui::CreateContext();
    ImGuiIO& io = ImGui::GetIO();
    io.ConfigFlags |= ImGuiConfigFlags_NavEnableKeyboard;
    io.IniFilename = nullptr;

    ImGui::StyleColorsDark();
    ImGui_ImplWin32_Init(g_hwnd);
    ImGui_ImplDX11_Init(g_device, g_context);

    g_orig_wndproc = reinterpret_cast<WNDPROC>(
        SetWindowLongPtrW(g_hwnd, GWLP_WNDPROC, reinterpret_cast<LONG_PTR>(&hooked_wndproc))
    );

    mono_bridge::initialize();
    g_initialized = true;
    return true;
}

} // namespace

namespace overlay {

void on_present(IDXGISwapChain* swap_chain) {
    if (!g_initialized) {
        if (!init_imgui(swap_chain)) return;
    }

    mono_bridge::tick();

    ImGui_ImplDX11_NewFrame();
    ImGui_ImplWin32_NewFrame();
    ImGui::NewFrame();

    ImGuiIO& io = ImGui::GetIO();
    io.MouseDrawCursor = g_menu_open;

    if (g_menu_open) {
        ImGui::SetNextWindowSize(ImVec2(420.0f, 340.0f), ImGuiCond_FirstUseEver);
        if (ImGui::Begin("Trees Hate You - ImGui [F7]", &g_menu_open, ImGuiWindowFlags_NoCollapse)) {
            auto& st = mono_bridge::state();
            ImGui::Text("Mono Attached: %s", st.attached ? "YES" : "NO");
            ImGui::Separator();

            if (ImGui::BeginTabBar("TreesTabs")) {
                if (ImGui::BeginTabItem("Player")) {
                    ImGui::Checkbox("Godmode (Anti-Death)", &st.godmode);
                    ImGui::Checkbox("No Tripping", &st.no_trip);
                    ImGui::Checkbox("Auto Respawn", &st.auto_respawn);
                    ImGui::SliderFloat("Speed Multiplier", &st.speed_mult, 1.0f, 10.0f, "%.1fx");
                    ImGui::EndTabItem();
                }

                if (ImGui::BeginTabItem("Economy & Unlocks")) {
                    ImGui::Text("Current Coins: %d", st.current_coins);
                    ImGui::Text("Level Reached: %d | Checkpoint: %d", st.level_reached, st.checkpoint);
                    ImGui::Checkbox("Disable Kaizo Mode", &st.disable_kaizo);
                    ImGui::InputInt("Amount", &st.coins_to_add);
                    if (ImGui::Button("Add Coins")) {
                        mono_bridge::add_coins(st.coins_to_add);
                    }
                    ImGui::SameLine();
                    if (ImGui::Button("Unlock All Levels")) {
                        mono_bridge::unlock_all_levels();
                    }
                    ImGui::EndTabItem();
                }

                ImGui::EndTabBar();
            }
        }
        ImGui::End();
    }

    ImGui::Render();
    g_context->OMSetRenderTargets(1, &g_rtv, nullptr);
    ImGui_ImplDX11_RenderDrawData(ImGui::GetDrawData());
}

void on_pre_resize() {
    if (!g_initialized) return;
    cleanup_render_target();
}

void on_post_resize(IDXGISwapChain* swap_chain) {
    if (!g_initialized) return;
    create_render_target(swap_chain);
}

void shutdown() {
    if (!g_initialized) return;
    if (g_hwnd && g_orig_wndproc) {
        SetWindowLongPtrW(g_hwnd, GWLP_WNDPROC, reinterpret_cast<LONG_PTR>(g_orig_wndproc));
        g_orig_wndproc = nullptr;
    }
    ImGui_ImplDX11_Shutdown();
    ImGui_ImplWin32_Shutdown();
    ImGui::DestroyContext();
    cleanup_render_target();
    if (g_context) { g_context->Release(); g_context = nullptr; }
    if (g_device) { g_device->Release(); g_device = nullptr; }
    g_initialized = false;
}

} // namespace overlay
