// TreesEx/src/mono_bridge.cpp
#include "mono_bridge.hpp"

#include <windows.h>

namespace {

using MonoDomain = void;
using MonoAssembly = void;
using MonoImage = void;
using MonoClass = void;
using MonoClassField = void;
using MonoObject = void;
using MonoThread = void;

using fn_mono_get_root_domain = MonoDomain* (*)();
using fn_mono_thread_attach = MonoThread* (*)(MonoDomain*);
using fn_mono_domain_assembly_open = MonoAssembly* (*)(MonoDomain*, const char*);
using fn_mono_assembly_get_image = MonoImage* (*)(MonoAssembly*);
using fn_mono_class_from_name = MonoClass* (*)(MonoImage*, const char*, const char*);
using fn_mono_class_get_field_from_name = MonoClassField* (*)(MonoClass*, const char*);
using fn_mono_class_vtable = void* (*)(MonoDomain*, MonoClass*);
using fn_mono_field_static_get_value = void (*)(void*, MonoClassField*, void*);
using fn_mono_field_get_value = void (*)(MonoObject*, MonoClassField*, void*);
using fn_mono_field_set_value = void (*)(MonoObject*, MonoClassField*, void*);

fn_mono_get_root_domain p_mono_get_root_domain = nullptr;
fn_mono_thread_attach p_mono_thread_attach = nullptr;
fn_mono_domain_assembly_open p_mono_domain_assembly_open = nullptr;
fn_mono_assembly_get_image p_mono_assembly_get_image = nullptr;
fn_mono_class_from_name p_mono_class_from_name = nullptr;
fn_mono_class_get_field_from_name p_mono_class_get_field_from_name = nullptr;
fn_mono_class_vtable p_mono_class_vtable = nullptr;
fn_mono_field_static_get_value p_mono_field_static_get_value = nullptr;
fn_mono_field_get_value p_mono_field_get_value = nullptr;
fn_mono_field_set_value p_mono_field_set_value = nullptr;

MonoDomain* g_domain = nullptr;
MonoImage* g_image = nullptr;

MonoClass* g_pc_class = nullptr;
MonoClassField* g_pc_instance = nullptr;
MonoClassField* g_pc_speed_mult = nullptr;
MonoClassField* g_pc_dead = nullptr;
MonoClassField* g_pc_tripping = nullptr;
MonoClassField* g_pc_auto_respawn = nullptr;

MonoClass* g_pd_class = nullptr;
MonoClassField* g_pd_active_file = nullptr;
MonoClassField* g_pd_coin_count = nullptr;
MonoClassField* g_pd_level_reached = nullptr;
MonoClassField* g_pd_checkpoint = nullptr;
MonoClassField* g_pd_kaizo = nullptr;

mono_bridge::CheatState g_state{};

template <typename T>
bool resolve(HMODULE mod, const char* name, T& out) {
    out = reinterpret_cast<T>(GetProcAddress(mod, name));
    return out != nullptr;
}

MonoObject* get_static_object(MonoClass* klass, MonoClassField* field) {
    if (!g_domain || !klass || !field) return nullptr;
    void* vtable = p_mono_class_vtable(g_domain, klass);
    if (!vtable) return nullptr;
    MonoObject* obj = nullptr;
    p_mono_field_static_get_value(vtable, field, &obj);
    return obj;
}

} // namespace

