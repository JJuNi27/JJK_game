# PASS 4H — Static Blender Peak Mass 3D study (2026-11-02)

**LOCAL UNCOMMITTED / CODEX VALIDATED (targeted technical scope) / PENDING USER VISUAL REVIEW.**

This is one static L2 candidate, not a replacement for production REV1 or the
existing Art-Directed L2/L3 preview. No new L3, animation, Shape Keys, VFX Graph,
combat integration, camera controller, or gameplay changes were made.

## 1. Starting and final environment

- Branch: `feat/shibuya-combat-mvp`.
- HEAD: `4933b37a1e10380042981384bb92a4d356ce8107` (unchanged).
- Existing dirty file: `unity/unity.slnx`, preserved byte-for-byte.
- SHA-256: `738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71`.
- Blender executable: `C:/Program Files/Blender Foundation/Blender 5.2/blender.exe`, version 5.2.1 LTS.
- Unity executable: `D:/Unity/Editors/6000.3.20f1/Editor/Unity.exe`.
- The initial CLI lookup found no Pipeline, but a later check found Editor PID
  47448, stopped Play Mode, clean `ShibuyaCombatMVP`, seven scene roots. The
  initial inference that no Editor was open was corrected. A batch launch was
  refused before starting another Editor. Validation then used the existing
  Pipeline at 127.0.0.1:7800, without focus commands or UI automation.
- Final Editor state: stopped, not compiling, same scene clean with seven roots.

## 2. Inputs actually checked

Read AGENTS, CURRENT_HANDOFF, CURRENT_TASK, USER_VERIFIED_SETTINGS, the final
2026-11-02 integrated handoff, BLACK_FLASH_VFX, Art-Directed Core Review, Temporal
Assessment, Temporal/Shape R&D, WIP Checkpoint, and UNITY_VALIDATION. The latest
WIP/status notes take precedence over historical LOCAL UNCOMMITTED entries.

Read the existing ArtPreview/Profile/Shader and the Legacy R&D preview wrapper.
Viewed the actual PEAK MASS image (`videos/pose-1-on-light.png`), the existing
four-pose artwork and layer target. The original atlas and reference image were
not edited, traced into runtime cards, or copied into new textures.

## 3. Blender to Unity workflow

`tools/blackflash_peak_mass_3d.py` is the reproducible authoring source. It runs
inside a separate factory-startup Blender process. Explicitly authored 3D
stations define unequal broad ink volumes, depth folds and a few long tears.
Voxel union combines intersections; oblique authored cuts break the outline.
A final remesh resolves coincident cut intersections, followed by decimation,
small-sliver cleanup, triangulation and normal repair. There is no random
branch graph, tube growth, central sphere, image extrusion, or runtime mesh
generation in the new candidate.

The script saves `tools/BlackFlashPeakMass3D.blend` outside Unity Assets and
exports `BlackFlashPeakMass3D.fbx` inside the new Editor-only QA folder. FBX
uses Y-up, -Z-forward, unit scale and baked static space conversion. A fixed
up-axis orientation correction aligns the principal rising tear with the
screen-right direction of the source artwork. Unity imports the FBX without
animation, colliders or imported materials. The new QA shader supplies an
opaque unlit black material, with no metallic lighting or post-processing.

Final source export: nonmanifold edges 0, degenerate faces 0 for all four mesh
objects. Unity: **12,398 vertices / 24,784 triangles**, bounds approximately
**3.705 × 3.881 × 2.806 m**. This is an unoptimized static study, not a production
cost target or GPU performance measurement.

Blender saved/exported successfully but printed unused factory brush-material
relative-path warnings and a failed user-thumbnail write outside the workspace.
These did not block .blend/FBX output. No permission or path settings were changed
to bypass them. Source/export failure histories are retained in the QA folder.

## 4. Independent QA and Korean controls

Menu: **JJK Game → 시부야 PASS4H → 흑섬 3D 최대 파열 비교**.

Play Mode is not required. One window switches between the static 3D candidate,
existing 2D L2, and existing REV1 (full presentation at its stored review time).
Front/45°/side/rear/top buttons, yaw/pitch sliders, automatic rotation and optional
block-character size/occlusion proxies are provided. The proxies are reference
blocks, not the actual match actors. `임시 자원 정리`, closing the window or domain
reload disposes the temporary preview. It uses an isolated Preview Scene and
does not save or attach objects to the gameplay scene.

The new profile has Korean SerializedProperty Inspector labels for model,
shader, size, orientation, black/background colors, camera distance/FOV, existing
2D review age and REV1 review age. Undo/object picker/standard serialized editing
are retained. After changing a profile, use `설정 다시 읽기` to rebuild materials.

## 5. Images and static turntable

Final evidence root:
`unity/Logs/ShibuyaPass4HPeakMass3DQA/20261102/run-003/`.

- `comparisons/compare-front_2D-3D-REV1.png`
- `comparisons/compare-diagonal_2D-3D-REV1.png`
- `comparisons/compare-side_2D-3D-REV1.png`
- `comparisons/compare-rear_2D-3D-REV1.png`
- `comparisons/compare-top_2D-3D-REV1.png`
- `3d-turntable-4s-30fps.mp4`
- `evidence/context-*.png`: new candidate with size/occlusion proxies.
- `evidence/0-*.png`, `1-*.png`, `2-*.png`: 3D / 2D / REV1 respectively.

Comparison columns are **existing 2D L2 / new 3D L2 / existing REV1**. All use
the same camera distance 8 m, FOV 40°, background and position. Existing 2D age
is .06 s, REV1 age is .15 s; the 3D mesh is static. Actual screen bounds were not
rescaled to force equal area. REV1 includes its existing red/light/smoke layers
and normalized nominal 4 m playback; it is a context comparison, not an L2-only
or equal-area benchmark. The 2D source uses its unchanged 5 m canvas settings.

