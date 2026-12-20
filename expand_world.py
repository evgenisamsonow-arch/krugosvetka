# -*- coding: utf-8 -*-
"""Расширяет сцену: жилой город, ходячие жители, замок и катсцена."""
from __future__ import annotations

import math
import sys
from pathlib import Path

import bpy

BLEND_DIR = Path(__file__).resolve().parent
if str(BLEND_DIR) not in sys.path:
    sys.path.insert(0, str(BLEND_DIR))

import build_scene as bs

CUTSCENE_START = 120
STORM_START = 176
FACE_START = 280
CUTSCENE_END = 350


def coll(name):
    existing = bpy.data.collections.get(name)
    if existing:
        return existing
    collection = bpy.data.collections.new(name)
    bpy.context.scene.collection.children.link(collection)
    return collection


def emission(name, rgb, strength):
    mat = bs.material(name, rgb)
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Emission Color"].default_value = (rgb[0] / 255, rgb[1] / 255, rgb[2] / 255, 1)
    bsdf.inputs["Emission Strength"].default_value = strength
    return mat


def glass(name, rgb, alpha, strength=0.0):
    mat = bs.material(name, rgb)
    mat.blend_method = "BLEND"
    if hasattr(mat, "surface_render_method"):
        mat.surface_render_method = "BLENDED"
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Alpha"].default_value = alpha
    bsdf.inputs["Roughness"].default_value = 0.25
    if strength:
        bsdf.inputs["Emission Color"].default_value = (rgb[0] / 255, rgb[1] / 255, rgb[2] / 255, 1)
        bsdf.inputs["Emission Strength"].default_value = strength
    return mat


def cylinder(name, loc, radius, depth, rgb, collection):
    bpy.ops.mesh.primitive_cylinder_add(radius=radius, depth=depth, location=(loc[0], loc[2], loc[1]))
    obj = bpy.context.object
    obj.name = name
    obj.data.materials.append(bs.material(name + "_mat", rgb))
    bs.link(obj, collection)
    return obj


def key_hide(obj, frame, hidden):
    obj.hide_viewport = hidden
    obj.hide_render = hidden
    obj.keyframe_insert("hide_viewport", frame=frame)
    obj.keyframe_insert("hide_render", frame=frame)


def armature_of(root):
    stack = list(root.children)
    while stack:
        obj = stack.pop()
        if obj.type == "ARMATURE":
            return obj
        stack.extend(obj.children)
    return None


def play_action(arm, prefix):
    chosen = None
    slot = None
    for action in bpy.data.actions:
        if action.name != prefix and not action.name.startswith(prefix + "."):
            continue
        for item in action.slots:
            if arm.name in item.identifier:
                chosen = action
                slot = item
                break
        if chosen:
            break
        if chosen is None:
            chosen = action
    if chosen is None:
        return
    arm.animation_data_create()
    arm.animation_data.action = chosen
    if slot is None and chosen.slots:
        slot = chosen.slots[0]
    if slot is not None:
        arm.animation_data.action_slot = slot
    if hasattr(chosen, "use_cyclic"):
        chosen.use_cyclic = True


def resident(model, name, path, scale, collection):
    start = path[0]
    root = bs.person(model, name, (start[0], 0, start[1]), scale, 0, collection)
    arm = armature_of(root)
    if arm:
        play_action(arm, "walk")
    frames = 96
    for index, (x, z) in enumerate(path):
        frame = 1 + int(index * (frames - 1) / max(1, len(path) - 1))
        nxt = path[min(index + 1, len(path) - 1)]
        prev = path[max(index - 1, 0)]
        dx = nxt[0] - prev[0]
        dz = nxt[1] - prev[1]
        yaw = math.degrees(math.atan2(dx, dz)) if dx or dz else 0
        root.location = (x, z, 0)
        root.rotation_euler[2] = math.radians(-yaw)
        root.keyframe_insert("location", frame=frame)
        root.keyframe_insert("rotation_euler", frame=frame)
    if root.animation_data and root.animation_data.action:
        for fcurve in root.animation_data.action.fcurves:
            for point in fcurve.keyframe_points:
                point.interpolation = "LINEAR"
            fcurve.modifiers.new("CYCLES")
    return root


