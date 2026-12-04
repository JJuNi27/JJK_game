"""Author a NEW closed 3D rupture with Birth/Peak/Tear morphs in Blender.

Run Blender --background --factory-startup --python this.py -- --qa <new folder>.
Does not load, modify or copy the earlier static Peak Mass model or artwork.
FBX carries morph targets; Unity owns the editable playback curves/separation.
"""
import argparse
import json
import math
import sys
from pathlib import Path

import bpy
import bmesh
from mathutils import Vector

ROOT = Path(__file__).resolve().parents[1]
parser = argparse.ArgumentParser()
parser.add_argument("--qa", required=True)
args = parser.parse_args(sys.argv[sys.argv.index("--") + 1:])
qa = Path(args.qa).resolve()
qa.mkdir(parents=True, exist_ok=True)
asset = ROOT / "unity/Assets/Shibuya/Editor/BlackFlashBurst3D/BlackFlashBurst3D.fbx"
asset.parent.mkdir(parents=True, exist_ok=True)
bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete(use_global=False)
bpy.context.scene.unit_settings.system = "METRIC"
bpy.context.scene.unit_settings.scale_length = 1
bpy.context.scene.render.fps = 100
bpy.context.scene.frame_start = 1
bpy.context.scene.frame_end = 35
bpy.context.preferences.filepaths.save_version = 0


def bpoint(v):
    # Same measured FBX orientation as the preceding static pipeline, not its mesh.
    return Vector((-v.x, v.z, v.y))


# Explicit irregular outlines, NOT equally spaced radial rays. Unequal mass on
# the left, one principal rising slash, a low torn curl and two depth folds.
# Each is a closed curved volume with a different depth/bend/orientation.
shapes = [
    ("Rupture_00_WestMass", -.16, .23, .28, [
        (-1.75,.55),(-1.33,.47),(-1.62,.79),(-1.12,.64),(-1.18,1.04),
        (-.83,.76),(-.67,1.01),(-.50,.55),(-.28,.67),(-.23,.28),
        (.22,.34),(.34,.07),(.05,-.13),(.25,-.35),(-.21,-.42),
        (-.43,-.72),(-.60,-.46),(-.94,-.67),(-.86,-.32),(-1.30,-.48),
        (-1.12,-.14),(-1.65,-.22),(-1.32,.04),(-1.78,.14),(-1.42,.29)]),
    ("Rupture_01_RisingTear", .12, .14, -.28, [
        (-.13,.04),(.12,.52),(.36,.48),(.38,.86),(.63,.77),(.91,1.29),
        (.83,.91),(1.18,1.40),(1.13,1.12),(1.63,1.78),(1.48,1.39),
        (2.02,1.99),(1.46,1.12),(1.42,.91),(1.11,.92),(1.02,.59),
        (.76,.66),(.69,.29),(.42,.31),(.29,-.08),(.07,-.17)]),
    ("Rupture_02_LowCurl", .30, .17, .30, [
        (-.49,.10),(-.10,.24),(.14,.05),(.57,.02),(.43,-.23),(.81,-.34),
        (.44,-.42),(.65,-.75),(.25,-.61),(.21,-1.03),(-.03,-.78),
        (-.35,-1.34),(-.25,-.84),(-.64,-1.01),(-.46,-.62),(-.81,-.69),
        (-.55,-.32),(-.86,-.22)]),
    ("Rupture_03_RearFold", .66, .24, -.42, [
        (-.69,-.12),(-.49,.23),(-.73,.52),(-.36,.43),(-.17,.86),
        (-.08,.54),(.36,.91),(.27,.54),(.66,.52),(.44,.26),(.81,.15),
        (.43,-.04),(.49,-.39),(.17,-.25),(-.03,-.60),(-.15,-.28),(-.51,-.42)]),
    ("Rupture_04_FrontRip", -.69, .17, .34, [
        (-.83,.34),(-.36,.27),(-.16,.62),(-.10,.24),(.32,.31),(.21,.02),
        (.62,-.15),(.22,-.19),(.34,-.54),(-.02,-.32),(-.32,-.67),
        (-.29,-.27),(-.61,-.34),(-.49,-.06),(-.83,.05)]),
    ("Rupture_05_ShedWest", -.40, .10, .10, [
        (-1.59,.87),(-1.37,1.01),(-1.47,1.18),(-1.70,1.43),(-1.61,1.12),(-1.81,1.12)]),
    ("Rupture_06_ShedRight", .32, .09, -.12, [
        (1.17,-.05),(1.42,.01),(1.66,-.15),(1.40,-.17),(1.22,-.34),(1.29,-.18)]),
    ("Rupture_07_ShedLow", .11, .08, .12, [
        (-.87,-1.10),(-.66,-.98),(-.72,-1.25),(-1.03,-1.53),(-.87,-1.24)]),
]


