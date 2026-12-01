# Serves the WebGL build of the game on this PC only (http://localhost:8080) and opens it in your browser.
# Nothing is reachable from other computers. Close this window to stop the server.
$ErrorActionPreference = 'Stop'
$root = Join-Path $PSScriptRoot 'WebGLBuild'
$port = 8080
if (-not (Test-Path (Join-Path $root 'index.html'))) {
    Write-Host "No WebGL build found in $root" -ForegroundColor Red
    Write-Host "Build it first in Unity: Tools > RipFix > Build WebGL"
    Read-Host 'Press Enter to close'
    exit 1
}
$types = @{
    '.html' = 'text/html'; '.js' = 'application/javascript'; '.css' = 'text/css'; '.json' = 'application/json'
    '.png' = 'image/png'; '.jpg' = 'image/jpeg'; '.ico' = 'image/x-icon'; '.svg' = 'image/svg+xml'
    '.wasm' = 'application/wasm'; '.data' = 'application/octet-stream'; '.unityweb' = 'application/octet-stream'
    '.mp4' = 'video/mp4'; '.txt' = 'text/plain'
}
$listener = New-Object System.Net.HttpListener
$listener.Prefixes.Add("http://localhost:$port/")
try { $listener.Start() } catch {
    Write-Host "Couldn't start the server on port $port (is it already running?)" -ForegroundColor Red
    Read-Host 'Press Enter to close'
    exit 1
}
Write-Host "Serving the game at http://localhost:$port/  (close this window to stop)" -ForegroundColor Green
Start-Process "http://localhost:$port/"
try {
    while ($listener.IsListening) {
        $ctx = $listener.GetContext()
        $path = [Uri]::UnescapeDataString($ctx.Request.Url.AbsolutePath.TrimStart('/'))
        if ($path -eq '') { $path = 'index.html' }
        $file = [IO.Path]::GetFullPath((Join-Path $root $path))
        $res = $ctx.Response
        try {
            if (-not $file.StartsWith([IO.Path]::GetFullPath($root)) -or -not (Test-Path $file -PathType Leaf)) {
                $res.StatusCode = 404
            } else {
                $name = [IO.Path]::GetFileName($file)
                $ext = [IO.Path]::GetExtension($file).ToLower()
                # pre-compressed Unity files: tell the browser how they are encoded
                if ($ext -eq '.gz' -or $ext -eq '.br') {
                    $res.AddHeader('Content-Encoding', $(if ($ext -eq '.gz') { 'gzip' } else { 'br' }))
                    $ext = [IO.Path]::GetExtension($name.Substring(0, $name.Length - 3)).ToLower()
                } elseif ($ext -eq '.unityweb') {
                    # .unityweb files are gzip inside; let the browser unpack them natively (much faster and lighter than the JS fallback)
                    $probe = New-Object IO.FileStream($file, [IO.FileMode]::Open, [IO.FileAccess]::Read, ([IO.FileShare]::ReadWrite -bor [IO.FileShare]::Delete))
                    try { $b0 = $probe.ReadByte(); $b1 = $probe.ReadByte() } finally { $probe.Dispose() }
                    if ($b0 -eq 0x1f -and $b1 -eq 0x8b) { $res.AddHeader('Content-Encoding', 'gzip') }
                }
                $res.ContentType = $(if ($types.ContainsKey($ext)) { $types[$ext] } else { 'application/octet-stream' })
                $res.AddHeader('Cache-Control', 'no-cache')
                # ETag/Last-Modified let the game's download cache notice when you rebuild, instead of reusing old data
                $fi = New-Object IO.FileInfo $file
                $etag = '"' + $fi.Length + '-' + $fi.LastWriteTimeUtc.Ticks + '"'
                $res.AddHeader('ETag', $etag)
                $res.AddHeader('Last-Modified', $fi.LastWriteTimeUtc.ToString('r'))
                if ($ctx.Request.Headers['If-None-Match'] -eq $etag) {
                    $res.StatusCode = 304
                } else {
                    # FileShare.ReadWrite|Delete so a running server never blocks Unity from rebuilding,
                    # and the file is always released even if the browser drops the download midway
                    $fs = New-Object IO.FileStream($file, [IO.FileMode]::Open, [IO.FileAccess]::Read, ([IO.FileShare]::ReadWrite -bor [IO.FileShare]::Delete))
                    try {
                        $res.ContentLength64 = $fs.Length
                        $fs.CopyTo($res.OutputStream)
                    } finally { $fs.Dispose() }
                }
            }
        } catch { $res.StatusCode = 500 }
        finally { try { $res.OutputStream.Close() } catch {} }
    }
} finally { $listener.Stop() }