def widen_ground():
    grass = bpy.data.objects["Трава"]
    grass.location = (0.0, 130.0, 0.0)
    grass.scale = (180.0, 360.0, 1.0)
    road = bpy.data.objects["Дорога"]
    road.location = (0.0, 100.0, 0.02)
    road.scale = (6.5, 270.0, 1.0)


def build_district(collection):
    streets = (
        ("Улица запад", (-36, 0.04, 16), (7.2, 1, 58)),
        ("Улица восток", (36, 0.04, 16), (7.2, 1, 58)),
        ("Переулок юг", (0, 0.045, -8), (78, 1, 5.2)),
        ("Переулок север", (0, 0.045, 40), (78, 1, 5.2)),
    )
    for name, loc, scale in streets:
        bs.plane(name, loc, scale, (150, 132, 104), collection)

    houses = []
    for z in (-4, 6, 16, 26, 36):
        houses.append((-48, z, True, 4.0))
        houses.append((-26, z, False, 3.8))
        houses.append((26, z, True, 3.8))
        houses.append((48, z, False, 4.0))
    for x, z, wood, size in houses:
        bs.house(x, z, wood, size, collection)
        bs.town("fence", (x, 0, z + size * 0.55), 1.6, 0, collection)
        bs.nature("tree_small", (x + (2.4 if x < 0 else -2.4), 0, z - 1.6), 2.2, 20, collection)

    for z in (-2, 10, 22, 34):
        bs.town("lantern", (-36, 0, z), 1.6, 0, collection)
        bs.town("lantern", (36, 0, z), 1.6, 0, collection)
    bs.town("stall", (-36, 0, 16), 2.1, 90, collection)
    bs.town("stall-bench", (36, 0, 16), 1.5, -90, collection)
    bs.town("fountain-round", (-36, 0, 28), 1.1, 0, collection)
    bs.sign("Жилой квартал", (-36, 3.4, 16), collection)
    bs.sign("Восточная улица", (36, 3.4, 16), collection)


def build_residents(collection):
    west = [(-36, -2), (-36, 12), (-36, 28), (-36, 38), (-36, 20), (-36, 4), (-36, -2)]
    east = [(36, 38), (36, 22), (36, 8), (36, -2), (36, 14), (36, 30), (36, 38)]
    square = [(-8, 2), (8, 2), (8, 12), (-8, 12), (-8, 2)]
    north = [(-6, 24), (6, 24), (6, 36), (-6, 36), (-6, 24)]
    specs = (
        ("character-female-a", "Жительница запада", west, 2.45),
        ("character-male-b", "Житель запада", west[::-1], 2.5),
        ("character-female-c", "Соседка", [(-40, 8), (-32, 8), (-32, 20), (-40, 20), (-40, 8)], 2.4),
        ("character-male-g", "Дворник", [(-34, 30), (-34, 6), (-34, 30)], 2.5),
        ("character-female-d", "Жительница востока", east, 2.45),
        ("character-male-b", "Житель востока", east[::-1], 2.5),
        ("character-worker", "Мастеровой", [(32, 4), (40, 4), (40, 18), (32, 18), (32, 4)], 2.5),
        ("character-female-f", "Торговка", [(34, 28), (38, 28), (38, 36), (34, 36), (34, 28)], 2.4),
        ("character-male-d", "Прохожий", square, 2.45),
        ("character-female-a", "Прохожая", square[::-1], 2.4),
        ("character-male-f", "Северный житель", north, 2.5),
        ("character-female-c", "Северная жительница", north[::-1], 2.4),
    )
    for model, name, path, scale in specs:
        resident(model, name, path, scale, collection)


