"""Blender-Nachbearbeitung für generierte 3D-Modelle (headless).

Aufruf (macht tools/assetgen/run.py automatisch):
  blender -b --factory-startup --python tools/assetgen/blender/postprocess.py -- \
      --input in.glb --output out.glb --height 6.5 --max-tris 15000 [--rotate-z 90] [--preview out.png]

Schritte:
  1. GLB importieren, alle Teilobjekte zu einem Mesh zusammenfassen, Transformationen anwenden
  2. auf Zielhöhe in Metern skalieren (Godot: 1 Einheit = 1 Meter)
  3. Ursprung unten mittig setzen (Gebäude stehen auf dem Boden)
  4. auf maximale Dreieckszahl reduzieren (Decimate)
  5. als GLB exportieren; LOD-Stufen erzeugt Godot beim Import automatisch
  6. optional: Vorschaubild rendern, damit Agenten das Ergebnis ansehen können
Am Ende steht eine Zeile 'ASSETGEN_STATS {json}' mit Kennzahlen.
"""

import argparse
import json
import math
import sys

import bpy
from mathutils import Matrix, Vector


def parse_args():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    p = argparse.ArgumentParser()
    p.add_argument("--input", required=True)
    p.add_argument("--output", required=True)
    p.add_argument("--height", type=float, default=0.0, help="Zielhöhe in Metern (0 = unverändert)")
    p.add_argument("--max-tris", type=int, default=0, help="maximale Dreiecke (0 = unverändert)")
    p.add_argument("--rotate-z", type=float, default=0.0, help="Drehung um die Hochachse in Grad")
    p.add_argument("--preview", default="", help="optionaler Pfad für ein Vorschaubild (PNG)")
    return p.parse_args(argv)


def triangle_count(obj):
    return sum(len(poly.vertices) - 2 for poly in obj.data.polygons)


def main():
    args = parse_args()
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=args.input)

    meshes = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    if not meshes:
        raise SystemExit("Keine Meshes in der Datei gefunden.")

    # Weltmatrizen in die Geometrie übernehmen, Eltern (glTF-Empties) lösen
    for o in meshes:
        world = o.matrix_world.copy()
        o.parent = None
        o.matrix_world = world
    bpy.ops.object.select_all(action="DESELECT")
    for o in meshes:
        o.select_set(True)
    bpy.context.view_layer.objects.active = meshes[0]
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    if len(meshes) > 1:
        bpy.ops.object.join()
    obj = bpy.context.view_layer.objects.active
    for o in list(bpy.context.scene.objects):
        if o != obj:
            bpy.data.objects.remove(o, do_unlink=True)
    obj.name = "Asset"

    if args.rotate_z:
        obj.data.transform(Matrix.Rotation(math.radians(args.rotate_z), 4, "Z"))

    tris_before = triangle_count(obj)
    coords = [v.co for v in obj.data.vertices]
    lo = Vector((min(c.x for c in coords), min(c.y for c in coords), min(c.z for c in coords)))
    hi = Vector((max(c.x for c in coords), max(c.y for c in coords), max(c.z for c in coords)))
    size = hi - lo

    scale = args.height / size.z if args.height > 0 and size.z > 0 else 1.0
    # Ursprung unten mittig, dann skalieren
    offset = Vector(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, lo.z))
    obj.data.transform(Matrix.Translation(-offset))
    obj.data.transform(Matrix.Scale(scale, 4))
    obj.location = (0, 0, 0)

    if args.max_tris and tris_before > args.max_tris:
        mod = obj.modifiers.new("Decimate", "DECIMATE")
        mod.ratio = max(0.01, args.max_tris / tris_before)
        bpy.ops.object.select_all(action="DESELECT")
        obj.select_set(True)
        bpy.context.view_layer.objects.active = obj
        bpy.ops.object.modifier_apply(modifier=mod.name)

    bpy.ops.export_scene.gltf(filepath=args.output, export_format="GLB", export_yup=True)

    stats = {
        "dreiecke_vorher": tris_before,
        "dreiecke_nachher": triangle_count(obj),
        "groesse_m": [round(size.x * scale, 3), round(size.y * scale, 3), round(size.z * scale, 3)],
        "skalierung": round(scale, 5),
        "materialien": len(obj.data.materials),
        "vorschau": "",
    }

    if args.preview:
        try:
            render_preview(obj, args.preview)
            stats["vorschau"] = args.preview
        except Exception as exc:  # Vorschau ist optional (z. B. ohne Grafiktreiber)
            stats["vorschau_fehler"] = str(exc)[:300]

    print("ASSETGEN_STATS " + json.dumps(stats))


def render_preview(obj, path):
    scene = bpy.context.scene
    dims = obj.dimensions
    radius = max(dims) or 1.0
    target = Vector((0, 0, dims.z / 2))
    cam_data = bpy.data.cameras.new("PreviewCam")
    cam = bpy.data.objects.new("PreviewCam", cam_data)
    scene.collection.objects.link(cam)
    direction = Vector((1.0, -1.2, 0.8)).normalized()
    cam.location = target + direction * radius * 2.2
    cam.rotation_euler = (target - cam.location).to_track_quat("-Z", "Y").to_euler()
    scene.camera = cam
    light_data = bpy.data.lights.new("PreviewSun", "SUN")
    light = bpy.data.objects.new("PreviewSun", light_data)
    light.rotation_euler = (math.radians(50), 0, math.radians(30))
    scene.collection.objects.link(light)
    scene.render.engine = "BLENDER_WORKBENCH"
    scene.display.shading.light = "STUDIO"
    scene.display.shading.color_type = "TEXTURE"
    scene.render.resolution_x = 768
    scene.render.resolution_y = 768
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)


if __name__ == "__main__":
    main()
