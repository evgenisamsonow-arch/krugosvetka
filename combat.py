# -*- coding: utf-8 -*-
from __future__ import annotations

from ursina import Entity, Vec3, destroy, rgb, distance_xz


class Combat:
    def __init__(self):
        self.projectiles = []
        self.slash_timer = 0

    def melee(self, player, enemies, state):
        if player.attack_timer > 0:
            return None
        player.attack_timer = 0.42
        player.play_attack()
        if player.sword:
            player.sword.animate_rotation((42, 10, 28), duration=0.08)
            player.sword.animate_rotation((16, 10, 74), duration=0.12, delay=0.08)
        hit = None
        for enemy in enemies:
            if not enemy.alive:
                continue
            if distance_xz(player.root.position, enemy.root.position) <= 3.1:
                killed = enemy.take_damage(state.melee)
                hit = enemy
                if killed:
                    return enemy
        return hit

    def magic(self, player, state):
        if player.magic_timer > 0:
            return False
        cost = 10
        if not state.spend_mana(cost):
            return False
        player.magic_timer = 0.7
        direction = player.root.forward
        bolt = Entity(
            model="sphere",
            color=rgb(90, 210, 240),
            scale=0.28,
            position=player.root.position + Vec3(0, 1.2, 0) + direction * 0.8,
        )
        self.projectiles.append({"entity": bolt, "dir": direction, "life": 1.1, "damage": state.magic})
        return True

    def party_bolt(self, follower, enemy, damage=10):
        direction = (enemy.root.position - follower.root.position).normalized()
        bolt = Entity(
            model="sphere",
            color=rgb(190, 110, 230),
            scale=0.22,
            position=follower.root.position + Vec3(0, 1.2, 0),
        )
        self.projectiles.append({"entity": bolt, "dir": direction, "life": 1.0, "damage": damage})

    def update(self, enemies, state, dt):
        killed = []
        for shot in list(self.projectiles):
            shot["life"] -= dt
            shot["entity"].position += shot["dir"] * 18 * dt
            hit_enemy = None
            for enemy in enemies:
                if enemy.alive and distance_xz(shot["entity"].position, enemy.root.position) < 1.3:
                    hit_enemy = enemy
                    break
            if hit_enemy or shot["life"] <= 0:
                if hit_enemy and hit_enemy.take_damage(shot["damage"]):
                    killed.append(hit_enemy)
                destroy(shot["entity"])
                self.projectiles.remove(shot)
        return killed
