# -*- coding: utf-8 -*-
from pathlib import Path

import bpy

ROOT = Path(__file__).resolve().parent
OUT = ROOT / "eteria_previews"
SCENE = "01 • Этерия • Шестой голос"


def main():
    OUT.mkdir(exist_ok=True)
    scene = bpy.data.scenes[SCENE]
    bpy.context.window.scene = scene
    scene.render.engine = "BLENDER_EEVEE_NEXT" if "BLENDER_EEVEE_NEXT" in bpy.types.RenderSettings.bl_rna.properties["engine"].enum_items.keys() else "BLENDER_EEVEE"
    scene.render.resolution_x = 1280
    scene.render.resolution_y = 720
    scene.render.image_settings.file_format = "PNG"
    scene.render.film_transparent = False
    if scene.timeline_markers:
        scene.timeline_markers.clear()
    cameras = [
        "Камера гаража",
        "Камера площади",
        "Камера сверху",
        "Вид всей долины",
        "Камера моста",
        "Миньхаус.001",
        "Замок Грома",
        "Огонь в лесу",
        "Камера квартала",
    ]
    for name in cameras:
        cam = scene.objects.get(name) or bpy.data.objects.get(name)
        if cam is None:
            print("missing camera", name)
            continue
        scene.camera = cam
        path = OUT / (name.replace(" ", "_").replace(".", "_") + ".png")
        scene.render.filepath = str(path)
        bpy.ops.render.render(write_still=True)
        print("rendered", path)


if __name__ == "__main__":
    main()
