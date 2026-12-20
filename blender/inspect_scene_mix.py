# -*- coding: utf-8 -*-
import bpy

print("FILE", bpy.data.filepath)
for scene in bpy.data.scenes:
    print("SCENE", scene.name, "objects", len(scene.objects), "engine", scene.render.engine)
    cols = []
    def walk(lc, depth=0):
        cols.append(("  " * depth) + lc.collection.name + f" [{len(lc.collection.objects)}]")
        for child in lc.children:
            walk(child, depth + 1)
    walk(scene.view_layers[0].layer_collection)
    print(" LAYER")
    for line in cols:
        print("  ", line)

scene = bpy.data.scenes["01 • Этерия • Шестой голос"]
old_names = ("Гараж", "Город", "Дорога", "Жилой город", "Жители", "Замок", "Карта", "Мост", "Персонажи", "Катсцена", "Аура", "Буря", "Враги")
print("OLD OBJECTS IN ETERIA SCENE")
count = 0
for obj in scene.objects:
    cols = [c.name for c in obj.users_collection]
    if any(name in cols for name in old_names):
        count += 1
        if count <= 40:
            print(" ", obj.name, obj.type, cols, tuple(round(v, 1) for v in obj.location))
print(" old count", count)

print("VISIBLE MESH SAMPLE")
shown = 0
for obj in scene.objects:
    if obj.type != "MESH":
        continue
    cols = [c.name for c in obj.users_collection]
    if shown < 15:
        print(" ", obj.name, cols)
        shown += 1
print(" scene mesh", sum(1 for o in scene.objects if o.type == "MESH"))
