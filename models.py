# -*- coding: utf-8 -*-
from __future__ import annotations

from pathlib import Path

from panda3d.core import Filename, GeomVertexRewriter, Material, MaterialAttrib
from math import cos, radians, sin

from ursina import Entity, Mesh, Vec3, application
from ursina.texture import Texture

ROOT = Path(__file__).resolve().parent.parent
CHAR_DIR = ROOT / "assets" / "downloads" / "mini-characters" / "Models" / "OBJ format"
TOWN_DIR = ROOT / "assets" / "downloads" / "fantasy-town" / "Models" / "GLB format"
NATURE_DIR = ROOT / "assets" / "downloads" / "nature-kit" / "Models" / "GLTF format"
PET_DIR = ROOT / "assets" / "downloads" / "cube-pets" / "Models" / "GLB format"

_MESH_CACHE = {}
_NODE_CACHE = {}
_TEXTURE = None


def panda_filename(path):
    return Filename.fromOsSpecific(str(Path(path).resolve()))


def flatten_metal(node):
    if not node:
        return
    for np in node.findAllMatches("**/+GeomNode"):
        geom_node = np.node()
        for index in range(geom_node.getNumGeoms()):
            state = geom_node.getGeomState(index)
            attrib = state.getAttrib(MaterialAttrib.getClassType())
            if not attrib:
                continue
            material = Material(attrib.getMaterial())
            if material.getMetallic() <= 0.05:
                continue
            material.setMetallic(0)
            geom_node.setGeomState(index, state.setAttrib(MaterialAttrib.make(material)))


def load_scene_model(path):
    key = str(Path(path).resolve())
    if key not in _NODE_CACHE:
        node = application.base.loader.loadModel(panda_filename(key))
        flatten_metal(node)
        _NODE_CACHE[key] = node
    source = _NODE_CACHE[key]
    if not source:
        return None
    parent = source.getParent()
    if parent.isEmpty():
        parent = application.base.render
    return source.copyTo(parent)


def character_texture():
    global _TEXTURE
    if _TEXTURE is None:
        _TEXTURE = Texture(CHAR_DIR / "Textures" / "colormap.png")
    return _TEXTURE


def load_character_mesh(name):
    if name in _MESH_CACHE:
        return _MESH_CACHE[name]
    path = CHAR_DIR / f"{name}.obj"
    verts = []
    uvs = []
    norms = []
    faces = []
    for raw in path.read_text(encoding="utf-8", errors="replace").splitlines():
        line = raw.strip()
        if line.startswith("v "):
            parts = line.split()
            verts.append(Vec3(-float(parts[1]), float(parts[2]), float(parts[3])))
        elif line.startswith("vt "):
            parts = line.split()
            uvs.append((float(parts[1]), float(parts[2])))
        elif line.startswith("vn "):
            parts = line.split()
            norms.append(Vec3(-float(parts[1]), float(parts[2]), float(parts[3])))
        elif line.startswith("f "):
            corners = []
            for item in line.split()[1:]:
                bits = item.split("/")
                vi = int(bits[0]) - 1
                ui = int(bits[1]) - 1 if len(bits) > 1 and bits[1] else 0
                ni = int(bits[2]) - 1 if len(bits) > 2 and bits[2] else 0
                corners.append((vi, ui, ni))
            for i in range(1, len(corners) - 1):
                faces.append((corners[0], corners[i], corners[i + 1]))

    mesh_verts = []
    mesh_uvs = []
    mesh_norms = []
    for face in faces:
        for vi, ui, ni in face:
            mesh_verts.append(verts[vi])
            mesh_uvs.append(uvs[ui] if uvs else (0, 0))
            mesh_norms.append(norms[ni] if norms else Vec3(0, 1, 0))

    mesh = Mesh(vertices=mesh_verts, uvs=mesh_uvs, normals=mesh_norms, mode="triangle")
    _MESH_CACHE[name] = mesh
    return mesh


def character(name, position=(0, 0, 0), scale=2.7, rotation_y=0, parent=None):
    entity = Entity(
        parent=parent,
        model=load_character_mesh(name),
        texture=character_texture(),
        position=position,
        scale=scale,
        rotation_y=rotation_y,
        double_sided=True,
    )
    return entity


