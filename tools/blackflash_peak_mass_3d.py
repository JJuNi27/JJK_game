"""Blender-authored static Peak Mass study. Run with Blender --background --python.

Authored stations are in Unity coordinates (x right, y up, z depth). No atlas
tracing/extrusion, random branch graph, sphere core, animation, or runtime mesh
generator. This script owns only its new .blend/.fbx and the supplied QA folder.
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
asset = ROOT / "unity/Assets/Shibuya/Editor/BlackFlashPeakMass3D/BlackFlashPeakMass3D.fbx"
source = ROOT / "tools/BlackFlashPeakMass3D.blend"
qa.mkdir(parents=True, exist_ok=True)
asset.parent.mkdir(parents=True, exist_ok=True)
bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete(use_global=False)
bpy.context.scene.unit_settings.system = "METRIC"
bpy.context.scene.unit_settings.scale_length = 1.0
bpy.context.preferences.filepaths.save_version = 0


def blender_point(p):
    return (p.x, -p.z, p.y)


def tear(name, stations, phase=0):
    """A closed, asymmetric lens with explicitly authored 3D stations.

    The twelve-sided section carries unequal lips. Its broad axis twists through
    space rather than lying on a common image plane. Stations store xyz,width,
    depth,roll; they are design data, not randomly distributed radial rays.
    """
    vertices, faces = [], []
    count = 12
    for j, row in enumerate(stations):
        p = Vector(row[:3])
        before = Vector(stations[max(0, j - 1)][:3])
        after = Vector(stations[min(len(stations) - 1, j + 1)][:3])
        tangent = (after - before).normalized()
        side = Vector((-tangent.y, tangent.x, 0))
        if side.length < .1:
            side = Vector((1, 0, 0))
        side.normalize()
        normal = tangent.cross(side).normalized()
        angle = math.radians(row[5])
        axis = side * math.cos(angle) + normal * math.sin(angle)
        thickness = tangent.cross(axis).normalized()
        for k in range(count):
            a = k * math.tau / count
            # Deliberately unequal lips; bounded contour cuts, not surface noise.
            lip = [1, .83, .9, 1, .74, .88, .92, 1.12, .83, 1, .91, 1.08][(k + phase + j) % count]
            q = p + axis * (math.cos(a) * row[3] * lip) + thickness * (math.sin(a) * row[4])
            vertices.append(blender_point(q))
        if j:
            for k in range(count):
                a = (j - 1) * count + k
                b = (j - 1) * count + (k + 1) % count
                c = j * count + (k + 1) % count
                d = j * count + k
                faces.append((a, b, c, d))
    faces.append(tuple(reversed(range(count))))
    faces.append(tuple((len(stations) - 1) * count + k for k in range(count)))
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(vertices, [], faces)
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    bm = bmesh.new()
    bm.from_mesh(mesh)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()
    return obj


# One broad western mass, a rising tear, and unequal lower/depth folds. These
# carry the peak reference's hierarchy without reproducing an X-shaped fan.
definitions = [
    ("WesternInkMass", [
        (.12, -.02, .04, .19, .22, -8),
        (-.32, .15, -.04, .54, .43, -15),
        (-.75, .31, -.24, .60, .41, -32),
        (-1.13, .48, -.37, .43, .31, -24),
        (-1.39, .76, -.24, .32, .18, 8),
        (-1.72, 1.14, -.02, .025, .025, 25),
    ]),
    ("AscendingRupture", [
        (-.12, -.16, .07, .18, .21, 16),
        (.21, .27, .14, .46, .35, 12),
        (.59, .71, .30, .36, .27, -16),
        (.94, 1.06, .53, .25, .18, -35),
        (1.24, 1.46, .65, .17, .11, -16),
        (1.59, 1.86, .53, .08, .055, 10),
        (1.98, 2.29, .44, .009, .009, 0),
    ]),
    ("LowerSweptFold", [
        (.14, .12, .11, .18, .20, -10),
        (-.18, -.24, .36, .47, .33, -30),
        (-.56, -.60, .60, .34, .28, -52),
        (-.94, -.88, .81, .24, .21, -30),
        (-1.34, -1.22, .96, .13, .10, -12),
        (-1.89, -1.77, 1.02, .008, .008, 0),
    ]),
    ("LowRightTornLip", [
        (-.14, .11, -.14, .12, .16, 8),
        (.28, -.14, -.34, .40, .32, 15),
        (.72, -.36, -.60, .31, .20, 42),
        (1.04, -.66, -.71, .19, .10, 62),
        (1.40, -.84, -.61, .008, .008, 20),
    ]),
    ("RearRuptureFold", [
        (-.3, -.18, .25, .13, .17, 18),
        (-.10, .06, -.28, .49, .36, 26),
        (.04, .34, -.76, .42, .29, 52),
        (.30, .53, -1.21, .24, .18, 72),
        (.56, .69, -1.79, .012, .012, 60),
    ]),
    ("WesternRaggedLip", [
        (-.48, .19, -.11, .20, .16, -22),
        (-.89, -.03, -.30, .22, .13, -35),
        (-1.26, -.14, -.44, .13, .075, -20),
        (-1.61, -.05, -.48, .006, .006, 0),
    ]),
]
parts = [tear(name, rows, i) for i, (name, rows) in enumerate(definitions)]
bpy.ops.object.select_all(action="DESELECT")
for obj in parts:
    obj.select_set(True)
bpy.context.view_layer.objects.active = parts[0]
bpy.ops.object.join()
body = bpy.context.object
body.name = "PeakMass_MainRupture"
# Voxel union joins intersecting authored volumes. It is not a runtime growth
# algorithm; the resulting mesh is exported once and remains entirely static.
mod = body.modifiers.new("Authored volume union", "REMESH")
mod.mode = "VOXEL"
mod.voxel_size = .027
mod.use_smooth_shade = True
bpy.ops.object.modifier_apply(modifier=mod.name)
mod = body.modifiers.new("Retain ragged silhouette", "DECIMATE")
mod.ratio = .32
bpy.ops.object.modifier_apply(modifier=mod.name)

# Short, unequal edge nicks in the broad western mass. Cutters open outward;
# they do not generate repeated holes or a ring of spikes.
for i, (pos, size, rotation) in enumerate([
    ((-.98, .68, -.24), (.30, .055, .65), -24),
    ((-.88, -.13, -.18), (.29, .050, .62), 25),
    ((.64, .79, .32), (.25, .035, .58), -31),
]):
    bpy.ops.mesh.primitive_cube_add(size=2, location=blender_point(Vector(pos)))
    cutter = bpy.context.object
    cutter.name = "TemporaryLipCut"
    cutter.scale = (size[0], size[2], size[1])
    cutter.rotation_euler.y = -math.radians(rotation)
    bpy.context.view_layer.objects.active = body
    mod = body.modifiers.new("Torn lip " + str(i), "BOOLEAN")
    mod.operation = "DIFFERENCE"
    mod.solver = "EXACT"
    mod.object = cutter
    bpy.ops.object.modifier_apply(modifier=mod.name)
    bpy.data.objects.remove(cutter, do_unlink=True)


def carve_notch(label, outline, near, far, drift):
    """Authored concave cut through unequal depth planes, never a repeated fan."""
    verts = [blender_point(Vector((x, y, near))) for x, y in outline]
    verts += [blender_point(Vector((x + drift[0], y + drift[1], far))) for x, y in outline]
    n = len(outline)
    faces = [tuple(reversed(range(n))), tuple(n + k for k in range(n))]
    faces += [(k, (k + 1) % n, (k + 1) % n + n, k + n) for k in range(n)]
    mesh = bpy.data.meshes.new(label)
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    cut = bpy.data.objects.new(label, mesh)
    bpy.context.collection.objects.link(cut)
    bm = bmesh.new(); bm.from_mesh(mesh)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh); bm.free()
    bpy.context.view_layer.objects.active = body
    mod = body.modifiers.new(label, "BOOLEAN")
    mod.operation = "DIFFERENCE"; mod.solver = "EXACT"; mod.object = cut
    bpy.ops.object.modifier_apply(modifier=mod.name)
    bpy.data.objects.remove(cut, do_unlink=True)


# Unequal deep bites and slit-like tears keep the broad mass while breaking
# its earlier smooth wing outline. Their oblique depth planes are independent.
for row in [
    ("WestUpperBite", [(-1.8, .48), (-.79, .40), (-1.57, .73)], -.9, .7, (.12, -.05)),
    ("WestLowerBite", [(-1.7, -.43), (-.65, -.21), (-1.38, -.13)], -.95, .8, (-.1, .07)),
    ("WestCrownSplit", [(-1.11, 1.18), (-.69, .58), (-.78, 1.23)], -.7, .6, (-.1, .1)),
    ("RisingLeftSplit", [(.65, 1.49), (.69, .94), (.94, 1.46)], -.4, .95, (.08, .05)),
    ("RisingRightBite", [(1.51, 1.28), (1.03, 1.10), (1.29, 1.58)], -.2, 1.0, (-.05, .03)),
    ("LowFoldSplit", [(-1.04, -1.46), (-.64, -.75), (-.78, -1.49)], -.5, 1.4, (-.1, .02)),
    ("RightLipSplit", [(.94, -.92), (.57, -.46), (1.19, -.76)], -1.2, .35, (.08, .02)),
]:
    carve_notch(*row)

# Resolve coincident boolean lips into one closed surface before export. This
# also avoids non-manifold pinches where two oblique authored cuts meet.
bpy.context.view_layer.objects.active = body
mod = body.modifiers.new("Seal cut intersections", "REMESH")
mod.mode = "VOXEL"; mod.voxel_size = .025; mod.use_smooth_shade = True
bpy.ops.object.modifier_apply(modifier=mod.name)
mod = body.modifiers.new("Static study topology", "DECIMATE")
mod.ratio = .30
bpy.ops.object.modifier_apply(modifier=mod.name)

fragments = [
    tear("DetachedInk_UpperWest", [(-1.12, 1.02, .48, .006, .006, 0), (-1.32, 1.27, .57, .11, .08, 35), (-1.49, 1.51, .61, .005, .005, 15)], 3),
    tear("DetachedInk_Right", [(1.08, .12, -.47, .005, .005, 0), (1.32, .18, -.61, .12, .095, 54), (1.60, .11, -.76, .006, .006, 20)], 5),
    tear("DetachedInk_Low", [(.24, -.92, .35, .005, .005, 0), (.40, -1.16, .45, .09, .07, -25), (.49, -1.40, .61, .004, .004, 10)], 2),
]
objects = [body] + fragments
mat = bpy.data.materials.new("PeakMass_BlackReference")
mat.diffuse_color = (.002, .001, .003, 1)
for obj in objects:
    obj.data.materials.clear()
    obj.data.materials.append(mat)
    for poly in obj.data.polygons:
        poly.use_smooth = True
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    # Boolean lip cuts can leave sub-millimetre slivers which collapse when the
    # FBX importer welds single-precision vertices. Clean the source, not QA's
    # acceptance threshold; keep the first export and its failed Unity report.
    bmesh.ops.remove_doubles(bm, verts=list(bm.verts), dist=.0002)
    bmesh.ops.dissolve_degenerate(bm, edges=list(bm.edges), dist=.0005)
    bmesh.ops.triangulate(bm, faces=bm.faces)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(obj.data)
    bm.free()
    # FBX's handedness conversion mirrors the horizontal axis in this Unity
    # import. A fixed 180-degree up-axis edit keeps the authored front aligned
    # with the PEAK MASS reference (long rising tear to screen right).
    for vertex in obj.data.vertices:
        vertex.co.x *= -1
        vertex.co.y *= -1

bpy.ops.object.select_all(action="DESELECT")
for obj in objects:
    obj.select_set(True)
bpy.context.view_layer.objects.active = body
bpy.ops.wm.save_as_mainfile(filepath=str(source))
bpy.ops.export_scene.fbx(filepath=str(asset), use_selection=True, object_types={"MESH"},
                         bake_anim=False, add_leaf_bones=False, axis_forward="-Z", axis_up="Y",
                         apply_unit_scale=True, bake_space_transform=True, mesh_smooth_type="FACE")
stats = []
for obj in objects:
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    stats.append({"name": obj.name, "vertices": len(bm.verts), "triangles": len(bm.faces),
                  "nonmanifoldEdges": sum(not e.is_manifold for e in bm.edges),
                  "degenerateFaces": sum(f.calc_area() < 1e-10 for f in bm.faces),
                  "signedVolume": bm.calc_volume(signed=True)})
    bm.free()
(qa / "blender-export.json").write_text(json.dumps({"blender": bpy.app.version_string,
    "source": str(source), "fbx": str(asset), "objects": stats,
    "authoredStations": definitions, "staticOnly": True}, indent=2), encoding="utf-8")
print("PEAK_MASS_EXPORT " + json.dumps(stats))
