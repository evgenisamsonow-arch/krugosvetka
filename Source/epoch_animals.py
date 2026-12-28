"""Blender --background --disable-autoexec -P Source/epoch_animals.py -- <folder with the two CC0 FBX files>."""
import sys, bpy, numpy as np
from pathlib import Path
src=Path(__file__).parent/'road_models.py'
code=src.read_text()
code=code[:code.index('models=sorted')]+"""
monsters={'Triceratops.fbx':(.37,'Idle Walk Attack Run'),'Apatosaurus.fbx':(.34,'Idle Walk Attack Run')}
models=[indir/k for k in monsters]
"""+code[code.index('out=open'):]
code=code.replace('road.bytes','ages.bytes').replace("name=path.stem.split(\"_\",1)[1]","name=path.stem").replace('def pigment(m):','def pigment(m):\n return np.sqrt(np.array(m.diffuse_color)[:3])*1.34').replace('assert np.amax(abs(poses))<7','assert np.amax(abs(poses))<16').replace('*4000','*1800').replace('[19,15,19,20]','[15,23,9,12]')
exec(code)