def build_castle(collection):
    black = (8, 8, 10)
    dark = (16, 14, 18)
    bs.plane("Чёрная земля", (0, 0.01, 248), (78, 1, 70), (18, 16, 20), collection)
    bs.box("Стена замка юг", (0, 4.2, 222), (46, 8.4, 2.2), black, collection)
    bs.box("Стена замка север", (0, 4.2, 274), (46, 8.4, 2.2), black, collection)
    bs.box("Стена замка запад", (-23, 4.2, 248), (2.2, 8.4, 52), black, collection)
    bs.box("Стена замка восток", (23, 4.2, 248), (2.2, 8.4, 52), black, collection)
    bs.box("Донжон", (0, 14, 250), (22, 28, 20), dark, collection)
    bs.box("Донжон верх", (0, 30, 250), (16, 8, 14), black, collection)
    cylinder("Шпиль", (0, 40, 250), 2.4, 16, black, collection)
    for x, z in ((-20, 226), (20, 226), (-20, 270), (20, 270)):
        cylinder(f"Башня {x} {z}", (x, 16, z), 4.2, 32, black, collection)
        cylinder(f"Шпиль башни {x} {z}", (x, 36, z), 1.5, 10, dark, collection)
    bs.box("Ворота замка", (0, 5.2, 221.2), (7.2, 8.4, 1.2), (4, 4, 6), collection)
    bs.box("Ступени замка", (0, 0.35, 216), (10, 0.7, 8), (22, 20, 24), collection)
    for x in (-8, -4, 4, 8):
        bs.box(f"Зубец {x}", (x, 9.1, 222), (1.6, 1.6, 2.4), black, collection)

    aura = coll("Аура")
    for index, (scale, alpha) in enumerate(((38, 0.16), (52, 0.10), (68, 0.06))):
        shell = bs.sphere(f"Аура {index}", (0, 16, 248), scale, (6, 4, 10), aura)
        shell.data.materials.clear()
        shell.data.materials.append(glass(f"Аура_mat_{index}", (12, 6, 18), alpha, 0.35))
        shell.scale = (1.0, 1.0, 0.78)
        shell.keyframe_insert("scale", frame=1)
        shell.scale = (1.08, 1.08, 0.86)
        shell.keyframe_insert("scale", frame=48)
        shell.scale = (1.0, 1.0, 0.78)
        shell.keyframe_insert("scale", frame=96)
        if shell.animation_data and shell.animation_data.action:
            for fcurve in shell.animation_data.action.fcurves:
                fcurve.modifiers.new("CYCLES")

    bs.plane("Порог", (0, 0.06, 188), (8.5, 1, 3.2), (28, 24, 30), collection)
    bs.box("Столб порога л", (-4.4, 2.2, 188), (0.7, 4.4, 0.7), black, collection)
    bs.box("Столб порога п", (4.4, 2.2, 188), (0.7, 4.4, 0.7), black, collection)
    bs.box("Перекладина порога", (0, 4.5, 188), (9.4, 0.45, 0.7), black, collection)
    trigger = bpy.data.objects.new("Триггер замка", None)
    trigger.empty_display_type = "CUBE"
    trigger.empty_display_size = 3.2
    trigger.location = (0.0, 188.0, 1.6)
    collection.objects.link(trigger)
    bs.sign("Порог замка", (0, 5.3, 188), collection, 0.36)
    bs.sign("Чёрный замок", (0, 12.5, 220), collection, 0.7)


