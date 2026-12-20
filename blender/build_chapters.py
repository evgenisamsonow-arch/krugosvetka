# -*- coding: utf-8 -*-
"""Достраивает главы II и III в сцене Этерии. Запуск: blender --background Этерия_исходная.blend --python build_chapters.py"""
from __future__ import annotations

import math
from pathlib import Path

import bpy
from mathutils import Vector

ROOT = Path(__file__).resolve().parent
OUT = ROOT / "Этерия_главы.blend"
SCENE_NAME = "01 • Этерия • Шестой голос"


def scene():
    return bpy.data.scenes[SCENE_NAME]


def collection(name):
    col = bpy.data.collections.get(name)
    if col is None:
        col = bpy.data.collections.new(name)
        scene().collection.children.link(col)
    return col


def link(obj, col):
    for owner in list(obj.users_collection):
        owner.objects.unlink(obj)
    col.objects.link(obj)
    return obj


def mat(name):
    found = bpy.data.materials.get(name)
    if found is None:
        raise RuntimeError(name)
    return found


def gold_material():
    existing = bpy.data.materials.get("Этерия • Золото моста")
    if existing:
        return existing
    material = bpy.data.materials.new("Этерия • Золото моста")
    material.use_nodes = True
    bsdf = material.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (0.86, 0.64, 0.22, 1)
    bsdf.inputs["Roughness"].default_value = 0.28
    if "Metallic" in bsdf.inputs:
        bsdf.inputs["Metallic"].default_value = 0.65
    if "Emission Color" in bsdf.inputs:
        bsdf.inputs["Emission Color"].default_value = (1.0, 0.74, 0.28, 1)
        bsdf.inputs["Emission Strength"].default_value = 2.4
    return material


def dark_ground_material():
    existing = bpy.data.materials.get("Этерия • Мох леса")
    if existing:
        return existing
    source = mat("Этерия • Трава")
    material = source.copy()
    material.name = "Этерия • Мох леса"
    bsdf = material.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = (0.12, 0.16, 0.10, 1)
    return material


def box(name, loc, scale, material, col, rot_z=0.0):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc)
    obj = bpy.context.object
    obj.name = name
    obj.scale = scale
    obj.rotation_euler.z = rot_z
    obj.data.materials.append(material)
    return link(obj, col)


