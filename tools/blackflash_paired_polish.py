"""New thin/long authored profiles; legacy and violent tear keys share the same peak.
No previous model, blend file, texture or QA output is written.
"""
from pathlib import Path
import argparse,sys,json,math
import bpy,bmesh
from mathutils import Vector,Quaternion
r=Path(__file__).resolve().parents[1]
p=argparse.ArgumentParser();p.add_argument('--qa',required=True);a=p.parse_args(sys.argv[sys.argv.index('--')+1:]);q=Path(a.qa);q.mkdir(parents=True,exist_ok=False)
out=r/'unity/Assets/Shibuya/Editor/BlackFlashPairedPolish3D';out.mkdir(parents=True,exist_ok=True)
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False);bpy.context.preferences.filepaths.save_version=0
# Deliberately unequal, discontinuously changing width/depth and non-mirrored gestures.
# No transform-only stretch of the previous short bulb-root shapes.
paths=[
 ('LongRise',[(-.12,-.08,-.05,.015,.018,0),(.08,.06,.04,.16,.14,12),(.40,.22,.21,.23,.16,-28),(.72,.46,.29,.055,.09,35),(1.14,.56,.19,.17,.13,-15),(1.48,.87,.37,.038,.06,24),(1.87,.92,.52,.080,.07,-18),(2.68,1.62,.70,.001,.002,0)]),
 ('BrokenSweep',[(.10,.10,.06,.012,.015,0),(-.09,-.02,-.08,.12,.13,-22),(-.43,-.13,-.29,.19,.15,32),(-.74,-.40,-.24,.038,.07,-18),(-1.08,-.33,-.45,.12,.10,15),(-1.41,-.58,-.71,.035,.06,-30),(-2.13,-.67,-1.02,.001,.002,0)]),
 ('UpperSlash',[(-.05,.04,.09,.01,.01,0),(-.23,.34,.21,.055,.065,20),(-.48,.57,.52,.090,.075,-30),(-.43,.89,.62,.018,.04,18),(-.84,1.03,.41,.05,.06,-10),(-1.19,1.93,.86,.001,.002,0)]),
 ('ShortRebound',[(.06,-.06,.13,.014,.012,0),(.31,-.24,.44,.11,.09,22),(.42,-.49,.69,.025,.055,-20),(.35,-.70,.92,.065,.07,18),(.76,-1.32,1.17,.001,.002,0)]),
 ('DeepFissure',[(-.03,.08,-.12,.01,.01,0),(.16,.24,-.43,.07,.085,-30),(.09,.52,-.75,.12,.10,28),(.36,.57,-1.10,.022,.05,-18),(.20,.84,-1.39,.065,.09,12),(.49,1.36,-2.03,.001,.002,0)])]
N,S=61,16
def at(rows,u):
 f=u*(len(rows)-1);i=min(len(rows)-2,int(f));t=f-i;return [rows[i][k]*(1-t)+rows[i+1][k]*t for k in range(6)]
