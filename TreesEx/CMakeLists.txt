# TreesEx/CMakeLists.txt
cmake_minimum_required(VERSION 3.20)
project(trees_overlay LANGUAGES CXX C)

set(CMAKE_CXX_STANDARD 20)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

add_library(trees_overlay SHARED
    src/dllmain.cpp
    src/hook.cpp
    src/overlay.cpp
    src/mono_bridge.cpp
    ../third_party/imgui/imgui.cpp
    ../third_party/imgui/imgui_draw.cpp
    ../third_party/imgui/imgui_tables.cpp
    ../third_party/imgui/imgui_widgets.cpp
    ../third_party/imgui/backends/imgui_impl_dx11.cpp
    ../third_party/imgui/backends/imgui_impl_win32.cpp
    ../third_party/minhook/src/buffer.c
    ../third_party/minhook/src/hook.c
    ../third_party/minhook/src/trampoline.c
    ../third_party/minhook/src/hde/hde64.c
)

target_include_directories(trees_overlay PRIVATE
    ${CMAKE_CURRENT_SOURCE_DIR}/src
    ${CMAKE_CURRENT_SOURCE_DIR}/../third_party/imgui
    ${CMAKE_CURRENT_SOURCE_DIR}/../third_party/imgui/backends
    ${CMAKE_CURRENT_SOURCE_DIR}/../third_party/minhook/include
)

target_link_libraries(trees_overlay PRIVATE
    d3d11
    dxgi
)

if(MSVC)
    target_compile_options(trees_overlay PRIVATE /W4 /O2 /EHsc)
endif()

add_executable(trees_loader
    loader/main.cpp
)

if(MSVC)
    target_compile_options(trees_loader PRIVATE /W4 /O2 /EHsc)
endif()
