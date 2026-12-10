// src/map.cpp
#include "map.hpp"

#include <imgui.h>
#include <algorithm>
#include <cctype>
#include <cmath>
#include <cstring>

namespace {

float g_zoom = 1.0f;
ImVec2 g_pan{0.0f, 0.0f};
bool g_hide_collected = false;
esp::MapLayer g_active_layer = esp::MapLayer::Teyvat;
char g_search_buf[64]{};

bool contains_icase(const std::string& haystack, const char* needle) {
    if (!needle || needle[0] == '\0') return true;
    size_t nlen = std::strlen(needle);
    if (nlen > haystack.size()) return false;
    for (size_t i = 0; i <= haystack.size() - nlen; ++i) {
        bool match = true;
        for (size_t j = 0; j < nlen; ++j) {
            if (std::tolower(static_cast<unsigned char>(haystack[i + j])) !=
                std::tolower(static_cast<unsigned char>(needle[j]))) {
                match = false;
                break;
            }
        }
        if (match) return true;
    }
    return false;
}

} // namespace

namespace map {

void initialize() {
    g_zoom = 1.0f;
    g_pan = ImVec2(0.0f, 0.0f);
    g_active_layer = esp::MapLayer::Teyvat;
}

esp::MapLayer active_layer() {
    return g_active_layer;
}

void render(bool* open) {
    ImGui::SetNextWindowSize(ImVec2(980.0f, 680.0f), ImGuiCond_FirstUseEver);
    if (!ImGui::Begin("Genshin Impact 7.2 Interactive Map [F7]", open, ImGuiWindowFlags_NoCollapse)) {
        ImGui::End();
        return;
    }

    esp::EspConfig& cfg = esp::config();

    if (ImGui::BeginChild("Sidebar", ImVec2(260.0f, 0.0f), true)) {
        ImGui::TextUnformatted("Map Layer");
        if (ImGui::BeginCombo("##MapLayer", esp::layer_name(g_active_layer))) {
            for (int i = 0; i <= static_cast<int>(esp::MapLayer::FrostMoon); ++i) {
                auto layer = static_cast<esp::MapLayer>(i);
                bool selected = (layer == g_active_layer);
                if (ImGui::Selectable(esp::layer_name(layer), selected)) {
                    g_active_layer = layer;
                    g_pan = ImVec2(0.0f, 0.0f);
                }
                if (selected) ImGui::SetItemDefaultFocus();
            }
            ImGui::EndCombo();
        }

        ImGui::InputTextWithHint("##Search", "Search markers...", g_search_buf, sizeof(g_search_buf));
        ImGui::Separator();

        if (ImGui::CollapsingHeader("ESP Visuals", ImGuiTreeNodeFlags_DefaultOpen)) {
            ImGui::Checkbox("Enable ESP", &cfg.enabled);
            ImGui::Checkbox("Show Distance", &cfg.show_distance);
            ImGui::Checkbox("Tracers", &cfg.show_tracers);
            ImGui::Checkbox("Glow Outline", &cfg.glow_outline);
            const char* styles[] = {"Dot", "Box", "Dot + Tracer"};
            int style_idx = static_cast<int>(cfg.style);
            if (ImGui::Combo("Style", &style_idx, styles, 3)) {
                cfg.style = static_cast<esp::EspStyle>(style_idx);
            }
            ImGui::SliderFloat("Marker Size", &cfg.marker_size, 3.0f, 12.0f, "%.1f");
            ImGui::SliderFloat("Max Dist", &cfg.max_distance, 50.0f, 1000.0f, "%.0fm");
        }

        if (ImGui::CollapsingHeader("Oculi", ImGuiTreeNodeFlags_DefaultOpen)) {
            ImGui::Checkbox("Anemoculus", &cfg.show_anemoculus);
            ImGui::Checkbox("Geoculus", &cfg.show_geoculus);
            ImGui::Checkbox("Electroculus", &cfg.show_electroculus);
            ImGui::Checkbox("Dendroculus", &cfg.show_dendroculus);
            ImGui::Checkbox("Hydroculus", &cfg.show_hydroculus);
            ImGui::Checkbox("Pyroculus", &cfg.show_pyroculus);
            ImGui::Checkbox("Cryoculus", &cfg.show_cryoculus);
            ImGui::Checkbox("Lunoculus", &cfg.show_lunoculus);
        }

        if (ImGui::CollapsingHeader("Chests", ImGuiTreeNodeFlags_DefaultOpen)) {
            ImGui::Checkbox("Common Chest", &cfg.show_common_chest);
            ImGui::Checkbox("Exquisite Chest", &cfg.show_exquisite_chest);
            ImGui::Checkbox("Precious Chest", &cfg.show_precious_chest);
            ImGui::Checkbox("Luxurious Chest", &cfg.show_luxurious_chest);
            ImGui::Checkbox("Remarkable Chest", &cfg.show_remarkable_chest);
            ImGui::Checkbox("Shrine of Depths", &cfg.show_shrine_of_depths);
        }

        if (ImGui::CollapsingHeader("World & Navigation")) {
            ImGui::Checkbox("Teleport Waypoints", &cfg.show_teleports);
            ImGui::Checkbox("Statues of The Seven", &cfg.show_statues);
            ImGui::Checkbox("Domains", &cfg.show_domains);
            ImGui::Checkbox("Puzzles", &cfg.show_puzzles);
            ImGui::Checkbox("Enemies", &cfg.show_enemies);
            ImGui::Checkbox("Resources", &cfg.show_resources);
        }

        ImGui::Separator();
        ImGui::Checkbox("Hide Collected", &g_hide_collected);
        if (ImGui::Button("Reset View", ImVec2(-1.0f, 0.0f))) {
            g_zoom = 1.0f;
            g_pan = ImVec2(0.0f, 0.0f);
        }
        ImGui::EndChild();
    }

    ImGui::SameLine();

    if (ImGui::BeginChild("MapCanvas", ImVec2(0.0f, 0.0f), true, ImGuiWindowFlags_NoScrollbar | ImGuiWindowFlags_NoMove)) {
        ImVec2 canvas_p0 = ImGui::GetCursorScreenPos();
        ImVec2 canvas_sz = ImGui::GetContentRegionAvail();
        if (canvas_sz.x < 50.0f) canvas_sz.x = 50.0f;
        if (canvas_sz.y < 50.0f) canvas_sz.y = 50.0f;
        ImVec2 canvas_p1(canvas_p0.x + canvas_sz.x, canvas_p0.y + canvas_sz.y);

        ImDrawList* draw = ImGui::GetWindowDrawList();
        draw->AddRectFilled(canvas_p0, canvas_p1, IM_COL32(20, 24, 32, 255));
        draw->AddRect(canvas_p0, canvas_p1, IM_COL32(70, 80, 100, 255));

        ImGui::InvisibleButton("canvas", canvas_sz, ImGuiButtonFlags_MouseButtonLeft | ImGuiButtonFlags_MouseButtonRight);
        bool hovered = ImGui::IsItemHovered();
        bool active = ImGui::IsItemActive();

        ImGuiIO& io = ImGui::GetIO();
        if (hovered && io.MouseWheel != 0.0f) {
            float prev_zoom = g_zoom;
            g_zoom = std::clamp(g_zoom * (io.MouseWheel > 0.0f ? 1.15f : 0.87f), 0.25f, 8.0f);
            ImVec2 mouse_rel(io.MousePos.x - (canvas_p0.x + canvas_sz.x * 0.5f),
                             io.MousePos.y - (canvas_p0.y + canvas_sz.y * 0.5f));
            float ratio = g_zoom / prev_zoom;
            g_pan.x = mouse_rel.x - (mouse_rel.x - g_pan.x) * ratio;
            g_pan.y = mouse_rel.y - (mouse_rel.y - g_pan.y) * ratio;
        }

        if (active && ImGui::IsMouseDragging(ImGuiMouseButton_Left)) {
            g_pan.x += io.MouseDelta.x;
            g_pan.y += io.MouseDelta.y;
        }

        draw->PushClipRect(canvas_p0, canvas_p1, true);

        ImVec2 origin(canvas_p0.x + canvas_sz.x * 0.5f + g_pan.x,
                      canvas_p0.y + canvas_sz.y * 0.5f + g_pan.y);

        float grid_step = 64.0f * g_zoom;
        if (grid_step >= 12.0f) {
            for (float x = std::fmod(origin.x - canvas_p0.x, grid_step); x < canvas_sz.x; x += grid_step) {
                draw->AddLine(ImVec2(canvas_p0.x + x, canvas_p0.y), ImVec2(canvas_p0.x + x, canvas_p1.y), IM_COL32(40, 46, 58, 120));
            }
            for (float y = std::fmod(origin.y - canvas_p0.y, grid_step); y < canvas_sz.y; y += grid_step) {
                draw->AddLine(ImVec2(canvas_p0.x, canvas_p0.y + y), ImVec2(canvas_p1.x, canvas_p0.y + y), IM_COL32(40, 46, 58, 120));
            }
        }

        esp::Vec3 ppos = esp::player_position();
        ImVec2 player_screen(origin.x + ppos.x * g_zoom, origin.y - ppos.z * g_zoom);
        draw->AddCircleFilled(player_screen, 6.0f, IM_COL32(255, 255, 255, 255));
        draw->AddCircle(player_screen, 8.0f, IM_COL32(60, 180, 255, 255), 0, 2.0f);

        auto& list = esp::markers();
        for (auto& m : list) {
            if (m.layer != g_active_layer) continue;
            if (!esp::is_category_enabled(m.category)) continue;
            if (g_hide_collected && m.collected) continue;
            if (!contains_icase(m.label, g_search_buf)) continue;

            ImVec2 pos(origin.x + m.position.x * g_zoom, origin.y - m.position.z * g_zoom);
            ImU32 col = m.collected ? IM_COL32(120, 120, 120, 140) : esp::category_color(m.category);

            draw->AddCircleFilled(pos, 5.5f, col);
            draw->AddCircle(pos, 6.5f, IM_COL32(0, 0, 0, 220), 0, 1.5f);

            float dx = io.MousePos.x - pos.x;
            float dy = io.MousePos.y - pos.y;
            if (hovered && (dx * dx + dy * dy) <= 64.0f) {
                ImGui::SetTooltip("%s\n(%.0f, %.0f, %.0f)\nRight-click to toggle collected",
                                  m.label.c_str(), m.position.x, m.position.y, m.position.z);
                if (ImGui::IsMouseClicked(ImGuiMouseButton_Right)) {
                    m.collected = !m.collected;
                }
            }
        }

        draw->PopClipRect();
        ImGui::EndChild();
    }

    ImGui::End();
}

} // namespace map