def bp(v):return Vector((-v.x,v.z,v.y))
stats=[];objects=[]
for index,(name,rows) in enumerate(paths):
 peak=[];birth=[];tear=[];violent=[];uvs=[];colors=[]
 for k in range(N):
  u=k/(N-1);row=at(rows,u);c=Vector(row[:3]);t=(Vector(at(rows,min(1,u+.002))[:3])-Vector(at(rows,max(0,u-.002))[:3])).normalized();side=t.cross(Vector((0,0,1))).normalized()
  if side.length<.1:side=t.cross(Vector((0,1,0))).normalized()
  side=Quaternion(t,math.radians(row[5]))@side;deep=t.cross(side).normalized()
  for j in range(S):
   angle=j*math.tau/S
   rag=1-.49*max(0,1-abs(u-(.28+.027*math.sin(angle*2+index)))/.025)-.58*max(0,1-abs(u-(.68+.026*math.cos(angle*3+index)))/.021)
   rag*=1+.16*math.sin(u*67+angle*3+index)*math.sin(math.pi*u)
   cross=(side*math.cos(angle)*row[3]+deep*math.sin(angle)*row[4])*rag
   v=c+cross;peak.append(bp(v));birth.append(bp(c*(.28+.12*u)+cross*.24))
   d=Vector((.19*math.sin(u*10+index),.21*math.cos(u*7+index),.25*math.sin(u*6+index)))*u
   tear.append(bp(c+d+cross*(1-.38*u)))
   # Section-specific motion is exposed after clip cuts: no elastic bridge at a break.
   section=0 if u<.32 else (1 if u<.66 else 2)
   kick=Vector((.16+.33*section,(-1 if (index+section)%2 else 1)*(.10+.23*section),(-1 if index%2 else 1)*(.18+.28*section)))
   kick*=math.sin(math.pi*u*.7)*(.55+section*.38)
   violent.append(bp(c*(1+.2*u)+kick+cross*(1-.65*u)))
   uvs.append((u,j/S));colors.append((abs(math.sin(angle)),u,.5+.5*math.cos(angle),1))
 for k,u in [(0,0),(N-1,1)]:
  for arr in [peak,birth,tear,violent]:arr.append(sum((arr[k*S+j] for j in range(S)),Vector())/S)
  uvs.append((u,.25));colors.append((1,u,0,1))
 faces=[]
 for k in range(N-1):
  for j in range(S):a=k*S+j;b=k*S+(j+1)%S;c=(k+1)*S+(j+1)%S;d=(k+1)*S+j;faces.extend([(a,b,c),(a,c,d)])
 for j in range(S):faces.extend([(N*S,(j+1)%S,j),(N*S+1,(N-1)*S+j,(N-1)*S+(j+1)%S)])
 m=bpy.data.meshes.new(name);m.from_pydata(peak,[],faces);m.update();o=bpy.data.objects.new('Polish_%02d_%s'%(index,name),m);bpy.context.collection.objects.link(o)
 bm=bmesh.new();bm.from_mesh(m);bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(m);bm.free()
 uv=m.uv_layers.new(name='PairUV');col=m.color_attributes.new(name='PairMask',type='FLOAT_COLOR',domain='POINT')
 for f in m.polygons:
  f.use_smooth=True
  for li in f.loop_indices:uv.data[li].uv=uvs[m.loops[li].vertex_index]
 for v,c in zip(col.data,colors):v.color=c
 keys=[o.shape_key_add(name=n) for n in ['Basis','Peak','Tear','ViolentTear']]
 for k in range(len(peak)):
  for key,arr in zip(keys,[birth,peak,tear,violent]):key.data[k].co=arr[k]
  m.vertices[k].co=birth[k]
 for f,p,t in [(1,0,0),(3,1,0),(10,0,1)]:keys[1].value=p;keys[3].value=t;keys[1].keyframe_insert(data_path='value',frame=f);keys[3].keyframe_insert(data_path='value',frame=f)
 bm=bmesh.new();bm.from_mesh(m);stats.append({'name':o.name,'vertices':len(bm.verts),'triangles':len(bm.faces),'nonmanifold':sum(not e.is_manifold for e in bm.edges),'pathLength':sum((Vector(rows[i+1][:3])-Vector(rows[i][:3])).length for i in range(len(rows)-1)),'maxWidth':2*max(x[3] for x in rows),'maxDepth':2*max(x[4] for x in rows)});bm.free();objects.append(o)
bpy.context.scene.render.fps=100;bpy.context.scene.frame_set(3);bpy.context.view_layer.objects.active=objects[0];bpy.ops.wm.save_as_mainfile(filepath=str(r/'tools/BlackFlashPairedPolish.blend'));bpy.context.scene.frame_set(1)
bpy.ops.export_scene.fbx(filepath=str(out/'BlackFlashPairedPolish.fbx'),object_types={'MESH'},use_mesh_modifiers=False,bake_anim=False,add_leaf_bones=False,axis_forward='-Z',axis_up='Y',bake_space_transform=True,colors_type='LINEAR')
(q/'export.json').write_text(json.dumps({'objects':stats,'paths':paths},indent=2),encoding='utf8');print('PAIRED_POLISH_EXPORT_OK',json.dumps(stats))