def build_weather(collection):
    clouds = []
    for index, (x, z, y, scale) in enumerate((
        (-30, 180, 28, 16), (0, 200, 32, 22), (28, 176, 27, 15),
        (-18, 230, 34, 20), (22, 240, 31, 18), (0, 250, 38, 26),
        (-40, 210, 30, 14), (40, 220, 29, 14), (-8, 160, 26, 12),
        (12, 270, 33, 18), (-24, 260, 30, 16), (8, 190, 36, 17),
    )):
        cloud = bs.sphere(f"Туча {index}", (x, y, z), (scale, scale * 0.38, scale * 0.7), (28, 30, 36), collection)
        clouds.append(cloud)
        key_hide(cloud, 1, True)
        key_hide(cloud, STORM_START, False)

    rng = 1
    for index in range(140):
        rng = (rng * 1103515245 + 12345) & 0x7FFFFFFF
        x = ((rng % 700) / 10) - 35
        rng = (rng * 1103515245 + 12345) & 0x7FFFFFFF
        z = 170 + (rng % 1100) / 10
        rng = (rng * 1103515245 + 12345) & 0x7FFFFFFF
        y = 2 + (rng % 180) / 10
        drop = bs.box(f"Дождь {index}", (x, y, z), (0.035, 0.85, 0.035), (150, 170, 190), collection)
        key_hide(drop, 1, True)
        key_hide(drop, STORM_START + 8, False)
        drop.location.z = y
        drop.keyframe_insert("location", frame=STORM_START + 8)
        drop.location.z = 0.4
        drop.keyframe_insert("location", frame=STORM_START + 20)
        if drop.animation_data and drop.animation_data.action:
            for fcurve in drop.animation_data.action.fcurves:
                if fcurve.data_path == "location":
                    fcurve.modifiers.new("CYCLES")

    bolts = []
    for index, (x, z) in enumerate(((-6, 236), (8, 252), (0, 244))):
        bolt = bs.box(f"Молния {index}", (x, 22, z), (0.18, 28, 0.18), (230, 236, 255), collection)
        bolt.data.materials.clear()
        bolt.data.materials.append(emission(f"Молния_mat_{index}", (220, 230, 255), 18))
        bolts.append(bolt)
        key_hide(bolt, 1, True)
    for frame in (196, 214, 236, 258):
        for bolt in bolts:
            key_hide(bolt, frame - 1, True)
            key_hide(bolt, frame, False)
            key_hide(bolt, frame + 2, True)

    flash = bpy.data.lights.new("Вспышка молнии", "POINT")
    flash.energy = 0
    flash.color = (0.75, 0.82, 1.0)
    flash_obj = bpy.data.objects.new("Вспышка молнии", flash)
    flash_obj.location = (0.0, 246.0, 30.0)
    collection.objects.link(flash_obj)
    for frame, energy in ((1, 0), (195, 0), (196, 8000), (199, 0), (213, 0), (214, 9000), (217, 0), (235, 0), (236, 7000), (239, 0)):
        flash.energy = energy
        flash.keyframe_insert("energy", frame=frame)

    world = bpy.context.scene.world
    background = world.node_tree.nodes["Background"]
    background.inputs[0].default_value = (142 / 255, 186 / 255, 214 / 255, 1)
    background.inputs[0].keyframe_insert("default_value", frame=1)
    background.inputs[0].keyframe_insert("default_value", frame=CUTSCENE_START)
    background.inputs[0].default_value = (0.05, 0.06, 0.09, 1)
    background.inputs[0].keyframe_insert("default_value", frame=STORM_START)
    background.inputs[1].default_value = 0.55
    background.inputs[1].keyframe_insert("default_value", frame=CUTSCENE_START)
    background.inputs[1].default_value = 0.12
    background.inputs[1].keyframe_insert("default_value", frame=STORM_START)

    sun = bpy.data.objects.get("Солнце")
    if sun and sun.data:
        sun.data.energy = 2.4
        sun.data.keyframe_insert("energy", frame=CUTSCENE_START)
        sun.data.energy = 0.25
        sun.data.keyframe_insert("energy", frame=STORM_START)


def scared_hero(model, name, loc, collection):
    root = bs.person(model, name, loc, 2.7, 0, collection)
    arm = armature_of(root)
    if arm:
        play_action(arm, "idle")
        arm.hide_viewport = False
        arm.hide_set(False)
        if bpy.context.object and bpy.context.object.mode != "OBJECT":
            bpy.context.object.hide_viewport = False
            bpy.context.object.hide_set(False)
            bpy.ops.object.mode_set(mode="OBJECT")
        bpy.ops.object.select_all(action="DESELECT")
        arm.select_set(True)
        bpy.context.view_layer.objects.active = arm
        bpy.ops.object.mode_set(mode="POSE")
        head = arm.pose.bones.get("head")
        arm_l = arm.pose.bones.get("arm-left")
        arm_r = arm.pose.bones.get("arm-right")
        if head:
            head.rotation_mode = "XYZ"
            head.rotation_euler[0] = math.radians(-18)
            head.keyframe_insert("rotation_euler", frame=FACE_START)
        if arm_l:
            arm_l.rotation_mode = "XYZ"
            arm_l.rotation_euler[2] = math.radians(55)
            arm_l.keyframe_insert("rotation_euler", frame=FACE_START)
        if arm_r:
            arm_r.rotation_mode = "XYZ"
            arm_r.rotation_euler[2] = math.radians(-55)
            arm_r.keyframe_insert("rotation_euler", frame=FACE_START)
        bpy.ops.object.mode_set(mode="OBJECT")
    # Wide eyes and an open mouth read as fear on the close-up.
    for side, dx in (("л", -0.16), ("п", 0.16)):
        eye = bs.sphere(f"{name} глаз {side}", (loc[0] + dx, 1.72, loc[2] + 0.28), 0.11, (245, 245, 240), collection)
        eye.parent = root
        eye.location = (dx, 0.28, 1.72)
    mouth = bs.sphere(f"{name} рот", (loc[0], 1.48, loc[2] + 0.3), (0.16, 0.12, 0.08), (40, 16, 18), collection)
    mouth.parent = root
    mouth.location = (0.0, 0.3, 1.48)
    return root


