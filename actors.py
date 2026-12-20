# -*- coding: utf-8 -*-
from __future__ import annotations

import math

from ursina import Entity, Text, Vec3, color, destroy, rgb, distance_xz

from game.models import character, character_rig, pet

SKIN = rgb(232, 196, 160)

LOOKS = {
    "reiman": "character-male-a",
    "hura": "character-male-c",
    "adrian": "character-male-e",
    "marta": "character-female-e",
    "merchant": "character-male-d",
    "mage": "character-female-b",
    "guard": "character-soldier",
    "warden": "character-male-f",
    "road_bandit": "character-raider",
}

HAND = (0.01, -0.30, 0.03)
HOLD = (178, 8, 12)

GEAR = {
    "hura": ("weapon-sword", HAND, HOLD, 2.3),
    "guard": ("weapon-spear", HAND, HOLD, 2.2),
    "road_bandit": ("weapon-sword", HAND, HOLD, 2.35),
}


def name_tag(root, text, y=2.15):
    return Text(text=text, parent=root, y=y, billboard=True, origin=(0, 0), scale=6, background=True, color=color.white)


def attach_look(root, look, scale=2.7, gear_id=None):
    rig = character_rig(look, parent=root, scale=scale)
    gear = GEAR.get(gear_id)
    if gear:
        name, pos, rot, gear_scale = gear
        arm = rig.parts.get("arm_r") or rig.root
        item = character(name, parent=arm, position=pos, scale=gear_scale / scale)
        item.rotation = rot
        rig.held = item
    return rig


class Player:
    def __init__(self, hero):
        self.root = Entity(position=(0, 0, -14.45))
        self.root.rotation_y = 180
        self.body = attach_look(self.root, LOOKS["reiman"], 2.75)
        self.sword = None
        self.backpack = None
        self.crystal = None
        self.pass_badge = None
        self.tag = name_tag(self.root, hero["name"], 2.2)
        self.speed = 6.4
        self.facing = 180
        self.attack_timer = 0
        self.magic_timer = 0
        self.moving = False
        self.talking = False
        self.gear_key = None

    @property
    def position(self):
        return self.root.position

    def try_move(self, dx, dz, world):
        nx = self.root.x + dx
        nz = self.root.z + dz
        moved = False
        if not world.blocked(nx, self.root.z):
            self.root.x = nx
            moved = True
        if not world.blocked(self.root.x, nz):
            self.root.z = nz
            moved = True
        self.root.y = world.ground_y(self.root.x, self.root.z)
        self.moving = bool(moved and (dx or dz))
        if self.moving:
            self.facing = math.degrees(math.atan2(dx, dz))
            self.root.rotation_y = self.facing

    def update_anim(self, dt, scared=False):
        self.body.update(
            dt,
            self.moving,
            attacking=self.attack_timer > 0.28,
            talking=getattr(self, "talking", False),
            scared=scared,
        )
        if not self.moving and not scared:
            self.body.root.rotation_x = 0

    def play_attack(self):
        self.body.attack = 0.28

    def refresh_gear(self, items):
        key = tuple(items)
        if key == self.gear_key:
            return
        self.gear_key = key
        if self.sword:
            destroy(self.sword)
            self.sword = None
        if self.backpack:
            destroy(self.backpack)
            self.backpack = None
        if self.crystal:
            destroy(self.crystal)
            self.crystal = None
        if self.pass_badge:
            destroy(self.pass_badge)
            self.pass_badge = None
        if "ash_blade" in items:
            arm = self.body.parts.get("arm_r") or self.body.root
            self.sword = character("weapon-sword", parent=arm, position=HAND, scale=0.92)
            self.sword.rotation = HOLD
        if "travel_pack" in items:
            self.backpack = character("item-luggage-upright", parent=self.body.root, position=(0, 0.16, -0.22), scale=0.82)
            self.backpack.rotation = (0, 90, 0)
        if "ether_crystal" in items:
            self.crystal = Entity(parent=self.body.root, model="sphere", color=rgb(90, 210, 240), position=(0.16, 0.28, 0.02), scale=0.07)
        if "bridge_pass" in items:
            self.pass_badge = Entity(parent=self.body.root, model="cube", color=rgb(214, 186, 92), position=(-0.14, 0.30, 0.08), scale=(0.08, 0.11, 0.02))


class Follower:
    def __init__(self, info):
        self.info = info
        self.root = Entity(position=(info["offset"][0], 0, -8 + info["offset"][2]))
        self.body = attach_look(self.root, LOOKS[info["id"]], 2.6, info["id"])
        self.tag = name_tag(self.root, info["name"], 2.1)
        self.offset = Vec3(*info["offset"])
        self.help_timer = 1.0
        self.active = False
        self.root.enabled = False
        self.last_pos = Vec3(self.root.position)

    def start_follow(self):
        self.active = True
        self.root.enabled = True

    def stop_follow(self):
        self.active = False
        self.root.enabled = False
        self.root.position = (self.info["offset"][0], 0, -8 + self.info["offset"][2])
        self.last_pos = Vec3(self.root.position)

    def update(self, player, dt):
        if not self.active:
            return
        back = player.root.back * abs(self.offset.z)
        side = player.root.right * self.offset.x
        target = player.root.position + back + side
        self.root.position = lerp_vec(self.root.position, target, min(1, dt * 3.4))
        moved = distance_xz(self.root.position, self.last_pos) > 0.01
        self.last_pos = Vec3(self.root.position)
        self.body.update(dt, moved)
        self.root.look_at_2d(player.root.position, "y")


