"""Bild -> GLB mit Microsoft TRELLIS.2 (lokal). Wird von der Pipeline über [model3d.command] aufgerufen.

Voraussetzungen (laut TRELLIS.2-Repository): Linux (unter Windows: WSL2), NVIDIA-GPU, CUDA 12.4, Conda-Umgebung
aus `setup.sh --new-env --basic --flash-attn --nvdiffrast --nvdiffrec --cumesh --o-voxel --flexgemm`.
Das Repository nennt offiziell mindestens 24 GB Grafikspeicher. Auf 16 GB (RTX 4080 Super) ist das ein Versuch:
siehe docs/pipeline/LOKAL-EINRICHTEN.md (Ticket T11).

Aufruf:
  conda run -n trellis2 python trellis2_to_glb.py --image in.png --output out.glb [--faces 150000] [--texture 2048]
"""

import argparse
import os

os.environ.setdefault("OPENCV_IO_ENABLE_OPENEXR", "1")
os.environ.setdefault("PYTORCH_CUDA_ALLOC_CONF", "expandable_segments:True")  # spart Grafikspeicher

import torch  # noqa: E402
from PIL import Image  # noqa: E402
from trellis2.pipelines import Trellis2ImageTo3DPipeline  # noqa: E402
import o_voxel  # noqa: E402


def main() -> None:
    p = argparse.ArgumentParser()
    p.add_argument("--image", required=True)
    p.add_argument("--output", required=True)
    p.add_argument("--faces", type=int, default=150000, help="Ziel-Dreiecke beim Export; Blender reduziert danach weiter")
    p.add_argument("--texture", type=int, default=2048, help="Texturgröße in Pixeln (2048 spart Speicher gegenüber 4096)")
    args = p.parse_args()

    pipeline = Trellis2ImageTo3DPipeline.from_pretrained("microsoft/TRELLIS.2-4B")
    pipeline.cuda()

    image = Image.open(args.image)
    mesh = pipeline.run(image)[0]
    mesh.simplify(16777216)  # Grenze von nvdiffrast

    del pipeline
    torch.cuda.empty_cache()

    glb = o_voxel.postprocess.to_glb(
        vertices=mesh.vertices,
        faces=mesh.faces,
        attr_volume=mesh.attrs,
        coords=mesh.coords,
        attr_layout=mesh.layout,
        voxel_size=mesh.voxel_size,
        aabb=[[-0.5, -0.5, -0.5], [0.5, 0.5, 0.5]],
        decimation_target=args.faces,
        texture_size=args.texture,
        remesh=True,
        remesh_band=1,
        remesh_project=0,
        verbose=True,
    )
    # PNG-Texturen statt WebP: Godot importiert beides, PNG ist robuster in Blender
    glb.export(args.output)


if __name__ == "__main__":
    main()
