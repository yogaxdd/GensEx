// TreesEx/src/overlay.hpp
#pragma once

#include <d3d11.h>

namespace overlay {

void on_present(IDXGISwapChain* swap_chain);
void on_pre_resize();
void on_post_resize(IDXGISwapChain* swap_chain);
void shutdown();

} // namespace overlay