def _parse_obj(name):
    path = CHAR_DIR / f"{name}.obj"
    verts = []
    uvs = []
    norms = []
    faces = []
    for raw in path.read_text(encoding="utf-8", errors="replace").splitlines():
        line = raw.strip()
        if line.startswith("v "):
            parts = line.split()
            verts.append((float(parts[1]), float(parts[2]), float(parts[3])))
        elif line.startswith("vt "):
            parts = line.split()
            uvs.append((float(parts[1]), float(parts[2])))
        elif line.startswith("vn "):
            parts = line.split()
            norms.append((float(parts[1]), float(parts[2]), float(parts[3])))
        elif line.startswith("f "):
            corners = []
            for item in line.split()[1:]:
                bits = item.split("/")
                vi = int(bits[0]) - 1
                ui = int(bits[1]) - 1 if len(bits) > 1 and bits[1] else 0
                ni = int(bits[2]) - 1 if len(bits) > 2 and bits[2] else 0
                corners.append((vi, ui, ni))
            for i in range(1, len(corners) - 1):
                faces.append((corners[0], corners[i], corners[i + 1]))
    return verts, uvs, norms, faces


def _part_mesh(verts, uvs, norms, faces, pivot):
    mesh_verts = []
    mesh_uvs = []
    mesh_norms = []
    px, py, pz = pivot
    for face in faces:
        for vi, ui, ni in face:
            x, y, z = verts[vi]
            mesh_verts.append(Vec3(-(x - px), y - py, z - pz))
            mesh_uvs.append(uvs[ui] if uvs else (0, 0))
            if norms:
                nx, ny, nz = norms[ni]
                mesh_norms.append(Vec3(-nx, ny, nz))
            else:
                mesh_norms.append(Vec3(0, 1, 0))
    return Mesh(vertices=mesh_verts, uvs=mesh_uvs, normals=mesh_norms, mode="triangle")


def _classify_face(verts, face, hip_y, arm_x):
    cx = sum(verts[vi][0] for vi, _, _ in face) / 3
    cy = sum(verts[vi][1] for vi, _, _ in face) / 3
    if cy < hip_y:
        return "leg_l" if cx < 0 else "leg_r"
    if abs(cx) > arm_x:
        return "arm_l" if cx < 0 else "arm_r"
    return "torso"


_RIG_CACHE = {}


def load_character_rig_data(name):
    if name in _RIG_CACHE:
        return _RIG_CACHE[name]
    verts, uvs, norms, faces = _parse_obj(name)
    xs = [v[0] for v in verts]
    ys = [v[1] for v in verts]
    min_y, max_y = min(ys), max(ys)
    height = max(0.01, max_y - min_y)
    hip_y = min_y + height * 0.34
    arm_x = max(abs(min(xs)), abs(max(xs))) * 0.42
    groups = {"torso": [], "arm_l": [], "arm_r": [], "leg_l": [], "leg_r": []}
    for face in faces:
        groups[_classify_face(verts, face, hip_y, arm_x)].append(face)

    def pivot_for(part):
        used = {vi for face in groups[part] for vi, _, _ in face}
        if not used:
            return (0, hip_y, 0)
        pts = [verts[i] for i in used]
        if part.startswith("arm"):
            inner = min(pts, key=lambda p: abs(p[0]))
            return (inner[0], max(p[1] for p in pts) - 0.02, 0)
        if part.startswith("leg"):
            return (sum(p[0] for p in pts) / len(pts), hip_y, 0)
        return (0, 0, 0)

    data = {"parts": {}, "pivots": {}, "height": height}
    for part, part_faces in groups.items():
        pivot = pivot_for(part)
        data["pivots"][part] = pivot
        data["parts"][part] = _part_mesh(verts, uvs, norms, part_faces, pivot) if part_faces else None
    _RIG_CACHE[name] = data
    return data


_SKIN_CACHE = {}


def _bone_weight(x, y, hip_y, arm_x):
    # Hands hang beside the hips, so arms must win over the old hip-height cut.
    if y > 0.16 and abs(x) > 0.16:
        bone = "arm_l" if x < 0 else "arm_r"
        if abs(x) >= 0.22:
            return bone, 1.0
        return bone, max(0.0, min(1.0, (abs(x) - 0.16) / 0.06))
    if y < hip_y + 0.045:
        bone = "leg_l" if x < 0 else "leg_r"
        if y <= hip_y - 0.015:
            return bone, 1.0
        return bone, max(0.0, min(1.0, (hip_y + 0.045 - y) / 0.06))
    return "torso", 0.0


