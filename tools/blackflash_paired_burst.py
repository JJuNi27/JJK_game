"""Independent, authored solid rupture paths. Existing R&D sources are never written."""
from pathlib import Path
import argparse,sys,json,math
import bpy,bmesh
from mathutils import Vector,Quaternion
r=Path(__file__).resolve().parents[1]
p=argparse.ArgumentParser();p.add_argument('--qa',required=True);a=p.parse_args(sys.argv[sys.argv.index('--')+1:]);q=Path(a.qa);q.mkdir(parents=True,exist_ok=False)
out=r/'unity/Assets/Shibuya/Editor/BlackFlashPaired3D';out.mkdir(parents=True,exist_ok=True)
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False);bpy.context.preferences.filepaths.save_version=0
# XYZ center / half width / half depth / twist. Five distinct authored gestures.
paths=[
 [('BroadRise'),[(-.22,-.12,-.06,.025,.025,0),(.04,.02,.01,.34,.27,12),(.30,.25,.18,.46,.25,-15),(.53,.43,.23,.24,.22,31),(.86,.54,.10,.32,.16,-5),(1.04,.82,.32,.10,.11,25),(1.53,1.16,.50,.001,.002,0)]],
 [('BroadRecoil'),[(.16,.12,.07,.02,.02,0),(-.06,.01,-.10,.30,.24,-20),(-.38,-.09,-.20,.39,.22,18),(-.62,-.27,-.06,.15,.17,-32),(-.86,-.24,-.26,.27,.15,10),(-1.02,-.55,-.43,.045,.07,15),(-1.38,-.78,-.59,.001,.002,0)]],
 [('UpperShard'),[(-.11,.08,.08,.02,.02,0),(-.34,.28,.30,.14,.12,0),(-.41,.60,.43,.075,.10,35),(-.73,.84,.33,.12,.08,-20),(-.80,1.34,.51,.001,.002,0)]],
 [('LowerSpurt'),[(.06,-.09,.13,.02,.02,0),(.32,-.25,.39,.16,.12,20),(.38,-.56,.61,.055,.09,-10),(.27,-.81,.82,.09,.08,15),(.61,-1.26,.98,.001,.002,0)]],
 [('DepthRip'),[(-.04,.10,-.15,.02,.02,0),(.18,.32,-.45,.17,.12,-30),(.08,.46,-.77,.055,.10,5),(.28,.73,-.99,.105,.10,40),(.12,1.02,-1.48,.001,.002,0)]]]
N,S=45,16
def at(rows,u):
 f=u*(len(rows)-1);i=min(len(rows)-2,int(f));t=f-i;return [rows[i][k]*(1-t)+rows[i+1][k]*t for k in range(6)]
def bp(v):return Vector((-v.x,v.z,v.y))
stats=[];objects=[]
for index,(name,rows) in enumerate(paths):
 peak=[];birth=[];tear=[];uvs=[];colors=[]
 for k in range(N):
  u=k/(N-1);row=at(rows,u);c=Vector(row[:3]);t=(Vector(at(rows,min(1,u+.002))[:3])-Vector(at(rows,max(0,u-.002))[:3])).normalized();side=t.cross(Vector((0,0,1))).normalized()
  if side.length<.1:side=t.cross(Vector((0,1,0))).normalized()
  side=Quaternion(t,math.radians(row[5]))@side;deep=t.cross(side).normalized()
  for j in range(S):
   angle=j*math.tau/S
   # Asymmetric torn outline; broad valleys rather than repeated saw teeth.
   rag=1-.46*max(0,1-abs(u-(.31+.025*math.sin(angle*2+index)))/.035)-.53*max(0,1-abs(u-(.66+.035*math.cos(angle*3+index)))/.028)
   rag*=1+.12*math.sin(u*53+angle*3+index)*math.sin(math.pi*u)
   cross=(side*math.cos(angle)*row[3]+deep*math.sin(angle)*row[4])*rag
   v=c+cross;peak.append(bp(v));birth.append(bp(v*.19))
   d=Vector((.19*math.sin(u*10+index),.21*math.cos(u*7+index),.25*math.sin(u*6+index)))*u
   tear.append(bp(c+d+cross*(1-.38*u)));uvs.append((u,j/S));colors.append((abs(math.sin(angle)),u,.5+.5*math.cos(angle),1))
 for k,u in [(0,0),(N-1,1)]:
  for arr in [peak,birth,tear]:arr.append(sum((arr[k*S+j] for j in range(S)),Vector())/S)
  uvs.append((u,.25));colors.append((1,u,0,1))
 faces=[]
 for k in range(N-1):
  for j in range(S):a=k*S+j;b=k*S+(j+1)%S;c=(k+1)*S+(j+1)%S;d=(k+1)*S+j;faces.extend([(a,b,c),(a,c,d)])
 for j in range(S):faces.extend([(N*S,(j+1)%S,j),(N*S+1,(N-1)*S+j,(N-1)*S+(j+1)%S)])
 m=bpy.data.meshes.new(name);m.from_pydata(peak,[],faces);m.update();o=bpy.data.objects.new('Pair_%02d_%s'%(index,name),m);bpy.context.collection.objects.link(o)
 bm=bmesh.new();bm.from_mesh(m);bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(m);bm.free()
 uv=m.uv_layers.new(name='PairUV');col=m.color_attributes.new(name='PairMask',type='FLOAT_COLOR',domain='POINT')
 for face in m.polygons:
  face.use_smooth=True
  for li in face.loop_indices:uv.data[li].uv=uvs[m.loops[li].vertex_index]
 for v,c in zip(col.data,colors):v.color=c
 bs=o.shape_key_add(name='Basis');pk=o.shape_key_add(name='Peak');tr=o.shape_key_add(name='Tear')
 for k in range(len(peak)):bs.data[k].co=birth[k];pk.data[k].co=peak[k];tr.data[k].co=tear[k];m.vertices[k].co=birth[k]
 for f,p,t in [(1,0,0),(4,1,0),(10,0,1)]:pk.value=p;tr.value=t;pk.keyframe_insert(data_path='value',frame=f);tr.keyframe_insert(data_path='value',frame=f)
 bm=bmesh.new();bm.from_mesh(m);stats.append({'name':o.name,'vertices':len(bm.verts),'triangles':len(bm.faces),'nonmanifold':sum(not e.is_manifold for e in bm.edges)});bm.free();objects.append(o)
bpy.context.scene.render.fps=100;bpy.context.scene.frame_set(4);bpy.context.view_layer.objects.active=objects[0];bpy.ops.wm.save_as_mainfile(filepath=str(r/'tools/BlackFlashPairedBurst.blend'));bpy.context.scene.frame_set(1)
bpy.ops.export_scene.fbx(filepath=str(out/'BlackFlashPairedBurst.fbx'),object_types={'MESH'},use_mesh_modifiers=False,bake_anim=False,add_leaf_bones=False,axis_forward='-Z',axis_up='Y',bake_space_transform=True,colors_type='LINEAR')
(q/'export.json').write_text(json.dumps({'objects':stats,'authoredPaths':paths},indent=2),encoding='utf8');print('PAIRED_EXPORT_OK',json.dumps(stats))
