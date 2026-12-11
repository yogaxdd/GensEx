// TreesEx/src/mono_bridge.hpp
#pragma once

#include <cstdint>

namespace mono_bridge {

struct CheatState {
    bool godmode = false;
    bool no_trip = false;
    bool auto_respawn = true;
    bool disable_kaizo = false;
    float speed_mult = 1.0f;
    int32_t coins_to_add = 100;

    // Live readouts
    bool attached = false;
    int32_t current_coins = 0;
    int32_t level_reached = 0;
    int32_t checkpoint = -1;
};

bool initialize();
void tick();
void add_coins(int32_t amount);
void unlock_all_levels();
CheatState& state();

} // namespace mono_bridge
