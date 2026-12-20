# -*- coding: utf-8 -*-
import bpy

col = bpy.data.collections["10 • Коллизии • включите для прове"]
obj = col.objects[0]
print("name", obj.name, "type", obj.type)
print("keys", list(obj.keys()))
print("children", [(c.name, c.type, tuple(c.dimensions), tuple(c.location)) for c in obj.children])
print("empty display", obj.empty_display_type, obj.empty_display_size)
print("scale", tuple(obj.scale), "rot", tuple(obj.rotation_euler))
# sample a few
for item in list(col.objects)[:3]:
    print("---", item.name)
    print(" keys", {k: item[k] for k in item.keys()})
    print(" children", len(item.children), "scale", tuple(round(v, 3) for v in item.scale))
    if item.children:
        child = item.children[0]
        print(" child", child.name, child.type, tuple(round(v, 3) for v in child.dimensions), tuple(round(v, 3) for v in child.scale))

# types
from collections import Counter
print(Counter(o.type for o in col.objects))
print("with children", sum(1 for o in col.objects if o.children))
print("mesh children", sum(1 for o in col.objects for c in o.children if c.type == "MESH"))
