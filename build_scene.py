# -*- coding: utf-8 -*-
"""Собирает сцену Кругосветки в Blender. Запуск: blender --background --python blender/build_scene.py"""
from __future__ import annotations

import math
from pathlib import Path

import bpy

ROOT = Path(__file__).resolve().parent.parent
TOWN = ROOT / "assets" / "downloads" / "fantasy-town" / "Models" / "GLB format"
NATURE = ROOT / "assets" / "downloads" / "nature-kit" / "Models" / "GLTF format"
CHARS = ROOT / "assets" / "downloads" / "mini-characters" / "Models" / "GLB format"
PETS = ROOT / "assets" / "downloads" / "cube-pets" / "Models" / "GLB format"
OUT = ROOT / "blender" / "Кругосветка.blend"
FONT = Path(r"C:\Windows\Fonts\arial.ttf")

GRASS = (86, 138, 74)
PATH = (166, 140, 96)
STONE = (148, 140, 128)
WATER = (48, 110, 150)
WOOD = (132, 96, 62)
CRYSTAL = (90, 200, 230)


def coll(name):
    collection = bpy.data.collections.new(name)
    bpy.context.scene.collection.children.link(collection)
    return collection


def material(name, rgb, texture=None):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    links = mat.node_tree.links
    bsdf = nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (rgb[0] / 255, rgb[1] / 255, rgb[2] / 255, 1)
    bsdf.inputs["Roughness"].default_value = 0.7
    if "Metallic" in bsdf.inputs:
        bsdf.inputs["Metallic"].default_value = 0
    if texture:
        image = bpy.data.images.load(str(texture), check_existing=True)
        tex = nodes.new("ShaderNodeTexImage")
        tex.image = image
        links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])
    return mat


def link(obj, collection):
    for owner in list(obj.users_collection):
        owner.objects.unlink(obj)
    collection.objects.link(obj)


def box(name, loc, scale, rgb, collection, rot_y=0, rot_z=0):
    bpy.ops.mesh.primitive_cube_add(size=1, location=(loc[0], loc[2], loc[1]))
    obj = bpy.context.object
    obj.name = name
    obj.scale = (scale[0], scale[2], scale[1])
    obj.rotation_euler = (0.0, math.radians(rot_z), math.radians(-rot_y))
    obj.data.materials.append(material(name + "_mat", rgb))
    link(obj, collection)
    return obj


def plane(name, loc, scale, rgb, collection):
    bpy.ops.mesh.primitive_plane_add(size=1, location=(loc[0], loc[2], loc[1]))
    obj = bpy.context.object
    obj.name = name
    obj.scale = (scale[0], scale[2], 1)
    obj.data.materials.append(material(name + "_mat", rgb))
    link(obj, collection)
    return obj


def sphere(name, loc, scale, rgb, collection):
    if isinstance(scale, (int, float)):
        radius = scale * 0.5
        dims = (scale, scale, scale)
    else:
        radius = 0.5
        dims = (scale[0], scale[2], scale[1])
    bpy.ops.mesh.primitive_uv_sphere_add(radius=radius, location=(loc[0], loc[2], loc[1]), segments=16, ring_count=8)
    obj = bpy.context.object
    obj.name = name
    if not isinstance(scale, (int, float)):
        obj.scale = dims
    obj.data.materials.append(material(name + "_mat", rgb))
    link(obj, collection)
    return obj


def sign(text, loc, collection, size=0.42, face=1):
    curve = bpy.data.curves.new(text, "FONT")
    curve.body = text
    curve.size = size
    curve.align_x = "CENTER"
    curve.align_y = "CENTER"
    curve.extrude = 0.015
    if FONT.exists():
        curve.font = bpy.data.fonts.load(str(FONT), check_existing=True)
    obj = bpy.data.objects.new(text, curve)
    obj.location = (loc[0], loc[2], loc[1])
    obj.rotation_euler = (math.radians(90), 0.0, math.radians(180))
    mat = material(text + "_mat", (245, 245, 240))
    mat.use_backface_culling = False
    obj.data.materials.append(mat)
    collection.objects.link(obj)
    return obj


