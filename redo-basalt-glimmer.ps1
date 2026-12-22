#Requires -Version 5.1
<#
.SYNOPSIS
  Redo the Muse Glimmer (Basalt) setup from scratch on Windows, idempotently.
  Preserves the existing Qwen4 flow (C:\Tools\basalt\basalt_config.json, alias qwen4).

  Usage:
    powershell -ExecutionPolicy Bypass -File .\redo-basalt-glimmer.ps1
    powershell -ExecutionPolicy Bypass -File .\redo-basalt-glimmer.ps1 -SkipBuild   # config + model only
    powershell -ExecutionPolicy Bypass -File .\redo-basalt-glimmer.ps1 -ConfigurePi # also merge pi models.json

  See BASALT_GLIMMER_REDO.md for the full, highlighted walkthrough.
#>
[CmdletBinding()]
param(
  [string] $BasaltDir = "C:\Tools\basalt-main",
  [string] $CudaInstaller = "$env:USERPROFILE\Downloads\cuda_13.5.1_windows_x86_64.exe",
  [string] $CudaVersion = "13.5",
  [switch] $SkipBuild,
  [switch] $SkipModelDownload,
  [switch] $ConfigurePi
)
$ErrorActionPreference = "Stop"

function Fail { param($Msg) Write-Host "ERROR: $Msg" -ForegroundColor Red; exit 1 }
function Ok   { param($Msg) Write-Host "OK: $Msg" -ForegroundColor Green }
function Step { param($Msg) Write-Host ""; Write-Host "==> $Msg" -ForegroundColor Cyan }

# 1. CUDA SDK (13.5.1) — the big, easy-to-lose step. Doctor requires CUDA 13 + cuBLAS + Blackwell.
Step "1/5 CUDA $CudaVersion SDK (nvcc / cuBLAS)"
if (-not (Test-Path $CudaInstaller)) {
  Write-Host "Missing installer: $CudaInstaller"
  Write-Host "Download CUDA 13.5.1 (Windows x86_64) from https://developer.nvidia.com/cuda-toolkit-archive"
  Write-Host "and save it as: $CudaInstaller   (then re-run this script)"
  Fail "CUDA installer not found."
}
$CudaRoot = "C:\Program Files\NVIDIA GPU Computing Toolkit\CUDA\v$CudaVersion"
if (-not (Test-Path "$CudaRoot\bin\nvcc.exe")) {
  Write-Host "Installing CUDA from $CudaInstaller ..."
  Start-Process $CudaInstaller -ArgumentList "-silent" -Wait
  if (-not (Test-Path "$CudaRoot\bin\nvcc.exe")) { Fail "nvcc.exe still not found under $CudaRoot\bin" }
}
$env:CUDA_PATH = $CudaRoot
$env:PATH = "$CudaRoot\bin;$env:PATH"
& "$CudaRoot\bin\nvcc.exe" --version | Select-Object -First 4
Ok "CUDA $CudaVersion at $CudaRoot"

# 2. Prerequisites: git, cmake, uv (Ninja / Visual Studio are found by the release preset)
Step "2/5 Prerequisites (git, cmake, uv, Visual Studio)"
foreach ($cmd in @("git", "cmake", "uv")) {
  if (-not (Get-Command $cmd -ErrorAction SilentlyContinue)) { Fail "$cmd not on PATH. Install it (cmake + Visual Studio with MSVC, uv via winget install astral-sh.uv)." }
}
Ok "git / cmake / uv present"

# 3. Source + build (cmake --workflow --preset release: newest VS + its CUDA toolkit, bin/ + .venv)
Step "3/5 Basalt source + build"
if (-not (Test-Path $BasaltDir)) {
  git clone https://github.com/jesdga95/basalt $BasaltDir
  Ok "Cloned jesdga95/basalt -> $BasaltDir"
} else { Ok "Source already at $BasaltDir" }
if (-not $SkipBuild -and -not (Test-Path "$BasaltDir\bin\basalt.exe")) {
  Push-Location $BasaltDir
  try { cmake --workflow --preset release }
  finally { Pop-Location }
  if (-not (Test-Path "$BasaltDir\bin\basalt.exe")) { Fail "bin\basalt.exe not produced by cmake --workflow --preset release" }
}
Ok "bin\basalt.exe present"

# 4. Glimmer STQ pack (2.00bpw-Attn2.50, 10.93 GiB, tuned for a 12 GiB RTX 5070)
Step "4/5 Glimmer model pack"
$Model = "$BasaltDir\models\Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50.basalt"
if (-not (Test-Path $Model) -and -not $SkipModelDownload) {
  New-Item -ItemType Directory -Force "$BasaltDir\models" | Out-Null
  uv tool run --from huggingface-hub hf download florian862-art/Muse-Glimmer-1.5-30B-STQ-Basalt `
    "Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50.basalt" --local-dir "$BasaltDir\models"
}
if (-not (Test-Path $Model)) { Fail "Model pack missing: $Model (re-run without -SkipModelDownload)" }
Ok $Model

# 5. Optimized config + doctor preflight
Step "5/5 Optimized config + doctor"
$Config = "$BasaltDir\basalt-glimmer-config.json"
Copy-Item (Join-Path $PSScriptRoot "basalt-glimmer-config.json") $Config -Force
Ok "Config written: $Config"
& "$BasaltDir\bin\basalt.exe" doctor --config $Config; if ($LASTEXITCODE -ne 0) { Fail "basalt doctor failed (see lines above). Fix, then re-run." }
Ok "doctor passed. Serve with:  cd $BasaltDir; .\bin\basalt.exe serve --config basalt-glimmer-config.json"

if ($ConfigurePi) {
  $py = python -c "import json,sys; p=r'$env:USERPROFILE\.pi\agent\models.json'; d=json.load(open(p,encoding='utf-8-sig')) if __import__('os').path.exists(p) else {'providers':{}}; d.setdefault('providers',{}).setdefault('basalt',{'baseUrl':'http://localhost:8080/v1','api':'openai-completions','apiKey':'basalt-local','compat':{'supportsStore':False,'supportsDeveloperRole':False,'supportsReasoningEffort':False}}); m={'id':'Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50','name':'Muse Glimmer 1.5 30B STQ 2.00bpw-Attn2.50 (Local Basalt)','reasoning':True,'input':['text','image','video'],'cost':{'input':0,'output':0,'cacheRead':0,'cacheWrite':0},'contextWindow':131072,'maxTokens':32768}; d['providers']['basalt']['models']=[x for x in d['providers']['basalt'].get('models',[]) if x.get('id')!=m['id']]+[m]; json.dump(d,open(p,'w',encoding='utf-8'),indent=2)"
  if ($LASTEXITCODE -ne 0) { Fail "pi models.json merge failed" }
  Ok "pi models.json merged for basalt/Glimmer"
}
Write-Host ""; Write-Host "Done. Run pi with:  pi --provider basalt --model Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50"
