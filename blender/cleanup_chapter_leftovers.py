# -*- coding: utf-8 -*-
import bpy

scene = bpy.data.scenes["01 • Этерия • Шестой голос"]
bpy.context.window.scene = scene
prefixes = (
    "Тропа за замком",
    "Тропа леса",
    "Тропа прогалины",
    "Столб врат",
    "Обход замка",
    "Поляна глав",
    "Вода моста",
    "Мост судеб дорожка",
    "Мост судеб настил",
    "Перила ",
    "Столбик ",
    "Дом берега",
    "Крыша берега",
    "Дальний берег",
)
removed = []
for obj in list(bpy.data.objects):
    if obj.name.startswith(prefixes) or obj.name in prefixes:
        removed.append(obj.name)
        bpy.data.objects.remove(obj, do_unlink=True)
print("removed", removed)
bridge = bpy.data.objects.get("Мост судеб")
if bridge:
    print("bridge loc", tuple(round(v, 2) for v in bridge.location), "scale", tuple(round(v, 2) for v in bridge.scale), "dims", tuple(round(v, 2) for v in bridge.dimensions))
print("scenes", [s.name for s in bpy.data.scenes])
print("old cols", [name for name in ("Гараж", "Город", "Замок", "Карта") if bpy.data.collections.get(name)])
bpy.ops.wm.save_mainfile()
print("saved")