def cylinder(name, loc, radius, depth, material, col, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cylinder_add(radius=radius, depth=depth, location=loc)
    obj = bpy.context.object
    obj.name = name
    obj.rotation_euler = rot
    obj.data.materials.append(material)
    return link(obj, col)


def sphere(name, loc, scale, material, col):
    bpy.ops.mesh.primitive_uv_sphere_add(radius=0.5, location=loc, segments=12, ring_count=8)
    obj = bpy.context.object
    obj.name = name
    obj.scale = scale
    obj.data.materials.append(material)
    return link(obj, col)


def ground_z(x, y, fallback=0.2):
    deps = bpy.context.evaluated_depsgraph_get()
    hit, loc, *_ = scene().ray_cast(deps, Vector((x, y, 90)), Vector((0, 0, -1)))
    if hit and loc.z > -1.0:
        return loc.z
    return fallback


def duplicate_tree(obj, col):
    copy = obj.copy()
    copy.data = obj.data
    col.objects.link(copy)
    for child in obj.children:
        child_copy = child.copy()
        if child.data:
            child_copy.data = child.data
        col.objects.link(child_copy)
        child_copy.parent = copy
    return copy


def place_copy(source_name, col, loc, rot_z=0.0, scale=1.0):
    source = bpy.data.objects.get(source_name)
    if source is None:
        return None
    copy = duplicate_tree(source, col)
    copy.location = loc
    copy.rotation_euler.z = rot_z
    copy.scale = (scale, scale, scale)
    return copy


def duplicate_rig(source_name, new_name, col, loc, rot_z=0.0, scale=(1, 1, 1)):
    source = bpy.data.objects[source_name]

    def dup(obj, parent):
        new = obj.copy()
        if obj.data:
            new.data = obj.data
        col.objects.link(new)
        new.parent = parent
        new.matrix_parent_inverse = obj.matrix_parent_inverse.copy()
        for child in obj.children:
            dup(child, new)
        return new

    root = dup(source, None)
    root.name = new_name
    root.location = loc
    root.rotation_euler = (0.0, 0.0, rot_z)
    root.scale = scale
    return root


def look_camera(name, loc, target, col):
    data = bpy.data.cameras.new(name)
    data.lens = 32
    cam = bpy.data.objects.new(name, data)
    col.objects.link(cam)
    cam.location = loc
    direction = Vector(target) - Vector(loc)
    cam.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()
    return cam


def add_marker(frame, name, cam):
    marker = scene().timeline_markers.new(name, frame=frame)
    marker.camera = cam


def build_stall(col):
    x, y = 7.4, 349.5
    z = ground_z(x, y, 1.8)
    wood = mat("Этерия • Дуб")
    cloth = mat("Этерия • Сукно")
    glow = mat("Этерия • Свет эфира")
    stone = mat("Этерия • Кладка")
    box("Лавка оберегов столешница", (x, y, z + 0.92), (2.4, 1.1, 0.12), wood, col)
    box("Лавка оберегов ножка л", (x - 0.9, y, z + 0.45), (0.12, 0.12, 0.9), wood, col)
    box("Лавка оберегов ножка п", (x + 0.9, y, z + 0.45), (0.12, 0.12, 0.9), wood, col)
    box("Лавка оберегов столб л", (x - 1.15, y - 0.45, z + 1.7), (0.12, 0.12, 1.7), wood, col)
    box("Лавка оберегов столб п", (x + 1.15, y - 0.45, z + 1.7), (0.12, 0.12, 1.7), wood, col)
    box("Лавка оберегов крыша", (x, y - 0.15, z + 2.55), (2.7, 1.6, 0.1), cloth, col, rot_z=0.0)
    box("Лавка оберегов прилавок", (x, y + 0.15, z + 1.05), (2.1, 0.7, 0.08), stone, col)
    for i, ox in enumerate((-0.7, -0.25, 0.2, 0.65)):
        charm = sphere(f"Оберег на лавке {i}", (x + ox, y + 0.1, z + 1.22), (0.16, 0.16, 0.22), glow, col)
        cord = cylinder(f"Шнур оберега {i}", (x + ox, y + 0.1, z + 1.55), 0.015, 0.45, wood, col)
        charm.rotation_euler.z = i * 0.4
        cord.rotation_euler.x = 0
    seller = duplicate_rig("Дед Фадей", "Лавочник оберегов", col, (x, y - 1.15, z), rot_z=0.0)
    return z, seller


def build_party(col, prefix, origin, facing, spread=1.3):
    x, y, z = origin
    specs = (
        ("Рейман.001", f"{prefix} Рейман", 0.0),
        ("Хура.001", f"{prefix} Хура", -spread),
        ("Адриан.001", f"{prefix} Адриан", spread),
    )
    made = []
    for source, name, side in specs:
        made.append(duplicate_rig(source, name, col, (x + side, y, z), rot_z=facing))
    return made


def build_path_and_forest(col_path, col_forest):
    wood = mat("Этерия • Дуб")
    stone = mat("Этерия • Брусчатка")
    moss = dark_ground_material()
    rock = mat("Этерия • Скала")
    glow = mat("Этерия • Свет эфира")

    # Земля могучего леса за замком.
    box("Земля могучего леса", (0, 640, -0.15), (170, 280, 0.5), moss, col_forest)
    box("Дальний берег", (0, 790, -0.05), (150, 50, 0.4), mat("Этерия • Трава"), col_forest)

    path = [
        (10, 372), (22, 392), (38, 418), (48, 448), (42, 478),
        (28, 508), (16, 538), (8, 568), (4, 610), (0, 642),
    ]
    for i, (x, y) in enumerate(path):
        z = 0.22 if y >= 468 else ground_z(x, y, 0.4)
        box(f"Тропа глав {i}", (x, y, z + 0.04), (3.4, 8.5, 0.08), stone, col_path)

    lantern_src = bpy.data.objects.get("lantern.048") or bpy.data.objects.get("lantern.001")
    for i, (x, y) in enumerate(path):
        if lantern_src is None:
            break
        z = 0.22 if y >= 468 else ground_z(x + 2.4, y, 0.4)
        lamp = place_copy(lantern_src.name, col_path, (x + 2.3, y, z), rot_z=0.2 * i)
        if lamp:
            lamp.name = f"Фонарь тропы {i}"

    oak_names = [name for name in ("oak0", "oak1", "oak2", "oak3") if bpy.data.objects.get(name)]
    index = 0
    for y in range(490, 760, 9):
        for x in range(-70, 74, 8):
            if abs(x) < 7 and 500 < y < 750:
                continue
            if  -6 < x < 16 and 560 < y < 600:
                continue
            if not oak_names:
                break
            src = oak_names[index % len(oak_names)]
            tree = place_copy(src, col_forest, (x + (index % 3) - 1, y + (index % 5) * 0.4, 0.15), rot_z=index * 0.7, scale=1.15 + (index % 4) * 0.08)
            if tree:
                tree.name = f"Дерево могучего леса {index}"
            index += 1

    # Прогалина и расколотые валуны.
    box("Прогалина", (4, 582, 0.2), (22, 20, 0.12), rock, col_forest)
    stone_src = bpy.data.objects.get("stone2") or bpy.data.objects.get("stone0")
    for i, (x, y, s) in enumerate(((-4, 576, 1.6), (12, 578, 1.3), (-2, 590, 1.8), (14, 588, 1.2), (2, 574, 1.1))):
        if stone_src:
            rock_obj = place_copy(stone_src.name, col_forest, (x, y, 0.25), rot_z=i, scale=s)
            if rock_obj:
                rock_obj.name = f"Расколотый валун {i}"

    # Осколки оберегов.
    glow = mat("Этерия • Свет эфира")
    for i, (x, y) in enumerate(((2.2, 580.4), (3.4, 579.6), (4.6, 580.8), (1.6, 579.2), (5.2, 579.8), (3.0, 581.4))):
        box(f"Осколок оберега {i}", (x, y, 0.32), (0.18, 0.12, 0.05), glow, col_forest, rot_z=i * 0.5)

    return path


def build_crows(col):
    black = bpy.data.materials.get("Этерия • Воронья стая")
    if black is None:
        black = bpy.data.materials.new("Этерия • Воронья стая")
        black.use_nodes = True
        bsdf = black.node_tree.nodes.get("Principled BSDF")
        bsdf.inputs["Base Color"].default_value = (0.02, 0.02, 0.025, 1)
        bsdf.inputs["Roughness"].default_value = 0.6
    spots = [
        (26, 500, 0.45), (24.5, 501.2, 1.6), (28, 499, 2.2), (22, 503, 2.8),
        (30, 504, 3.4), (18, 498, 2.0), (33, 497, 2.6), (20, 506, 3.8),
        (27, 508, 4.2), (15, 502, 3.1), (31, 510, 3.6), (23, 496, 1.2),
    ]
    for i, (x, y, z) in enumerate(spots):
        body = sphere(f"Ворон {i}", (x, y, z), (0.28, 0.42, 0.22), black, col)
        wing_l = box(f"Ворон {i} крыло л", (x - 0.28, y, z), (0.42, 0.16, 0.04), black, col, rot_z=0.4)
        wing_r = box(f"Ворон {i} крыло п", (x + 0.28, y, z), (0.42, 0.16, 0.04), black, col, rot_z=-0.4)
        beak = box(f"Ворон {i} клюв", (x, y + 0.24, z), (0.05, 0.16, 0.04), black, col)
    # Ворон на тропе перед отрядом.
    sphere("Ворон на тропе", (27.2, 506.5, 0.42), (0.32, 0.5, 0.26), black, col)
    box("Ворон на тропе клюв", (27.2, 506.85, 0.42), (0.06, 0.18, 0.05), black, col)


def build_grom(col):
    root = duplicate_rig("Страж ворот", "Миньхаус Гром", col, (4.0, 590.5, 0.2), rot_z=math.pi, scale=(1.45, 1.55, 1.38))
    metal = mat("Этерия • Воронение")
    plaster = mat("Этерия • Штукатурка")
    dark = bpy.data.materials.get("Этерия • Воронья стая")
    box("Гром нагрудник", (4.0, 590.15, 1.55), (1.15, 0.42, 0.85), metal, col)
    box("Гром наплечник л", (3.15, 590.2, 2.05), (0.42, 0.38, 0.28), metal, col)
    box("Гром наплечник п", (4.85, 590.2, 2.05), (0.42, 0.38, 0.28), metal, col)
    box("Гром меч за спиной", (4.15, 590.85, 1.9), (0.12, 0.08, 1.7), metal, col, rot_z=0.2)
    # Левая половина лица пустая: тёмная впадина и видимые зубы.
    box("Гром пустая глазница", (3.78, 590.05, 2.42), (0.22, 0.08, 0.28), dark, col)
    box("Гром зубы", (3.82, 590.02, 2.18), (0.2, 0.06, 0.08), plaster, col)
    return root


def build_bridge(col):
    gold = gold_material()
    stone = mat("Этерия • Кладка")
    box("Уступ перед мостом", (0, 646, 0.35), (16, 10, 0.5), stone, col)
    box("Мост судеб настил", (0, 704, 1.15), (8.5, 108, 0.28), gold, col)
    for i, y in enumerate(range(656, 756, 8)):
        cylinder(f"Мост судеб арка л {i}", (-3.6, y, 0.15), 0.18, 2.2, gold, col)
        cylinder(f"Мост судеб арка п {i}", (3.6, y, 0.15), 0.18, 2.2, gold, col)
        box(f"Мост судеб перила л {i}", (-4.15, y, 1.85), (0.12, 7.4, 0.12), gold, col)
        box(f"Мост судеб перила п {i}", (4.15, y, 1.85), (0.12, 7.4, 0.12), gold, col)
        box(f"Мост судеб узор л {i}", (-4.15, y, 1.5), (0.08, 0.08, 0.55), gold, col)
        box(f"Мост судеб узор п {i}", (4.15, y, 1.5), (0.08, 0.08, 0.55), gold, col)
    for i, y in enumerate((670, 700, 730)):
        bpy.ops.mesh.primitive_torus_add(location=(0, y, 0.2), major_radius=3.4, minor_radius=0.16, rotation=(math.radians(90), 0, 0))
        arch = bpy.context.object
        arch.name = f"Мост судеб арка пролёта {i}"
        arch.data.materials.append(gold)
        link(arch, col)
    light_data = bpy.data.lights.new("Свет моста судеб", "AREA")
    light_data.energy = 800
    light_data.color = (1.0, 0.78, 0.35)
    light_data.size = 12
    light = bpy.data.objects.new("Свет моста судеб", light_data)
    col.objects.link(light)
    light.location = (0, 704, 8)
    light.rotation_euler = (0, 0, 0)


def build_cameras(col):
    cams = []
    stall_z = ground_z(7.4, 349.5, 1.8)
    cams.append(("Лавка оберегов", look_camera("Лавка оберегов", (2.2, 344.5, stall_z + 2.4), (7.2, 350.2, stall_z + 1.4), col), 400))
    cams.append(("Замок из Миньхауса", look_camera("Замок из Миньхауса", (0, 360, 8), (0, 418, 28), col), 430))
    cams.append(("Вороны у леса", look_camera("Вороны у леса", (20, 496, 2.6), (28, 508, 1.4), col), 470))
    cams.append(("Прогалина Грома", look_camera("Прогалина Грома", (4, 572, 2.8), (4, 590, 1.8), col), 520))
    cams.append(("Мост судеб", look_camera("Мост судеб", (0, 638, 3.4), (0, 700, 2.2), col), 580))
    for frame, name, cam in ((item[2], item[0], item[1]) for item in cams):
        add_marker(frame, name, cam)
    scene().frame_end = max(scene().frame_end, 620)
    return cams


def main():
    bpy.context.window.scene = scene()
    col_ch2 = collection("11 • Глава II • Миньхаус")
    col_ch3 = collection("12 • Глава III • Могучий лес")
    col_cam = collection("13 • Камеры глав")

    stall_z, _seller = build_stall(col_ch2)
    build_party(col_ch2, "Миньхаус", (4.6, 346.8, stall_z), facing=0.35)
    castle_z = ground_z(0, 372, 1.5)
    build_party(col_ch2, "У замка", (0.0, 368.0, castle_z), facing=0.0)

    build_path_and_forest(col_ch2, col_ch3)
    build_crows(col_ch2)
    build_party(col_ch2, "У леса", (26.5, 503.5, 0.2), facing=0.2)

    build_grom(col_ch3)
    build_party(col_ch3, "На прогалине", (4.0, 578.5, 0.25), facing=0.0)
    build_bridge(col_ch3)
    build_party(col_ch3, "У моста", (0.0, 644.0, 0.7), facing=0.0)
    build_cameras(col_cam)

    scene().camera = bpy.data.objects.get("Лавка оберегов") or scene().camera
    bpy.ops.wm.save_as_mainfile(filepath=str(OUT))
    print("SAVED", OUT)


if __name__ == "__main__":
    main()
