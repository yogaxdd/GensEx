// src/overlay.hpp
#pragma once

#include <d3d11.h>

namespace overlay {

void on_present(IDXGISwapChain* swap_chain);
void on_pre_resize();
void on_post_resize(IDXGISwapChain* swap_chain);
void shutdown();

bool is_map_open();
void set_map_open(bool open);

} // namespace overlay
