"""Six authored closed ink strokes for the independent Burst Polish QA.
No branch graph, random radial fan, or changes to the protected Burst sources.
"""
import argparse
import json
import math
import sys
from pathlib import Path
import bpy
import bmesh
from mathutils import Vector

root=Path(__file__).resolve().parents[1]
parser=argparse.ArgumentParser();parser.add_argument('--qa',required=True)
args=parser.parse_args(sys.argv[sys.argv.index('--')+1:])
qa=Path(args.qa);qa.mkdir(parents=True,exist_ok=True)
out=root/'unity/Assets/Shibuya/Editor/BlackFlashBurstPolish3D/BlackRuptureFragments.fbx';out.parent.mkdir(parents=True,exist_ok=True)
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
bpy.context.scene.unit_settings.system='METRIC';bpy.context.scene.unit_settings.scale_length=1
bpy.context.preferences.filepaths.save_version=0
def bp(p):return Vector((-p.x,p.z,p.y))

# Local forward is +Z; the Unity profile orients each stroke to an authored
# ejection direction from a measured vertex on the current main rupture.
paths=[
 [(0,0,0,.004),(.025,.01,.14,.045),(-.035,.04,.30,.022),(.055,.085,.52,.053),(.025,.11,.76,.003)],
 [(0,0,0,.003),(-.025,.035,.12,.035),(-.065,.025,.28,.065),(-.025,-.015,.43,.018),(.055,.02,.62,.002)],
 [(0,0,0,.003),(.045,-.015,.18,.025),(.08,-.05,.37,.048),(.015,-.025,.58,.021),(-.025,.02,.91,.002)],
 [(0,0,0,.004),(-.01,.04,.10,.064),(.025,.065,.22,.030),(.09,.02,.36,.046),(.11,-.025,.53,.002)],
 [(0,0,0,.003),(.035,-.02,.11,.022),(.015,.055,.23,.046),(-.045,.075,.41,.016),(-.09,.02,.66,.002)],
 [(0,0,0,.004),(-.02,.015,.15,.050),(.035,-.03,.31,.028),(.075,-.075,.49,.063),(.04,-.04,.72,.002)]
]
objects=[];stats=[]
for index,path in enumerate(paths):
    verts=[];uvs=[];faces=[];count=8
    for j,row in enumerate(path):
        p=Vector(row[:3]);before=Vector(path[max(0,j-1)][:3]);after=Vector(path[min(len(path)-1,j+1)][:3]);tangent=(after-before).normalized()
        side=tangent.cross(Vector((0,1,0))).normalized();normal=tangent.cross(side).normalized()
        f=j/(len(path)-1)
        for k in range(count):
            a=k*math.tau/count;uneven=[1,.71,1.12,.84,.79,1,.62,1.07][(k+j+index)%8]
            point=p+side*math.cos(a)*row[3]*uneven+normal*math.sin(a)*max(.002,row[3]*.28)
            verts.append(bp(point));uvs.append((f,k/count))
        if j:
            for k in range(count):
                a=(j-1)*count+k;b=(j-1)*count+(k+1)%count;c=j*count+(k+1)%count;d=j*count+k;faces.append((a,b,c,d))
    faces += [tuple(reversed(range(count))),tuple((len(path)-1)*count+k for k in range(count))]
    mesh=bpy.data.meshes.new(f'InkStroke_{index:02d}');mesh.from_pydata(verts,[],faces);mesh.update()
    obj=bpy.data.objects.new(mesh.name,mesh);bpy.context.collection.objects.link(obj)
    uv=mesh.uv_layers.new(name='AttachedStrokeUV')
    for poly in mesh.polygons:
        poly.use_smooth=True
        for li in poly.loop_indices:uv.data[li].uv=uvs[mesh.loops[li].vertex_index]
    bm=bmesh.new();bm.from_mesh(mesh);bmesh.ops.triangulate(bm,faces=list(bm.faces));bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(mesh);bm.free()
    obj.shape_key_add(name='Basis',from_mix=False);whip=obj.shape_key_add(name='Whip',from_mix=False)
    length=path[-1][2]
    for v,key in zip(mesh.vertices,whip.data):
        # Bend relative to the attached root, with a different handed curl per stroke.
        p=Vector((-v.co.x,v.co.z,v.co.y));f=max(0,min(1,p.z/length));p.x+=math.sin(f*math.pi)*.11*((index%2)*2-1);p.y+=f*f*.09*math.cos(index)
        key.co=bp(p)
    objects.append(obj)
    bm=bmesh.new();bm.from_mesh(mesh);stats.append({'name':obj.name,'vertices':len(bm.verts),'triangles':len(bm.faces),'nonmanifold':sum(not e.is_manifold for e in bm.edges),'length':length});bm.free()
bpy.context.view_layer.objects.active=objects[0]
bpy.ops.wm.save_as_mainfile(filepath=str(root/'tools/BlackRuptureFragments.blend'))
bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.fbx(filepath=str(out),use_selection=True,object_types={'MESH'},use_mesh_modifiers=False,bake_anim=False,add_leaf_bones=False,axis_forward='-Z',axis_up='Y',apply_unit_scale=True,bake_space_transform=True)
(qa/'blender-export.json').write_text(json.dumps({'blender':bpy.app.version_string,'objects':stats,'paths':paths,'fbx':str(out)},indent=2),encoding='utf-8')
print('INK_STROKES_EXPORT '+json.dumps(stats))
