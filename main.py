# -*- coding: utf-8 -*-
from __future__ import annotations

import math
import sys
from pathlib import Path

from ursina import (
    Ursina,
    Entity,
    Text,
    Vec3,
    camera,
    mouse,
    window,
    held_keys,
    time,
    application,
    color,
    rgb,
    clamp,
    destroy,
    distance_xz,
)
from ursina import Text as UrsinaText

ROOT = Path(__file__).resolve().parent
if str(ROOT) not in sys.path:
    sys.path.insert(0, str(ROOT))

from game.data import load_all
from game.state import GameState
from game.world import World
from game.actors import Player, Follower, Npc, Enemy, Walker, nearest_npc
from game.combat import Combat
from game.dialogue import choose_dialogue, apply_dialogue, dialogue_speaker
from game.menu import MainMenu
from game.saves import load_settings, read_slot, save_settings, stamp, write_slot
from game.ui import GameUI

UrsinaText.default_font = "OpenSans-Regular.ttf"


class Game:
    def __init__(self):
        self.data = load_all()
        self.state = GameState(self.data)
        self.world = World()
        self.player = Player(self.data["heroes"]["player"])
        self.player.refresh_gear(self.state.items)
        self.world.refresh_pickups(self.state.items)
        self.followers = [Follower(info) for info in self.data["heroes"]["party"]]
        self.npcs = [Npc(info) for info in self.data["npcs"]]
        for npc in self.npcs:
            if npc.party:
                npc.root.look_at_2d(Vec3(0, 0, -16.85), "y")
        self.walkers = self.make_walkers()
        self.enemies = []
        for spawn in self.data["enemies"]["spawns"]:
            spec = self.data["enemies"]["types"][spawn["type"]]
            self.enemies.append(Enemy(spawn["type"], spec, spawn["x"], spawn["z"]))
        self.combat = Combat()
        self.ui = GameUI(self.state)
        self.settings = load_settings()
        self.menu = MainMenu(self)
        self.cam_yaw = 0
        self.pitch = 16
        self.cam_dist = 8.2
        self.look_sens_x = 102
        self.look_sens_y = 78
        self.dialogue = None
        self.dialogue_index = 0
        self.blade_point = {"id": "blade", "name": "Верстак", "position": Vec3(-2.8, 0, -16.4)}
        self.safe_point = Vec3(0, 0, -14.45)
        self.cutscene = False
        self.sleep_scene = None
        self.castle_scene = None
        self.castle_seen = False
        self.choice_open = False
        self.crow_seen = False
        self.grom = self.npc_by_id("grom")
        if self.grom:
            self.grom.hide()
            self.grom.root.scale = 1.35
        self.menu_time = 0
        mouse.locked = False
        self.look_grace = 0.7
        camera.fov = 70
        self.apply_settings(self.settings)
        self.enter_menu()

    def make_walkers(self):
        west = [(-26, -2), (-26, 12), (-26, 28), (-26, 36), (-26, 18), (-26, 4)]
        east = [(26, 36), (26, 20), (26, 6), (26, -2), (26, 14), (26, 28)]
        square = [(-8, 2), (8, 2), (8, 12), (-8, 12)]
        north = [(-6, 24), (6, 24), (6, 36), (-6, 36)]
        specs = (
            ("character-female-a", "Жительница запада", west, 2.45),
            ("character-male-b", "Житель запада", list(reversed(west)), 2.5),
            ("character-female-c", "Соседка", [(-40, 8), (-32, 8), (-32, 20), (-40, 20)], 2.4),
            ("character-male-g", "Дворник", [(-34, 30), (-34, 6)], 2.5),
            ("character-female-d", "Жительница востока", east, 2.45),
            ("character-male-b", "Житель востока", list(reversed(east)), 2.5),
            ("character-worker", "Мастеровой", [(32, 4), (40, 4), (40, 18), (32, 18)], 2.5),
            ("character-female-f", "Торговка", [(34, 28), (38, 28), (38, 36), (34, 36)], 2.4),
            ("character-male-d", "Прохожий", square, 2.45),
            ("character-female-a", "Прохожая", list(reversed(square)), 2.4),
            ("character-male-f", "Северный житель", north, 2.5),
            ("character-female-c", "Северная жительница", list(reversed(north)), 2.4),
        )
        return [Walker(look, name, path, scale) for look, name, path, scale in specs]

    def interactables(self):
        extras = []
        if "ash_blade" not in self.state.items:
            extras.append(self.blade_point)
        npcs = []
        for npc in self.npcs:
            if npc.party and self.state.party_ready():
                continue
            npcs.append(npc)
        return nearest_npc(self.player, npcs, extras)

    def start_dialogue(self, target_id):
        self.start_dialogue_id(choose_dialogue(target_id, self.state))

    def start_dialogue_id(self, dialogue_id):
        self.dialogue = self.data["dialogues"][dialogue_id]
        self.dialogue_index = 0
        self.state.mode = "dialogue"
        self.cutscene = bool(self.dialogue.get("shots"))
        mouse.locked = False
        self.set_cutscene_view(self.cutscene)
        self.show_dialogue_line()

    def show_dialogue_line(self):
        line = self.dialogue["lines"][self.dialogue_index]
        choices = None
        if self.dialogue_index == len(self.dialogue["lines"]) - 1:
            choices = self.dialogue.get("choices")
        self.choice_open = bool(choices)
        self.ui.open_dialogue(dialogue_speaker(self.dialogue, self.dialogue_index), line, choices)
        if self.cutscene:
            self.apply_cutscene_shot()

    def choose_dialogue_option(self, index):
        if not self.dialogue or not self.choice_open:
            return
        choices = self.dialogue.get("choices") or []
        if index < 0 or index >= len(choices):
            return
        choice = choices[index]
        self.choice_open = False
        if not apply_dialogue(self.dialogue, self.state):
            self.ui.show_toast("Не хватает денег.")
            self.choice_open = True
            return
        self.ui.close_dialogue()
        self.dialogue = None
        nxt = choice.get("next")
        if nxt:
            self.start_dialogue_id(nxt)
            return
        self.finish_dialogue()

    def finish_dialogue(self):
        self.cutscene = False
        self.set_cutscene_view(False)
        self.state.mode = "play"
        mouse.locked = True
        self.look_grace = 0.35
        if self.state.has("talk_council") and not self.state.has("slept"):
            self.start_sleep_scene()
        elif self.state.has("slept"):
            self.begin_follow()
        if self.state.gate_open():
            self.world.open_gate()
        if self.state.has("grom_pass"):
            self.world.open_forest_path()
        self.player.refresh_gear(self.state.items)
        self.world.refresh_pickups(self.state.items)
        self.ui.show_toast(self.state.message)
        if self.state.quest_id == "chapter_done" and self.state.chapter_done:
            self.ui.show_toast("Глава 1 завершена. В Миньхаусе найдите лавочника оберегов.", 4.5)
        if self.state.quest_id == "chapter3_done":
            self.ui.show_toast("Глава III пройдена. Мост судеб открыт.", 4.5)

    def advance_dialogue(self):
        if not self.dialogue or self.choice_open:
            return
        self.dialogue_index += 1
        if self.dialogue_index < len(self.dialogue["lines"]):
            self.show_dialogue_line()
            return
        if not apply_dialogue(self.dialogue, self.state):
            self.ui.show_toast("Не хватает денег.")
            self.dialogue_index -= 1
            return
        self.ui.close_dialogue()
        self.dialogue = None
        self.finish_dialogue()

    def begin_follow(self):
        for npc in self.npcs:
            if npc.party:
                npc.hide()
        for follower in self.followers:
            follower.start_follow()

    def start_sleep_scene(self):
        if self.sleep_scene:
            return
        self.state.mode = "sleep"
        self.cutscene = False
        self.ui.close_dialogue()
        self.ui.set_hud(True)
        self.ui.show_toast("Ночь. Герои расходятся по домам.", 3.2)
        self.world.set_night(True)
        self.world.dynamic = []
        self.player.tag.enabled = False
        for npc in self.npcs:
            if hasattr(npc, "tag"):
                npc.tag.enabled = False
        mouse.locked = False
        for follower in self.followers:
            follower.stop_follow()
        actors = [("reiman", self.player.root, self.player.body)]
        for npc in self.npcs:
            if npc.party:
                npc.show()
                actors.append((npc.id, npc.root, npc.body))
        routes = {
            "reiman": [(1.6, -13.2), (0.0, -18.8), (0.0, -20.6)],
            "hura": [(-1.2, -12.6), (-4.5, -10.4), (-10.0, -6.4)],
            "adrian": [(1.2, -12.6), (4.5, -10.4), (10.0, -6.4)],
        }
        self.sleep_scene = {"actors": actors, "phase": {}, "route": {}, "stuck": {}, "lie_timer": 0.0}
        for hero_id, root, body in actors:
            root.rotation_x = 0
            root.y = 0
            home = self.world.homes[hero_id]
            self.sleep_scene["route"][hero_id] = list(routes[hero_id]) + [home["stand"]]
            self.sleep_scene["phase"][hero_id] = "walk"
            self.sleep_scene["stuck"][hero_id] = 0.0

    def step_actor(self, root, body, target, dt, speed=3.6):
        dx = target[0] - root.x
        dz = target[1] - root.z
        dist = math.hypot(dx, dz)
        held = self.world.dynamic
        self.world.dynamic = []
        try:
            return self._step_actor(root, body, target, dt, speed, dx, dz, dist)
        finally:
            self.world.dynamic = held

    def _step_actor(self, root, body, target, dt, speed, dx, dz, dist):
        if dist <= 0.16:
            if not self.world.blocked(target[0], target[1], 0.4):
                root.x, root.z = target
            root.y = 0
            body.update(dt, False)
            return True
        step = min(dist, speed * dt)
        nx = root.x + dx / dist * step
        nz = root.z + dz / dist * step
        moved = False
        if not self.world.blocked(nx, root.z, 0.4):
            root.x = nx
            moved = True
        if not self.world.blocked(root.x, nz, 0.4):
            root.z = nz
            moved = True
        root.y = 0
        root.rotation_x = 0
        if moved:
            root.rotation_y = math.degrees(math.atan2(dx, dz))
        body.update(dt, moved)
        return False

    def lie_on_bed(self, root, body, home):
        root.rotation_y = 0
        root.rotation_x = -90
        root.x = home["bed"][0]
        root.z = home["bed"][1] + 0.78
        root.y = 0.84
        body.update(0, False, lying=True)

    def update_sleep_scene(self, dt):
        scene = self.sleep_scene
        if not scene:
            return
        all_asleep = True
        for hero_id, root, body in scene["actors"]:
            home = self.world.homes[hero_id]
            phase = scene["phase"][hero_id]
            if phase == "walk":
                route = scene["route"][hero_id]
                if not route:
                    scene["phase"][hero_id] = "lie"
                else:
                    before = (root.x, root.z)
                    if self.step_actor(root, body, route[0], dt, speed=3.2):
                        route.pop(0)
                        scene["stuck"][hero_id] = 0.0
                    elif math.hypot(root.x - before[0], root.z - before[1]) < 0.002:
                        scene["stuck"][hero_id] += dt
                        if scene["stuck"][hero_id] > 0.8:
                            root.x, root.z = route[0]
                            route.pop(0)
                            scene["stuck"][hero_id] = 0.0
                    else:
                        scene["stuck"][hero_id] = 0.0
                all_asleep = False
            elif phase == "lie":
                self.lie_on_bed(root, body, home)
            else:
                all_asleep = False
        if all_asleep:
            scene["lie_timer"] += dt
            if scene["lie_timer"] > 1.6:
                self.finish_sleep_scene()

    def update_sleep_camera(self):
        phase = self.sleep_scene["phase"].get("reiman") if self.sleep_scene else None
        if phase in ("walk", "lie") and self.sleep_scene["route"].get("reiman") == []:
            bed = self.world.homes["reiman"]["bed"]
            camera.position = Vec3(bed[0] + 2.3, 3.3, bed[1] + 2.6)
            camera.look_at(Vec3(bed[0], 0.7, bed[1]))
        else:
            target = self.player.root.position + Vec3(0, 1.2, 0)
            camera.position = target + Vec3(2.2, 3.0, 4.6)
            camera.look_at(target)
        camera.rotation_z = 0

    def finish_sleep_scene(self):
        self.sleep_scene = None
        self.world.dynamic = []
        self.world.set_night(False)
        self.player.root.position = Vec3(0, 0, 1.4)
        self.player.root.rotation_x = 0
        self.player.root.rotation_y = 0
        self.player.facing = 0
        self.player.root.y = 0
        self.player.body.pose_key = None
        self.player.body.update(0, False)
        self.player.tag.enabled = True
        for npc in self.npcs:
            if hasattr(npc, "tag"):
                npc.tag.enabled = True
        spots = {"hura": (-1.7, 2.6), "adrian": (1.7, 2.6)}
        for npc in self.npcs:
            if npc.party:
                npc.show()
                npc.root.position = (spots[npc.id][0], 0, spots[npc.id][1])
                npc.root.rotation_x = 0
                npc.root.rotation_y = 180
                npc.root.y = 0
                npc.body.pose_key = None
                npc.body.update(0, False)
        self.safe_point = Vec3(0, 0, 1.4)
        self.cam_yaw = 0
        self.start_dialogue_id("morning")

    def start_castle_scene(self):
        if self.castle_scene or self.castle_seen:
            return
        self.castle_seen = True
        self.state.mode = "castle"
        self.cutscene = True
        self.set_cutscene_view(True)
        self.ui.show_prompt("")
        for walker in self.walkers:
            walker.tag.enabled = False
        mouse.locked = False
        self.world.dynamic = []
        self.player.root.position = Vec3(0, 0, 376.0)
        self.player.root.rotation_y = 0
        self.player.facing = 0
        self.player.moving = False
        spots = ((-1.45, 375.4), (1.45, 375.4))
        for follower, spot in zip(self.followers, spots):
            if not follower.active:
                continue
            follower.root.enabled = True
            follower.root.position = Vec3(spot[0], 0, spot[1])
            follower.root.rotation_y = 0
        self.castle_scene = {"time": 0.0, "strike": 1.2}
        self.ui.show_toast("За мостом стоит чёрный замок.", 2.4)

    def update_castle_scene(self, dt):
        scene = self.castle_scene
        if not scene:
            return
        scene["time"] += dt
        t = scene["time"]
        if t >= 3.2 and not self.world.storm:
            self.world.set_storm(True)
        if self.world.storm:
            scene["strike"] -= dt
            if scene["strike"] <= 0:
                self.world.strike()
                scene["strike"] = 0.85
        scared = t >= 8.4
        if scared:
            self.player.root.rotation_y = 180
            self.player.facing = 180
            for follower in self.followers:
                if follower.root.enabled:
                    follower.root.rotation_y = 180
        self.player.body.update(dt, False, scared=scared)
        for follower in self.followers:
            if follower.root.enabled:
                follower.body.update(dt, False, scared=scared)
        if t >= 12.2:
            self.finish_castle_scene()

    def update_castle_camera(self, dt=0.016):
        t = self.castle_scene["time"] if self.castle_scene else 0
        if t < 3.2:
            target = Vec3(0, 11, 350)
            look = Vec3(0, 20, 415)
        elif t < 8.4:
            target = Vec3(-12, 12, 346)
            look = Vec3(0, 18, 415)
        else:
            target = Vec3(0, 1.72, 372.2)
            look = Vec3(0, 1.48, 376.2)
        if t < 0.05:
            camera.position = target
        else:
            camera.position = camera.position + (target - camera.position) * min(1, dt * 2.4)
        camera.look_at(look)
        camera.rotation_z = 0

    def finish_castle_scene(self):
        self.castle_scene = None
        self.cutscene = False
        self.set_cutscene_view(False)
        for walker in self.walkers:
            walker.tag.enabled = True
        self.state.mode = "play"
        self.player.root.position = Vec3(0, 0, 378.0)
        self.player.root.rotation_y = 0
        self.player.facing = 0
        self.player.body.pose_key = None
        self.player.body.root.rotation_x = 0
        self.player.body.update(0, False)
        for follower in self.followers:
            follower.body.pose_key = None
            follower.body.root.rotation_x = 0
            follower.body.update(0, False)
        mouse.locked = True
        self.look_grace = 0.35
        self.ui.show_toast("Небо потемнело. Замок смотрит на отряд. Тропа обходит его справа.", 4.0)

    def update_chapter_triggers(self):
        z = self.player.root.z
        x = self.player.root.x
        if "grom_charm" in self.state.items and not self.state.has("hura_calmed") and z > 360:
            self.start_dialogue_id("hura_charms")
            return
        if not self.crow_seen and z > 500 and "grom_charm" in self.state.items:
            self.crow_seen = True
            self.start_dialogue_id("crow_scene")
            return
        if z > 600 and abs(x) < 10 and not self.state.has("charms_broken"):
            if "grom_charm" not in self.state.items:
                self.player.root.z = 596
                self.ui.show_toast("Без оберегов на прогалину лучше не выходить.")
                return
            self.state.items = [item for item in self.state.items if item != "grom_charm"]
            self.state.add_flag("charms_broken")
            self.world.show_charm_shards()
            if self.grom:
                self.grom.show()
                self.grom.root.position = (0, 0, 618)
            self.start_dialogue_id("grom_riddle_1")
            return
        if self.state.has("grom_failed") and z > 600:
            self.state.flags.discard("grom_failed")
            self.player.root.z = 594
            self.ui.show_toast("Гром вернул отряд к краю прогалины.")
            return
        if self.state.has("grom_pass") and z > 650 and not self.state.has("reached_bridge"):
            self.start_dialogue_id("bridge_arrive")

    def npc_by_id(self, npc_id):
        for npc in self.npcs:
            if npc.id == npc_id:
                return npc
        return None

    def set_cutscene_view(self, active):
        self.ui.set_cutscene(active)
        self.player.tag.enabled = not active
        for npc in self.npcs:
            if hasattr(npc, "tag"):
                npc.tag.enabled = not active
        for follower in self.followers:
            if hasattr(follower, "tag"):
                follower.tag.enabled = not active

    def frame_closeup(self, root, height):
        face = root.position + Vec3(0, height, 0)
        camera.position = face + root.forward * 2.55 + root.right * 0.32 + Vec3(0, 0.22, 0)
        camera.look_at(face + Vec3(0, -0.5, 0))
        camera.rotation_z = 0

    def apply_cutscene_shot(self):
        shots = self.dialogue.get("shots") or []
        shot = shots[self.dialogue_index] if self.dialogue_index < len(shots) else "wide"
        if shot == "reiman":
            self.frame_closeup(self.player.root, 1.48)
            return
        if shot in ("hura", "adrian"):
            npc = self.npc_by_id(shot)
            self.frame_closeup(npc.root, 1.44)
            return
        if shot == "pack":
            target = Vec3(0.1, 1.05, -16.7)
            camera.position = Vec3(-1.1, 1.7, -13.1)
        else:
            target = Vec3(0.1, 1.05, -16.7)
            camera.position = Vec3(0.2, 1.85, -12.55)
        camera.look_at(target)
        camera.rotation_z = 0

    def update_camera(self, dt):
        if self.cutscene:
            self.apply_cutscene_shot()
            return
        yaw = math.radians(self.cam_yaw)
        pitch = math.radians(self.pitch)
        target = self.player.root.position + Vec3(0, 1.35, 0)
        dist = self.cam_dist
        desired = target
        for _ in range(10):
            offset = Vec3(
                math.sin(yaw) * math.cos(pitch) * dist,
                0.35 + math.sin(pitch) * dist,
                -math.cos(yaw) * math.cos(pitch) * dist,
            )
            desired = target + offset
            if desired.y < 0.7:
                desired.y = 0.7
            if self.world.near_building(desired.x, desired.z, 1.0):
                desired.y = max(desired.y, 4.7)
            if not self.world.blocked(desired.x, desired.z, 0.55):
                break
            dist = max(3.2, dist - 0.5)
        if self.world.near_building(desired.x, desired.z, 1.0):
            desired.y = max(desired.y, 4.7)
        camera.position = lerp_camera(camera.position, desired, min(1, dt * 14))
        camera.look_at(target)
        camera.rotation_z = 0

    def apply_look(self):
        if self.look_grace > 0:
            return
        if not (mouse.locked or mouse.right):
            return
        look_x = mouse.velocity[0]
        look_y = mouse.velocity[1]
        if abs(look_x) > 0.55 or abs(look_y) > 0.55:
            return
        self.cam_yaw += look_x * self.look_sens_x
        invert = -1 if self.settings.get("invert_y") else 1
        self.pitch = clamp(self.pitch - look_y * self.look_sens_y * invert, 4, 46)

    def handle_play_input(self, key):
        if key == "e":
            target = self.interactables()
            if target:
                target_id = target.id if hasattr(target, "id") else target["id"]
                self.start_dialogue(target_id)
        elif key == "j":
            show = self.ui.toggle_journal()
            mouse.locked = not show
            self.state.mode = "journal" if show else "play"
            if not show:
                self.look_grace = 0.25
        elif key == "i":
            show = self.ui.toggle_bag()
            mouse.locked = not show
            self.state.mode = "bag" if show else "play"
            if not show:
                self.look_grace = 0.25
        elif key == "left mouse down":
            if not mouse.locked:
                mouse.locked = True
                self.look_grace = 0.2
            else:
                self.try_melee()
        elif key == "q":
            self.try_magic()
        elif key == "scroll up":
            self.cam_dist = clamp(self.cam_dist - 0.6, 4.5, 12)
        elif key == "scroll down":
            self.cam_dist = clamp(self.cam_dist + 0.6, 4.5, 12)
        elif key == "escape":
            self.open_pause()

    def try_melee(self):
        result = self.combat.melee(self.player, self.enemies, self.state)
        if isinstance(result, Enemy) and not result.alive:
            self.on_enemy_killed(result)

    def try_magic(self):
        if not self.combat.magic(self.player, self.state):
            if self.state.mana < 10:
                self.ui.show_toast("Маны не хватает.")

    def on_enemy_killed(self, enemy):
        leveled = self.state.gain_xp(enemy.spec["xp"])
        self.ui.show_toast(f"{enemy.name} повержен. +{enemy.spec['xp']} опыта")
        if leveled:
            self.ui.show_toast(f"Новый уровень: {self.state.level}")
        if all(not item.alive for item in self.enemies):
            self.state.add_flag("road_clear")
            self.state.refresh_quest()
            self.ui.show_toast(self.state.message)

    def respawn(self):
        self.state.hp = self.state.max_hp
        self.state.mana = self.state.max_mana
        self.player.root.position = self.safe_point
        self.ui.show_toast("Отряд поднял вас на ноги. Вы вернулись к безопасной точке.")

    def update(self):
        dt = time.dt
        self.ui.update(dt)
        self.world.update(dt, self.player.position)
        self.player.attack_timer = max(0, self.player.attack_timer - dt)
        self.player.magic_timer = max(0, self.player.magic_timer - dt)
        self.state.regen(dt)

        if self.state.mode in ("menu", "saves", "settings", "pause"):
            self.update_menu_camera(dt)
        elif self.state.mode == "play":
            self.look_grace = max(0, self.look_grace - dt)
            self.apply_look()
            yaw = math.radians(self.cam_yaw)
            forward = Vec3(math.sin(yaw), 0, math.cos(yaw))
            right = Vec3(math.cos(yaw), 0, -math.sin(yaw))
            move = Vec3(0, 0, 0)
            if held_keys["w"]:
                move += forward
            if held_keys["s"]:
                move -= forward
            if held_keys["a"]:
                move -= right
            if held_keys["d"]:
                move += right
            self.world.dynamic = []
            for npc in self.npcs:
                if npc.root.enabled:
                    self.world.dynamic.append((npc.root.x, npc.root.z, 0.42))
            for enemy in self.enemies:
                if enemy.alive:
                    self.world.dynamic.append((enemy.root.x, enemy.root.z, 0.55))
            if move.length() > 0:
                move = move.normalized() * self.player.speed * dt
                self.player.try_move(move.x, move.z, self.world)
            else:
                self.player.moving = False
            self.player.update_anim(dt)
            self.player.root.y = self.world.ground_y(self.player.root.x, self.player.root.z)
            self.player.refresh_gear(self.state.items)
            target = self.interactables()
            if target:
                name = target.name if hasattr(target, "name") else target["name"]
                self.ui.show_prompt(f"E — говорить: {name}")
            else:
                self.ui.show_prompt("")
        elif self.state.mode in ("journal", "bag"):
            if held_keys["escape"]:
                self.ui.close_journal()
                self.ui.close_bag()
                self.state.mode = "play"

        talking = self.state.mode == "dialogue"
        self.player.talking = talking
        self.anim_tick = getattr(self, "anim_tick", 0) + 1
        for npc in self.npcs:
            if npc.root.enabled and hasattr(npc, "body"):
                far = distance_xz(npc.root.position, self.player.root.position) > 28
                if far and self.anim_tick % 4:
                    continue
                npc.body.update(dt, False, talking=talking and npc.party)
        if self.state.mode == "dialogue":
            self.player.update_anim(dt)
        if self.sleep_scene:
            self.update_sleep_scene(dt)
        if self.castle_scene:
            self.update_castle_scene(dt)
        for walker in self.walkers:
            walker.update(dt)
        if self.state.mode in ("play", "dialogue", "journal", "bag", "sleep"):
            for follower in self.followers:
                follower.update(self.player, dt)
                follower.help_timer -= dt

        if self.state.party_ready() and self.state.mode == "play":
            self.party_help()

        if self.state.mode == "play":
            for enemy in self.enemies:
                damage = enemy.update(self.player, self.state, dt, self.world)
                if damage:
                    if self.state.hurt(damage):
                        self.respawn()
                    else:
                        self.ui.show_toast(f"{enemy.name} ранит Реймана")

            for killed in self.combat.update(self.enemies, self.state, dt):
                self.on_enemy_killed(killed)

            if self.player.root.z > 8:
                self.safe_point = Vec3(self.player.root.x, 0, max(-6, self.player.root.z - 8))

            if self.player.root.z > 46 and not self.state.has("left_town"):
                if self.state.gate_open():
                    self.state.add_flag("left_town")
                    self.state.refresh_quest()
                    self.ui.show_toast(self.state.message)
                else:
                    self.player.root.z = 40.5
                    self.ui.show_toast("Ворота ещё закрыты.")

            if self.state.quest_id == "road_fight" and all(not enemy.alive for enemy in self.enemies):
                self.state.add_flag("road_clear")
                self.state.refresh_quest()

            if not self.castle_seen and self.player.root.z > 378 and abs(self.player.root.x) < 8:
                self.start_castle_scene()
            self.update_chapter_triggers()

        if self.sleep_scene:
            self.update_sleep_camera()
        elif self.castle_scene:
            self.update_castle_camera(dt)
        elif self.state.mode not in ("menu", "saves", "settings", "pause"):
            self.update_camera(dt)

    def party_help(self):
        living = [enemy for enemy in self.enemies if enemy.alive]
        if not living:
            return
        nearest = min(living, key=lambda enemy: distance_xz(self.player.root.position, enemy.root.position))
        if distance_xz(self.player.root.position, nearest.root.position) > 12:
            return
        for follower in self.followers:
            if follower.help_timer > 0:
                continue
            if follower.info["id"] == "adrian":
                follower.help_timer = 2.1
                self.combat.party_bolt(follower, nearest, 11)
            elif follower.info["id"] == "hura" and distance_xz(follower.root.position, nearest.root.position) < 3.0:
                follower.help_timer = 1.6
                if nearest.take_damage(6):
                    self.on_enemy_killed(nearest)

    def enter_menu(self):
        self.state.mode = "menu"
        self.ui.set_hud(False)
        self.menu.show_main()
        mouse.locked = False

    def start_new_game(self):
        self.reset_session()
        self.begin_play()
        self.start_dialogue_id("intro")

    def begin_play(self):
        self.state.mode = "play"
        self.menu.hide()
        self.ui.set_hud(True)
        mouse.locked = True
        self.look_grace = 0.45
        self.update_camera(1)

    def open_pause(self):
        if self.state.mode != "play":
            return
        self.state.mode = "pause"
        self.ui.set_hud(False)
        self.menu.show_pause()
        mouse.locked = False

    def resume_game(self):
        self.begin_play()

    def return_to_menu(self):
        self.reset_session()
        self.enter_menu()

    def quit_game(self):
        application.quit()

    def apply_settings(self, changes):
        self.settings.update(changes)
        self.settings = save_settings(self.settings)
        self.look_sens_x = 102 * self.settings["mouse_sens"]
        self.look_sens_y = 78 * self.settings["mouse_sens"]
        window.fullscreen = bool(self.settings["fullscreen"])

    def update_menu_camera(self, dt):
        self.menu_time += dt
        yaw = math.radians(self.menu_time * 8)
        camera.position = Vec3(math.sin(yaw) * 9.5, 4.6, -6.5 + math.cos(yaw) * 8.5)
        camera.look_at(Vec3(0, 1.5, -15.2))
        camera.rotation_z = 0

    def reset_session(self):
        self.data = load_all()
        self.state = GameState(self.data)
        self.ui.state = self.state
        self.player.root.position = Vec3(0, 0, -14.45)
        self.player.root.rotation_y = 0
        self.player.facing = 0
        self.player.moving = False
        self.player.gear_key = None
        self.player.refresh_gear(self.state.items)
        self.world.close_gate()
        self.world.close_forest_path()
        self.world.hide_charm_shards()
        self.world.refresh_pickups(self.state.items)
        for npc in self.npcs:
            npc.show()
            if npc.party:
                npc.root.look_at_2d(Vec3(0, 0, -16.85), "y")
        self.choice_open = False
        self.crow_seen = False
        self.grom = self.npc_by_id("grom")
        if self.grom:
            self.grom.hide()
            self.grom.root.scale = 1.35
        for follower in self.followers:
            follower.stop_follow()
        self.respawn_enemies()
        for shot in list(self.combat.projectiles):
            destroy(shot["entity"])
        self.combat.projectiles.clear()
        self.dialogue = None
        self.dialogue_index = 0
        self.cam_yaw = 0
        self.pitch = 16
        self.cam_dist = 8.2
        self.safe_point = Vec3(0, 0, -14.45)
        self.cutscene = False
        self.sleep_scene = None
        self.castle_scene = None
        self.castle_seen = False
        self.world.set_storm(False)
        self.world.set_night(False)
        self.ui.close_dialogue()
        self.ui.close_journal()
        self.ui.close_bag()

    def respawn_enemies(self, saved=None):
        for enemy in self.enemies:
            if enemy.alive:
                destroy(enemy.root)
        self.enemies = []
        for index, spawn in enumerate(self.data["enemies"]["spawns"]):
            spec = self.data["enemies"]["types"][spawn["type"]]
            enemy = Enemy(spawn["type"], spec, spawn["x"], spawn["z"])
            if saved and index < len(saved):
                info = saved[index]
                enemy.hp = info.get("hp", enemy.hp)
                enemy.root.position = Vec3(info.get("x", spawn["x"]), 0, info.get("z", spawn["z"]))
                if not info.get("alive", True):
                    enemy.alive = False
                    destroy(enemy.root)
            self.enemies.append(enemy)

    def snapshot(self):
        return {
            "version": 1,
            "saved_at": stamp(),
            "quest_title": self.state.quest()["title"],
            "player": {
                "x": self.player.root.x,
                "z": self.player.root.z,
                "facing": self.player.facing,
            },
            "camera": {"yaw": self.cam_yaw, "pitch": self.pitch, "dist": self.cam_dist},
            "safe_point": {"x": self.safe_point.x, "z": self.safe_point.z},
            "state": self.state.to_dict(),
            "enemies": [
                {
                    "alive": enemy.alive,
                    "hp": enemy.hp,
                    "x": enemy.root.x if enemy.alive else 0,
                    "z": enemy.root.z if enemy.alive else 0,
                }
                for enemy in self.enemies
            ],
        }

    def save_to_slot(self, slot):
        write_slot(slot, self.snapshot())
        self.ui.show_toast(f"Поход записан в слот {slot}.")

    def load_from_slot(self, slot):
        payload = read_slot(slot)
        if not payload:
            self.menu.note.text = "Не удалось прочитать сохранение."
            return
        self.reset_session()
        self.state.load_dict(payload.get("state", {}))
        player = payload.get("player", {})
        self.player.root.position = Vec3(player.get("x", 0), 0, player.get("z", -14.45))
        self.player.facing = player.get("facing", 0)
        self.player.root.rotation_y = self.player.facing
        camera_data = payload.get("camera", {})
        self.cam_yaw = camera_data.get("yaw", 0)
        self.pitch = camera_data.get("pitch", 16)
        self.cam_dist = camera_data.get("dist", 8.2)
        safe = payload.get("safe_point", {})
        self.safe_point = Vec3(safe.get("x", 0), 0, safe.get("z", -14.45))
        self.player.gear_key = None
        self.player.refresh_gear(self.state.items)
        self.world.refresh_pickups(self.state.items)
        if self.state.gate_open():
            self.world.open_gate()
        self.crow_seen = self.state.has("saw_crows")
        if self.state.has("grom_pass"):
            self.world.open_forest_path()
        if self.state.has("charms_broken"):
            self.world.show_charm_shards()
            if self.grom:
                self.grom.show()
                self.grom.root.scale = 1.35
        if self.state.has("talk_council") and not self.state.has("slept"):
            self.start_sleep_scene()
        elif self.state.has("slept"):
            self.begin_follow()
        self.respawn_enemies(payload.get("enemies"))
        self.begin_play()
        self.ui.show_toast(self.state.message)

    def input(self, key):
        if self.state.mode in ("menu", "saves", "settings"):
            if key == "escape" and self.state.mode != "menu":
                self.menu.go_back()
            elif key in ("enter", "space") and self.state.mode == "menu":
                self.start_new_game()
            return
        if self.state.mode == "pause":
            if key == "escape":
                self.resume_game()
            return
        if self.state.mode == "dialogue":
            if self.choice_open and key in ("1", "2", "3"):
                self.choose_dialogue_option(int(key) - 1)
            elif key in ("e", "space", "enter", "left mouse down"):
                self.advance_dialogue()
            return
        if self.sleep_scene and key in ("e", "space", "enter"):
            self.finish_sleep_scene()
            return
        if self.castle_scene and key in ("e", "space", "enter"):
            self.finish_castle_scene()
            return
        if self.state.mode == "journal" and key in ("j", "escape"):
            self.ui.close_journal()
            self.state.mode = "play"
            mouse.locked = True
            self.look_grace = 0.35
            return
        if self.state.mode == "bag" and key in ("i", "escape"):
            self.ui.close_bag()
            self.state.mode = "play"
            mouse.locked = True
            self.look_grace = 0.35
            return
        if self.state.mode == "play":
            self.handle_play_input(key)


def lerp_camera(current, target, amount):
    return current + (target - current) * amount


game = None


def update():
    if game:
        game.update()


def input(key):
    if game:
        game.input(key)


def main():
    global game
    application.asset_folder = ROOT
    app = Ursina(
        title="Кругосветка",
        borderless=False,
        fullscreen=load_settings()["fullscreen"],
        size=(1280, 720),
        development_mode=False,
        vsync=True,
    )
    window.color = rgb(18, 22, 28)
    try:
        from panda3d.core import WindowProperties

        props = WindowProperties()
        props.setTitle("Кругосветка")
        app.win.requestProperties(props)
    except Exception:
        pass
    game = Game()
    app.run()


if __name__ == "__main__":
    main()
