"""New authored 2 broad / 3 thin strokes and optional density; old files untouched."""
from pathlib import Path
import argparse,sys,json,math
import bpy,bmesh
from mathutils import Vector,Quaternion
r=Path(__file__).resolve().parents[1];p=argparse.ArgumentParser();p.add_argument('--qa',required=True);a=p.parse_args(sys.argv[sys.argv.index('--')+1:]);q=Path(a.qa);q.mkdir(parents=True,exist_ok=False);out=r/'unity/Assets/Shibuya/Editor/BlackFlashStrokeHybrid3D';out.mkdir(parents=True,exist_ok=True)
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False);bpy.context.preferences.filepaths.save_version=0
# Center xyz, half width/depth, roll. Individual shapes, no shared branch root.
flows=[
 ('Stroke_00_BroadRise',[(-.32,-.20,.02,.018,.014,0),(-.03,.00,.03,.42,.18,-6),(.31,.20,.13,.55,.16,8),(.64,.35,.08,.20,.10,-4),(.92,.60,.23,.33,.11,6),(1.28,.74,.22,.07,.045,0),(1.74,1.13,.33,.003,.002,0)]),
 ('Stroke_01_BroadSweep',[(.30,.16,-.11,.025,.02,0),(.02,-.13,.12,.40,.20,10),(-.35,-.19,.30,.48,.17,-4),(-.67,-.40,.20,.17,.08,8),(-.89,-.42,.41,.23,.08,0),(-1.16,-.74,.38,.045,.03,0),(-1.53,-.89,.46,.002,.002,0)]),
 ('Stroke_02_ThinUpper',[(-.10,.13,-.06,.025,.02,0),(-.44,.42,-.14,.11,.055,8),(-.55,.77,-.31,.035,.025,0),(-.92,.93,-.26,.065,.03,0),(-1.20,1.38,-.48,.002,.002,0)]),
 ('Stroke_03_ThinLower',[(.07,-.11,.18,.025,.025,0),(.27,-.42,.42,.12,.055,5),(.20,-.73,.63,.03,.02,-7),(.52,-.88,.69,.055,.035,0),(.63,-1.34,.92,.002,.002,0)]),
 ('Stroke_04_ThinDepth',[(.04,.07,-.10,.02,.025,0),(.29,.20,-.47,.11,.06,-10),(.22,.44,-.83,.025,.025,0),(.52,.53,-1.05,.065,.04,0),(.49,.84,-1.55,.002,.002,0)]),
 ('Stroke_05_OptionalDensity',[(-.25,-.17,-.07,.015,.02,0),(-.07,-.06,-.04,.26,.17,-6),(.09,.04,.06,.29,.18,9),(.22,.14,.11,.13,.10,-10),(.36,.24,.13,.003,.003,0)])]
def at(data,u):
 f=u*(len(data)-1);i=min(len(data)-2,int(f));t=f-i;return [data[i][k]*(1-t)+data[i+1][k]*t for k in range(6)]