def load_skin_data(name):
    if name in _SKIN_CACHE:
        return _SKIN_CACHE[name]
    verts, uvs, norms, faces = _parse_obj(name)
    xs = [v[0] for v in verts]
    ys = [v[1] for v in verts]
    min_y, max_y = min(ys), max(ys)
    height = max(0.01, max_y - min_y)
    hip_y = min_y + height * 0.34
    arm_x = max(abs(min(xs)), abs(max(xs))) * 0.42

    def arm_pivot(sign):
        pts = [v for v in verts if (v[0] < -0.18 if sign < 0 else v[0] > 0.18) and v[1] > 0.16]
        if not pts:
            return (sign * arm_x, min_y + height * 0.78, 0)
        inner = min(pts, key=lambda p: abs(p[0]))
        return (inner[0], max(p[1] for p in pts) - 0.02, 0)

    def leg_pivot(sign):
        pts = [v for v in verts if v[1] < hip_y and abs(v[0]) < 0.18 and ((v[0] < 0) if sign < 0 else (v[0] >= 0))]
        if not pts:
            return (sign * 0.08, hip_y, 0)
        return (sum(p[0] for p in pts) / len(pts), hip_y, 0)

    pivots = {
        "arm_l": arm_pivot(-1),
        "arm_r": arm_pivot(1),
        "leg_l": leg_pivot(-1),
        "leg_r": leg_pivot(1),
    }
    corners = []
    for face in faces:
        for vi, ui, ni in face:
            x, y, z = verts[vi]
            bone, weight = _bone_weight(x, y, hip_y, arm_x)
            if norms:
                nx, ny, nz = norms[ni]
                normal = (-nx, ny, nz)
            else:
                normal = (0, 1, 0)
            corners.append({
                "bind": (-x, y, z),
                "normal": normal,
                "uv": uvs[ui] if uvs else (0, 0),
                "bone": bone,
                "weight": weight,
                "pivot": pivots.get(bone, (0, 0, 0)),
            })
    packed = []
    packed_uvs = []
    for corner in corners:
        packed.append((
            corner["bind"],
            corner["normal"],
            corner["bone"],
            corner["weight"],
            corner["pivot"],
        ))
        packed_uvs.append(corner["uv"])
    data = {"corners": packed, "uvs": packed_uvs, "pivots": pivots, "height": height, "name": name}
    _SKIN_CACHE[name] = data
    return data


def _rot_x(point, angle):
    rad = radians(angle)
    y = point[1] * cos(rad) - point[2] * sin(rad)
    z = point[1] * sin(rad) + point[2] * cos(rad)
    return (point[0], y, z)


def _rot_y(point, angle):
    rad = radians(angle)
    x = point[0] * cos(rad) + point[2] * sin(rad)
    z = -point[0] * sin(rad) + point[2] * cos(rad)
    return (x, point[1], z)


def _rot_z(point, angle):
    rad = radians(angle)
    x = point[0] * cos(rad) - point[1] * sin(rad)
    y = point[0] * sin(rad) + point[1] * cos(rad)
    return (x, y, point[2])


def _pose_point(point, pivot, bone, pose):
    px, py, pz = -pivot[0], pivot[1], pivot[2]
    local = (point[0] - px, point[1] - py, point[2] - pz)
    if bone.startswith("leg"):
        local = _rot_x(local, pose)
    elif bone.startswith("arm"):
        swing, down = pose
        local = _rot_z(local, down)
        local = _rot_x(local, swing)
    return (local[0] + px, local[1] + py, local[2] + pz)


def _pose_normal(normal, bone, pose):
    if bone.startswith("leg"):
        return _rot_x(normal, pose)
    if bone.startswith("arm"):
        swing, down = pose
        turned = _rot_z(normal, down)
        return _rot_x(turned, swing)
    return normal


_POSE_CACHE = {}


def _skin_arrays(corners, pose):
    verts = []
    norms = []
    for bind, normal, bone, weight, pivot in corners:
        if bone == "torso" or weight <= 0:
            verts.append(bind)
            norms.append(normal)
            continue
        posed = _pose_point(bind, pivot, bone, pose[bone])
        posed_n = _pose_normal(normal, bone, pose[bone])
        if weight >= 1:
            verts.append(posed)
            norms.append(posed_n)
        else:
            verts.append((
                bind[0] + (posed[0] - bind[0]) * weight,
                bind[1] + (posed[1] - bind[1]) * weight,
                bind[2] + (posed[2] - bind[2]) * weight,
            ))
            norms.append((
                normal[0] + (posed_n[0] - normal[0]) * weight,
                normal[1] + (posed_n[1] - normal[1]) * weight,
                normal[2] + (posed_n[2] - normal[2]) * weight,
            ))
    return verts, norms


def cached_pose(name, corners, key, pose):
    cache_key = (name, key)
    cached = _POSE_CACHE.get(cache_key)
    if cached is None:
        cached = _skin_arrays(corners, pose)
        _POSE_CACHE[cache_key] = cached
    return cached


