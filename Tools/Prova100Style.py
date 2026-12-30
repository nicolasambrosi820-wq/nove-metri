"""Blender 5, in background. Solo riprese Neutral originali. Nessun filtro sulle pose."""
import bpy
from mathutils import Vector
import sys
import zipfile
import tempfile
from pathlib import Path


def intervalli(ok, minimo):
    start = None
    for i, vero in enumerate(list(ok) + [False]):
        if vero and start is None:
            start = i
        if not vero and start is not None:
            if i - start >= minimo:
                yield start, i - 1
            start = None

def segmenti(tipo, dati, fps):
    n = len(dati)
    if tipo in ('ID','FW','FR','TR1','SW'):
        yield tipo, 0, n-1
    if tipo not in ('SW','TR1'):
        return
    h = max(1, round(.16*fps))
    for i in range(n):
        p,right = dati[i][:2]
        a,b = max(0,i-h),min(i+h,n-1)
        v = (dati[b][0]-dati[a][0]) * (fps/max(1,b-a))
        dati[i] = p,right,v.length,v.dot(right)
    def longest(ok):
        return max(intervalli(ok,round(.65*fps)),key=lambda ab:ab[1]-ab[0],default=None)
    if tipo == 'SW':
        for segno,nome in ((1,'DX'),(-1,'SX')):
            r = longest(segno*d[3] > .32 and segno*d[3] > .72*d[2] for d in dati)
            if r:
                yield nome,r[0],r[1]
        return
    f = round(fps)
    fermi = list(intervalli((d[2]<.24 for d in dati),round(.36*fps)))
    for a,b in fermi:
        if b+f<n and min(d[2] for d in dati[b+f//2:b+f])>.65:
            yield 'START',a,min(n-1,b+2*f)
            break
    for a,b in fermi:
        if a>=f and min(d[2] for d in dati[a-f:a-f//2])>.65:
            yield 'STOP',max(0,a-2*f),b
            break
    for i in range(f,n-f):
        if dati[i-f//2][1].dot(dati[i+f//2][1]) < .2 and dati[i][2]>.45:
            yield 'TURN',i-f,i+f
            break

def converti(path, tipo, dest):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s = bpy.context.scene
    s.frame_end = 1
    bpy.ops.import_anim.bvh(filepath=str(path),frame_start=1,global_scale=1,
        update_scene_fps=True,update_scene_duration=True,rotate_mode='QUATERNION')
    obj = bpy.context.object
    bones = obj.pose.bones
    s.frame_set(1)
    def pos(k):
        return obj.matrix_world @ bones[k].head
    # Fattore unico per le unità della sorgente, mai per la lunghezza dei passi.
    altezza = (pos('Head')-pos('LeftAnkle')).length
    unita = min((.001,.01,.0254,1),key=lambda u:abs(altezza*u-1.6))
    if not 1.15 < altezza*unita < 2.15:
        raise ValueError('Scala BVH non riconosciuta')
    if unita != 1:
        bpy.ops.wm.read_factory_settings(use_empty=True)
        s = bpy.context.scene
        s.frame_end = 1
        bpy.ops.import_anim.bvh(filepath=str(path),frame_start=1,global_scale=unita,
            update_scene_fps=True,update_scene_duration=True,rotate_mode='QUATERNION')
        obj = bpy.context.object
        bones = obj.pose.bones
    fps = s.render.fps/s.render.fps_base
    dati = []
    for i in range(1,round(obj.animation_data.action.frame_range[1])+1):
        s.frame_set(i)
        dati.append((pos('Hips').to_2d(),(pos('RightHip')-pos('LeftHip')).to_2d().normalized()))
    # Nomi Humanoid riconoscibili. Nessuna modifica alle curve.
    for side in ['Left','Right']:
        for old,new in [('Shoulder','UpperArm'),('Collar','Shoulder'),('Elbow','LowerArm'),
                        ('Wrist','Hand'),('Hip','UpperLeg'),('Knee','LowerLeg'),
                        ('Ankle','Foot'),('Toe','Toes')]:
            bones[side+old].name = side+new
    bones['Chest'].name = 'Spine'
    bones['Chest3'].name = 'Chest'
    bones['Chest4'].name = 'UpperChest'
    # Il BVH parte da 1. Il fotogramma zero serve solo come posa statica FBX.
    # L'esportatore ripristina la posa corrente dopo il bake delle curve.
    s.frame_set(0)
    for osso in bones:
        osso.matrix_basis.identity()
    bpy.context.view_layer.update()
    quota = -min((obj.matrix_world @ bones[lato+'Toes'].tail).z
                 for lato in ['Left','Right'])
    bacino = bones['Hips']
    bacino.location = ((obj.matrix_world @ bacino.bone.matrix_local)
                       .to_3x3().inverted() @ Vector((0,0,quota)))
    for osso in bones:
        for campo in ('location','rotation_quaternion','scale'):
            osso.keyframe_insert(data_path=campo,frame=0)
    for nome,a,b in segmenti(tipo,dati,fps):
        s.frame_end = b+1
        s.frame_start = a+1
        s.frame_set(0)
        print('Neutral',tipo,nome,a,b,fps,flush=True)
        risultato = bpy.ops.export_scene.fbx(filepath=str(dest/(nome+'.fbx')),
            object_types={'ARMATURE'},add_leaf_bones=False, bake_anim=True,
            bake_anim_use_nla_strips=False,bake_anim_use_all_actions=False,
            bake_anim_simplify_factor=0, bake_anim_step=1, axis_forward='-Z',axis_up='Y')
        if 'FINISHED' not in risultato:
            raise RuntimeError(nome)

def main():
    archivio,out = sys.argv[sys.argv.index('--')+1:]
    dest = Path(out)
    dest.mkdir(parents=True,exist_ok=True)
    with zipfile.ZipFile(archivio) as z, tempfile.TemporaryDirectory() as d:
        for tipo in ['ID','FW','FR','SW','TR1']:
            nome = 'Neutral_'+tipo+'.bvh'
            item = next(x for x in z.infolist() if Path(x.filename).name.lower()==nome.lower())
            if item.file_size>120_000_000:
                raise ValueError(nome)
            path = Path(d)/nome
            path.write_bytes(z.read(item))
            converti(path,tipo,dest)

if __name__ == '__main__':
    main()
