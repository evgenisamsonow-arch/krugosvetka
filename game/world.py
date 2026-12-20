# -*- coding: utf-8 -*-
from __future__ import annotations

import json
import math
from pathlib import Path

from ursina import Entity, Sky, DirectionalLight, AmbientLight, color, destroy, rgb, time

from game.models import character, load_scene_model

ROOT = Path(__file__).resolve().parent.parent
ETERIA = ROOT / "assets" / "eteria"


def character_pack(position, scale=2.3):
    return character("item-luggage-upright", position=position, scale=scale)


class World:
    def __init__(self):
        self.colliders = []
        self.entities = []
        self.dynamic = []
        self.gate_block = None
        self.tram = None
        self.blade_marker = None
        self.pack_marker = None
        self.aura = []
        self.clouds = []
        self.rain = []
        self.bolt = None
        self.storm = False
        self.storm_blend = 0.0
        self.storm_focus = (0.0, 410.0)
        self.flash = 0.0
        self.tram_route = []
        self.tram_index = 0
        self.tram_wait = 0.0
        self.grom_gate = None
        self.grom_gate_block = (0, 632, 4.5, 0.55)
        self.charm_shards = []
        self.heights = json.loads((ETERIA / "heights.json").read_text(encoding="utf-8"))
        self.homes = {
            "reiman": {"door": (0.0, -19.4), "stand": (0.0, -21.2), "bed": (0.0, -22.4), "lie_z": -21.6},
            "hura": {"door": (-10.0, -5.6), "stand": (-10.0, -7.2), "bed": (-10.0, -8.6), "lie_z": -7.8},
            "adrian": {"door": (10.0, -5.6), "stand": (10.0, -7.2), "bed": (10.0, -8.6), "lie_z": -7.8},
        }
        self._build_lights()
        self._load_map()
        self._build_weather()
        self.close_gate()
        self.close_forest_path()
        self.hide_charm_shards()

    def add(self, entity):
        self.entities.append(entity)
        return entity

    def collider(self, x, z, hw, hd):
        self.colliders.append((x, z, hw, hd))

    def _build_lights(self):
        self.sky = Sky(color=rgb(142, 186, 214))
        self.day_color = rgb(142, 186, 214)
        DirectionalLight(shadows=False, rotation=(45, -30, 0))
        AmbientLight(color=rgb(190, 190, 180))

    def _load_map(self):
        self.map_root = self.add(Entity(model=load_scene_model(ETERIA / "map.glb")))
        for box in json.loads((ETERIA / "colliders.json").read_text(encoding="utf-8")):
            self.collider(box[0], box[1], box[2], box[3])
        for i, (x, z) in enumerate(((-1.2, 611.2), (0.4, 610.4), (1.3, 611.6), (-0.3, 612.2))):
            shard = self.add(Entity(model="cube", color=rgb(210, 220, 230), position=(x, 0.46, z), scale=(0.28, 0.08, 0.16), rotation_y=i * 25))
            shard.enabled = False
            self.charm_shards.append(shard)

    def _build_weather(self):
        for scale in (42, 56, 72):
            shell = self.add(Entity(
                model="sphere",
                color=rgb(18, 16, 22),
                position=(0, 22, 418),
                scale=(scale, scale * 0.78, scale),
                unlit=True,
            ))
            shell.enabled = False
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
                position=(x_off, y, 410 + z_off),
                scale=(scale, scale * 0.38, scale * 0.7),
                unlit=True,
            ))
            cloud.enabled = False
            cloud.x_off = x_off
            cloud.z_off = z_off
            cloud.speed = 11.5 + (index % 5) * 1.6
            self.clouds.append(cloud)
        for _index in range(46):
            drop = self.add(Entity(model="cube", color=rgb(170, 190, 210), scale=(0.035, 0.8, 0.035), unlit=True))
            drop.enabled = False
            self.rain.append(drop)
        self.bolt = self.add(Entity(model="cube", color=rgb(230, 236, 255), position=(0, 28, 430), scale=(0.22, 30, 0.22), unlit=True))
        self.bolt.enabled = False

    def refresh_pickups(self, items):
        if "ash_blade" in items:
            if self.blade_marker:
                destroy(self.blade_marker)
                self.blade_marker = None
        elif self.blade_marker is None:
            self.blade_marker = self.add(Entity(model="cube", color=rgb(180, 180, 190), position=(-2.8, 1.05, -16.4), scale=(0.08, 0.08, 0.7)))
        if "travel_pack" in items:
            if self.pack_marker:
                destroy(self.pack_marker)
                self.pack_marker = None
        elif self.pack_marker is None:
            self.pack_marker = character_pack(position=(1.2, 0.85, -16.6), scale=1.6)

    def open_gate(self):
        if self.gate_block is None:
            return
        self.colliders = [box for box in self.colliders if not (abs(box[0]) < 0.1 and abs(box[1] - 42) < 0.8)]
        destroy(self.gate_block)
        self.gate_block = None

    def close_gate(self):
        if self.gate_block is not None:
            return
        self.gate_block = self.add(Entity(model=load_scene_model(ETERIA / "gate.glb")))
        if not any(abs(box[0]) < 0.1 and abs(box[1] - 42) < 0.8 for box in self.colliders):
            self.collider(0, 42, 3.2, 0.55)

    def open_forest_path(self):
        if self.grom_gate is None:
            return
        destroy(self.grom_gate)
        self.grom_gate = None
        self.colliders = [box for box in self.colliders if box != self.grom_gate_block]

    def close_forest_path(self):
        if self.grom_gate is not None:
            return
        gate_path = ETERIA / "grom_gate.glb"
        if gate_path.exists():
            self.grom_gate = self.add(Entity(model=load_scene_model(gate_path)))
        else:
            self.grom_gate = self.add(Entity(model="cube", texture=str(ETERIA / "04.png"), color=rgb(90, 92, 96), position=(0, 1.7, 632), scale=(8.6, 3.4, 0.7)))
        if self.grom_gate_block not in self.colliders:
            self.colliders.append(self.grom_gate_block)

    def show_charm_shards(self):
        for shard in self.charm_shards:
            shard.enabled = True

    def hide_charm_shards(self):
        for shard in self.charm_shards:
            shard.enabled = False

    def ground_y(self, x, z):
        if 648 < z < 690 and abs(x) < 3.2:
            return 0.78
        if z >= 500:
            return 0.28
        data = self.heights
        step = data["step"]
        fx = (x - data["x0"]) / step
        fz = (z - data["y0"]) / step
        ix = int(math.floor(fx))
        iz = int(math.floor(fz))
        if ix < 0 or iz < 0 or ix >= data["w"] - 1 or iz >= data["h"] - 1:
            return 0.0
        tx = fx - ix
        tz = fz - iz
        z00 = data["z"][iz][ix]
        z10 = data["z"][iz][ix + 1]
        z01 = data["z"][iz + 1][ix]
        z11 = data["z"][iz + 1][ix + 1]
        a = z00 * (1 - tx) + z10 * tx
        b = z01 * (1 - tx) + z11 * tx
        return a * (1 - tz) + b * tz

    def blocked(self, x, z, radius=0.55):
        if x < -150 or x > 150 or z < -34 or z > 735:
            return True
        if 304 < z < 336 and abs(x) > 3.1:
            return True
        if 648 < z < 690 and abs(x) > 3.15:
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

    def set_night(self, night):
        if self.storm:
            return
        self.sky.color = rgb(16, 22, 48) if night else self.day_color

    def set_storm(self, active):
        self.storm = active
        if active:
            self.storm_blend = 0.0
            for shell in self.aura:
                shell.enabled = True
            for index, cloud in enumerate(self.clouds):
                cloud.enabled = True
                cloud.x = self.storm_focus[0] - 52 - (index % 6) * 8
                cloud.z = self.storm_focus[1] + cloud.z_off
        else:
            self.storm_blend = 0.0
            self.sky.color = self.day_color
            for shell in self.aura:
                shell.enabled = False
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

    def strike(self):
        if not self.storm:
            return
        self.flash = 0.28
        self.bolt.enabled = True
        self.bolt.x = self.storm_focus[0] - 8 + (time.time() * 17) % 16
        self.bolt.z = self.storm_focus[1] + 18 + (time.time() * 9) % 18
        self.sky.color = rgb(210, 220, 255)

    def update(self, dt, focus=None):
        if focus is not None:
            self.storm_focus = (focus.x, focus.z)
        pulse = 1.0 + 0.06 * math.sin(time.time() * 1.7)
        for index, shell in enumerate(self.aura):
            if not shell.enabled:
                continue
            base = (42, 56, 72)[index]
            shell.scale = (base * pulse, base * 0.78 * pulse, base * pulse)
            shell.position = (self.storm_focus[0], 22, self.storm_focus[1] + 8)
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