class CharacterRig:
    def __init__(self, name, parent=None, scale=2.7):
        data = load_skin_data(name)
        self.name = name
        self.root = Entity(parent=parent, scale=scale)
        self.corners = data["corners"]
        self.phase = 0.0
        self.attack = 0.0
        self.parts = {}
        for part, pivot in data["pivots"].items():
            self.parts[part] = Entity(parent=self.root, position=(-pivot[0], pivot[1], pivot[2]))
        verts = [Vec3(*corner[0]) for corner in self.corners]
        norms = [Vec3(*corner[1]) for corner in self.corners]
        self.mesh = Mesh(vertices=verts, uvs=data["uvs"], normals=norms, mode="triangle", static=False)
        self.body = Entity(parent=self.root, model=self.mesh, texture=character_texture(), double_sided=True)
        self.height = data["height"] * scale
        self.pose_key = None
        self.lying = False
        self.update(0, False)

    def update(self, dt, moving, attacking=False, talking=False, lying=False, scared=False):
        self.lying = lying
        if scared:
            left = (28, 88)
            right = (-28, -88)
            pose = {"leg_l": 0, "leg_r": 0, "arm_l": left, "arm_r": right}
            key = ("scared",)
            if key != self.pose_key:
                self.pose_key = key
                self._skin(key, pose)
            self._set_arm("arm_l", left[0], left[1])
            self._set_arm("arm_r", right[0], right[1])
            self.root.rotation_x = -8
            self.root.y = 0
            return
        if lying:
            left = (0, -18)
            right = (0, 18)
            pose = {"leg_l": 0, "leg_r": 0, "arm_l": left, "arm_r": right}
            key = ("lie",)
            if key != self.pose_key:
                self.pose_key = key
                self._skin(key, pose)
            self._set_arm("arm_l", left[0], left[1])
            self._set_arm("arm_r", right[0], right[1])
            self.root.rotation_x = 0
            self.root.y = 0
            return
        if attacking:
            self.attack = 0.28
        self.attack = max(0.0, self.attack - dt)
        talking = talking and not moving and self.attack <= 0
        if moving:
            self.phase += dt * 8.4
        elif talking:
            self.phase += dt * 2.4
        else:
            self.phase += dt * 1.6
        if talking:
            beat = sin(self.phase)
            left = (beat * 16, -28)
            right = (-beat * 20, 22)
            swing = 0
            lean = 0
        else:
            swing = sin(self.phase) * (34 if moving else 5)
            lean = 4 if moving else 0
            arm = swing * (0.85 if moving else 0.4)
            left = (-arm, -42)
            right = (-55, 18) if self.attack > 0 else (arm, 42)
        pose = {
            "leg_l": swing,
            "leg_r": -swing,
            "arm_l": left,
            "arm_r": right,
        }
        key = (
            int(round(swing / 3.0)),
            int(round(left[0] / 3.0)),
            int(round(right[0] / 3.0)),
            self.attack > 0,
            talking,
        )
        if key != self.pose_key:
            self.pose_key = key
            snapped = {
                "leg_l": key[0] * 3.0,
                "leg_r": -key[0] * 3.0,
                "arm_l": (key[1] * 3.0, left[1]),
                "arm_r": (key[2] * 3.0, right[1]),
            }
            self._skin(key, snapped)
        self._set_arm("arm_l", left[0], left[1])
        self._set_arm("arm_r", right[0], right[1])
        self.root.rotation_x = lean
        self.root.y = abs(sin(self.phase)) * (0.025 if moving else 0.004)

    def _skin(self, key, pose):
        verts, norms = cached_pose(self.name, self.corners, key, pose)
        geom = self.mesh.geomNode.modifyGeom(0)
        vdata = geom.modifyVertexData()
        vertex = GeomVertexRewriter(vdata, "vertex")
        normal = GeomVertexRewriter(vdata, "normal")
        for point, direction in zip(verts, norms):
            vertex.setData3f(point[0], point[1], point[2])
            normal.setData3f(direction[0], direction[1], direction[2])

    def _set_arm(self, part, swing, down):
        holder = self.parts.get(part)
        if holder:
            holder.rotation_x = swing
            holder.rotation_y = 0
            holder.rotation_z = down


def character_rig(name, parent=None, scale=2.7):
    return CharacterRig(name, parent=parent, scale=scale)


def town(name, position=(0, 0, 0), scale=1, rotation_y=0, parent=None):
    return Entity(
        parent=parent,
        model=load_scene_model(TOWN_DIR / f"{name}.glb"),
        position=position,
        scale=scale,
        rotation_y=rotation_y,
    )


def nature(name, position=(0, 0, 0), scale=1, rotation_y=0, parent=None):
    return Entity(
        parent=parent,
        model=load_scene_model(NATURE_DIR / f"{name}.glb"),
        position=position,
        scale=scale,
        rotation_y=rotation_y,
    )


def pet(name, position=(0, 0, 0), scale=1, rotation_y=0, parent=None):
    return Entity(
        parent=parent,
        model=load_scene_model(PET_DIR / f"{name}.glb"),
        position=position,
        scale=scale,
        rotation_y=rotation_y,
    )
