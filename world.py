# -*- coding: utf-8 -*-
from __future__ import annotations

import math

from ursina import Entity, Sky, DirectionalLight, AmbientLight, PointLight, Text, color, destroy, rgb, time, Cylinder, Cone

from game.models import character, nature, town

TEX = "assets/textures"


def character_pack(position, scale=2.3):
    return character("item-luggage-upright", position=position, scale=scale)

GRASS = rgb(86, 138, 74)
PATH = rgb(166, 140, 96)
STONE = rgb(148, 140, 128)
WATER = rgb(48, 110, 150)
CRYSTAL = rgb(90, 200, 230)


class World:
    def __init__(self):
        self.colliders = []
        self.entities = []
        self.dynamic = []
        self.gate_block = None
        self.tram = None
        self.blade_marker = None
        self.aura = []
        self.clouds = []
        self.rain = []
        self.bolt = None
        self.storm = False
        self.storm_blend = 0.0
        self.storm_focus = (0.0, 200.0)
        self.flash = 0.0
        self.tram_route = []
        self.tram_index = 0
        self.tram_wait = 0.0
        self._build_lights()
        self._build_ground()
        self._build_garage()
        self._build_town()
        self._build_district()
        self._build_road()
        self._build_mostovoy()
        self._build_castle()
        self._build_fences()
        self._build_tram_line()

    def add(self, entity):
        self.entities.append(entity)
        return entity

    def collider(self, x, z, hw, hd):
        self.colliders.append((x, z, hw, hd))

    def _build_lights(self):
        self.sky = Sky(color=rgb(142, 186, 214))
        self.day_color = rgb(142, 186, 214)
        DirectionalLight(shadows=False, rotation=(45, -30, 0))
        AmbientLight(color=rgb(180, 180, 170))

    def surface(self, texture, position, scale, texture_scale, color_tint=color.white, collider=None):
        entity = self.add(Entity(
            model="plane",
            texture=f"{TEX}/{texture}",
            color=color_tint,
            scale=scale,
            position=position,
            collider=collider,
        ))
        entity.texture_scale = texture_scale
        return entity

    def _build_ground(self):
        self.surface("grass.png", (0, 0, 130), (180, 1, 360), (48, 96), collider="box")
        self.surface("road.png", (0, 0.02, 100), (6.5, 1, 270), (2, 70))
        self.surface("cobble.png", (0, 0.03, 4), (18, 1, 16), (6, 5))

    def sign(self, text, x, y, z, scale=12):
        holder = self.add(Entity(position=(x, y, z)))
        return Text(text=text, parent=holder, billboard=True, origin=(0, 0), scale=scale, color=color.white, background=True)

    def house(self, x, z, wood=True, size=4.2):
        wall = "wall-wood" if wood else "wall"
        door = "wall-wood-door" if wood else "wall-door"
        window = "wall-wood-window-shutters" if wood else "wall-window-shutters"
        half = size * 0.5
        height = 2.0
        # Kenney walls are thin panels on local +X, outer face at x=0.50.
        outer = 0.50
        pieces = [
            (door, (x, 0, z + half - outer), -90),
            (window, (x, 0, z - half + outer), 90),
            (window, (x + half - outer, 0, z), 0),
            (wall, (x - half + outer, 0, z), 180),
        ]
        for name, pos, rot in pieces:
            self.add(town(name, position=pos, scale=(1.0, height, size), rotation_y=rot))
        roof_span = (size + 0.5) / 1.10
        roof_h = size * 0.70
        self.add(town("roof-gable", position=(x, height, z), scale=(roof_span, roof_h, roof_span)))
        self.add(town("chimney", position=(x + half * 0.22, height + roof_h * 0.28, z - half * 0.16), scale=(1.45, 1.85, 1.45)))
        self.collider(x, z, half + 0.25, half + 0.25)
        self.age_house(x, z, wood, size)

    def tree(self, x, z, scale=3.2, kind="tree_default"):
        self.add(nature(kind, position=(x, 0, z), scale=scale, rotation_y=(x * 17 + z * 9) % 360))
        self.collider(x, z, 0.55, 0.55)

    def lamp(self, x, z):
        self.add(town("lantern", position=(x, 0, z), scale=1.7))
        self.collider(x, z, 0.28, 0.28)

    def age_house(self, x, z, wood, size):
        half = size * 0.5
        seed = int(abs(x) * 13 + abs(z) * 7)
        side = -1 if seed % 2 == 0 else 1
        if seed % 3 != 1:
            for offset, height in ((-0.45, 1.7), (0.35, 1.35)):
                vine = self.add(Entity(
                    model="quad",
                    texture=f"{TEX}/vines.png",
                    position=(x + side * (half + 0.04), height * 0.55, z + offset),
                    scale=(0.7, height),
                    rotation_y=-90 if side < 0 else 90,
                    double_sided=True,
                ))
                vine.texture_scale = (1, 1)
            self.add(nature("plant_bush", position=(x + side * (half + 0.35), 0, z - half + 0.3), scale=1.8))
        if seed % 3 != 0:
            crack = self.add(Entity(
                model="quad",
                texture=f"{TEX}/cracks.png",
                position=(x - side * (half + 0.03), 1.15, z),
                scale=(1.6, 1.8),
                rotation_y=90 if side < 0 else -90,
                double_sided=True,
                unlit=True,
            ))
            crack.unlit = True
            broken = "wall-wood-broken" if wood else "wall-broken"
            self.add(town(broken, position=(x, 0, z - half + 0.48), scale=(0.7, 1.1, size * 0.45), rotation_y=90))

    def wood_fence_run(self, start, end, fixed, along="x"):
        cursor = start
        while cursor <= end:
            if along == "x":
                x, z, yaw = cursor, fixed, 0
            else:
                x, z, yaw = fixed, cursor, 90
            post = self.add(Entity(model="cube", texture=f"{TEX}/wood.png", position=(x, 1.7, z), scale=(0.28, 3.4, 0.28), rotation_y=yaw))
            post.texture_scale = (1, 2)
            if along == "x":
                rail = self.add(Entity(model="cube", texture=f"{TEX}/wood.png", position=(x + 1.05, 1.55, z), scale=(2.1, 2.5, 0.16)))
                self.collider(x + 1.05, z, 1.15, 0.28)
            else:
                rail = self.add(Entity(model="cube", texture=f"{TEX}/wood.png", position=(x, 1.55, z + 1.05), scale=(0.16, 2.5, 2.1)))
                self.collider(x, z + 1.05, 0.28, 1.15)
            rail.texture_scale = (2, 2)
            for height in (0.7, 2.35):
                if along == "x":
                    bar = self.add(Entity(model="cube", texture=f"{TEX}/wood.png", position=(x + 1.05, height, z), scale=(2.1, 0.18, 0.12)))
                else:
                    bar = self.add(Entity(model="cube", texture=f"{TEX}/wood.png", position=(x, height, z + 1.05), scale=(0.12, 0.18, 2.1)))
                bar.texture_scale = (2, 1)
            cursor += 2.1

    def stone_fence_run(self, start, end, fixed, along="x"):
        cursor = start
        while cursor <= end:
            if along == "x":
                block = self.add(Entity(model="cube", texture=f"{TEX}/stone.png", position=(cursor, 0.7, fixed), scale=(2.3, 1.4, 0.55)))
                cap = self.add(Entity(model="cube", texture=f"{TEX}/stone.png", position=(cursor, 1.48, fixed), scale=(2.4, 0.18, 0.7)))
                self.collider(cursor, fixed, 1.2, 0.4)
            else:
                block = self.add(Entity(model="cube", texture=f"{TEX}/stone.png", position=(fixed, 0.7, cursor), scale=(0.55, 1.4, 2.3)))
                cap = self.add(Entity(model="cube", texture=f"{TEX}/stone.png", position=(fixed, 1.48, cursor), scale=(0.7, 0.18, 2.4)))
                self.collider(fixed, cursor, 0.4, 1.2)
            block.texture_scale = (1.4, 1)
            cap.texture_scale = (1.4, 0.4)
            cursor += 2.3

    def _build_fences(self):
        self.wood_fence_run(-52, 50, -26, "x")
        self.wood_fence_run(-24, 40, -54, "z")
        self.wood_fence_run(-24, 40, 54, "z")
        self.wood_fence_run(-52, -6, 42, "x")
        self.wood_fence_run(6, 50, 42, "x")
        self.stone_fence_run(-28, -5.2, 204, "x")
        self.stone_fence_run(5.2, 26, 204, "x")
        self.stone_fence_run(206, 274, -30, "z")
        self.stone_fence_run(206, 274, 30, "z")
        self.stone_fence_run(-28, 26, 276, "x")

    def _build_tram_line(self):
        self.tram_route = [
            ((0, -3), "Площадь", 2.4),
            ((-36, -3), None, 0),
            ((-36, 16), "Западная улица", 2.0),
            ((-36, 40), None, 0),
            ((0, 40), "Северные ворота", 2.0),
            ((36, 40), None, 0),
            ((36, 16), "Восточная улица", 2.0),
            ((36, -3), None, 0),
        ]
        points = [item[0] for item in self.tram_route] + [self.tram_route[0][0]]
        for (x1, z1), (x2, z2) in zip(points, points[1:]):
            length = math.hypot(x2 - x1, z2 - z1)
            yaw = math.degrees(math.atan2(x2 - x1, z2 - z1))
            rail = self.add(Entity(
                model="cube",
                texture=f"{TEX}/stone.png",
                color=rgb(70, 68, 64),
                position=((x1 + x2) * 0.5, 0.06, (z1 + z2) * 0.5),
                scale=(0.28, 0.05, length),
                rotation_y=yaw,
            ))
            rail.texture_scale = (1, max(1, length / 4))
        for (x, z), name, _wait in self.tram_route:
            if not name:
                continue
            self.surface("cobble.png", (x, 0.05, z), (4.2, 1, 3.2), (2, 2))
            self.add(town("stall-bench", position=(x + 2.4, 0, z), scale=1.2, rotation_y=90))
            self.sign(name, x, 2.8, z, scale=7)
        if self.tram:
            self.tram.position = (0, 0, -3)
            self.tram.rotation_y = 0

    def _build_garage(self):
        wood = rgb(132, 96, 62)
        dsp = rgb(176, 142, 92)
        paper = rgb(226, 214, 176)
        metal = rgb(92, 96, 102)
        floor = self.add(Entity(model="cube", texture=f"{TEX}/stone.png", color=rgb(150, 146, 138), position=(0, 0.03, -15.6), scale=(8.6, 0.06, 7.4)))
        floor.texture_scale = (4, 3)
        for position, scale in (
            ((-2.7, 1.7, -19.15), (3.4, 3.4, 0.22)),
            ((2.7, 1.7, -19.15), (3.4, 3.4, 0.22)),
            ((0, 2.85, -19.15), (2.0, 1.1, 0.22)),
            ((-4.25, 1.7, -15.6), (0.22, 3.4, 7.2)),
            ((4.25, 1.7, -15.6), (0.22, 3.4, 7.2)),
            ((-3.2, 1.7, -12.05), (2.15, 3.4, 0.22)),
            ((3.2, 1.7, -12.05), (2.15, 3.4, 0.22)),
        ):
            plank = self.add(Entity(model="cube", texture=f"{TEX}/wood.png", color=color.white, position=position, scale=scale))
            plank.texture_scale = (2, 2)
        arch = rgb(118, 110, 100)
        self.add(Entity(model="cube", color=arch, position=(-2.15, 1.55, -12.05), scale=(0.42, 3.1, 0.48)))
        self.add(Entity(model="cube", color=arch, position=(2.15, 1.55, -12.05), scale=(0.42, 3.1, 0.48)))
        self.add(Entity(model="cube", color=arch, position=(0, 3.18, -12.05), scale=(4.7, 0.4, 0.5)))
        self.add(Entity(model="cube", color=arch, position=(-1.45, 2.78, -12.05), scale=(1.15, 0.32, 0.46), rotation_z=28))
        self.add(Entity(model="cube", color=arch, position=(1.45, 2.78, -12.05), scale=(1.15, 0.32, 0.46), rotation_z=-28))
        self.collider(-2.7, -19.15, 1.7, 0.25)
        self.collider(2.7, -19.15, 1.7, 0.25)
        self.collider(-4.25, -15.6, 0.25, 3.6)
        self.collider(4.25, -15.6, 0.25, 3.6)
        self.collider(-3.2, -12.05, 1.15, 0.28)
        self.collider(3.2, -12.05, 1.15, 0.28)

        self.add(Entity(model="cube", color=dsp, position=(0, 0.78, -16.85), scale=(2.5, 0.08, 1.35)))
        for x, z in ((-1.05, -17.35), (1.05, -17.35), (-1.05, -16.35), (1.05, -16.35)):
            self.add(Entity(model="cube", color=rgb(120, 88, 54), position=(x, 0.38, z), scale=(0.1, 0.76, 0.1)))
        self.add(Entity(model="cube", color=paper, position=(0.05, 0.84, -16.85), scale=(1.15, 0.02, 0.78), rotation_y=8))
        self.add(Entity(model="cube", color=rgb(70, 110, 150), position=(0.05, 0.855, -16.85), scale=(0.72, 0.012, 0.08), rotation_y=8))
        self.collider(0, -16.85, 1.35, 0.8)
        self.sign("Гараж Реймана", 0, 4.15, -11.7)
        PointLight(position=(0, 2.7, -15.8), color=rgb(255, 226, 180))

        for side in (-1, 1):
            x = side * 3.55
            self.add(Entity(model="cube", color=metal, position=(x, 1.15, -16.4), scale=(0.55, 2.2, 2.6)))
            self.add(Entity(model="cube", color=rgb(150, 154, 158), position=(x - side * 0.18, 0.55, -16.4), scale=(0.42, 0.06, 2.4)))
            self.add(Entity(model="cube", color=rgb(150, 154, 158), position=(x - side * 0.18, 1.25, -16.4), scale=(0.42, 0.06, 2.4)))
            self.add(Entity(model="cube", color=rgb(150, 154, 158), position=(x - side * 0.18, 1.95, -16.4), scale=(0.42, 0.06, 2.4)))
            self.collider(x, -16.4, 0.4, 1.4)
        self._fill_shelves()
        self.add(town("stall-bench", position=(3.2, 0, -13.3), scale=1.3, rotation_y=90))
        self.collider(3.2, -13.3, 0.7, 0.45)
        self.add(character("item-luggage", position=(-1.3, 0.86, -16.7), scale=1.7, rotation_y=20))
        self.add(character("item-luggage-upright", position=(1.15, 0.86, -17.0), scale=1.8, rotation_y=-15))
        self.homes = {}
        self._hero_house("reiman", "Дом Реймана", 0, -21.9, wood=True)
        self._hero_house("hura", "Дом Хуры", -13.5, -9.2, wood=True, door_z=-6.5)
        self._hero_house("adrian", "Дом Адриана", 13.5, -9.2, wood=False, door_z=-6.5)

    def _fill_shelves(self):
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
                    self.add(town(name, position=(x, y, z), scale=scale, rotation_y=rot))
                else:
                    self.add(character(name, position=(x, y, z), scale=scale, rotation_y=rot))
                self.add(Entity(model="cube", color=rgb(168, 132, 78), position=(side * 3.05, y - 0.08, z), scale=(0.28, 0.08, 0.28)))

    def _hero_house(self, hero_id, title, x, z, wood=True, door_z=None):
        wall = color.white
        wall_tex = f"{TEX}/wood.png" if wood else f"{TEX}/stone.png"
        roof = rgb(92, 64, 48) if wood else rgb(78, 96, 88)
        width, depth, height = 5.2, 5.0, 2.8
        door_z = z + depth * 0.5 if door_z is None else door_z
        floor = self.add(Entity(model="cube", texture=f"{TEX}/wood.png", color=rgb(150, 120, 86), position=(x, 0.04, z), scale=(width, 0.08, depth)))
        floor.texture_scale = (2, 2)
        for position, scale in (
            ((x, height * 0.5, z - depth * 0.5), (width, height, 0.18)),
            ((x - width * 0.5, height * 0.5, z), (0.18, height, depth)),
            ((x + width * 0.5, height * 0.5, z), (0.18, height, depth)),
            ((x - 1.85, height * 0.5, door_z), (1.5, height, 0.18)),
            ((x + 1.85, height * 0.5, door_z), (1.5, height, 0.18)),
            ((x, 2.35, door_z), (2.2, 0.9, 0.18)),
        ):
            piece = self.add(Entity(model="cube", texture=wall_tex, color=wall, position=position, scale=scale))
            piece.texture_scale = (2, 2)
        roof_piece = self.add(Entity(model="cube", texture=f"{TEX}/slate.png", color=roof, position=(x, height + 0.35, z), scale=(width + 0.5, 0.7, depth + 0.5)))
        roof_piece.texture_scale = (3, 3)
        self.age_house(x, z, wood, width)
        self.add(Entity(model="cube", color=rgb(92, 62, 42), position=(x, 0.28, z - 1.35), scale=(1.9, 0.22, 2.9)))
        self.add(Entity(model="cube", color=rgb(62, 98, 148), position=(x, 0.46, z - 1.2), scale=(1.7, 0.16, 2.35)))
        self.add(Entity(model="cube", color=rgb(236, 230, 214), position=(x, 0.58, z - 2.35), scale=(1.15, 0.16, 0.42)))
        self.collider(x, z - 1.35, 1.0, 1.5)
        self.collider(x, z - depth * 0.5, width * 0.5, 0.2)
        self.collider(x - width * 0.5, z, 0.2, depth * 0.5)
        self.collider(x + width * 0.5, z, 0.2, depth * 0.5)
        self.collider(x - 1.85, door_z, 0.75, 0.2)
        self.collider(x + 1.85, door_z, 0.75, 0.2)
        holder = self.add(Entity(position=(x, 3.35, door_z + 0.4)))
        Text(text=title, parent=holder, billboard=True, origin=(0, 0), scale=6, color=color.white, background=True)
        self.homes[hero_id] = {
            "door": (x, door_z + 1.1),
            "stand": (x, z + 0.85),
            "bed": (x, z - 1.15),
            "lie_z": z - 0.15,
        }

    def set_night(self, night):
        if self.storm:
            return
        self.sky.color = rgb(16, 22, 48) if night else self.day_color

    def _build_town(self):
        self.house(-10, -8, wood=True)
        self.house(10, -8, wood=False)
        self.house(-16, 4, wood=True, size=4.4)
        self.house(16, 3, wood=False, size=4.4)
        self.house(-15, 16, wood=True)
        self.house(15, 17, wood=False)
        self.house(-8, 24, wood=True, size=3.8)
        self.house(8, 25, wood=False, size=3.8)
        self.house(-10, 33, wood=False, size=4.0)
        self.house(10, 34, wood=True, size=4.0)
        self.house(-7.6, 13.2, wood=True, size=3.5)
        self.house(7.6, 13.6, wood=False, size=3.5)
        self.house(-7.4, 29.2, wood=False, size=3.6)
        self.house(7.4, 29.6, wood=True, size=3.6)
        self.house(-7.5, 37.4, wood=True, size=3.4)
        self.house(7.5, 37.8, wood=False, size=3.4)

        self.add(town("stall-red", position=(-12.2, 0, 13.2), scale=2.4, rotation_y=20))
        self.blade_marker = self.add(town("blade", position=(-12.2, 1.05, 13.2), scale=0.7, rotation_y=90))
        self.collider(-12.2, 13.2, 1.5, 1.2)
        self.sign("Мастерская", -12.2, 3.6, 13.2)

        self.add(town("stall-green", position=(13.8, 0, 12.8), scale=2.5, rotation_y=-15))
        self.pack_marker = character_pack(position=(14.6, 0.85, 12.4), scale=2.3)
        self.add(town("cart", position=(16.2, 0, 11.4), scale=2.0, rotation_y=30))
        self.collider(16.2, 11.4, 1.1, 0.8)
        self.collider(13.8, 12.8, 1.6, 1.3)
        self.sign("Рынок", 13.8, 3.5, 12.8)

        self.house(-13.2, -4.8, wood=False, size=3.6)
        self.add(Entity(model="sphere", color=CRYSTAL, position=(-13.2, 4.3, -4.8), scale=0.55))
        self.sign("Лавка Эфира", -13.2, 5.2, -4.8)

        self.add(Entity(model="cube", color=rgb(90, 90, 96), position=(0, 0.08, -1.5), scale=(28, 0.08, 0.35)))
        self.add(town("poles", position=(-8.5, 0, -2.55), scale=2.1))
        self.add(town("poles", position=(8.5, 0, -2.55), scale=2.1))
        self.collider(-8.5, -2.55, 0.35, 0.35)
        self.collider(8.5, -2.55, 0.35, 0.35)
        self.tram = self.add(Entity(position=(-10, 0, -1.5)))
        town("cart-high", parent=self.tram, position=(0, 0.05, 0.15), scale=3.5, rotation_y=0)
        town("cart-high", parent=self.tram, position=(0, 0.05, -2.15), scale=3.3, rotation_y=0)
        town("lantern", parent=self.tram, position=(0.85, 0.9, 0.2), scale=0.85)
        town("lantern", parent=self.tram, position=(-0.85, 0.9, -2.1), scale=0.85)
        Entity(parent=self.tram, model="sphere", color=CRYSTAL, position=(0, 2.15, -0.9), scale=0.38)
        self.sign("Трамвай", 0, 3.0, -1.5)

        self.house(5.5, -6.5, wood=False, size=3.2)
        self.add(Entity(model="sphere", color=CRYSTAL, position=(5.5, 3.55, -6.5), scale=0.42))
        self.sign("Эфир", 5.5, 4.3, -6.5)

        self.add(town("fountain-round", position=(0, 0, 4), scale=1.5))
        self.collider(0, 4, 1.6, 1.6)
        self.sign("Мили'он", 0, 4.4, 4)
        self.lamp(-4, 1)
        self.lamp(4, 1)
        self.lamp(-4, 20)
        self.lamp(4, 20)
        self.lamp(-4, 32)
        self.lamp(4, 32)
        self.add(town("banner-green", position=(-2.4, 0, 7.2), scale=2.0))
        self.add(town("banner-red", position=(2.4, 0, 7.2), scale=2.0))
        self.collider(-2.4, 7.2, 0.28, 0.28)
        self.collider(2.4, 7.2, 0.28, 0.28)
        for x, z, kind in (
            (-6.5, 9.5, "flower_redA"),
            (6.2, 9.8, "flower_yellowB"),
            (-3.4, 11.2, "plant_bush"),
            (3.6, 11.0, "flower_purpleA"),
            (-18.5, 1.5, "plant_bushLarge"),
            (18.2, 0.8, "plant_bush"),
        ):
            self.add(nature(kind, position=(x, 0, z), scale=2.2 if "bush" in kind else 2.6))

        for x, z, kind in (
            (-20, -12, "tree_default"),
            (20, -12, "tree_oak"),
            (-22, 10, "tree_detailed"),
            (22, 12, "tree_default"),
            (-20, 28, "tree_pineDefaultA"),
            (21, 30, "tree_oak"),
            (-5.6, 11, "tree_small"),
            (5.6, 15, "tree_default"),
            (-5.5, 22, "tree_oak"),
            (5.5, 26, "tree_small"),
            (-5.6, 35, "tree_default"),
            (5.6, 39, "tree_oak"),
            (-7.5, 30, "tree_small"),
            (7.2, 31, "tree_default"),
            (-18, 38, "tree_detailed"),
            (18, 37, "tree_oak"),
            (-7, -14, "tree_small"),
            (7, -15, "tree_default"),
        ):
            self.tree(x, z, 3.4, kind)

        self.add(town("wall-arch", position=(0, 0, 42), scale=(7.2, 4.6, 3.2)))
        self.gate_block = self.add(town("fence-gate", position=(0, 0, 42), scale=(5.4, 3.2, 2.2)))
        self.collider(0, 42, 3.4, 0.6)
        self.collider(-4.2, 42, 0.9, 0.9)
        self.collider(4.2, 42, 0.9, 0.9)
        self.sign("Северные ворота", 0, 6.6, 42)
        self.collider(0, -24, 40, 1.2)

    def _build_road(self):
        kinds = ("tree_default", "tree_oak", "tree_pineDefaultA", "tree_detailed")
        for i, z in enumerate(range(50, 145, 8)):
            side = 9 if (z // 8) % 2 == 0 else -9
            self.tree(side, z, 3.3, kinds[i % 4])
            self.tree(-side * 0.7, z + 3, 2.8, kinds[(i + 1) % 4])
            if i % 3 == 0:
                self.add(nature("rock_largeA", position=(side * 0.45, 0, z + 1.5), scale=1.6))
                self.collider(side * 0.45, z + 1.5, 0.7, 0.7)
                self.add(nature("plant_bush", position=(-side * 0.4, 0, z - 1), scale=2.0))
                self.collider(-side * 0.4, z - 1, 0.45, 0.45)
        self.sign("Северный тракт", 0, 3.6, 54)
        self.add(nature("campfire_logs", position=(-3.5, 0, 88), scale=3.2))
        self.collider(-3.5, 88, 0.7, 0.7)
        self.add(nature("tent_smallOpen", position=(-5.4, 0, 89.2), scale=2.4, rotation_y=40))
        self.collider(-5.4, 89.2, 1.1, 1.1)
        self.sign("Привал", -3.5, 2.4, 88)

    def _build_mostovoy(self):
        self.add(Entity(model="plane", color=WATER, scale=(70, 1, 10), position=(0, 0.03, 150)))
        self.add(Entity(model="cube", color=rgb(118, 114, 106), position=(0, 0.12, 150), scale=(6.3, 0.22, 11.4)))
        self.add(Entity(model="cube", color=PATH, position=(0, 0.25, 150), scale=(5.3, 0.04, 11.1)))
        stone = rgb(156, 150, 140)
        for z in (147.5, 150.0, 152.5):
            piece = self.add(nature("bridge_stone", position=(0, 0.22, z), scale=4.1))
            piece.color = stone
        for z in (147.6, 150.0, 152.4):
            left = self.add(nature("bridge_side_stone", position=(-2.75, 0.22, z), scale=3.5, rotation_y=90))
            right = self.add(nature("bridge_side_stone", position=(2.75, 0.22, z), scale=3.5, rotation_y=90))
            left.color = stone
            right.color = stone
        self.add(Entity(model="cube", color=rgb(132, 128, 120), position=(-3.05, 0.72, 150), scale=(0.22, 0.7, 11.2)))
        self.add(Entity(model="cube", color=rgb(132, 128, 120), position=(3.05, 0.72, 150), scale=(0.22, 0.7, 11.2)))
        self.collider(-3.05, 150, 0.28, 5.5)
        self.collider(3.05, 150, 0.28, 5.5)
        self.sign("Мост к Миньхаусу", 0, 3.5, 144.2)

        self.house(-10, 164, wood=False)
        self.house(10, 165, wood=True)
        self.house(-9, 176, wood=True)
        self.house(9, 177, wood=False)
        self.add(town("fountain-square", position=(0, 0, 170), scale=1.3))
        self.sign("Миньхаус", 0, 4.2, 168)
        self.lamp(-4, 162)
        self.lamp(4, 162)
        for x, z in ((-18, 160), (18, 162), (-17, 180), (17, 182)):
            self.tree(x, z, 3.2, "tree_oak")

        self.collider(0, 278, 58, 1.2)
        self.collider(-58, 120, 1.2, 170)
        self.collider(58, 120, 1.2, 170)

    def _build_district(self):
        for position, scale, tile in (
            ((-36, 0.04, 16), (7.2, 1, 58), (2, 16)),
            ((36, 0.04, 16), (7.2, 1, 58), (2, 16)),
            ((0, 0.045, -8), (78, 1, 5.2), (20, 2)),
            ((0, 0.045, 40), (78, 1, 5.2), (20, 2)),
        ):
            self.surface("road.png", position, scale, tile)
        for z in (-4, 6, 16, 26, 36):
            self.house(-48, z, wood=True, size=4.0)
            self.house(-26, z, wood=False, size=3.8)
            self.house(26, z, wood=True, size=3.8)
            self.house(48, z, wood=False, size=4.0)
            self.add(town("fence", position=(-48, 0, z + 2.2), scale=1.6))
            self.add(town("fence", position=(-26, 0, z + 2.1), scale=1.6))
            self.add(town("fence", position=(26, 0, z + 2.1), scale=1.6))
            self.add(town("fence", position=(48, 0, z + 2.2), scale=1.6))
            self.tree(-45.6, z - 1.6, 2.2, "tree_small")
            self.tree(-28.4, z - 1.6, 2.2, "tree_small")
            self.tree(28.4, z - 1.6, 2.2, "tree_small")
            self.tree(45.6, z - 1.6, 2.2, "tree_small")
        for z in (-2, 10, 22, 34):
            self.lamp(-39.3, z)
            self.lamp(39.3, z)
        self.add(town("stall", position=(-32.7, 0, 16), scale=2.1, rotation_y=90))
        self.add(town("stall-bench", position=(32.7, 0, 16), scale=1.5, rotation_y=-90))
        self.add(town("fountain-round", position=(-32.8, 0, 28), scale=1.1))
        self.collider(-32.7, 16, 1.3, 1.1)
        self.collider(32.7, 16, 0.8, 0.6)
        self.collider(-32.8, 28, 1.2, 1.2)
        self.sign("Жилой квартал", -36, 3.4, 16)
        self.sign("Восточная улица", 36, 3.4, 16)

    def castle_block(self, position, scale, shade=None, textured=True):
        entity = self.add(Entity(model="cube", color=shade or color.white, position=position, scale=scale))
        if textured:
            entity.texture = f"{TEX}/castle_stone.png"
            entity.texture_scale = (max(1, scale[0] / 3), max(1, scale[1] / 3))
        return entity

    def castle_tower(self, x, z, radius, height, roof=9.5):
        black = rgb(8, 8, 10)
        dark = rgb(18, 14, 22)
        tower = self.add(Entity(model=Cylinder(resolution=14), texture=f"{TEX}/castle_stone.png", color=color.white, position=(x, 0, z), scale=(radius * 2, height, radius * 2)))
        tower.texture_scale = (4, max(2, height / 4))
        band = self.add(Entity(model=Cylinder(resolution=14), texture=f"{TEX}/castle_stone.png", color=rgb(180, 176, 186), position=(x, height - 1.1, z), scale=(radius * 2.25, 1.3, radius * 2.25)))
        band.texture_scale = (4, 1)
        roof_piece = self.add(Entity(model=Cone(resolution=12), texture=f"{TEX}/slate.png", color=rgb(190, 186, 198), position=(x, height, z), scale=(radius * 2.5, roof, radius * 2.5)))
        roof_piece.texture_scale = (3, 3)
        for index in range(8):
            angle = index * math.tau / 8
            mx = x + math.cos(angle) * (radius + 0.15)
            mz = z + math.sin(angle) * (radius + 0.15)
            self.castle_block((mx, height + 0.55, mz), (1.15, 1.5, 1.15), dark)
        self.castle_block((x, height * 0.62, z - radius - 0.08), (0.38, 1.8, 0.16), rgb(92, 28, 120), textured=False)
        self.collider(x, z, radius + 0.4, radius + 0.4)

    def castle_merlons(self, start, end, y, z=None, x=None, along="x"):
        step = 2.3
        cursor = start
        while cursor <= end:
            if along == "x":
                self.castle_block((cursor, y, z), (1.35, 1.7, 2.5), rgb(14, 12, 16))
            else:
                self.castle_block((x, y, cursor), (2.5, 1.7, 1.35), rgb(14, 12, 16))
            cursor += step

    def _build_castle(self):
        black = rgb(8, 8, 10)
        dark = rgb(16, 14, 18)
        stone = rgb(22, 18, 26)
        glow = rgb(118, 36, 156)
        ground = self.surface("castle_stone.png", (0, 0.01, 248), (78, 1, 70), (16, 14), color_tint=rgb(70, 66, 76))
        path = self.surface("road.png", (0, 0.05, 200), (8.5, 1, 42), (2, 10), color_tint=rgb(90, 82, 74))

        self.castle_block((-14.2, 5.1, 222), (18.4, 10.2, 2.6), black)
        self.castle_block((14.2, 5.1, 222), (18.4, 10.2, 2.6), black)
        self.castle_block((0, 5.1, 274), (46, 10.2, 2.6), black)
        self.castle_block((-23, 5.1, 248), (2.6, 10.2, 52), black)
        self.castle_block((23, 5.1, 248), (2.6, 10.2, 52), black)
        self.castle_merlons(-22.4, -5.6, 11.05, z=222)
        self.castle_merlons(5.6, 22.4, 11.05, z=222)
        self.castle_merlons(-22.4, 22.4, 11.05, z=274)
        self.castle_merlons(224.5, 271.5, 11.05, x=-23, along="z")
        self.castle_merlons(224.5, 271.5, 11.05, x=23, along="z")

        self.castle_tower(-20, 226, 4.4, 28, 11)
        self.castle_tower(20, 226, 4.4, 28, 11)
        self.castle_tower(-20, 270, 4.4, 30, 12)
        self.castle_tower(20, 270, 4.4, 30, 12)
        self.castle_tower(-6.4, 221.2, 3.3, 18, 8)
        self.castle_tower(6.4, 221.2, 3.3, 18, 8)

        self.castle_block((0, 8.6, 221.4), (8.2, 3.2, 2.8), stone)
        self.castle_block((0, 5.4, 220.6), (5.6, 9.2, 0.7), rgb(4, 4, 6))
        for x in (-2.1, -1.05, 0, 1.05, 2.1):
            self.castle_block((x, 5.2, 220.15), (0.16, 8.4, 0.16), rgb(48, 44, 54), textured=False)
        self.castle_block((0, 10.4, 220.2), (6.4, 0.35, 0.28), rgb(48, 44, 54), textured=False)
        self.castle_block((0, 0.12, 216.2), (8.4, 0.24, 4.2), rgb(26, 22, 28))

        self.castle_block((0, 12, 250), (24, 24, 20), dark)
        self.castle_block((0, 27.5, 250), (18, 9, 15), black)
        self.castle_block((0, 34.2, 250), (12, 5.5, 11), stone)
        spire = self.add(Entity(model=Cone(resolution=12), texture=f"{TEX}/slate.png", color=rgb(190, 186, 198), position=(0, 36.8, 250), scale=(8.5, 16, 8.5)))
        spire.texture_scale = (3, 4)
        self.castle_tower(-8.5, 242, 2.6, 34, 9)
        self.castle_tower(8.5, 242, 2.6, 34, 9)
        self.castle_tower(-8.5, 258, 2.6, 34, 9)
        self.castle_tower(8.5, 258, 2.6, 34, 9)
        for x, y in ((-6, 10), (0, 10), (6, 10), (-6, 16), (0, 16), (6, 16), (-4, 22), (4, 22), (0, 28)):
            self.castle_block((x, y, 239.85), (0.7, 2.2, 0.18), glow, textured=False)
        for z in (246, 252, 258):
            self.castle_block((-12.15, 14, z), (0.18, 2.4, 0.7), glow, textured=False)
            self.castle_block((12.15, 14, z), (0.18, 2.4, 0.7), glow, textured=False)

        for x, z, yaw in ((-16, 220.4, 0), (16, 220.4, 0), (-23.6, 236, 90), (23.6, 236, -90), (-23.6, 258, 90), (23.6, 258, -90)):
            banner = self.add(town("banner-red", position=(x, 7.4, z), scale=3.2, rotation_y=yaw))
            banner.color = rgb(28, 8, 18)
        for x in (-10, 10):
            pillar = self.add(town("pillar-stone", position=(x, 0, 214), scale=2.6))
            pillar.color = rgb(24, 20, 28)
            self.collider(x, 214, 0.55, 0.55)
            flame = self.add(Entity(model="sphere", color=rgb(150, 40, 190), position=(x, 4.3, 214), scale=0.55, unlit=True))
            flame.unlit = True
        for x, z in ((-14, 206), (14, 208), (-18, 198), (17, 200), (-11, 192), (12, 194)):
            tree = self.add(town("tree-high-crooked", position=(x, 0, z), scale=3.6, rotation_y=(x * 13 + z) % 360))
            tree.color = rgb(18, 16, 20)
            self.collider(x, z, 0.7, 0.7)
        for x, z in ((-8, 204), (9, 202), (-16, 212), (15, 211)):
            rock = self.add(nature("rock_largeA", position=(x, 0, z), scale=2.2, rotation_y=x * 8))
            rock.color = rgb(32, 28, 34)
            self.collider(x, z, 0.8, 0.8)

        self.collider(0, 222, 23, 1.6)
        self.collider(0, 274, 23, 1.6)
        self.collider(-23, 248, 1.6, 26)
        self.collider(23, 248, 1.6, 26)
        self.collider(0, 250, 12, 11)

        self.castle_block((-4.6, 2.6, 188), (1.1, 5.2, 1.1), black)
        self.castle_block((4.6, 2.6, 188), (1.1, 5.2, 1.1), black)
        self.castle_block((0, 5.5, 188), (10.4, 0.7, 1.2), black)
        self.castle_block((0, 6.5, 188), (2.2, 1.4, 1.2), dark)
        left_banner = self.add(town("banner-red", position=(-4.6, 3.4, 187.3), scale=2.2))
        right_banner = self.add(town("banner-red", position=(4.6, 3.4, 187.3), scale=2.2))
        left_banner.color = rgb(24, 6, 14)
        right_banner.color = rgb(24, 6, 14)
        self.sign("Порог замка", 0, 8.6, 188, scale=7)
        self.sign("Чёрный замок", 0, 13.8, 219.2, scale=8)
        PointLight(position=(0, 8, 216), color=rgb(120, 40, 160))
        for scale, alpha in ((42, 48), (56, 32), (72, 20)):
            shell = self.add(Entity(
                model="sphere",
                color=color.rgba(28, 8, 42, alpha),
                position=(0, 18, 248),
                scale=(scale, scale * 0.78, scale),
                unlit=True,
            ))
            self.aura.append(shell)
        for index, (x_off, z_off, y, scale) in enumerate((
            (-36, -28, 27, 18), (-8, -18, 31, 24), (22, -34, 26, 16),
            (-24, 8, 33, 22), (16, 18, 30, 20), (-4, 36, 36, 28),
            (-42, 22, 25, 15), (34, 4, 34, 19), (8, -6, 29, 17),
            (-16, 48, 32, 21), (28, 42, 28, 16), (-30, -8, 35, 18),
        )):
            cloud = self.add(Entity(
                model="sphere",
                color=rgb(28, 30, 36),
                position=(x_off, y, 200 + z_off),
                scale=(scale, scale * 0.38, scale * 0.7),
                unlit=True,
            ))
            cloud.enabled = False
            cloud.x_off = x_off
            cloud.z_off = z_off
            cloud.speed = 11.5 + (index % 5) * 1.6
            cloud.color = rgb(22, 24, 30)
            cloud.unlit = True
            self.clouds.append(cloud)
        for index in range(46):
            drop = self.add(Entity(model="cube", color=rgb(170, 190, 210), scale=(0.035, 0.8, 0.035), unlit=True))
            drop.enabled = False
            self.rain.append(drop)
        self.bolt = self.add(Entity(model="cube", color=rgb(230, 236, 255), position=(0, 24, 236), scale=(0.22, 30, 0.22), unlit=True))
        self.bolt.enabled = False

    def set_storm(self, active):
        self.storm = active
        if active:
            self.storm_blend = 0.0
            for index, cloud in enumerate(self.clouds):
                cloud.enabled = True
                cloud.x = self.storm_focus[0] - 52 - (index % 6) * 8
                cloud.z = self.storm_focus[1] + cloud.z_off
        else:
            self.storm_blend = 0.0
            self.sky.color = self.day_color
            for cloud in self.clouds:
                cloud.enabled = False
        for drop in self.rain:
            drop.enabled = active
            if active:
                drop.position = (
                    self.storm_focus[0] + (hash(id(drop)) % 36) - 18,
                    8 + (hash(id(drop)) % 16),
                    self.storm_focus[1] + (hash(id(drop)) % 40) - 16,
                )
        if not active and self.bolt:
            self.bolt.enabled = False
            self.flash = 0

    def strike(self):
        if not self.storm:
            return
        self.flash = 0.28
        self.bolt.enabled = True
        self.bolt.x = self.storm_focus[0] - 8 + (time.time() * 17) % 16
        self.bolt.z = self.storm_focus[1] + 28 + (time.time() * 9) % 18
        self.sky.color = rgb(210, 220, 255)

    def refresh_pickups(self, items):
        if "ash_blade" in items:
            if self.blade_marker:
                destroy(self.blade_marker)
                self.blade_marker = None
        elif self.blade_marker is None:
            self.blade_marker = self.add(town("blade", position=(-12.2, 1.05, 13.2), scale=0.7, rotation_y=90))
        if "travel_pack" in items:
            if getattr(self, "pack_marker", None):
                destroy(self.pack_marker)
                self.pack_marker = None
        elif getattr(self, "pack_marker", None) is None:
            self.pack_marker = character_pack(position=(14.6, 0.85, 12.4), scale=2.3)

    def open_gate(self):
        if self.gate_block is None:
            return
        self.colliders = [box for box in self.colliders if not (abs(box[0]) < 0.1 and abs(box[1] - 42) < 0.1)]
        destroy(self.gate_block)
        self.gate_block = None

    def close_gate(self):
        if self.gate_block is not None:
            return
        self.gate_block = self.add(town("fence-gate", position=(0, 0, 42), scale=(5.4, 3.2, 2.2)))
        if not any(abs(box[0]) < 0.1 and abs(box[1] - 42) < 0.1 for box in self.colliders):
            self.collider(0, 42, 3.4, 0.6)

    def ground_y(self, x, z):
        if 144.3 < z < 155.7 and abs(x) < 2.7:
            return 0.27
        return 0.0

    def blocked(self, x, z, radius=0.55):
        if x < -56 or x > 56 or z < -32 or z > 276:
            return True
        if 145.2 < z < 154.8 and abs(x) > 2.35:
            return True
        if self.tram and abs(z - self.tram.z) < 1.5 + radius and abs(x - self.tram.x) < 1.5 + radius:
            return True
        for cx, cz, hw, hd in self.colliders:
            if abs(x - cx) < hw + radius and abs(z - cz) < hd + radius:
                return True
        for dx, dz, other in self.dynamic:
            reach = radius + other
            if (x - dx) * (x - dx) + (z - dz) * (z - dz) < reach * reach:
                return True
        return False

    def near_building(self, x, z, pad=0.9):
        for cx, cz, hw, hd in self.colliders:
            if hw > 8 or hd > 8 or hw < 0.7 or hd < 0.7:
                continue
            if abs(x - cx) < hw + pad and abs(z - cz) < hd + pad:
                return True
        return False

    def update(self, dt, focus=None):
        if focus is not None:
            self.storm_focus = (focus.x, focus.z)
        if self.tram and self.tram_route:
            if self.tram_wait > 0:
                self.tram_wait -= dt
            else:
                target = self.tram_route[self.tram_index][0]
                dx = target[0] - self.tram.x
                dz = target[1] - self.tram.z
                dist = math.hypot(dx, dz)
                if dist < 0.12:
                    stop = self.tram_route[self.tram_index]
                    self.tram_wait = stop[2]
                    self.tram_index = (self.tram_index + 1) % len(self.tram_route)
                else:
                    step = min(dist, dt * 5.2)
                    self.tram.x += dx / dist * step
                    self.tram.z += dz / dist * step
                    self.tram.rotation_y = math.degrees(math.atan2(dx, dz))
        pulse = 1.0 + 0.06 * math.sin(time.time() * 1.7)
        for index, shell in enumerate(self.aura):
            base = (42, 56, 72)[index]
            shell.scale = (base * pulse, base * 0.78 * pulse, base * pulse)
        if self.flash > 0:
            self.flash -= dt
            if self.flash <= 0:
                self.bolt.enabled = False
                if self.storm:
                    self.sky.color = rgb(18, 20, 28)
        if self.storm:
            self.storm_blend = min(1.0, self.storm_blend + dt * 0.55)
            if self.flash <= 0:
                shade = 18 + int((1.0 - self.storm_blend) * 90)
                self.sky.color = rgb(shade, shade + 2, shade + 10)
            focus_x, focus_z = self.storm_focus
            for cloud in self.clouds:
                cloud.x += cloud.speed * dt
                if cloud.x > focus_x + 62:
                    cloud.x = focus_x - 62
                cloud.z = focus_z + cloud.z_off
            for index, drop in enumerate(self.rain):
                drop.y -= dt * 18
                if drop.y < 0.2:
                    drop.y = 16
                    drop.x = focus_x + (index % 17) - 8
                    drop.z = focus_z + (index * 7) % 36 - 12