def build_cutscene(collection):
    scared = (
        scared_hero("character-male-a", "Рейман испуг", (-1.3, 0, 186.2), collection),
        scared_hero("character-male-c", "Хура испуг", (0.0, 0, 185.6), collection),
        scared_hero("character-male-e", "Адриан испуг", (1.3, 0, 186.2), collection),
    )
    for root in scared:
        key_hide(root, 1, True)
        key_hide(root, FACE_START, False)
        for child in root.children_recursive:
            key_hide(child, 1, True)
            key_hide(child, FACE_START, False)
        for extra_name in (f"{root.name} глаз л", f"{root.name} глаз п", f"{root.name} рот"):
            extra = bpy.data.objects.get(extra_name)
            if extra:
                key_hide(extra, 1, True)
                key_hide(extra, FACE_START, False)

    cam_data = bpy.data.cameras.new("Камера катсцены")
    cam = bpy.data.objects.new("Камера катсцены", cam_data)
    collection.objects.link(cam)
    cam.data.lens = 32
    shots = (
        (CUTSCENE_START, (0.0, 206.0, 8.5), (78, 0, 0), 28),
        (168, (0.0, 214.0, 12.0), (74, 0, 0), 35),
        (STORM_START, (-10.0, 208.0, 16.0), (68, 0, -12), 32),
        (250, (6.0, 200.0, 10.0), (76, 0, 8), 30),
        (FACE_START, (0.0, 189.4, 1.85), (88, 0, 180), 50),
        (CUTSCENE_END, (0.0, 189.1, 1.78), (90, 0, 180), 55),
    )
    for frame, loc, rot, lens in shots:
        cam.location = loc
        cam.rotation_euler = tuple(math.radians(v) for v in rot)
        cam.data.lens = lens
        cam.keyframe_insert("location", frame=frame)
        cam.keyframe_insert("rotation_euler", frame=frame)
        cam.data.keyframe_insert("lens", frame=frame)
    if cam.animation_data and cam.animation_data.action:
        for fcurve in cam.animation_data.action.fcurves:
            for point in fcurve.keyframe_points:
                point.interpolation = "BEZIER"

    scene = bpy.context.scene
    scene.frame_start = 1
    scene.frame_end = CUTSCENE_END
    scene.render.fps = 24
    scene.timeline_markers.new("Триггер замка", frame=CUTSCENE_START)
    scene.timeline_markers.new("Буря", frame=STORM_START)
    scene.timeline_markers.new("Испуг", frame=FACE_START)


def render_checks():
    scene = bpy.context.scene
    scene.render.resolution_x = 1280
    scene.render.resolution_y = 720
    views = bpy.data.collections["Камеры"]
    city = bs.camera("Камера квартала", (-36.0, -8.0, 16.0), (62, 0, 0), views)
    city.data.lens = 28
    castle = bs.camera("Камера замка", (0.0, 176.0, 7.5), (74, 0, 0), views)
    castle.data.lens = 28
    shots = (
        (1, city, "preview_city.png"),
        (1, castle, "preview_castle.png"),
        (150, bpy.data.objects["Камера катсцены"], "preview_cutscene_castle.png"),
        (216, bpy.data.objects["Камера катсцены"], "preview_cutscene_storm.png"),
        (300, bpy.data.objects["Камера катсцены"], "preview_cutscene_faces.png"),
    )
    for frame, cam, filename in shots:
        scene.frame_set(frame)
        scene.camera = cam
        scene.render.filepath = str(bs.ROOT / "blender" / filename)
        bpy.ops.render.render(write_still=True)
    scene.frame_set(1)
    scene.camera = bpy.data.objects["Камера гаража"]


def build():
    if bpy.data.collections.get("Жилой город"):
        print("already expanded")
        return
    widen_ground()
    build_district(coll("Жилой город"))
    build_residents(coll("Жители"))
    build_castle(coll("Замок"))
    build_weather(coll("Буря"))
    build_cutscene(coll("Катсцена"))
    bs.flatten_metal()
    bs.cleanup_orphans()
    bpy.ops.file.pack_all()
    render_checks()
    bpy.ops.wm.save_mainfile()
    print("expanded", bs.OUT)


if __name__ == "__main__":
    build()
