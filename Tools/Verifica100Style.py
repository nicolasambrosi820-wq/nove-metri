"""Eseguire con blender -b --python-exit-code 1 -P Tools/Verifica100Style.py"""
from pathlib import Path
import bpy
import numpy as np

cartella = Path(__file__).resolve().parents[1] / "Assets/Sorgenti/Anim/Prova100STYLE"
lunghezze = dict(ID=300, FW=81, FR=69, START=81, STOP=74, TURN=174,
                 DX=145, SX=154, SW=386, TR1=748)
campioni = {}
comune = None
for nome, n in lunghezze.items():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(cartella/(nome+".fbx")))
    scena = bpy.context.scene
    rig, = [o for o in scena.objects if o.type == "ARMATURE"]
    inizio, fine = map(round, rig.animation_data.action.frame_range)
    assert fine-inizio+1 == n, nome
    assert abs(scena.render.fps/scena.render.fps_base - 60) < .01, nome
    ossa = sorted(rig.data.bones.keys())
    assert len(ossa) == 23
    posa = {k: np.array(rig.matrix_world @ rig.data.bones[k].matrix_local) for k in ossa}
    if comune is None:
        comune = posa
    for k in ossa:
        np.testing.assert_allclose(posa[k], comune[k], atol=1e-5, rtol=0, err_msg=nome+" "+k)
    for lato in ("Left", "Right"):
        braccio = posa[lato+"Hand"][:3,3] - posa[lato+"UpperArm"][:3,3]
        assert abs(braccio[2]) < .001 and abs(braccio[0]) > .50, nome
    dati = []
    for i in range(inizio, fine+1):
        scena.frame_set(i)
        dati.append([rig.matrix_world @ rig.pose.bones[k].matrix for k in ossa])
    campioni[nome] = np.asarray(dati)
    assert np.isfinite(campioni[nome]).all(), nome

# Stessi istanti della registrazione, anche nelle finestre laterali.
for nome, sorgente, inizio in [('START','TR1',260), ('STOP','TR1',310),
                               ('DX','SW',10), ('SX','SW',216)]:
    estratto = campioni[nome]
    riferimento = campioni[sorgente][inizio:inizio+len(estratto)]
    np.testing.assert_allclose(estratto, riferimento, atol=.0001, rtol=0, err_msg=nome)
print("Posa comune e finestre verificate su",sum(lunghezze.values()),"campioni")
