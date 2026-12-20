# -*- coding: utf-8 -*-
import json
from pathlib import Path

import bpy

OUT = Path(__file__).resolve().parent / "eteria_inspect.json"


def image_info(img):
    packed = bool(img.packed_file)
    path = img.filepath
    size = list(img.size) if img.size else [0, 0]
    return {
        "name": img.name,
        "filepath": path,
        "packed": packed,
        "size": size,
        "users": img.users,
    }


def mat_info(mat):
    images = []
    if mat and mat.use_nodes and mat.node_tree:
        for node in mat.node_tree.nodes:
            if node.type == "TEX_IMAGE" and node.image:
                images.append(node.image.name)
    return {"name": mat.name if mat else None, "images": images}


def obj_info(obj):
    loc = [round(v, 3) for v in obj.location]
    dim = [round(v, 3) for v in obj.dimensions]
    mats = []
    if obj.type == "MESH" and obj.data:
        for slot in obj.material_slots:
            if slot.material:
                mats.append(slot.material.name)
    cols = [c.name for c in obj.users_collection]
    return {
        "name": obj.name,
        "type": obj.type,
        "loc": loc,
        "dim": dim,
        "mats": mats,
        "collections": cols,
        "hide": bool(obj.hide_get() or obj.hide_viewport or obj.hide_render),
        "parent": obj.parent.name if obj.parent else None,
    }


def main():
    data = {
        "filepath": bpy.data.filepath,
        "scenes": [s.name for s in bpy.data.scenes],
        "collections": [c.name for c in bpy.data.collections],
        "images": [image_info(img) for img in bpy.data.images],
        "materials": [mat_info(mat) for mat in bpy.data.materials],
        "objects": [obj_info(obj) for obj in bpy.data.objects],
        "cameras": [obj.name for obj in bpy.data.objects if obj.type == "CAMERA"],
        "armatures": [obj.name for obj in bpy.data.objects if obj.type == "ARMATURE"],
    }
    OUT.write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding="utf-8")
    print("wrote", OUT, "objects", len(data["objects"]), "images", len(data["images"]))


if __name__ == "__main__":
    main()
