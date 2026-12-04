"""Authored short ink masses and discontinuous fractures; preserves all older models."""
import argparse,json,math,sys
from pathlib import Path
import bpy,bmesh
from mathutils import Vector,Quaternion
r=Path(__file__).resolve().parents[1];p=argparse.ArgumentParser();p.add_argument('--qa',required=True);a=p.parse_args(sys.argv[sys.argv.index('--')+1:]);q=Path(a.qa);q.mkdir(parents=True,exist_ok=False)
out=r/'unity/Assets/Shibuya/Editor/BlackFlashFractured3D';out.mkdir(parents=True,exist_ok=True)
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False);bpy.context.preferences.filepaths.save_version=0
def bp(p):return Vector((-p.x,p.z,p.y))
# xyz center, half-width, half-depth, roll. Unequal notches are authored,
# never a periodic sawtooth or a radially repeated branch graph.
flows=[
('Fractured_00_CoreContact',0,[(-.47,-.29,-.12,.025,.025,-8),(-.23,-.13,.02,.53,.29,8),(.06,.03,.02,.66,.43,-12),(.28,.11,.16,.54,.31,9),(.57,.25,.10,.08,.07,-8),(.79,.30,.10,.002,.002,0)]),
('Fractured_01_CoreCross',0,[(-.52,.19,.11,.004,.004,0),(-.32,.12,.05,.40,.28,-8),(-.03,-.06,-.08,.55,.34,16),(.18,-.30,-.09,.47,.29,-20),(.32,-.56,.05,.05,.05,0),(.42,-.73,.12,.003,.003,0)]),
('Fractured_02_CoreDepth',0,[(-.25,-.18,-.62,.004,.004,0),(-.14,-.07,-.28,.38,.27,20),(.03,.05,.04,.42,.37,-15),(.12,.10,.40,.27,.23,20),(.32,.21,.60,.003,.003,0)]),
('Fractured_03_MainUpper',1,[(.18,.10,.13,.20,.13,0),(.43,.31,.10,.40,.23,-8),(.75,.45,.19,.33,.17,12),(.95,.65,.06,.11,.06,-12),(1.13,.76,.15,.20,.07,8),(1.31,.86,.03,.045,.03,0),(1.55,1.04,.08,.002,.002,0)]),
('Fractured_04_MainLeft',1,[(-.12,-.08,.18,.17,.10,0),(-.40,-.26,.20,.35,.21,8),(-.64,-.34,.32,.28,.14,-10),(-.82,-.63,.27,.10,.05,12),(-1.07,-.73,.18,.16,.06,0),(-1.28,-.85,.15,.025,.02,0),(-1.52,-.94,.10,.002,.002,0)]),
('Fractured_05_MainBack',1,[(-.15,.05,-.08,.12,.13,8),(-.36,.26,-.42,.31,.22,-10),(-.51,.42,-.72,.20,.16,5),(-.47,.60,-.94,.07,.05,0),(-.68,.72,-1.17,.002,.002,0)]),
('Fractured_06_RipUpper',2,[(.72,.53,.12,.045,.025,0),(1.04,.71,.18,.085,.035,5),(1.21,.94,.12,.018,.01,-8),(1.46,.91,.16,.034,.015,0),(1.74,1.27,.06,.002,.002,0)]),
('Fractured_07_RipLeft',2,[(-.68,-.42,.20,.026,.015,0),(-.95,-.55,.34,.065,.028,-8),(-1.14,-.78,.25,.016,.01,0),(-1.41,-.84,.40,.03,.012,0),(-1.87,-1.23,.27,.002,.002,0)]),
('Fractured_08_RipUp',2,[(.14,.39,-.10,.028,.015,0),(.17,.73,-.17,.052,.024,10),(.40,.86,-.12,.015,.01,0),(.37,1.14,-.23,.026,.015,0),(.60,1.53,-.28,.002,.002,0)]),
('Fractured_09_RipDepth',2,[(.13,-.28,.20,.025,.018,0),(.31,-.49,.48,.067,.035,-8),(.27,-.66,.73,.019,.012,0),(.49,-.88,.83,.035,.02,0),(.61,-1.17,1.11,.002,.002,0)]),
('Fractured_10_ShedRight',3,[(1.17,.51,.26,.008,.006,0),(1.28,.60,.28,.14,.065,-10),(1.48,.64,.38,.04,.026,5),(1.68,.76,.33,.002,.002,0)]),
('Fractured_11_ShedLeft',3,[(-1.13,.09,.13,.006,.004,0),(-1.24,.19,.30,.12,.05,12),(-1.42,.12,.39,.025,.018,-10),(-1.61,.22,.42,.002,.002,0)]),
('Fractured_12_ShedLower',3,[(-.46,-.76,.11,.005,.005,0),(-.62,-.87,.20,.11,.065,-15),(-.69,-1.08,.20,.02,.014,0),(-.89,-1.23,.32,.002,.002,0)]),
('Fractured_13_ShedUpper',3,[(.72,1.08,-.24,.004,.004,0),(.83,1.19,-.32,.095,.04,10),(1.01,1.29,-.28,.02,.01,-8),(1.10,1.47,-.39,.002,.002,0)])]
def at(data,u):
 f=u*(len(data)-1);i=min(len(data)-2,int(f));t=f-i
 # Linear, uneven short lobes rather than Catmull-Rom S-curves.
 return [data[i][j]*(1-t)+data[i+1][j]*t for j in range(6)]
