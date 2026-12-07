// src/map.hpp
#pragma once

#include "esp.hpp"

namespace map {

void initialize();
void render(bool* open);
esp::MapLayer active_layer();

} // namespace map