Turntable: 640×640, 120 Unity GPU captures, 4 s at encoded 30 fps. The mesh is
static and the camera advances 3° per frame at 25° elevation. This is offline
camera rotation, not a real-time Play Mode performance recording or a new
Black Flash animation. No interpolation was used to invent motion.

## 6. Observations and art limitations

The front retains a broad central mass and long unequal diagonal tears. The
side and top retain actual black coverage instead of depending on crossed
image cards. Isolated 640×640 pixels with RGB channels below 35:

| View | New 3D | Existing 2D L2 |
|---|---:|---:|
| Front, 18.435° elevation | 51,483 | 50,169 |
| 45°, 18.435° elevation | 47,117 | 46,005 |
| Side, 18.435° elevation | 40,899 | 36,000 |
| Rear, 18.435° elevation | 49,423 | 47,813 |
| Top, 89.9° elevation | 48,985 | 2,013 |

The top-view 2D remnant is its small center volume, not the broad artwork. These
counts demonstrate visibility under the tested setup, not artistic quality.

**Art is not accepted as complete.** The new silhouette is substantially coarser
than the artwork. Long thick lobes can still read as solid blades/wings, and
some angles retain an X-like arrangement. The fine torn fringe, small voids and
ink-like delicacy of PEAK MASS are not reproduced at the same quality. An unlit
black shader avoids metallic highlights but does not solve those shape issues.
The candidate has real depth; it is not yet evidence that full 3D looks better
than the existing 2D artwork. No L3/animation/camera impact is used to hide this.

The user should first compare silhouette quality and the turntable, then decide
whether this 3D direction merits further sculpting. No automatic promotion or
further animation work follows this report.

## 7. Technical checks and preserved failures

These are focused Unity Editor validation methods, not an NUnit gameplay suite
or a rerun of historical regression tests.

| Run | Result | Detail |
|---|---|---|
| run-001 | 0 PASS / 1 FAIL | FBX import exposed a tiny degenerate triangle; later checks were not reached |
| run-002 | 2 PASS / 1 FAIL | Import and five-view capture passed; Edit Mode REV1 comparison native-mesh cleanup failed |
| **run-003** | **single 3 PASS / 0 FAIL / 0 SKIP** | Final geometry/import, five views/turntable, six repeated cleanup/isolation cycles |

First failure: boolean slivers which collapsed during single-precision FBX
import. Fixed in the Blender source by source-geometry cleanup; the Unity
degenerate-triangle acceptance threshold was not reduced. A later cut-intersection
pinch was resolved with a final Blender voxel union before the final export.

Second failure: the reused legacy Visual's deferred runtime Destroy path does
not reliably release meshes in an Edit Mode preview. The new wrapper now retains
and immediately destroys only the five mesh handles it creates for its own REV1
comparison. Existing REV1/runtime/R&D files were not edited. The 35 unreferenced
meshes from the seven failed-preview instances were recorded and released only
after strict name/count/no-references/stopped-Play checks. This was native-memory
cleanup, not asset deletion. `failed-preview-mesh-cleanup.json` preserves IDs.

Final cleanup compares total native-mesh count before/after, checks owned
materials and roots are absent, and checks preview-scene count returns to its
baseline. No imported mesh is destroyed. Existing gameplay scene remains clean
with the same seven roots.

Compilation finished without errors; new shader error check passed. Final
Console ground truth: **0 errors / 3 warnings**, all three warnings from existing
PASS4F tests (CS0108/CS0252). The accumulated Pipeline buffer still has 27 errors,
7 warnings and 3 logs; these include old-command lookup errors from the CLI's
recompile compatibility path and the two original QA failures. The buffer was
not cleared; `console-history.json` preserves messages. No Pipeline update,
package installation, Frame Debugger, RenderDoc or Computer Use was performed.

## 8. Protection and files

Start-baseline **1,407 tracked source/data/document/reference file hashes are
unchanged**, including .slnx. Existing related QA **11,712 paths retain original
size and mtime**. This QA metadata comparison is not a new full SHA-256 audit of
all videos. Original reference hashes are also included in the source baseline.
REV1, Art L2/L3, source atlas, gameplay/grade/Zone/numbers, Gojo/F aura, scenes,
prefabs, Packages, ProjectSettings and existing metadata were not changed.

New restorable files:

1. `tools/blackflash_peak_mass_3d.py`
2. `tools/BlackFlashPeakMass3D.blend`
3. `unity/Assets/Shibuya/Editor/BlackFlashPeakMass3D.meta`
4. `unity/Assets/Shibuya/Editor/BlackFlashPeakMass3D/BlackFlashPeakMass3D.fbx` + `.meta`
5. `unity/Assets/Shibuya/Editor/BlackFlashPeakMass3D/BlackFlashPeakMass3D.shader` + `.meta`
6. `unity/Assets/Shibuya/Editor/BlackFlashPeakMass3D/BlackFlashPeakMass3DProfile.cs` + `.meta`
7. `unity/Assets/Shibuya/Editor/BlackFlashPeakMass3D/BlackFlashPeakMass3DPreview.cs` + `.meta`
8. `unity/Assets/Shibuya/Editor/BlackFlashPeakMass3D/BlackFlashPeakMass3DValidation.cs` + `.meta`
9. `unity/Assets/Shibuya/Editor/BlackFlashPeakMass3D/BlackFlashPeakMass3D QA.asset` + `.meta`
10. This report.

There are **16 new nonignored files**, no modifications to existing tracked
files beyond the original .slnx change. New captures, earlier exports, failed
results, preservation data and conversion scripts are ignored local QA evidence.
No staging, commit, push, reset, restore, clean, branch/worktree or package changes.