namespace mono_bridge {

bool initialize() {
    HMODULE mono = GetModuleHandleW(L"mono-2.0-bdwgc.dll");
    if (!mono) {
        return false;
    }

    if (!resolve(mono, "mono_get_root_domain", p_mono_get_root_domain) ||
        !resolve(mono, "mono_thread_attach", p_mono_thread_attach) ||
        !resolve(mono, "mono_domain_assembly_open", p_mono_domain_assembly_open) ||
        !resolve(mono, "mono_assembly_get_image", p_mono_assembly_get_image) ||
        !resolve(mono, "mono_class_from_name", p_mono_class_from_name) ||
        !resolve(mono, "mono_class_get_field_from_name", p_mono_class_get_field_from_name) ||
        !resolve(mono, "mono_class_vtable", p_mono_class_vtable) ||
        !resolve(mono, "mono_field_static_get_value", p_mono_field_static_get_value) ||
        !resolve(mono, "mono_field_get_value", p_mono_field_get_value) ||
        !resolve(mono, "mono_field_set_value", p_mono_field_set_value)) {
        return false;
    }

    g_domain = p_mono_get_root_domain();
    if (!g_domain) return false;
    p_mono_thread_attach(g_domain);

    MonoAssembly* asm_cs = p_mono_domain_assembly_open(g_domain, "Trees Hate You_Data/Managed/Assembly-CSharp.dll");
    if (!asm_cs) return false;

    g_image = p_mono_assembly_get_image(asm_cs);
    if (!g_image) return false;

    g_pc_class = p_mono_class_from_name(g_image, "", "PlayerController");
    if (g_pc_class) {
        g_pc_instance = p_mono_class_get_field_from_name(g_pc_class, "instance");
        g_pc_speed_mult = p_mono_class_get_field_from_name(g_pc_class, "speedMult");
        g_pc_dead = p_mono_class_get_field_from_name(g_pc_class, "dead");
        g_pc_tripping = p_mono_class_get_field_from_name(g_pc_class, "tripping");
        g_pc_auto_respawn = p_mono_class_get_field_from_name(g_pc_class, "autoRespawn");
    }

    g_pd_class = p_mono_class_from_name(g_image, "", "PlayerData");
    if (g_pd_class) {
        g_pd_active_file = p_mono_class_get_field_from_name(g_pd_class, "activeFile");
        g_pd_coin_count = p_mono_class_get_field_from_name(g_pd_class, "coinCount");
        g_pd_level_reached = p_mono_class_get_field_from_name(g_pd_class, "levelReached");
        g_pd_checkpoint = p_mono_class_get_field_from_name(g_pd_class, "checkpoint");
        g_pd_kaizo = p_mono_class_get_field_from_name(g_pd_class, "kaizo");
    }

    g_state.attached = (g_pc_class != nullptr && g_pd_class != nullptr);
    return g_state.attached;
}

void tick() {
    if (!g_state.attached) return;

    if (MonoObject* pc = get_static_object(g_pc_class, g_pc_instance)) {
        if (g_pc_speed_mult) {
            p_mono_field_set_value(pc, g_pc_speed_mult, &g_state.speed_mult);
        }
        if (g_state.godmode && g_pc_dead) {
            bool dead = false;
            p_mono_field_set_value(pc, g_pc_dead, &dead);
        }
        if (g_state.no_trip && g_pc_tripping) {
            bool trip = false;
            p_mono_field_set_value(pc, g_pc_tripping, &trip);
        }
        if (g_pc_auto_respawn) {
            p_mono_field_set_value(pc, g_pc_auto_respawn, &g_state.auto_respawn);
        }
    }

    if (MonoObject* pd = get_static_object(g_pd_class, g_pd_active_file)) {
        if (g_pd_coin_count) {
            p_mono_field_get_value(pd, g_pd_coin_count, &g_state.current_coins);
        }
        if (g_pd_level_reached) {
            p_mono_field_get_value(pd, g_pd_level_reached, &g_state.level_reached);
        }
        if (g_pd_checkpoint) {
            p_mono_field_get_value(pd, g_pd_checkpoint, &g_state.checkpoint);
        }
        if (g_state.disable_kaizo && g_pd_kaizo) {
            bool kz = false;
            p_mono_field_set_value(pd, g_pd_kaizo, &kz);
        }
    }
}

void add_coins(int32_t amount) {
    if (!g_state.attached) return;
    if (MonoObject* pd = get_static_object(g_pd_class, g_pd_active_file)) {
        if (g_pd_coin_count) {
            int32_t coins = 0;
            p_mono_field_get_value(pd, g_pd_coin_count, &coins);
            coins += amount;
            p_mono_field_set_value(pd, g_pd_coin_count, &coins);
            g_state.current_coins = coins;
        }
    }
}

void unlock_all_levels() {
    if (!g_state.attached) return;
    if (MonoObject* pd = get_static_object(g_pd_class, g_pd_active_file)) {
        if (g_pd_level_reached) {
            int32_t max_lvl = 99;
            p_mono_field_set_value(pd, g_pd_level_reached, &max_lvl);
            g_state.level_reached = max_lvl;
        }
    }
}

CheatState& state() {
    return g_state;
}

} // namespace mono_bridge