objects=[];stats=[];rings=41;sides=12
for index,(name,role,data) in enumerate(flows):
 peak=[];birth=[];tear=[];uvs=[];colors=[];maxw=max(v[3] for v in data)
 for k in range(rings):
  u=k/(rings-1);row=at(data,u);center=Vector(row[:3]);tangent=(Vector(at(data,min(1,u+.004))[:3])-Vector(at(data,max(0,u-.004))[:3])).normalized();side=tangent.cross(Vector((0,0,1))).normalized()
  if side.length<.1:side=tangent.cross(Vector((0,1,0))).normalized()
  side=Quaternion(tangent,math.radians(row[5]))@side;deep=tangent.cross(side).normalized()
  # Four differently located, nonperiodic bites; the thick center stays filled.
  notch=1
  for pos,span,amount in [(.29,.035,.35),(.51,.045,.48),(.67,.035,.65),(.84,.03,.45)]:
   shift=.012*math.sin(index*1.7+pos*31);notch*=1-amount*max(0,1-abs(u-pos-shift)/span)*(1 if role else .45)
  for j in range(sides):
   angle=j*math.tau/sides;scallop=1-.12*max(0,math.sin(angle*3+u*29+index))*min(1,u*2)
   cross=side*math.cos(angle)*row[3]*notch*scallop+deep*math.sin(angle)*row[4]*(.85+.15*math.cos(angle*2+u*21+index))
   v=center+cross;peak.append(bp(v));birth.append(bp(Vector((v.x*.16,v.y*.14,v.z*.22))))
   # Snapped differential motion, no rolling cloth or smooth longitudinal wave.
   zone=1 if u>.62 else (-.45 if u>.31 else 0);d=Vector((.13*zone*math.cos(index*2),.15*zone*math.sin(index*1.3),.12*zone*math.cos(index*1.1)))
   tear.append(bp(center+d+cross*(1-.12*u)))
   rank=max(0,min(1,row[3]/maxw*1.7*(1-abs(math.cos(angle)))));colors.append((rank,abs(math.cos(angle)),u,1));uvs.append((u,j/sides))
 for ring,u in [(0,0),(rings-1,1)]:
  ids=range(ring*sides,(ring+1)*sides)
  for target in [peak,birth,tear]:target.append(sum((target[n] for n in ids),Vector())/sides)
  uvs.append((u,.25));colors.append((0 if u else .5,0,u,1))
 faces=[]
 for k in range(rings-1):
  for j in range(sides):a=k*sides+j;b=k*sides+(j+1)%sides;c=(k+1)*sides+(j+1)%sides;d=(k+1)*sides+j;faces.extend([(a,b,c),(a,c,d)])
 for j in range(sides):faces.extend([(rings*sides,(j+1)%sides,j),(rings*sides+1,(rings-1)*sides+j,(rings-1)*sides+(j+1)%sides)])
 mesh=bpy.data.meshes.new(name);mesh.from_pydata(peak,[],faces);mesh.update();obj=bpy.data.objects.new(name,mesh);bpy.context.collection.objects.link(obj);bm=bmesh.new();bm.from_mesh(mesh);bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(mesh);bm.free()
 uv=mesh.uv_layers.new(name='FractureUV');mask=mesh.color_attributes.new(name='FracturePriority',type='FLOAT_COLOR',domain='POINT')
 for face in mesh.polygons:
  face.use_smooth=True
  for li in face.loop_indices:uv.data[li].uv=uvs[mesh.loops[li].vertex_index]
 for v,c in zip(mask.data,colors):v.color=c
 basis=obj.shape_key_add(name='Basis');pk=obj.shape_key_add(name='Peak');tr=obj.shape_key_add(name='Tear')
 for k in range(len(peak)):basis.data[k].co=birth[k];pk.data[k].co=peak[k];tr.data[k].co=tear[k];mesh.vertices[k].co=birth[k]
 for frame,p,t in [(1,0,0),(4,1,0),(9,.15,.85),(16,0,1),(31,0,1)]:pk.value=p;tr.value=t;pk.keyframe_insert(data_path='value',frame=frame);tr.keyframe_insert(data_path='value',frame=frame)
 objects.append(obj);bm=bmesh.new();bm.from_mesh(mesh);stats.append({'name':name,'role':role,'vertices':len(bm.verts),'triangles':len(bm.faces),'nonmanifold':sum(not e.is_manifold for e in bm.edges)});bm.free()
bpy.context.scene.render.fps=100;bpy.context.scene.frame_set(4);bpy.context.view_layer.objects.active=objects[0];bpy.ops.wm.save_as_mainfile(filepath=str(r/'tools/BlackFlashFracturedRupture.blend'));bpy.context.scene.frame_set(1);bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.fbx(filepath=str(out/'BlackFlashFracturedRupture.fbx'),use_selection=True,object_types={'MESH'},use_mesh_modifiers=False,bake_anim=False,add_leaf_bones=False,axis_forward='-Z',axis_up='Y',apply_unit_scale=True,bake_space_transform=True,mesh_smooth_type='FACE',colors_type='LINEAR')
(q/'blender-export.json').write_text(json.dumps({'blender':bpy.app.version_string,'objects':stats,'authoredFlows':flows},indent=2),encoding='utf8');print('FRACTURED_EXPORT_OK',json.dumps(stats))