class Walker:
    def __init__(self, look, name, path, scale=2.45):
        self.path = path
        self.index = 1 % len(path)
        self.root = Entity(position=(path[0][0], 0, path[0][1]))
        self.body = attach_look(self.root, look, scale)
        self.tag = name_tag(self.root, name, 2.05)
        self.speed = 2.15

    def update(self, dt):
        target = self.path[self.index]
        dx = target[0] - self.root.x
        dz = target[1] - self.root.z
        dist = math.hypot(dx, dz)
        if dist < 0.18:
            self.index = (self.index + 1) % len(self.path)
            self.body.update(dt, False)
            return
        step = min(dist, self.speed * dt)
        self.root.x += dx / dist * step
        self.root.z += dz / dist * step
        self.root.rotation_y = math.degrees(math.atan2(dx, dz))
        self.body.update(dt, True)


class Npc:
    def __init__(self, info):
        self.info = info
        self.id = info["id"]
        self.name = info["name"]
        self.root = Entity(position=(info["x"], 0, info["z"]))
        look = LOOKS.get(info["id"], "character-male-b")
        self.body = attach_look(self.root, look, 2.65, info["id"])
        self.tag = name_tag(self.root, info["name"], 2.15)
        self.party = info.get("party", False)

    def hide(self):
        self.root.enabled = False

    def show(self):
        self.root.enabled = True
        self.root.position = (self.info["x"], 0, self.info["z"])


class Enemy:
    def __init__(self, kind, spec, x, z):
        self.kind = kind
        self.spec = spec
        self.name = spec["name"]
        self.hp = spec["hp"]
        self.max_hp = spec["hp"]
        self.alive = True
        scale = spec["scale"]
        self.root = Entity(position=(x, 0, z))
        if kind == "crystal_slime":
            body = rgb(*spec["color"])
            Entity(parent=self.root, model="sphere", color=body, scale=(1.55 * scale, 1.05 * scale, 1.55 * scale), y=0.55 * scale)
            Entity(parent=self.root, model="sphere", color=body.tint(0.18), scale=(1.12 * scale, 0.78 * scale, 1.12 * scale), y=0.86 * scale)
            Entity(parent=self.root, model="sphere", color=rgb(190, 245, 255), scale=0.42 * scale, y=1.08 * scale)
            Entity(parent=self.root, model="sphere", color=rgb(30, 70, 95), scale=0.14 * scale, position=(-0.24 * scale, 0.82 * scale, 0.58 * scale))
            Entity(parent=self.root, model="sphere", color=rgb(30, 70, 95), scale=0.14 * scale, position=(0.24 * scale, 0.82 * scale, 0.58 * scale))
            Entity(parent=self.root, model="sphere", color=rgb(220, 250, 255), scale=0.05 * scale, position=(-0.20 * scale, 0.86 * scale, 0.64 * scale))
            Entity(parent=self.root, model="sphere", color=rgb(220, 250, 255), scale=0.05 * scale, position=(0.28 * scale, 0.86 * scale, 0.64 * scale))
        elif kind == "road_bandit":
            self.body = attach_look(self.root, LOOKS["road_bandit"], 2.7 * scale, "road_bandit")
        else:
            pet("animal-hog", parent=self.root, scale=1.15 * scale, rotation_y=180)
        name_tag(self.root, spec["name"], 2.25 * scale)
        self.attack_timer = 0.6
        self.hit_flash = 0

    def update(self, player, state, dt, world):
        if not self.alive:
            return None
        to_player = player.root.position - self.root.position
        dist = distance_xz(self.root.position, player.root.position)
        if dist < 16 and state.quest_id in ("road_fight", "reach_minhaus", "chapter_done"):
            if dist > 1.8:
                step = Vec3(to_player.x, 0, to_player.z).normalized() * self.spec["speed"] * dt
                nx = self.root.x + step.x
                nz = self.root.z + step.z
                if not world.blocked(nx, nz, 0.5):
                    self.root.x = nx
                    self.root.z = nz
                self.root.look_at_2d(player.root.position, "y")
            if hasattr(self, "body"):
                self.body.update(dt, dist > 1.8)
            self.attack_timer -= dt
            if dist <= 2.0 and self.attack_timer <= 0:
                self.attack_timer = 1.15
                return self.spec["damage"]
        if self.hit_flash > 0:
            self.hit_flash -= dt
        return None

    def take_damage(self, amount):
        if not self.alive:
            return False
        self.hp -= amount
        self.hit_flash = 0.12
        self.root.blink(color.white, duration=0.08)
        if self.hp <= 0:
            self.alive = False
            destroy(self.root)
            return True
        return False


def lerp_vec(a, b, t):
    return a + (b - a) * t


def nearest_npc(player, npcs, extra_points, radius=2.6):
    best = None
    best_dist = radius
    for npc in npcs:
        if not npc.root.enabled:
            continue
        dist = distance_xz(player.root.position, npc.root.position)
        if dist < best_dist:
            best = npc
            best_dist = dist
    for point in extra_points:
        dist = distance_xz(player.root.position, point["position"])
        if dist < best_dist:
            best = point
            best_dist = dist
    return best
