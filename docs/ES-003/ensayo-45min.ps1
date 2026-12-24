# ES-003: ensayo local autonomo de 45 min con clips ficticios 1080p30.
# Uso recomendado (Kilo inactivo, PC sin otras pruebas):
#   powershell -NoProfile -ExecutionPolicy Bypass -File docs\ES-003\ensayo-45min.ps1
# Opciones:
#   -TestShort     ejecuta una prueba de 25 s (NO es el ensayo de 45 min)
#   -SkipGenerate  reutiliza clips existentes en %TEMP%\es003\clips-45
#   -AllowConcurrent  continua aunque detecte un proceso Kilo (no recomendado)
param(
  [switch]$TestShort,
  [switch]$SkipGenerate,
  [switch]$AllowConcurrent,
  [string]$Ffmpeg = "$env:LOCALAPPDATA\CapCut\Apps\10.0.0.4298\ffmpeg.exe"
)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$repo = Resolve-Path (Join-Path $here "..\..")
$app = Join-Path $repo "bin\EscenaSync.exe"
$fx = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
$work = Join-Path $env:TEMP "es003\medidas-45min"
$clips = Join-Path $env:TEMP "es003\clips-45"
New-Item -ItemType Directory -Force -Path $work, $clips | Out-Null
$log = Join-Path $work "ensayo-45min.log"
function Log([string]$m) { $line = (Get-Date -Format "yyyy-MM-dd HH:mm:ss") + " " + $m; $line | Tee-Object -FilePath $log -Append }

# Valida que un clip reutilizado (-SkipGenerate) no sea un archivo corto o previo
# spacciado como clip de 45 min. Exige ~45 min, 1920x1080, 30 fps.
function Validar-Clip([string]$path, [string]$rol) {
  if (-not (Test-Path $path)) { throw "Falta el clip de ${rol}: $path" }
  $raw = & "$Ffprobe" -v error -select_streams v:0 -show_entries stream=width,height,r_frame_rate -show_entries format=duration -of default=noprint_wrappers=1 $path
  $w=$h=$null; $fps=0; $dur=0
  foreach ($l in $raw) {
    if ($l -match "^width=(\d+)$") { $w = [int]$matches[1] }
    elseif ($l -match "^height=(\d+)$") { $h = [int]$matches[1] }
    elseif ($l -match "^r_frame_rate=(\d+)/(\d+)$") { $fps = [int]$matches[1] / [int]$matches[2] }
    elseif ($l -match "^r_frame_rate=(\d+)$") { $fps = [int]$matches[1] }
    elseif ($l -match "^duration=([\d.]+)$") { $dur = [double]$matches[1] }
  }
  $notas = "dur={0:F0}s res={1}x{2} fps={3}" -f $dur,$w,$h,$fps
  if ($dur -lt 2730) { throw "Clip de $rol demasiado corto ($notas); -SkipGenerate no acepta archivos cortos como si fuesen de 45 min." }
  if ($w -ne 1920 -or $h -ne 1080) { throw "Clip de $rol no es 1920x1080 ($notas)." }
  if ([Math]::Abs($fps - 30) -gt 0.5) { throw "Clip de $rol no es 30 fps ($notas)." }
  Log ("Clip $rol valido: " + $notas)
}

if (-not (Test-Path $app)) { throw "Falta la app compilada: $app" }
$kilo = Get-Process | Where-Object { $_.ProcessName -match 'kilo' }
if ($kilo -and -not $AllowConcurrent) {
  Log ("ABORTA: proceso Kilo activo: " + (($kilo | ForEach-Object { "$($_.ProcessName)($($_.Id))" }) -join ", "))
  Log "No se ejecuto el ensayo. Repita cuando Kilo no mida recursos."
  exit 10
}

# Compilar generador y arnes con el csc local (sin instalar nada).
& "$fx\csc.exe" /nologo /optimize+ /target:exe /platform:anycpu /codepage:65001 /out:"$work\ClipGen.exe" /reference:System.Drawing.dll (Join-Path $here "ClipGen.cs")
if ($LASTEXITCODE -ne 0) { throw "No compilo ClipGen.cs" }
& "$fx\csc.exe" /nologo /optimize+ /target:exe /platform:anycpu /codepage:65001 /out:"$work\Harness.exe" "/reference:$fx\WPF\UIAutomationClient.dll" "/reference:$fx\WPF\UIAutomationTypes.dll" "/reference:$fx\WPF\WindowsBase.dll" /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Xml.Linq.dll (Join-Path $here "Harness.cs")
if ($LASTEXITCODE -ne 0) { throw "No compilo Harness.cs" }

$fondo = Join-Path $clips "fondo_45m.mp4"
$sub = Join-Path $clips "subtitulos_45m.mp4"
$clipSeconds = 2735
if (-not $SkipGenerate) {
  if (-not (Test-Path $Ffmpeg)) { throw "No se encontro ffmpeg local: $Ffmpeg" }
  Log "Generando clips ficticios 1920x1080 30 fps H.264/AAC silencioso (45:35). Tarda ~18 min y usa ~0.9 GB en TEMP; no se guardan en el repo."
  if (-not (Test-Path $fondo)) { & "$work\ClipGen.exe" $fondo $clipSeconds fondo $Ffmpeg 1200; if ($LASTEXITCODE -ne 0) { throw "Fallo ClipGen fondo" } }
  if (-not (Test-Path $sub)) { & "$work\ClipGen.exe" $sub $clipSeconds subtitulos $Ffmpeg 1200; if ($LASTEXITCODE -ne 0) { throw "Fallo ClipGen subtitulos" } }
}
if (-not (Test-Path $fondo) -or -not (Test-Path $sub)) { throw "Faltan clips en $clips" }
if (-not $TestShort) {
  Validar-Clip $fondo "fondo"
  Validar-Clip $sub "subtitulos"
}

if ($TestShort) {
  $label = "corta-" + (Get-Date -Format "HHmmss")
  Log "PRUEBA CORTA representativa de 25 s (no es el ensayo de 45 min)."
  $hargs = @("mode=long", "exe=$app", "label=$label", "fondo=$fondo", "sub=$sub", "work=$work", "duration_s=25", "checkpoints=0,0.25,0.40", "jump_from=20", "jump_to=10")
} else {
  $label = "es003-45min"
  Log "ENSAYO LARGO 45 min: reproduccion continua, checkpoints 0/10/20/30/40/final, luego pausa 35:00->34:00, +1 min, Inicio, Negro y cierre."
  $hargs = @("mode=long", "exe=$app", "label=$label", "fondo=$fondo", "sub=$sub", "work=$work", "duration_s=2730", "checkpoints=0,10,20,30,40", "jump_from=2100", "jump_to=2040")
}
Log ("Ejecutando: Harness.exe " + ($hargs -join " "))
& "$work\Harness.exe" @hargs
$code = $LASTEXITCODE
Log "Harness termino con codigo $code"
Log ("CSV: " + (Join-Path $work "ensayo-$label.csv"))
Log ("Capturas: " + (Join-Path $work "cp-$label-*.png"))
exit $code
