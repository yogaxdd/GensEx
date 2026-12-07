// src/esp.hpp
#pragma once

#include <cstdint>
#include <string>
#include <vector>

namespace esp {

struct Vec3 {
    float x = 0.0f;
    float y = 0.0f;
    float z = 0.0f;
};

struct Vec2 {
    float x = 0.0f;
    float y = 0.0f;
};

enum class MapLayer : uint8_t {
    Teyvat = 0,
    Enkanomiya,
    TheChasm,
    SeaOfBygoneEras,
    AncientSacredMountain,
    TempleOfSpace,
    FrostMoon
};

enum class MarkerCategory : uint8_t {
    // Oculi
    Anemoculus = 0,
    Geoculus,
    Electroculus,
    Dendroculus,
    Hydroculus,
    Pyroculus,
    Cryoculus,
    Lunoculus,
    // Chests
    CommonChest,
    ExquisiteChest,
    PreciousChest,
    LuxuriousChest,
    RemarkableChest,
    ShrineOfDepths,
    // Navigation & World
    Teleport,
    StatueOfSeven,
    Domain,
    Puzzle,
    Enemy,
    Resource
};

enum class EspStyle : uint8_t {
    Dot = 0,
    Box,
    DotAndTracer
};

struct WorldMarker {
    uint64_t id = 0;
    std::string label;
    MapLayer layer = MapLayer::Teyvat;
    MarkerCategory category = MarkerCategory::CommonChest;
    Vec3 position;
    bool collected = false;
};

struct EspConfig {
    bool enabled = true;
    float max_distance = 350.0f;
    bool show_distance = true;
    bool show_tracers = false;
    bool glow_outline = true;
    float marker_size = 5.0f;
    EspStyle style = EspStyle::Dot;

    // Oculi filters
    bool show_anemoculus = true;
    bool show_geoculus = true;
    bool show_electroculus = true;
    bool show_dendroculus = true;
    bool show_hydroculus = true;
    bool show_pyroculus = true;
    bool show_cryoculus = true;
    bool show_lunoculus = true;

    // Chest filters
    bool show_common_chest = true;
    bool show_exquisite_chest = true;
    bool show_precious_chest = true;
    bool show_luxurious_chest = true;
    bool show_remarkable_chest = true;
    bool show_shrine_of_depths = true;

    // World filters
    bool show_teleports = true;
    bool show_statues = true;
    bool show_domains = true;
    bool show_puzzles = true;
    bool show_enemies = false;
    bool show_resources = false;
};

void initialize();
void render(float screen_w, float screen_h, MapLayer active_layer);

EspConfig& config();
std::vector<WorldMarker>& markers();
Vec3 player_position();

bool is_category_enabled(MarkerCategory cat);
uint32_t category_color(MarkerCategory cat);
const char* layer_name(MapLayer layer);

} // namespace esp