def flatten_metal():
    for mat in bpy.data.materials:
        if not mat.use_nodes:
            continue
        bsdf = mat.node_tree.nodes.get("Principled BSDF")
        if bsdf and "Metallic" in bsdf.inputs and bsdf.inputs["Metallic"].default_value > 0.05:
            bsdf.inputs["Metallic"].default_value = 0


def import_model(path, name, loc, scale, rot_y, collection):
    before = set(bpy.data.objects)
    bpy.ops.import_scene.gltf(filepath=str(path))
    created = [obj for obj in bpy.data.objects if obj not in before]
    for obj in list(created):
        if obj.type == "MESH" and (obj.name.startswith("Icosphere") or obj.name.startswith("Sphere")):
            bpy.data.objects.remove(obj, do_unlink=True)
            created.remove(obj)
    root = bpy.data.objects.new(name, None)
    collection.objects.link(root)
    for obj in created:
        link(obj, collection)
        if obj.parent is None or obj.parent not in created:
            obj.parent = root
    if isinstance(scale, (int, float)):
        root.scale = (scale, scale, scale)
    else:
        root.scale = (scale[0], scale[2], scale[1])
    root.location = (loc[0], loc[2], loc[1])
    root.rotation_euler[2] = math.radians(-rot_y)
    return root


def town(name, loc, scale=1, rot_y=0, collection=None):
    return import_model(TOWN / f"{name}.glb", name, loc, scale, rot_y, collection)


def nature(name, loc, scale=1, rot_y=0, collection=None):
    return import_model(NATURE / f"{name}.glb", name, loc, scale, rot_y, collection)


def person(model, name, loc, scale, rot_y, collection):
    return import_model(CHARS / f"{model}.glb", name, loc, scale, rot_y, collection)


def item(model, name, loc, scale, rot_y, collection):
    return import_model(CHARS / f"{model}.glb", name, loc, scale, rot_y, collection)


def house(x, z, wood, size, collection):
    wall = "wall-wood" if wood else "wall"
    door = "wall-wood-door" if wood else "wall-door"
    window = "wall-wood-window-shutters" if wood else "wall-window-shutters"
    half = size * 0.5
    height = 2.0
    outer = 0.50
    pieces = (
        (door, (x, 0, z + half - outer), -90),
        (window, (x, 0, z - half + outer), 90),
        (window, (x + half - outer, 0, z), 0),
        (wall, (x - half + outer, 0, z), 180),
    )
    for name, loc, rot in pieces:
        town(name, loc, (1.0, height, size), rot, collection)
    roof_span = (size + 0.5) / 1.10
    roof_h = size * 0.70
    town("roof-gable", (x, height, z), (roof_span, roof_h, roof_span), 0, collection)
    town("chimney", (x + half * 0.22, height + roof_h * 0.28, z - half * 0.16), (1.45, 1.85, 1.45), 0, collection)


