// src/esp.cpp
#include "esp.hpp"

#include <imgui.h>
#include <cmath>
#include <cstdio>

namespace {

esp::EspConfig g_config{};
std::vector<esp::WorldMarker> g_markers{};
esp::Vec3 g_player_pos{0.0f, 0.0f, 0.0f};
float g_view_matrix[16]{
    1.0f, 0.0f, 0.0f, 0.0f,
    0.0f, 1.0f, 0.0f, 0.0f,
    0.0f, 0.0f, 1.0f, 0.0f,
    0.0f, 0.0f, 0.0f, 1.0f
};

bool world_to_screen(const esp::Vec3& world, const float m[16], float screen_w, float screen_h, esp::Vec2& out) {
    float clip_x = world.x * m[0] + world.y * m[4] + world.z * m[8]  + m[12];
    float clip_y = world.x * m[1] + world.y * m[5] + world.z * m[9]  + m[13];
    float clip_w = world.x * m[3] + world.y * m[7] + world.z * m[11] + m[15];

    if (clip_w < 0.001f) {
        return false;
    }

    float ndc_x = clip_x / clip_w;
    float ndc_y = clip_y / clip_w;

    out.x = (screen_w * 0.5f) * (1.0f + ndc_x);
    out.y = (screen_h * 0.5f) * (1.0f - ndc_y);
    return true;
}

float distance_3d(const esp::Vec3& a, const esp::Vec3& b) {
    float dx = a.x - b.x;
    float dy = a.y - b.y;
    float dz = a.z - b.z;
    return std::sqrt(dx * dx + dy * dy + dz * dz);
}

} // namespace

