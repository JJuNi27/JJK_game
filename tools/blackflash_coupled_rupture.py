"""Authored NEW ink-flow volumes for the independent L2/L3 coupled study.
Blender --background --factory-startup --python this.py -- --qa <new directory>
No old geometry, outline list, atlas pixels, .blend or FBX is modified/reused.
"""
import argparse,json,math,sys
from pathlib import Path
import bpy,bmesh
from mathutils import Vector,Quaternion
root=Path(__file__).resolve().parents[1];parser=argparse.ArgumentParser();parser.add_argument('--qa',required=True)
args=parser.parse_args(sys.argv[sys.argv.index('--')+1:]);qa=Path(args.qa);qa.mkdir(parents=True,exist_ok=False)
out=root/'unity/Assets/Shibuya/Editor/BlackFlashCoupled3D';out.mkdir(parents=True,exist_ok=True)
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
bpy.context.scene.unit_settings.system='METRIC';bpy.context.scene.unit_settings.scale_length=1;bpy.context.preferences.filepaths.save_version=0
def bp(p):return Vector((-p.x,p.z,p.y))
# Center, half-width, half-depth, roll. Wide, unequal lobes flow into long tails;
# there is no sphere, radial ray fan, sawtooth polygon or old branch graph.
flows=[
 ('Coupled_00_MainFlow',0,[(-.28,-.25,-.08,.20,.08,0),(.12,.02,.05,.62,.18,12),(.38,.28,.28,.52,.22,-22),(.78,.45,.18,.35,.16,37),(1.05,.81,.42,.20,.12,-15),(1.42,1.04,.02,.10,.07,30),(1.70,1.43,.25,.055,.035,8),(2.12,1.59,.10,.003,.002,0)]),
 ('Coupled_01_CounterFlow',0,[(.15,-.08,.18,.25,.12,0),(-.18,.14,.35,.58,.22,-25),(-.58,.10,.20,.52,.18,15),(-.95,-.08,-.05,.34,.14,35),(-1.15,-.43,.22,.16,.11,-30),(-1.54,-.65,-.05,.07,.04,10),(-1.92,-1.10,.12,.003,.002,0)]),
 ('Coupled_02_DepthFold',0,[(0,0,0,.30,.15,30),(-.14,-.25,-.10,.45,.20,-40),(-.38,-.52,-.48,.32,.19,15),(-.22,-.83,-.65,.20,.12,65),(-.45,-1.04,-.38,.08,.07,-20),(-.70,-1.28,-.56,.003,.002,0)]),
 ('Coupled_03_UpperSplit',1,[(.55,.45,.19,.065,.025,0),(.70,.77,.32,.10,.04,15),(.54,1.03,.08,.07,.03,-20),(.91,1.18,-.20,.05,.025,25),(.82,1.47,-.35,.026,.018,-20),(1.12,1.78,-.20,.002,.001,0)]),
 ('Coupled_04_LeftSplit',1,[(-.45,-.18,.18,.045,.025,0),(-.82,-.17,.42,.085,.035,20),(-.98,-.38,.68,.054,.025,-35),(-1.30,-.30,.54,.035,.02,18),(-1.60,-.53,.80,.002,.001,0)]),
 ('Coupled_05_ShedUpper',2,[(.80,.70,.30,.028,.015,0),(1.06,.84,.25,.13,.045,20),(1.24,.79,.15,.03,.015,-15),(1.40,.97,.26,.002,.001,0)]),
 ('Coupled_06_ShedLeft',2,[(-.85,.08,.18,.02,.012,0),(-1.05,.21,.35,.12,.045,-20),(-1.25,.11,.28,.035,.02,15),(-1.47,.26,.42,.002,.001,0)])
]
def at(data,u):
    f=u*(len(data)-1);i=min(len(data)-2,int(f));t=f-i
    # Broad bends are smooth; tail turns keep unequal sharp direction changes.
    values=[]
    for axis in range(6):
        a,b,c,d=[data[max(0,min(len(data)-1,k))][axis] for k in [i-1,i,i+1,i+2]]
        value=.5*(2*b+(-a+c)*t+(2*a-5*b+4*c-d)*t*t+(-a+3*b-3*c+d)*t*t*t)
        if axis in [3,4]:value=max(.001,value)
        values.append(value)
    return values