def hero_house(title, x, z, wood, door_z, collection):
    wall = (150, 112, 74) if wood else (168, 164, 156)
    roof = (92, 64, 48) if wood else (78, 96, 88)
    width, depth, height = 5.2, 5.0, 2.8
    box(title + "_пол", (x, 0.04, z), (width, 0.08, depth), (126, 108, 86), collection)
    box(title + "_зад", (x, height * 0.5, z - depth * 0.5), (width, height, 0.18), wall, collection)
    box(title + "_лево", (x - width * 0.5, height * 0.5, z), (0.18, height, depth), wall, collection)
    box(title + "_право", (x + width * 0.5, height * 0.5, z), (0.18, height, depth), wall, collection)
    box(title + "_дверь_л", (x - 1.85, height * 0.5, door_z), (1.5, height, 0.18), wall, collection)
    box(title + "_дверь_п", (x + 1.85, height * 0.5, door_z), (1.5, height, 0.18), wall, collection)
    box(title + "_перемычка", (x, 2.35, door_z), (2.2, 0.9, 0.18), wall, collection)
    box(title + "_крыша", (x, height + 0.35, z), (width + 0.5, 0.7, depth + 0.5), roof, collection)
    box(title + "_кровать", (x, 0.28, z - 1.35), (1.9, 0.22, 2.9), (92, 62, 42), collection)
    box(title + "_матрас", (x, 0.46, z - 1.2), (1.7, 0.16, 2.35), (62, 98, 148), collection)
    box(title + "_подушка", (x, 0.58, z - 2.35), (1.15, 0.16, 0.42), (236, 230, 214), collection)
    sign(title, (x, 3.35, door_z + 0.4), collection, 0.28, face=1)


def fill_shelves(collection):
    left = (
        (0.62, "town", "lantern", 0.85, 90),
        (0.62, "char", "item-luggage", 1.7, 90),
        (1.32, "char", "weapon-sword", 1.5, 0),
        (1.32, "town", "wheel", 0.7, 90),
        (1.32, "char", "item-luggage-upright", 1.6, 90),
        (2.02, "char", "weapon-spear", 1.35, 90),
        (2.02, "town", "blade", 0.7, 90),
        (2.02, "char", "shield-round", 1.4, 90),
    )
    right = (
        (0.62, "town", "cart", 0.85, 90),
        (0.62, "char", "item-luggage-upright", 1.7, 90),
        (1.32, "town", "lantern", 0.8, 0),
        (1.32, "char", "weapon-bow", 1.45, 90),
        (1.32, "char", "item-luggage", 1.6, 90),
        (2.02, "char", "shield-rectangle", 1.35, 90),
        (2.02, "town", "wheel", 0.65, 0),
        (2.02, "char", "weapon-sword", 1.4, 90),
    )
    for side, items in ((-1, left), (1, right)):
        slots = {}
        for y, kind, name, scale, rot in items:
            slot = slots.get(y, 0)
            slots[y] = slot + 1
            z = -17.25 + slot * 0.85
            x = side * 3.05
            if kind == "town":
                town(name, (x, y, z), scale, rot, collection)
            else:
                item(name, name, (x, y, z), scale, rot, collection)
            box(f"Подставка {side} {y} {slot}", (side * 3.05, y - 0.08, z), (0.28, 0.08, 0.28), (168, 132, 78), collection)


def slime(name, x, z, scale, collection):
    body = (70, 190, 210)
    sphere(name + "_тело", (x, 0.55 * scale, z), (1.55 * scale, 1.05 * scale, 1.55 * scale), body, collection)
    sphere(name + "_верх", (x, 0.86 * scale, z), (1.12 * scale, 0.78 * scale, 1.12 * scale), (110, 210, 220), collection)
    sphere(name + "_ядро", (x, 1.08 * scale, z), 0.42 * scale, (190, 245, 255), collection)
    sphere(name + "_глаз_л", (x - 0.24 * scale, 0.82 * scale, z + 0.58 * scale), 0.14 * scale, (30, 70, 95), collection)
    sphere(name + "_глаз_п", (x + 0.24 * scale, 0.82 * scale, z + 0.58 * scale), 0.14 * scale, (30, 70, 95), collection)


def camera(name, loc, rot, collection):
    data = bpy.data.cameras.new(name)
    obj = bpy.data.objects.new(name, data)
    obj.location = loc
    obj.rotation_euler = tuple(math.radians(v) for v in rot)
    collection.objects.link(obj)
    return obj


def cleanup_orphans():
    for collection in list(bpy.data.collections):
        if collection.name.startswith("Orphan") or collection.name.startswith("glTF"):
            if not collection.objects and not collection.children:
                bpy.data.collections.remove(collection)


