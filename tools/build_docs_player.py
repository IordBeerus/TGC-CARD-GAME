"""Build docs/index.html: the Unity template page, but with the 1.22 GB data file
assembled from web-data/ chunks served by raw.githubusercontent.com.
"""
import os
import shutil

ROOT = r"C:\Users\raypo\Downloads\Output Folder Slop\TGC CARD GAME"
SRC = os.path.join(ROOT, "WebGLBuild")
DOCS = os.path.join(ROOT, "docs")

NEW_SCRIPT = r'''      // served from a local web server (see README), the chunks sit next to docs/; online they come from GitHub
      var RAW_BASE = (location.hostname === "localhost" || location.hostname === "127.0.0.1")
        ? new URL("../web-data/", location.href).href
        : "https://raw.githubusercontent.com/IordBeerus/TGC-CARD-GAME/main/web-data/";
      var buildUrl = "Build";
      var loaderUrl = buildUrl + "/WebGLBuild.loader.js";
      var canvas = document.getElementById("unity-canvas");
      var barFill = document.getElementById("bar-fill");
      var pct = document.getElementById("pct");

      function setProgress(fraction, label) {
        var p = Math.max(0, Math.min(1, fraction));
        barFill.style.width = (p * 100).toFixed(1) + "%";
        pct.textContent = label || (Math.round(p * 100) + "%");
      }
      function mb(bytes) { return (bytes / 1048576).toFixed(bytes > 10485760 ? 0 : 1); }

      // The build's data file is 1.22 GB, which is more than GitHub allows in one file or in a
      // Pages site, so it lives in web-data/ as ~90 MB parts and is stitched back together here.
      async function fetchManifest() {
        var res = await fetch(RAW_BASE + "manifest.json", { cache: "no-store" });
        if (!res.ok) throw new Error("could not read the game manifest (HTTP " + res.status + ")");
        return res.json();
      }

      async function downloadChunks(manifest) {
        // version the URLs by content hash: a part that changed is fetched fresh, and an old
        // cached answer (raw.githubusercontent caches 404s too) can never stick around
        var version = (manifest.sha256 || "").slice(0, 12);
        var parts = new Array(manifest.chunks.length);
        var received = new Array(manifest.chunks.length).fill(0);
        var next = 0;
        function report() {
          var got = 0;
          for (var i = 0; i < received.length; i++) got += received[i];
          setProgress(got / manifest.size, Math.round(100 * got / manifest.size) + "%  ·  " +
                      mb(got) + " / " + mb(manifest.size) + " MB");
        }
        report();
        async function worker() {
          for (;;) {
            var index = next++;
            if (index >= manifest.chunks.length) return;
            var chunk = manifest.chunks[index];
            var url = RAW_BASE + chunk.name + (version ? "?v=" + version : "");
            var res = await fetch(url, { cache: "default" });
            if (!res.ok) throw new Error("could not download " + chunk.name + " (HTTP " + res.status + ")");
            var bytes = new Uint8Array(chunk.size);
            var offset = 0;
            if (res.body && res.body.getReader) {
              var reader = res.body.getReader();
              for (;;) {
                var step = await reader.read();
                if (step.done) break;
                bytes.set(step.value, offset);
                offset += step.value.length;
                received[index] = offset;
                report();
              }
            } else {
              bytes.set(new Uint8Array(await res.arrayBuffer()), 0);
              offset = bytes.length;
              received[index] = offset;
              report();
            }
            if (offset !== chunk.size) {
              throw new Error("download of " + chunk.name + " was cut short (" + offset + " of " + chunk.size + " bytes)");
            }
            parts[index] = bytes;
          }
        }
        var workers = [];
        for (var i = 0; i < Math.min(4, manifest.chunks.length); i++) workers.push(worker());
        await Promise.all(workers);
        return parts;
      }

      async function assembleDataUrl(manifest, parts) {
        var packed = new Blob(parts);
        var head = new Uint8Array(await packed.slice(0, 2).arrayBuffer());
        if (head[0] === 0x1f && head[1] === 0x8b && typeof DecompressionStream === "function") {
          setProgress(0, "Unpacking the game data…");
          try {
            var stream = packed.stream().pipeThrough(new DecompressionStream("gzip"));
            var unpacked = await new Response(stream).blob();
            return URL.createObjectURL(unpacked);
          } catch (e) {
            // fall through: Unity's loader can gunzip the data itself
            setProgress(0, "Starting…");
          }
        }
        return URL.createObjectURL(packed);
      }

      var config = {
        arguments: [],
        dataUrl: null,
        frameworkUrl: buildUrl + "/WebGLBuild.framework.js.unityweb",
        codeUrl: buildUrl + "/WebGLBuild.wasm.unityweb",
        streamingAssetsUrl: "StreamingAssets",
        companyName: "OPNeonGames",
        productName: "Card Shop Simulator",
        productVersion: "1.00",
        showBanner: unityShowBanner,
      };

      if (/iPhone|iPad|iPod|Android/i.test(navigator.userAgent)) canvas.className = "unity-mobile";

      function startUnity() {
        var script = document.createElement("script");
        script.src = loaderUrl;
        script.onload = function () {
          createUnityInstance(canvas, config, function (progress) {
            var p = Math.round(100 * progress);
            barFill.style.width = p + "%";
            pct.textContent = p === 100 ? "Starting…" : p + "%";
          }).then(function (instance) {
            window.unityInstance = instance;
            var loading = document.getElementById("loading");
            loading.classList.add("done");
            setTimeout(function () { loading.style.display = "none"; }, 600);
            canvas.focus();
          }).catch(function (message) {
            unityShowBanner(String(message), "error");
          });
        };
        script.onerror = function () {
          unityShowBanner("could not load " + loaderUrl, "error");
        };
        document.body.appendChild(script);
      }

      (async function () {
        try {
          var manifest = await fetchManifest();
          var parts = await downloadChunks(manifest);
          config.dataUrl = await assembleDataUrl(manifest, parts);
          parts = null;
          setProgress(1, "Starting…");
          startUnity();
        } catch (e) {
          setProgress(0, "Failed");
          unityShowBanner(String(e && e.message ? e.message : e), "error");
        }
      })();
'''

with open(os.path.join(SRC, "index.html"), encoding="utf-8") as fh:
    page = fh.read()

marker = '      var buildUrl = "Build";'
head, sep, _ = page.partition(marker)
assert sep, "template changed: buildUrl marker not found"
page = head + NEW_SCRIPT + "    </script>\n  </body>\n</html>\n"

os.makedirs(os.path.join(DOCS, "Build"), exist_ok=True)
with open(os.path.join(DOCS, "index.html"), "w", encoding="utf-8", newline="\n") as fh:
    fh.write(page)

for name in ("WebGLBuild.loader.js", "WebGLBuild.framework.js.unityweb", "WebGLBuild.wasm.unityweb"):
    shutil.copy2(os.path.join(SRC, "Build", name), os.path.join(DOCS, "Build", name))

shutil.copytree(os.path.join(SRC, "StreamingAssets"), os.path.join(DOCS, "StreamingAssets"), dirs_exist_ok=True)
print("wrote docs/index.html and copied Build + StreamingAssets")