objects=[];stats=[];rings=33;sides=12
for index,(name,role,data) in enumerate(flows):
    peak=[];birth=[];tear=[];uvs=[];colors=[];maxwidth=max(d[3] for d in data)
    for i in range(rings):
        u=i/(rings-1);row=at(data,u);center=Vector(row[:3]);before=Vector(at(data,max(0,u-.002))[:3]);after=Vector(at(data,min(1,u+.002))[:3]);tangent=(after-before).normalized()
        side=tangent.cross(Vector((0,0,1))).normalized()
        if side.length<.1:side=tangent.cross(Vector((0,1,0))).normalized()
        side=Quaternion(tangent,math.radians(row[5]))@side;depth=tangent.cross(side).normalized()
        for j in range(sides):
            a=j*math.tau/sides;uneven=.90+.10*math.sin(a*3+u*17+index*1.7)
            cross=side*math.cos(a)*row[3]*uneven+depth*math.sin(a)*row[4]*(.85+.15*math.cos(u*13+a))
            p=center+cross;peak.append(bp(p))
            # Birth is a folded, anisotropically compressed impact, not root scaling.
            b=Vector((p.x*(.10+.07*u),p.y*.18+.065*math.sin(u*9+index),p.z*.32+.08*p.x*math.sin(index+u*3)));birth.append(bp(b))
            displacement=Vector((.15*math.sin(u*13+index)*u,.20*math.sin(u*9+index*1.7)*u,.26*math.sin(u*11+index)*u))
            t=center+displacement+Quaternion(tangent,math.radians(30*math.sin(u*8+index)))@cross*(1-.23*u);tear.append(bp(t))
            rank=max(0,min(1,(row[3]/maxwidth)*1.7*(1-abs(math.cos(a)))))
            colors.append((rank,abs(math.cos(a)),u,1));uvs.append((u,j/sides))
    # Closed caps retain the same target count for every morph.
    for ring,u in [(0,0),(rings-1,1)]:
        ids=range(ring*sides,(ring+1)*sides)
        peak.append(sum((peak[k] for k in ids),Vector())/sides);birth.append(sum((birth[k] for k in ids),Vector())/sides);tear.append(sum((tear[k] for k in ids),Vector())/sides);uvs.append((u,.25));colors.append((0 if u else .5,0,u,1))
    faces=[]
    for i in range(rings-1):
        for j in range(sides):a=i*sides+j;b=i*sides+(j+1)%sides;c=(i+1)*sides+(j+1)%sides;d=(i+1)*sides+j;faces.extend([(a,b,c),(a,c,d)])
    for j in range(sides):faces.extend([(rings*sides,(j+1)%sides,j),(rings*sides+1,(rings-1)*sides+j,(rings-1)*sides+(j+1)%sides)])
    mesh=bpy.data.meshes.new(name);mesh.from_pydata(peak,[],faces);mesh.update();obj=bpy.data.objects.new(name,mesh);bpy.context.collection.objects.link(obj)
    bm=bmesh.new();bm.from_mesh(mesh);bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(mesh);bm.free()
    uv=mesh.uv_layers.new(name='FlowPathUV');mask=mesh.color_attributes.new(name='CoupledPriority',type='FLOAT_COLOR',domain='POINT')
    for poly in mesh.polygons:
        poly.use_smooth=True
        for li in poly.loop_indices:uv.data[li].uv=uvs[mesh.loops[li].vertex_index]
    for v,c in zip(mask.data,colors):v.color=c
    basis=obj.shape_key_add(name='Basis');pk=obj.shape_key_add(name='Peak');tr=obj.shape_key_add(name='Tear')
    for i in range(len(peak)):basis.data[i].co=birth[i];pk.data[i].co=peak[i];tr.data[i].co=tear[i];mesh.vertices[i].co=birth[i]
    for frame,p,t in [(1,0,0),(5,1,0),(10,.2,.8),(17,0,1),(31,0,1)]:
        pk.value=p;tr.value=t;pk.keyframe_insert(data_path='value',frame=frame);tr.keyframe_insert(data_path='value',frame=frame)
    objects.append(obj);bm=bmesh.new();bm.from_mesh(mesh);stats.append({'name':name,'role':role,'vertices':len(bm.verts),'triangles':len(bm.faces),'nonmanifold':sum(not e.is_manifold for e in bm.edges)});bm.free()
bpy.context.scene.render.fps=100;bpy.context.scene.frame_set(5);bpy.context.view_layer.objects.active=objects[0]
bpy.ops.wm.save_as_mainfile(filepath=str(root/'tools/BlackFlashCoupledRupture.blend'))
bpy.context.scene.frame_set(1);bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.fbx(filepath=str(out/'BlackFlashCoupledRupture.fbx'),use_selection=True,object_types={'MESH'},use_mesh_modifiers=False,bake_anim=False,add_leaf_bones=False,axis_forward='-Z',axis_up='Y',apply_unit_scale=True,bake_space_transform=True,mesh_smooth_type='FACE',colors_type='LINEAR')
(qa/'blender-export.json').write_text(json.dumps({'blender':bpy.app.version_string,'objects':stats,'authoredFlows':flows,'mask':'R border/core priority; G across-width rank; B length path; shared by L2 and L3'},indent=2),encoding='utf-8')
print('COUPLED_EXPORT_OK',json.dumps(stats))
