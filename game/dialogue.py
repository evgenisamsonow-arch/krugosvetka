# -*- coding: utf-8 -*-
from __future__ import annotations


def choose_dialogue(npc_id, state):
    if npc_id == "hura":
        if not state.has("talk_hura"):
            return "hura_start"
        if not state.has("talk_hura_packed"):
            return "hura_packed"
        if not state.has("talk_adrian"):
            return "hura_wait_adrian"
        if not state.has("talk_council"):
            return "hura_council"
        return "hura_ready"
    if npc_id == "adrian":
        if not state.has("talk_adrian"):
            return "adrian_start"
        if not state.has("talk_hura_packed"):
            return "adrian_wait_hura"
        if not state.has("talk_council"):
            return "adrian_council"
        return "adrian_ready"
    if npc_id == "marta":
        if not state.party_ready():
            return "marta_early"
        if not state.supplies_ready():
            return "marta_supplies"
        if not state.has("talk_marta"):
            return "marta_farewell"
        return "marta_after"
    if npc_id == "merchant":
        if not state.has("intro_done"):
            return "merchant_early"
        if "travel_pack" not in state.items:
            return "merchant_give"
        return "merchant_after"
    if npc_id == "mage":
        if not state.has("intro_done"):
            return "mage_early"
        if "ether_crystal" not in state.items:
            return "mage_give"
        return "mage_after"
    if npc_id == "blade":
        if not state.has("talk_hura"):
            return "blade_early"
        if "ash_blade" not in state.items:
            return "blade_take"
        return "hura_ready"
    if npc_id == "guard":
        if not state.has("talk_council"):
            return "guard_closed"
        if not state.has("talk_marta"):
            return "guard_need_marta"
        return "guard_open"
    if npc_id == "warden":
        if not state.has("road_clear"):
            return "warden_early"
        if not state.has("talk_warden"):
            return "warden_meet"
        return "warden_after"
    if npc_id == "charmseller":
        if not state.has("talk_warden"):
            return "seller_early"
        if "grom_charm" not in state.items:
            if state.money < 1500000:
                return "seller_poor"
            return "seller_deal"
        return "seller_after"
    if npc_id == "grom":
        if state.has("grom_pass"):
            return "grom_after"
        if state.has("charms_broken"):
            return "grom_riddle_1"
        return "grom_wait"
    return "party_road"


def apply_dialogue(dialogue, state):
    cost = int(dialogue.get("cost") or 0)
    if cost and state.money < cost:
        return False
    if cost:
        state.money -= cost
    state.add_flag(dialogue.get("flag"))
    state.add_item(dialogue.get("item"))
    if dialogue.get("money") is not None:
        state.money = int(dialogue["money"])
    state.refresh_quest()
    return True


def dialogue_speaker(dialogue, index):
    speakers = dialogue.get("speakers") or []
    if index < len(speakers):
        return speakers[index]
    return dialogue.get("speaker", "")