namespace esp {

void initialize() {
    g_markers.clear();
    uint64_t id = 1;

    // Teyvat
    g_markers.push_back({id++, "Mondstadt Teleport", MapLayer::Teyvat, MarkerCategory::Teleport, {0.0f, 15.0f, 0.0f}, false});
    g_markers.push_back({id++, "Anemoculus - Windrise", MapLayer::Teyvat, MarkerCategory::Anemoculus, {140.0f, 28.0f, -90.0f}, false});
    g_markers.push_back({id++, "Geoculus - Guyun Stone Forest", MapLayer::Teyvat, MarkerCategory::Geoculus, {95.0f, 22.0f, -340.0f}, false});
    g_markers.push_back({id++, "Electroculus - Narukami", MapLayer::Teyvat, MarkerCategory::Electroculus, {420.0f, 36.0f, -410.0f}, false});
    g_markers.push_back({id++, "Dendroculus - Sumeru", MapLayer::Teyvat, MarkerCategory::Dendroculus, {-260.0f, 30.0f, -220.0f}, false});
    g_markers.push_back({id++, "Hydroculus - Fontaine", MapLayer::Teyvat, MarkerCategory::Hydroculus, {-180.0f, 24.0f, 160.0f}, false});
    g_markers.push_back({id++, "Pyroculus - Natlan", MapLayer::Teyvat, MarkerCategory::Pyroculus, {-480.0f, 40.0f, -60.0f}, false});
    g_markers.push_back({id++, "Cryoculus - Snezhnaya", MapLayer::Teyvat, MarkerCategory::Cryoculus, {120.0f, 52.0f, 420.0f}, false});
    g_markers.push_back({id++, "Common Chest", MapLayer::Teyvat, MarkerCategory::CommonChest, {45.0f, 12.0f, 30.0f}, false});
    g_markers.push_back({id++, "Exquisite Chest", MapLayer::Teyvat, MarkerCategory::ExquisiteChest, {75.0f, 16.0f, -40.0f}, false});
    g_markers.push_back({id++, "Precious Chest", MapLayer::Teyvat, MarkerCategory::PreciousChest, {-65.0f, 20.0f, 95.0f}, false});
    g_markers.push_back({id++, "Luxurious Chest", MapLayer::Teyvat, MarkerCategory::LuxuriousChest, {260.0f, 48.0f, 120.0f}, false});
    g_markers.push_back({id++, "Remarkable Chest", MapLayer::Teyvat, MarkerCategory::RemarkableChest, {190.0f, 18.0f, -150.0f}, false});
    g_markers.push_back({id++, "Shrine of Depths", MapLayer::Teyvat, MarkerCategory::ShrineOfDepths, {-140.0f, 25.0f, 210.0f}, false});

    // Enkanomiya
    g_markers.push_back({id++, "Dainichi Mikoshi Waypoint", MapLayer::Enkanomiya, MarkerCategory::Teleport, {0.0f, 20.0f, 0.0f}, false});
    g_markers.push_back({id++, "Luxurious Chest - Enkanomiya", MapLayer::Enkanomiya, MarkerCategory::LuxuriousChest, {85.0f, 14.0f, -70.0f}, false});

    // The Chasm
    g_markers.push_back({id++, "The Chasm Underground Waypoint", MapLayer::TheChasm, MarkerCategory::Teleport, {10.0f, -40.0f, 20.0f}, false});
    g_markers.push_back({id++, "Precious Chest - Chasm", MapLayer::TheChasm, MarkerCategory::PreciousChest, {-90.0f, -55.0f, 65.0f}, false});

    // Sea of Bygone Eras
    g_markers.push_back({id++, "Sea of Bygone Eras Waypoint", MapLayer::SeaOfBygoneEras, MarkerCategory::Teleport, {0.0f, -20.0f, 0.0f}, false});
    g_markers.push_back({id++, "Hydroculus - Bygone Eras", MapLayer::SeaOfBygoneEras, MarkerCategory::Hydroculus, {110.0f, -12.0f, 45.0f}, false});

    // Ancient Sacred Mountain
    g_markers.push_back({id++, "Sacred Mountain Waypoint", MapLayer::AncientSacredMountain, MarkerCategory::Teleport, {0.0f, 30.0f, 0.0f}, false});
    g_markers.push_back({id++, "Pyroculus - Sacred Mountain", MapLayer::AncientSacredMountain, MarkerCategory::Pyroculus, {-75.0f, 42.0f, -55.0f}, false});

    // Temple of Space
    g_markers.push_back({id++, "Temple of Space Waypoint", MapLayer::TempleOfSpace, MarkerCategory::Teleport, {0.0f, 10.0f, 0.0f}, false});
    g_markers.push_back({id++, "Luxurious Chest - Temple of Space", MapLayer::TempleOfSpace, MarkerCategory::LuxuriousChest, {60.0f, 15.0f, 90.0f}, false});

    // Frost Moon
    g_markers.push_back({id++, "Frost Moon Waypoint", MapLayer::FrostMoon, MarkerCategory::Teleport, {0.0f, 10.0f, 0.0f}, false});
    g_markers.push_back({id++, "Lunoculus - Frost Moon", MapLayer::FrostMoon, MarkerCategory::Lunoculus, {90.0f, 28.0f, -60.0f}, false});
}

bool is_category_enabled(MarkerCategory cat) {
    switch (cat) {
        case MarkerCategory::Anemoculus:      return g_config.show_anemoculus;
        case MarkerCategory::Geoculus:        return g_config.show_geoculus;
        case MarkerCategory::Electroculus:    return g_config.show_electroculus;
        case MarkerCategory::Dendroculus:     return g_config.show_dendroculus;
        case MarkerCategory::Hydroculus:      return g_config.show_hydroculus;
        case MarkerCategory::Pyroculus:       return g_config.show_pyroculus;
        case MarkerCategory::Cryoculus:       return g_config.show_cryoculus;
        case MarkerCategory::Lunoculus:       return g_config.show_lunoculus;
        case MarkerCategory::CommonChest:     return g_config.show_common_chest;
        case MarkerCategory::ExquisiteChest:  return g_config.show_exquisite_chest;
        case MarkerCategory::PreciousChest:   return g_config.show_precious_chest;
        case MarkerCategory::LuxuriousChest:  return g_config.show_luxurious_chest;
        case MarkerCategory::RemarkableChest: return g_config.show_remarkable_chest;
        case MarkerCategory::ShrineOfDepths:  return g_config.show_shrine_of_depths;
        case MarkerCategory::Teleport:        return g_config.show_teleports;
        case MarkerCategory::StatueOfSeven:   return g_config.show_statues;
        case MarkerCategory::Domain:          return g_config.show_domains;
        case MarkerCategory::Puzzle:          return g_config.show_puzzles;
        case MarkerCategory::Enemy:           return g_config.show_enemies;
        case MarkerCategory::Resource:        return g_config.show_resources;
    }
    return false;
}

uint32_t category_color(MarkerCategory cat) {
    switch (cat) {
        case MarkerCategory::Anemoculus:      return IM_COL32(110, 240, 200, 255);
        case MarkerCategory::Geoculus:        return IM_COL32(255, 200, 70, 255);
        case MarkerCategory::Electroculus:    return IM_COL32(190, 120, 255, 255);
        case MarkerCategory::Dendroculus:     return IM_COL32(130, 235, 90, 255);
        case MarkerCategory::Hydroculus:      return IM_COL32(80, 190, 255, 255);
        case MarkerCategory::Pyroculus:       return IM_COL32(255, 110, 70, 255);
        case MarkerCategory::Cryoculus:       return IM_COL32(170, 235, 255, 255);
        case MarkerCategory::Lunoculus:       return IM_COL32(200, 210, 255, 255);
        case MarkerCategory::CommonChest:     return IM_COL32(190, 190, 190, 255);
        case MarkerCategory::ExquisiteChest:  return IM_COL32(110, 210, 150, 255);
        case MarkerCategory::PreciousChest:   return IM_COL32(100, 170, 255, 255);
        case MarkerCategory::LuxuriousChest:  return IM_COL32(255, 205, 60, 255);
        case MarkerCategory::RemarkableChest: return IM_COL32(120, 235, 220, 255);
        case MarkerCategory::ShrineOfDepths:  return IM_COL32(240, 150, 255, 255);
        case MarkerCategory::Teleport:        return IM_COL32(120, 180, 255, 255);
        case MarkerCategory::StatueOfSeven:   return IM_COL32(150, 225, 255, 255);
        case MarkerCategory::Domain:          return IM_COL32(180, 160, 255, 255);
        case MarkerCategory::Puzzle:          return IM_COL32(210, 130, 255, 255);
        case MarkerCategory::Enemy:           return IM_COL32(255, 90, 90, 255);
        case MarkerCategory::Resource:        return IM_COL32(120, 240, 140, 255);
    }
    return IM_COL32(255, 255, 255, 255);
}

const char* layer_name(MapLayer layer) {
    switch (layer) {
        case MapLayer::Teyvat:                return "Teyvat Map";
        case MapLayer::Enkanomiya:            return "Enkanomiya";
        case MapLayer::TheChasm:              return "The Chasm";
        case MapLayer::SeaOfBygoneEras:       return "Sea of Bygone Eras";
        case MapLayer::AncientSacredMountain: return "Ancient Sacred Mountain";
        case MapLayer::TempleOfSpace:         return "Temple of Space";
        case MapLayer::FrostMoon:             return "Frost Moon";
    }
    return "Teyvat Map";
}

void render(float screen_w, float screen_h, MapLayer active_layer) {
    if (!g_config.enabled) return;

    ImDrawList* draw = ImGui::GetBackgroundDrawList();
    if (!draw) return;

    ImVec2 tracer_origin(screen_w * 0.5f, screen_h);

    for (const auto& marker : g_markers) {
        if (marker.layer != active_layer || marker.collected || !is_category_enabled(marker.category)) {
            continue;
        }

        float dist = distance_3d(g_player_pos, marker.position);
        if (dist > g_config.max_distance) {
            continue;
        }

        Vec2 screen_pos{};
        if (!world_to_screen(marker.position, g_view_matrix, screen_w, screen_h, screen_pos)) {
            continue;
        }

        if (screen_pos.x < -50.0f || screen_pos.x > screen_w + 50.0f ||
            screen_pos.y < -50.0f || screen_pos.y > screen_h + 50.0f) {
            continue;
        }

        ImU32 col = category_color(marker.category);
        ImVec2 pt(screen_pos.x, screen_pos.y);

        if (g_config.show_tracers || g_config.style == EspStyle::DotAndTracer) {
            draw->AddLine(tracer_origin, pt, col, 1.2f);
        }

        if (g_config.style == EspStyle::Box) {
            float r = g_config.marker_size + 2.0f;
            if (g_config.glow_outline) {
                draw->AddRect(ImVec2(pt.x - r - 1.0f, pt.y - r - 1.0f), ImVec2(pt.x + r + 1.0f, pt.y + r + 1.0f), IM_COL32(0, 0, 0, 200), 0.0f, 0, 2.0f);
            }
            draw->AddRect(ImVec2(pt.x - r, pt.y - r), ImVec2(pt.x + r, pt.y + r), col, 0.0f, 0, 1.5f);
        } else {
            draw->AddCircleFilled(pt, g_config.marker_size, col);
            if (g_config.glow_outline) {
                draw->AddCircle(pt, g_config.marker_size + 2.0f, IM_COL32(0, 0, 0, 200), 0, 1.5f);
            }
        }

        char buf[128]{};
        if (g_config.show_distance) {
            std::snprintf(buf, sizeof(buf), "%s [%.0fm]", marker.label.c_str(), dist);
        } else {
            std::snprintf(buf, sizeof(buf), "%s", marker.label.c_str());
        }

        ImVec2 text_pos(pt.x + g_config.marker_size + 5.0f, pt.y - 7.0f);
        draw->AddText(ImVec2(text_pos.x + 1.0f, text_pos.y + 1.0f), IM_COL32(0, 0, 0, 220), buf);
        draw->AddText(text_pos, col, buf);
    }
}

EspConfig& config() {
    return g_config;
}

std::vector<WorldMarker>& markers() {
    return g_markers;
}

Vec3 player_position() {
    return g_player_pos;
}

} // namespace esp
