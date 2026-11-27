$ErrorActionPreference = 'Stop'

$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$out  = Join-Path $here 'build'

if (-not (Test-Path (Join-Path $here 'lib\MateriaLib-Quest.dll'))) { throw 'put the Quest build of MateriaLib (MateriaLib-Quest.dll) in lib\' }

& dotnet build (Join-Path $here 'quest\DyeingAPI.Quest.csproj') -c Release -o $out -nologo -v q
if ($LASTEXITCODE -ne 0) { throw 'build failed' }
$dll = Join-Path $out 'DyeingAPI.dll'
Write-Host ("{0} {1}" -f $dll, (Get-FileHash $dll -Algorithm SHA256).Hash.Substring(0, 8).ToLower())
