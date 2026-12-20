# -*- coding: utf-8 -*-
import json
from pathlib import Path

import bpy

OUT = Path(__file__).resolve().parent / "eteria_landmarks.json"
SCENE = "01 • Этерия • Шестой голос"


def main():
    scene = bpy.data.scenes[SCENE]
    bpy.context.window.scene = scene
    keys = (
        "гараж", "рейман", "хура", "адриан", "площад", "ворот", "мост", "миньхаус",
        "замок", "гром", "лес", "лавк", "дорог", "река", "трамвай", "дом", "камера",
        "мост судеб", "прогалин", "оберег",
    )
    found = []
    for obj in scene.objects:
        name = obj.name.lower()
        if any(k in name for k in keys) or obj.type == "CAMERA":
            found.append({
                "name": obj.name,
                "type": obj.type,
                "loc": [round(v, 2) for v in obj.matrix_world.translation],
                "dim": [round(v, 2) for v in obj.dimensions],
                "collections": [c.name for c in obj.users_collection],
            })
    cols = {}
    for col in scene.collection.children:
        cols[col.name] = len(col.objects)
        for child in col.children:
            cols[col.name + " / " + child.name] = len(child.objects)
    data = {
        "scene_objects": len(scene.objects),
        "collections": cols,
        "landmarks": found,
        "cameras": [
            {
                "name": cam.name,
                "loc": [round(v, 2) for v in cam.matrix_world.translation],
            }
            for cam in scene.objects if cam.type == "CAMERA"
        ],
    }
    OUT.write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding="utf-8")
    print("landmarks", len(found), "scene objects", len(scene.objects))


if __name__ == "__main__":
    main()
