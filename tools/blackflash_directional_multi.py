"""Independent directional-mask copy and TWO authored secondary ruptures.
Existing .blend, FBX, and source Python files are read-only inputs.
"""
import argparse,ast,json,math,sys
from pathlib import Path
import bpy,bmesh
from mathutils import Vector
root=Path(__file__).resolve().parents[1]
parser=argparse.ArgumentParser();parser.add_argument('--qa',required=True)
args=parser.parse_args(sys.argv[sys.argv.index('--')+1:]);qa=Path(args.qa);qa.mkdir(parents=True,exist_ok=False)
folder=root/'unity/Assets/Shibuya/Editor/BlackFlashDirectional3D';folder.mkdir(parents=True,exist_ok=True)
shapes=None
for node in ast.parse((root/'tools/blackflash_rupture_burst_3d.py').read_text(encoding='utf-8')).body:
    if isinstance(node,ast.Assign) and any(isinstance(t,ast.Name) and t.id=='shapes' for t in node.targets):shapes=ast.literal_eval(node.value)
assert shapes
def distance(p,outline):
    result=1e9
    for a,b in zip(outline,outline[1:]+outline[:1]):
        a=Vector(a);b=Vector(b);v=b-a;t=max(0,min(1,(p-a).dot(v)/max(1e-10,v.length_squared)));result=min(result,(p-a-v*t).length)
    return result
def mask(obj,outline,index,primary=True):
    attr=obj.data.color_attributes.new(name='DissolutionPriority',type='FLOAT_COLOR',domain='POINT')
    peak=obj.data.shape_keys.key_blocks['Peak']
    distances=[];radii=[]
    for v,key in zip(obj.data.vertices,peak.data):
        # Inverse of the measured Blender -> Unity coordinate convention.
        x,y=-key.co.x,key.co.z
        if primary and index==3:x-=.18*y
        if primary and index==4:y-=.12*x
        # Authored patch-plane border distance, not camera screen-space silhouette.
        distances.append(distance(Vector((x,y)),outline));radii.append(math.hypot(x,y))
    for v,d,rad in zip(obj.data.vertices,distances,radii):
        rank=max(0,min(1,d/(.19 if primary else .13)))
        width=1-max(0,min(1,d/max(1e-6,max(distances))))
        path=max(0,min(1,(rad-min(radii))/max(1e-6,max(radii)-min(radii))))
        attr.data[v.index].color=(rank,width,path,1)
def export(objects,path):
    bpy.ops.object.select_all(action='DESELECT')
    for obj in objects:obj.select_set(True)
    bpy.context.view_layer.objects.active=objects[0]
    bpy.ops.export_scene.fbx(filepath=str(path),use_selection=True,object_types={'MESH'},use_mesh_modifiers=False,bake_anim=False,add_leaf_bones=False,axis_forward='-Z',axis_up='Y',apply_unit_scale=True,bake_space_transform=True,mesh_smooth_type='FACE',colors_type='LINEAR')
def stats(objects):
    values=[]
    for obj in objects:
        bm=bmesh.new();bm.from_mesh(obj.data);values.append({'name':obj.name,'vertices':len(bm.verts),'triangles':len(bm.faces),'nonmanifold':sum(not e.is_manifold for e in bm.edges),'shapes':list(obj.data.shape_keys.key_blocks.keys())});bm.free()
    return values

bpy.ops.wm.open_mainfile(filepath=str(root/'tools/BlackFlashBurst3D.blend'))
bpy.context.preferences.filepaths.save_version=0;bpy.context.scene.frame_set(1)
primary=sorted([o for o in bpy.context.scene.objects if o.type=='MESH'],key=lambda o:o.name)
assert len(primary)==8
for i,obj in enumerate(primary):mask(obj,shapes[i][-1],i)
bpy.ops.wm.save_as_mainfile(filepath=str(root/'tools/BlackFlashDirectionalPrimary.blend'))
export(primary,folder/'BlackFlashDirectionalPrimary.fbx');primary_stats=stats(primary)

bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
# Unequal curved blot/tear outlines; neither a scaled copy nor an X/star.
outlines=[
 [(-.82,.09),(-.62,.27),(-.34,.30),(-.05,.27),(.15,.38),(.43,.63),(.34,.35),(.55,.42),(.40,.18),(.12,.09),(-.04,-.07),(.02,-.32),(-.13,-.55),(-.17,-.27),(-.37,-.16),(-.61,-.20),(-.54,-.06),(-.72,-.12)],
 [(-.62,-.12),(-.48,.06),(-.25,.15),(-.16,.42),(-.06,.21),(.15,.12),(.36,.23),(.52,.31),(.40,.06),(.62,.01),(.25,-.05),(.09,-.14),(.07,-.39),(-.04,-.23),(-.24,-.18),(-.49,-.28),(-.38,-.11)]
]
# Broad curved arcs between authored controls; a few sharp tears remain.
# This affects ONLY the new secondary meshes, not the protected primary.
def curved_outline(points):
    result=[];n=len(points)
    for i in range(n):
        a,b,c,d=[Vector(points[k%n]) for k in [i-1,i,i+1,i+2]]
        for j in range(3):
            t=j/3
            q=b.lerp(c,t) if i in [4,5,11,12] else .5*((2*b)+(-a+c)*t+(2*a-5*b+4*c-d)*t*t+(-a+3*b-3*c+d)*t*t*t)
            result.append(tuple(q))
    return result
outlines=[curved_outline(o) for o in outlines]
secondary=[]
for index,outline in enumerate(outlines):
    n=len(outline);verts=[(x,y,s) for s in [-1,1] for x,y in outline]
    faces=[tuple(reversed(range(n))),tuple(n+i for i in range(n))]+[(i,(i+1)%n,(i+1)%n+n,i+n) for i in range(n)]
    mesh=bpy.data.meshes.new('Secondary_'+str(index));mesh.from_pydata(verts,[],faces);mesh.update()
    bm=bmesh.new();bm.from_mesh(mesh);bmesh.ops.triangulate(bm,faces=list(bm.faces));bmesh.ops.subdivide_edges(bm,edges=list(bm.edges),cuts=2,use_grid_fill=True);bmesh.ops.triangulate(bm,faces=list(bm.faces));bm.to_mesh(mesh);bm.free()
    obj=bpy.data.objects.new(mesh.name,mesh);bpy.context.collection.objects.link(obj);peak=[];birth=[];tear=[]
    for v in mesh.vertices:
        x,y,s=v.co;z=(.12+s*.09)+.30*math.sin(x*3+y*2+index)+.25*y
        peak.append(Vector((-x,z,y)))
        birth.append(Vector((-.18*x+.05*math.sin(y*5),z*.32,y*.23+.08*math.sin(x*4))))
        tear.append(Vector((-(x+.13*math.sin(y*5+index)),z+.22*math.sin(x*4+index),y+.12*math.sin(x*6))))
    for v,p in zip(mesh.vertices,peak):v.co=p
    bm=bmesh.new();bm.from_mesh(mesh);bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(mesh);bm.free()
    uv=mesh.uv_layers.new(name='SecondaryRestUV')
    for poly in mesh.polygons:
        poly.use_smooth=True
        for li in poly.loop_indices:
            p=peak[mesh.loops[li].vertex_index];uv.data[li].uv=(-p.x/2+.5,p.z/2+.5)
    basis=obj.shape_key_add(name='Basis');pk=obj.shape_key_add(name='Peak');tr=obj.shape_key_add(name='Tear')
    for i,v in enumerate(mesh.vertices):basis.data[i].co=birth[i];pk.data[i].co=peak[i];tr.data[i].co=tear[i];v.co=birth[i]
    mask(obj,outline,index,False);secondary.append(obj)
bpy.context.view_layer.objects.active=secondary[0]
bpy.ops.wm.save_as_mainfile(filepath=str(root/'tools/BlackFlashSecondaryRuptures.blend'))
export(secondary,folder/'BlackFlashSecondaryRuptures.fbx')
(qa/'blender-export.json').write_text(json.dumps({'blender':bpy.app.version_string,'primary':primary_stats,'secondary':stats(secondary),'secondaryOutlines':outlines,'mask':'POINT linear color R = authored patch-plane distance to outline / width; not screen-space distance'},indent=2),encoding='utf-8')
print('DIRECTIONAL_EXPORT_OK')