def build():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    world = bpy.data.worlds.new("Небо")
    scene.world = world
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (142 / 255, 186 / 255, 214 / 255, 1)
    world.node_tree.nodes["Background"].inputs[1].default_value = 0.55

    ground = coll("Карта")
    garage = coll("Гараж")
    town_c = coll("Город")
    road = coll("Дорога")
    bridge = coll("Мост")
    people = coll("Персонажи")
    foes = coll("Враги")
    views = coll("Камеры")

    plane("Трава", (0, 0, 80), (90, 1, 230), GRASS, ground)
    plane("Дорога", (0, 0.02, 80), (6.5, 1, 200), PATH, ground)
    plane("Площадь", (0, 0.03, 4), (18, 1, 16), STONE, ground)

    box("Пол гаража", (0, 0.03, -15.6), (8.6, 0.06, 7.4), (118, 112, 104), garage)
    box("Гараж зад л", (-2.7, 1.7, -19.15), (3.4, 3.4, 0.22), WOOD, garage)
    box("Гараж зад п", (2.7, 1.7, -19.15), (3.4, 3.4, 0.22), WOOD, garage)
    box("Гараж зад верх", (0, 2.85, -19.15), (2.0, 1.1, 0.22), WOOD, garage)
    box("Гараж лево", (-4.25, 1.7, -15.6), (0.22, 3.4, 7.2), WOOD, garage)
    box("Гараж право", (4.25, 1.7, -15.6), (0.22, 3.4, 7.2), WOOD, garage)
    box("Гараж фасад л", (-3.2, 1.7, -12.05), (2.15, 3.4, 0.22), WOOD, garage)
    box("Гараж фасад п", (3.2, 1.7, -12.05), (2.15, 3.4, 0.22), WOOD, garage)
    arch = (118, 110, 100)
    box("Арка стойка л", (-2.15, 1.55, -12.05), (0.42, 3.1, 0.48), arch, garage)
    box("Арка стойка п", (2.15, 1.55, -12.05), (0.42, 3.1, 0.48), arch, garage)
    box("Арка верх", (0, 3.18, -12.05), (4.7, 0.4, 0.5), arch, garage)
    box("Арка скат л", (-1.45, 2.78, -12.05), (1.15, 0.32, 0.46), arch, garage, rot_z=28)
    box("Арка скат п", (1.45, 2.78, -12.05), (1.15, 0.32, 0.46), arch, garage, rot_z=-28)
    box("Стол", (0, 0.78, -16.85), (2.5, 0.08, 1.35), (176, 142, 92), garage)
    for x, z in ((-1.05, -17.35), (1.05, -17.35), (-1.05, -16.35), (1.05, -16.35)):
        box(f"Ножка {x} {z}", (x, 0.38, z), (0.1, 0.76, 0.1), (120, 88, 54), garage)
    box("Карта", (0.05, 0.84, -16.85), (1.15, 0.02, 0.78), (226, 214, 176), garage, rot_y=8)
    box("Река на карте", (0.05, 0.855, -16.85), (0.72, 0.012, 0.08), (70, 110, 150), garage, rot_y=8)
    sign("Гараж Реймана", (0, 4.15, -11.7), garage, 0.32, face=1)
    for side in (-1, 1):
        x = side * 3.55
        box(f"Стеллаж {side}", (x, 1.15, -16.4), (0.55, 2.2, 2.6), (92, 96, 102), garage)
        box(f"Полка низ {side}", (x - side * 0.18, 0.55, -16.4), (0.42, 0.06, 2.4), (150, 154, 158), garage)
        box(f"Полка середина {side}", (x - side * 0.18, 1.25, -16.4), (0.42, 0.06, 2.4), (150, 154, 158), garage)
        box(f"Полка верх {side}", (x - side * 0.18, 1.95, -16.4), (0.42, 0.06, 2.4), (150, 154, 158), garage)
    fill_shelves(garage)
    town("stall-bench", (3.2, 0, -13.3), 1.3, 90, garage)
    item("item-luggage", "Сумка на столе", (-1.3, 0.86, -16.7), 1.7, 20, garage)
    item("item-luggage-upright", "Рюкзак на столе", (1.15, 0.86, -17.0), 1.8, -15, garage)

    lamp = bpy.data.lights.new("Свет гаража", "POINT")
    lamp.energy = 250
    lamp.color = (1.0, 0.89, 0.71)
    lamp_obj = bpy.data.objects.new("Свет гаража", lamp)
    lamp_obj.location = (0, -15.8, 2.7)
    garage.objects.link(lamp_obj)

    hero_house("Дом Реймана", 0, -21.9, True, -19.4, garage)
    hero_house("Дом Хуры", -13.5, -9.2, True, -6.5, town_c)
    hero_house("Дом Адриана", 13.5, -9.2, False, -6.5, town_c)

    houses = (
        (-10, -8, True, 4.2), (10, -8, False, 4.2),
        (-16, 4, True, 4.4), (16, 3, False, 4.4),
        (-15, 16, True, 4.2), (15, 17, False, 4.2),
        (-8, 24, True, 3.8), (8, 25, False, 3.8),
        (-10, 33, False, 4.0), (10, 34, True, 4.0),
        (-7.6, 13.2, True, 3.5), (7.6, 13.6, False, 3.5),
        (-7.4, 29.2, False, 3.6), (7.4, 29.6, True, 3.6),
        (-7.5, 37.4, True, 3.4), (7.5, 37.8, False, 3.4),
        (-13.2, -4.8, False, 3.6), (5.5, -6.5, False, 3.2),
        (-10, 164, False, 4.2), (10, 165, True, 4.2),
        (-9, 176, True, 4.2), (9, 177, False, 4.2),
    )
    for x, z, wood, size in houses:
        house(x, z, wood, size, town_c if z < 150 else bridge)

    town("stall-red", (-12.2, 0, 13.2), 2.4, 20, town_c)
    town("blade", (-12.2, 1.05, 13.2), 0.7, 90, town_c)
    sign("Мастерская", (-12.2, 3.6, 13.2), town_c)
    town("stall-green", (13.8, 0, 12.8), 2.5, -15, town_c)
    item("item-luggage-upright", "Дорожный рюкзак", (14.6, 0.85, 12.4), 2.3, 0, town_c)
    town("cart", (16.2, 0, 11.4), 2.0, 30, town_c)
    sign("Рынок", (13.8, 3.5, 12.8), town_c)
    sphere("Кристалл лавки", (-13.2, 4.3, -4.8), 0.55, CRYSTAL, town_c)
    sign("Лавка Эфира", (-13.2, 5.2, -4.8), town_c)
    sphere("Кристалл эфира", (5.5, 3.55, -6.5), 0.42, CRYSTAL, town_c)
    sign("Эфир", (5.5, 4.3, -6.5), town_c)

    box("Рельсы", (0, 0.08, -1.5), (28, 0.08, 0.35), (90, 90, 96), town_c)
    town("poles", (-8.5, 0, -2.55), 2.1, 0, town_c)
    town("poles", (8.5, 0, -2.55), 2.1, 0, town_c)
    town("cart-high", (-10, 0.05, -1.35), 3.5, 90, town_c)
    town("cart-high", (-10, 0.05, -3.65), 3.3, 90, town_c)
    town("lantern", (-9.15, 0.9, -1.3), 0.85, 0, town_c)
    town("lantern", (-10.85, 0.9, -3.6), 0.85, 0, town_c)
    sphere("Кристалл трамвая", (-10, 2.15, -2.4), 0.38, CRYSTAL, town_c)
    sign("Трамвай", (0, 3.0, -1.5), town_c)

    town("fountain-round", (0, 0, 4), 1.5, 0, town_c)
    sign("Мили'он", (0, 4.4, 4), town_c)
    town("fountain-square", (0, 0, 170), 1.3, 0, bridge)
    town("wall-arch", (0, 0, 42), (7.2, 4.6, 3.2), 0, town_c)
    town("fence-gate", (0, 0, 42), (5.4, 3.2, 2.2), 0, town_c)
    sign("Северные ворота", (0, 6.6, 42), town_c)
    for x, z in ((-4, 1), (4, 1), (-4, 20), (4, 20), (-4, 32), (4, 32), (-4, 162), (4, 162)):
        town("lantern", (x, 0, z), 1.7, 0, town_c if z < 150 else bridge)
    town("banner-green", (-2.4, 0, 7.2), 2.0, 0, town_c)
    town("banner-red", (2.4, 0, 7.2), 2.0, 0, town_c)
    for x, z, kind in (
        (-6.5, 9.5, "flower_redA"),
        (6.2, 9.8, "flower_yellowB"),
        (-3.4, 11.2, "plant_bush"),
        (3.6, 11.0, "flower_purpleA"),
        (-18.5, 1.5, "plant_bushLarge"),
        (18.2, 0.8, "plant_bush"),
    ):
        nature(kind, (x, 0, z), 2.2 if "bush" in kind else 2.6, 0, town_c)

    trees = (
        (-20, -12, "tree_default"), (20, -12, "tree_oak"), (-22, 10, "tree_detailed"),
        (22, 12, "tree_default"), (-20, 28, "tree_pineDefaultA"), (21, 30, "tree_oak"),
        (-5.6, 11, "tree_small"), (5.6, 15, "tree_default"), (-5.5, 22, "tree_oak"),
        (5.5, 26, "tree_small"), (-5.6, 35, "tree_default"), (5.6, 39, "tree_oak"),
        (-7.5, 30, "tree_small"), (7.2, 31, "tree_default"),
        (-18, 38, "tree_detailed"), (18, 37, "tree_oak"), (-7, -14, "tree_small"),
        (7, -15, "tree_default"), (-18, 160, "tree_oak"), (18, 162, "tree_oak"),
        (-17, 180, "tree_oak"), (17, 182, "tree_oak"),
    )
    for x, z, kind in trees:
        nature(kind, (x, 0, z), 3.2 if z > 150 else 3.4, (x * 17 + z * 9) % 360, town_c if z < 150 else bridge)

    kinds = ("tree_default", "tree_oak", "tree_pineDefaultA", "tree_detailed")
    for i, z in enumerate(range(50, 145, 8)):
        side = 9 if (z // 8) % 2 == 0 else -9
        nature(kinds[i % 4], (side, 0, z), 3.3, 0, road)
        nature(kinds[(i + 1) % 4], (-side * 0.7, 0, z + 3), 2.8, 0, road)
        if i % 3 == 0:
            nature("rock_largeA", (side * 0.45, 0, z + 1.5), 1.6, 0, road)
            nature("plant_bush", (-side * 0.4, 0, z - 1), 2.0, 0, road)
    sign("Северный тракт", (0, 3.6, 54), road)
    nature("campfire_logs", (-3.5, 0, 88), 3.2, 0, road)
    nature("tent_smallOpen", (-5.4, 0, 89.2), 2.4, 40, road)
    sign("Привал", (-3.5, 2.4, 88), road)

    plane("Река", (0, 0.03, 150), (70, 1, 10), WATER, bridge)
    box("Настил моста", (0, 0.12, 150), (6.3, 0.22, 11.4), (118, 114, 106), bridge)
    box("Дорожка моста", (0, 0.25, 150), (5.3, 0.04, 11.1), PATH, bridge)
    for z in (147.5, 150.0, 152.5):
        nature("bridge_stone", (0, 0.22, z), 4.1, 0, bridge)
    for z in (147.6, 150.0, 152.4):
        nature("bridge_side_stone", (-2.75, 0.22, z), 3.5, 90, bridge)
        nature("bridge_side_stone", (2.75, 0.22, z), 3.5, 90, bridge)
    box("Перила л", (-3.05, 0.72, 150), (0.22, 0.7, 11.2), (132, 128, 120), bridge)
    box("Перила п", (3.05, 0.72, 150), (0.22, 0.7, 11.2), (132, 128, 120), bridge)
    sign("Мост к Миньхаусу", (0, 3.5, 144.2), bridge)
    sign("Миньхаус", (0, 4.2, 168), bridge)

    person("character-male-a", "Рейман", (0, 0, -14.45), 2.75, 180, people)
    person("character-male-c", "Хура", (-2.15, 0, -16.35), 2.65, 0, people)
    person("character-male-e", "Адриан", (2.15, 0, -16.25), 2.65, 0, people)
    person("character-female-e", "Марта", (0, 0, 9.5), 2.65, 180, people)
    person("character-male-d", "Остап", (13.5, 0, 12.5), 2.65, 180, people)
    person("character-female-b", "Лира", (-13.0, 0, -4.5), 2.65, 90, people)
    person("character-soldier", "Страж", (3.2, 0, 38.5), 2.65, 180, people)
    person("character-male-f", "Смотритель", (0, 0, 168), 2.65, 180, people)

    import_model(PETS / "animal-hog.glb", "Травяной зверь", (-6, 0, 62), 1.15, 180, foes)
    slime("Слизень", 7, 74, 0.85, foes)
    import_model(PETS / "animal-hog.glb", "Травяной зверь у привала", (4, 0, 92), 1.15, 180, foes)
    person("character-raider", "Бродяга", (-5, 0, 108), 2.7 * 1.05, 180, foes)
    slime("Слизень у моста", 6, 122, 0.85, foes)
    person("character-raider", "Бродяга у моста", (0, 0, 136), 2.7 * 1.05, 180, foes)

    sun = bpy.data.lights.new("Солнце", "SUN")
    sun.energy = 2.4
    sun_obj = bpy.data.objects.new("Солнце", sun)
    sun_obj.rotation_euler = (math.radians(45), math.radians(-30), 0)
    scene.collection.objects.link(sun_obj)

    garage_cam = camera("Камера гаража", (0.0, -4.4, 3.1), (72, 0, 180), views)
    garage_cam.data.lens = 28
    town_cam = camera("Камера площади", (0.0, -20.0, 14.0), (56, 0, 0), views)
    town_cam.data.lens = 28
    bridge_cam = camera("Камера моста", (0.0, 132.0, 6.4), (68, 0, 0), views)
    bridge_cam.data.lens = 32
    overview = camera("Камера сверху", (0.0, 80.0, 120.0), (0, 0, 0), views)
    overview.data.type = "ORTHO"
    overview.data.ortho_scale = 420
    scene.camera = garage_cam

    flatten_metal()
    cleanup_orphans()
    bpy.ops.file.pack_all()
    OUT.parent.mkdir(exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(OUT))

    scene.render.resolution_x = 1280
    scene.render.resolution_y = 720
    scene.render.filepath = str(ROOT / "blender" / "preview_garage.png")
    bpy.ops.render.render(write_still=True)
    scene.camera = bpy.data.objects["Камера площади"]
    scene.render.filepath = str(ROOT / "blender" / "preview_town.png")
    bpy.ops.render.render(write_still=True)
    scene.camera = bpy.data.objects["Камера моста"]
    scene.render.filepath = str(ROOT / "blender" / "preview_bridge.png")
    bpy.ops.render.render(write_still=True)
    scene.camera = garage_cam
    bpy.ops.wm.save_mainfile()
    print("saved", OUT)


if __name__ == "__main__":
    build()
