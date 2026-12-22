# Builds catalog\TangThuCac-chia-se.zip: the app and its pages only. No books, Excel, index.html, art or reading data.
$ErrorActionPreference = 'Stop'
$catalog = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$exe = Join-Path $catalog 'TangThuCac.exe'
if (-not (Test-Path $exe)) { throw 'Run build-exe.bat first' }
$tmp = Join-Path ([IO.Path]::GetTempPath()) 'TangThuCac-package'
if (Test-Path $tmp) { Remove-Item $tmp -Recurse -Force }
$app = New-Item -ItemType Directory -Force (Join-Path $tmp 'catalog\app')
Copy-Item $exe $tmp
Copy-Item (Join-Path $catalog '*.bat') (Join-Path $tmp 'catalog')
foreach ($d in 'web', 'scripts', 'lib') { Copy-Item (Join-Path $catalog "app\$d") $app -Recurse }
New-Item -ItemType Directory (Join-Path $app 'assets') | Out-Null
Copy-Item (Join-Path $catalog 'app\assets\fonts') (Join-Path $app 'assets') -Recurse  # no art
# pycache has no place in the shared copy
Get-ChildItem $app -Recurse -Directory -Filter __pycache__ | Remove-Item -Recurse -Force
# the home page greets the owner by name: remove it from the shared copy
$tpl = Join-Path $app 'web\template.html'
$utf8 = New-Object Text.UTF8Encoding $false
$html = [IO.File]::ReadAllText($tpl, $utf8)
[IO.File]::WriteAllText($tpl, ($html -replace ' Charlie\.";', '.";'), $utf8)
if ([IO.File]::ReadAllText($tpl, $utf8) -match 'Charlie') { throw 'Owner name is still in template.html' }
$zip = Join-Path $catalog 'TangThuCac-chia-se.zip'
if (Test-Path $zip) { Remove-Item $zip -Force }
Compress-Archive -Path (Join-Path $tmp '*') -DestinationPath $zip
Remove-Item $tmp -Recurse -Force
Write-Host "Created $zip"