def bp(v):return Vector((-v.x,v.z,v.y))
stats=[];objects=[];rings=37;sides=12
for index,(name,data) in enumerate(flows):
 peak=[];birth=[];tear=[];uvs=[];colors=[];maxwidth=max(v[3] for v in data)
 for k in range(rings):
  u=k/(rings-1);row=at(data,u);c=Vector(row[:3]);tangent=(Vector(at(data,min(1,u+.003))[:3])-Vector(at(data,max(0,u-.003))[:3])).normalized();side=tangent.cross(Vector((0,0,1))).normalized()
  if side.length<.1:side=tangent.cross(Vector((0,1,0))).normalized()
  side=Quaternion(tangent,math.radians(row[5]))@side;deep=tangent.cross(side).normalized();notch=1
  for pos,span,amount in [(.24,.027,.35),(.43,.035,.5),(.63,.024,.65),(.79,.03,.5)]:notch*=1-amount*max(0,1-abs(u-pos-.014*math.sin(index+pos*23))/span)
  for j in range(sides):
   angle=j*math.tau/sides;cross=side*math.cos(angle)*row[3]*notch+deep*math.sin(angle)*row[4]*(.85+.15*math.cos(u*21+angle*2));v=c+cross;peak.append(bp(v))
   birth.append(bp(Vector((v.x*(.13+.08*u),v.y*.15,v.z*.23))))
   d=Vector((.17*math.sin(index*2+u*7),.20*math.cos(index+u*5),.24*math.sin(index+u*9)))*u
   tear.append(bp(c+d+cross*(1-.18*u)))
   rank=max(0,min(1,row[3]/maxwidth*1.7*(1-abs(math.cos(angle)))))
   # Coarse authored segments, not a screen-wide rim or high-frequency red speckle.
   glow=max(0,1-abs(u-(.35 if index%2==0 else .62))/.23);glow=max(glow,max(0,1-abs(u-.83)/.09)*.65)
   colors.append((rank,abs(math.cos(angle)),u,glow));uvs.append((u,j/sides))
 for ring,u in [(0,0),(rings-1,1)]:
  ids=range(ring*sides,(ring+1)*sides)
  for v in [peak,birth,tear]:v.append(sum((v[i] for i in ids),Vector())/sides)
  uvs.append((u,.25));colors.append((0 if u else .5,0,u,0))
 faces=[]
 for k in range(rings-1):
  for j in range(sides):a=k*sides+j;b=k*sides+(j+1)%sides;c=(k+1)*sides+(j+1)%sides;d=(k+1)*sides+j;faces.extend([(a,b,c),(a,c,d)])
 for j in range(sides):faces.extend([(rings*sides,(j+1)%sides,j),(rings*sides+1,(rings-1)*sides+j,(rings-1)*sides+(j+1)%sides)])
 m=bpy.data.meshes.new(name);m.from_pydata(peak,[],faces);m.update();o=bpy.data.objects.new(name,m);bpy.context.collection.objects.link(o);bm=bmesh.new();bm.from_mesh(m);bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(m);bm.free();uv=m.uv_layers.new(name='StrokeUV');mask=m.color_attributes.new(name='StrokeMask',type='FLOAT_COLOR',domain='POINT')
 for face in m.polygons:
  face.use_smooth=True
  for li in face.loop_indices:uv.data[li].uv=uvs[m.loops[li].vertex_index]
 for v,c in zip(mask.data,colors):v.color=c
 basis=o.shape_key_add(name='Basis');pk=o.shape_key_add(name='Peak');tr=o.shape_key_add(name='Tear')
 for k in range(len(peak)):basis.data[k].co=birth[k];pk.data[k].co=peak[k];tr.data[k].co=tear[k];m.vertices[k].co=birth[k]
 for frame,p,t in [(1,0,0),(4,1,0),(10,0,1)]:pk.value=p;tr.value=t;pk.keyframe_insert(data_path='value',frame=frame);tr.keyframe_insert(data_path='value',frame=frame)
 objects.append(o);bm=bmesh.new();bm.from_mesh(m);stats.append({'name':name,'vertices':len(bm.verts),'triangles':len(bm.faces),'nonmanifold':sum(not e.is_manifold for e in bm.edges)});bm.free()
bpy.context.scene.render.fps=100;bpy.context.scene.frame_set(4);bpy.context.view_layer.objects.active=objects[0];bpy.ops.wm.save_as_mainfile(filepath=str(r/'tools/BlackFlashStrokeHybrid.blend'));bpy.context.scene.frame_set(1)
bpy.ops.export_scene.fbx(filepath=str(out/'BlackFlashStrokeHybrid.fbx'),use_selection=False,object_types={'MESH'},use_mesh_modifiers=False,bake_anim=False,add_leaf_bones=False,axis_forward='-Z',axis_up='Y',apply_unit_scale=True,bake_space_transform=True,colors_type='LINEAR')
(q/'export.json').write_text(json.dumps({'blender':bpy.app.version_string,'objects':stats,'authoredPaths':flows},indent=2),encoding='utf8');print('STROKE_EXPORT_OK',json.dumps(stats))
