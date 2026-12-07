// src/hook.hpp
#pragma once

#include <d3d11.h>
#include <dxgi.h>
#include <cstdint>

namespace hook {

using PresentFn = HRESULT(__stdcall*)(IDXGISwapChain* swap_chain, UINT sync_interval, UINT flags);
using ResizeBuffersFn = HRESULT(__stdcall*)(IDXGISwapChain* swap_chain, UINT buffer_count, UINT width, UINT height, DXGI_FORMAT new_format, UINT swap_chain_flags);

bool initialize();
void shutdown();

PresentFn original_present();
ResizeBuffersFn original_resize_buffers();

} // namespace hook
