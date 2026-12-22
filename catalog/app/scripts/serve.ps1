# Local web server for the book shelf: serves BOOKS_SHELVES on http://localhost:8765 (this computer only)
# so the flipbook reader can open PDFs. Started by Mo-ke-sach.bat; close the window to stop it.
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..\..\..')).Path.TrimEnd('\')
$port = 8765
$home_url = "http://localhost:$port/catalog/index.html"
$l = New-Object System.Net.HttpListener
$l.Prefixes.Add("http://localhost:$port/")
try { $l.Start() } catch {
  Write-Host "Port $port is busy - the shelf is probably already running. Opening it."
  Start-Process $home_url; Start-Sleep 3; exit
}
Write-Host "Book shelf running at $home_url"
Write-Host "Keep this window open while reading. Close it to stop."
Start-Process $home_url
$types = @{ '.html'='text/html; charset=utf-8'; '.mjs'='text/javascript'; '.js'='text/javascript'; '.css'='text/css';
            '.pdf'='application/pdf'; '.png'='image/png'; '.jpg'='image/jpeg'; '.ttf'='font/ttf'; '.svg'='image/svg+xml'; '.json'='application/json'; '.txt'='text/plain; charset=utf-8' }
# Started by TangThuCac.exe (TTC_AUTOSTOP=1): stop once the pages stop pinging, i.e. the shelf tabs are closed.
$auto = $env:TTC_AUTOSTOP -eq '1'
$seen = $false; $quietSince = $last = [DateTime]::UtcNow
$next = $l.GetContextAsync()
while ($l.IsListening) {
  $ready = $next.Wait(5000)
  $now = [DateTime]::UtcNow
  if (($now - $last).TotalSeconds -gt 30) { $quietSince = $now }  # PC slept or a long send: start counting again
  $last = $now
  if (-not $ready) {
    $limit = $(if ($seen) { 90 } else { 600 })
    if ($auto -and ($now - $quietSince).TotalSeconds -gt $limit) { Write-Host 'TTC_STOPPED'; $l.Stop(); break }
    continue
  }
  $c = $next.Result; $next = $l.GetContextAsync(); $req = $c.Request; $res = $c.Response
  $quietSince = $now
  try {
    if ($req.Url.AbsolutePath -eq '/__ping') { $seen = $true; $res.StatusCode = 204; continue }
    $rel = [Uri]::UnescapeDataString($req.Url.AbsolutePath).TrimStart('/').Replace('/', '\')
    if ($rel -eq '') { $res.Redirect('/catalog/index.html'); continue }
    $path = [IO.Path]::GetFullPath((Join-Path $root $rel))
    # only files inside the shelf folder
    if (-not $path.StartsWith($root + '\', [StringComparison]::OrdinalIgnoreCase) -or -not [IO.File]::Exists($path)) { $res.StatusCode = 404; continue }
    $ext = [IO.Path]::GetExtension($path).ToLower()
    $res.ContentType = $(if ($types.ContainsKey($ext)) { $types[$ext] } else { 'application/octet-stream' })
    $res.AddHeader('Accept-Ranges', 'bytes')
    $res.AddHeader('Cache-Control', 'no-cache')
    $fs = [IO.File]::Open($path, 'Open', 'Read', 'ReadWrite')
    try {
      $len = $fs.Length; $start = [long]0; $end = $len - 1
      $range = $req.Headers['Range']
      if ($range -and $range -match '^bytes=(\d*)-(\d*)$') {
        if ($Matches[1] -ne '') { $start = [long]$Matches[1]; if ($Matches[2] -ne '') { $end = [Math]::Min([long]$Matches[2], $len - 1) } }
        elseif ($Matches[2] -ne '') { $start = [Math]::Max([long]0, $len - [long]$Matches[2]) }
        if ($start -gt $end) { $res.StatusCode = 416; $res.AddHeader('Content-Range', "bytes */$len"); continue }
        $res.StatusCode = 206; $res.AddHeader('Content-Range', "bytes $start-$end/$len")
      }
      $res.ContentLength64 = $end - $start + 1
      if ($req.HttpMethod -eq 'HEAD') { continue }
      [void]$fs.Seek($start, 'Begin')
      $buf = New-Object byte[] 262144; $left = $end - $start + 1
      while ($left -gt 0) {
        $n = $fs.Read($buf, 0, [int][Math]::Min($buf.Length, $left)); if ($n -le 0) { break }
        $res.OutputStream.Write($buf, 0, $n); $left -= $n
      }
    } finally { $fs.Close() }
  } catch {
    # client closed the connection early (normal for PDF range reads) - ignore
  } finally { try { $res.Close() } catch {} }
}