def build(index, name, depth, thickness, bend, outline):
    n = len(outline)
    vertices = [(x,y,s) for s in [-1,1] for x,y in outline]
    faces = [tuple(reversed(range(n))), tuple(n+i for i in range(n))]
    faces += [(i,(i+1)%n,(i+1)%n+n,i+n) for i in range(n)]
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(vertices, [], faces)
    mesh.update()
    bm = bmesh.new(); bm.from_mesh(mesh)
    bmesh.ops.triangulate(bm, faces=list(bm.faces))
    bmesh.ops.subdivide_edges(bm, edges=list(bm.edges), cuts=2, use_grid_fill=True)
    bmesh.ops.triangulate(bm, faces=list(bm.faces))
    bm.to_mesh(mesh); bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    peak = []
    for v in mesh.vertices:
        x,y,s = v.co
        # Nonparallel curved front/back surfaces; no image cards or uniform extrusion.
        z = depth + bend*math.sin(x*1.8+y*1.3) + .10*x*y + s*thickness*(.75+.25*math.sin(x*3.7-y*2.1+index))
        if index == 3:
            z += .57*y; x += .18*y
        if index == 4:
            z -= .47*x; y += .12*x
        peak.append(Vector((x,y,z)))
    # Mesh coordinates use Birth as Basis. Its unequal compression and folds
    # cannot be reproduced by one root scale curve.
    birth, torn = [], []
    for p in peak:
        x,y,z = p
        birth.append(Vector((x*.21 + .10*math.sin(y*3+index)*z,
                             y*.27 + .07*math.sin(x*4-index),
                             z*.40 + .22*x*math.sin(index*1.1))))
        torn.append(Vector((x + .20*math.sin(y*4.4+index)*(.25+abs(x)),
                            y + .13*math.sin(x*5-index)*(.3+abs(y)),
                            z + .29*math.sin(x*2.2+y*2+index) + .12*y*math.cos(index))))
    for v,p in zip(mesh.vertices, peak): v.co = bpoint(p)
    bm = bmesh.new(); bm.from_mesh(mesh)
    bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))
    bm.to_mesh(mesh); bm.free()
    uv = mesh.uv_layers.new(name="StableRuptureUV")
    for poly in mesh.polygons:
        poly.use_smooth = True
        for li in poly.loop_indices:
            p = peak[mesh.loops[li].vertex_index]
            uv.data[li].uv = (p.x/5+.5,p.y/5+.5)
    basis = obj.shape_key_add(name="Basis", from_mix=False)
    key_peak = obj.shape_key_add(name="Peak", from_mix=False)
    key_tear = obj.shape_key_add(name="Tear", from_mix=False)
    for i in range(len(mesh.vertices)):
        basis.data[i].co = bpoint(birth[i])
        key_peak.data[i].co = bpoint(peak[i])
        key_tear.data[i].co = bpoint(torn[i])
        mesh.vertices[i].co = bpoint(birth[i])
    # Previewable Blender shape-key animation; Unity uses the exported targets
    # with its own Korean Data Asset curves, not a baked FBX timing clip.
    for frame,p,t in [(1,0,0),(6,1,0),(11,.65,.35),(18,0,1),(35,0,1)]:
        key_peak.value=p; key_tear.value=t
        key_peak.keyframe_insert(data_path="value",frame=frame)
        key_tear.keyframe_insert(data_path="value",frame=frame)
    key_peak.value=0; key_tear.value=0
    return obj


objects = [build(i,*row) for i,row in enumerate(shapes)]
bpy.context.scene.frame_set(6)
bpy.context.view_layer.objects.active=objects[0]
bpy.ops.wm.save_as_mainfile(filepath=str(ROOT/"tools/BlackFlashBurst3D.blend"))
bpy.context.scene.frame_set(1)
bpy.ops.object.select_all(action="DESELECT")
for obj in objects: obj.select_set(True)
bpy.ops.export_scene.fbx(filepath=str(asset),use_selection=True,object_types={"MESH"},
    use_mesh_modifiers=False,bake_anim=False,add_leaf_bones=False,axis_forward="-Z",axis_up="Y",
    apply_unit_scale=True,bake_space_transform=True,mesh_smooth_type="FACE")
stats=[]
for obj in objects:
    bm=bmesh.new();bm.from_mesh(obj.data)
    stats.append({"name":obj.name,"vertices":len(bm.verts),"triangles":len(bm.faces),
        "nonmanifold":sum(not e.is_manifold for e in bm.edges),
        "shapeKeys":list(obj.data.shape_keys.key_blocks.keys()),
        "peakMaximumDelta":max((obj.data.shape_keys.key_blocks['Peak'].data[i].co-v.co).length for i,v in enumerate(obj.data.vertices))})
    bm.free()
(qa/"blender-export.json").write_text(json.dumps({"blender":bpy.app.version_string,"fbx":str(asset),
    "objects":stats,"timingOwner":"Unity profile; FBX morph targets, not an imported animation clip",
    "authoredOutlines":shapes},indent=2),encoding="utf-8")
print("BURST_EXPORT "+json.dumps(stats))
