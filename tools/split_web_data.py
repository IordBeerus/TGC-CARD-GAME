"""Split the WebGL data file into chunks the repo can hold and write a manifest.

GitHub rejects files over 100 MB and caps a Pages site at 1 GB, so the 1.22 GB
gzipped Unity data file is split into <100 MB parts the player page fetches from
raw.githubusercontent.com (which sends Access-Control-Allow-Origin: *).
"""
import hashlib
import json
import os

ROOT = r"C:\Users\raypo\Downloads\Output Folder Slop\TGC CARD GAME"
SRC = os.path.join(ROOT, "WebGLBuild", "Build", "WebGLBuild.data.unityweb")
OUT = os.path.join(ROOT, "web-data")
CHUNK = 90 * 1024 * 1024  # 90 MB, safely under GitHub's 100 MB per-file limit

os.makedirs(OUT, exist_ok=True)
size = os.path.getsize(SRC)
total = (size + CHUNK - 1) // CHUNK
chunks = []
with open(SRC, "rb") as fh:
    for i in range(total):
        data = fh.read(CHUNK)
        name = "data.part%02d.bin" % i
        path = os.path.join(OUT, name)
        with open(path, "wb") as out:
            out.write(data)
        chunks.append({"name": name, "size": len(data), "sha256": hashlib.sha256(data).hexdigest()})
        print("%s %d bytes" % (name, len(data)))

data_sha = hashlib.sha256()
with open(SRC, "rb") as fh:
    for block in iter(lambda: fh.read(1 << 20), b""):
        data_sha.update(block)

manifest = {
    "source": "WebGLBuild/Build/WebGLBuild.data.unityweb",
    "size": size,
    "sha256": data_sha.hexdigest(),
    "contentEncoding": "gzip",
    "baseUrl": "https://raw.githubusercontent.com/IordBeerus/TGC-CARD-GAME/main/web-data/",
    "chunks": chunks,
}
with open(os.path.join(OUT, "manifest.json"), "w", encoding="utf-8") as fh:
    json.dump(manifest, fh, indent=2)
    fh.write("\n")
print("total %d bytes in %d chunks; sha256 %s" % (size, total, manifest["sha256"]))
