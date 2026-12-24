param([int]$ProcId, [string]$Label = "probe", [string]$Out = "es002-tmp/respuesta.csv")
$ErrorActionPreference = "SilentlyContinue"
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
$A = [System.Windows.Automation.AutomationElement]
$T = [System.Windows.Automation.ControlType]
$rootWin = $null
for ($i = 0; $i -lt 30 -and $rootWin -eq $null; $i++) {
    $cond = New-Object System.Windows.Automation.PropertyCondition($A::ProcessIdProperty, $ProcId)
    $w = $A::RootElement.FindFirst([System.Windows.Automation.TreeScope]::Children, $cond)
    if ($w -ne $null -and $w.Current.Name -like "EscenaSync*") { $rootWin = $w }
    else { Start-Sleep -Milliseconds 100 }
}
if ($rootWin -eq $null) { Write-Output "NO_WINDOW"; exit 1 }
$textCond = New-Object System.Windows.Automation.PropertyCondition($A::ControlTypeProperty, $T::Text)
$btnCond = New-Object System.Windows.Automation.PropertyCondition($A::ControlTypeProperty, $T::Button)
function Get-Clock {
    $texts = $rootWin.FindAll([System.Windows.Automation.TreeScope]::Descendants, $textCond)
    $vals = @()
    foreach ($t in $texts) { $vals += $t.Current.Name }
    foreach ($v in $vals) {
        if ($v -match '^(\d\d):(\d\d):(\d\d) / (\d\d):(\d\d):(\d\d)$') {
            $h=[int]$Matches[1]; $m=[int]$Matches[2]; $s=[int]$Matches[3]; return $h*3600+$m*60+$s
        }
    }
    $total = -1
    foreach ($v in $vals) { if ($v -match '^/ (\d\d):(\d\d):(\d\d)$') { $total = [int]$Matches[1]*3600+[int]$Matches[2]*60+[int]$Matches[3] } }
    $cands = @()
    foreach ($v in $vals) { if ($v -match '^(\d\d):(\d\d):(\d\d)$') { $cands += ([int]$Matches[1]*3600+[int]$Matches[2]*60+[int]$Matches[3]) } }
    if ($cands.Count -gt 0) {
        foreach ($c in $cands) { if ($c -ne $total) { return $c } }
        return $cands[0]
    }
    return -1
}
function Find-Button([string]$name) {
    $btns = $rootWin.FindAll([System.Windows.Automation.TreeScope]::Descendants, $btnCond)
    foreach ($b in $btns) { if ($b.Current.Name -eq $name) { return $b } }
    return $null
}
function Invoke-Button([string]$name) {
    $b = Find-Button $name
    if ($b -eq $null) { return $false }
    $p = $b.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern)
    $p.Invoke()
    return $true
}
function Wait-Clock([scriptblock]$pred, [int]$timeoutMs = 3000) {
    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    while ($sw.ElapsedMilliseconds -lt $timeoutMs) {
        $c = Get-Clock
        if (& $pred $c) { return $sw.ElapsedMilliseconds }
        Start-Sleep -Milliseconds 20
    }
    return -1
}
# Response test 1: Play -> clock advances from 0
$c0 = Get-Clock
$sw = [System.Diagnostics.Stopwatch]::StartNew()
$okPlay = Invoke-Button "Reproducir ambos"
if (-not $okPlay) { $okPlay = Invoke-Button "Reproducir" }
$playMs = Wait-Clock { param($c) $c -gt $c0 } 3000
$sw.Stop()
Start-Sleep -Milliseconds 600
# Continuity sampling for 6 seconds while playing
$samples = @()
$sw2 = [System.Diagnostics.Stopwatch]::StartNew()
for ($i = 0; $i -lt 25; $i++) {
    $c = Get-Clock
    $samples += [pscustomobject]@{ ms = $sw2.ElapsedMilliseconds; clock = $c }
    Start-Sleep -Milliseconds 220
}
$first = $samples[0]; $last = $samples[$samples.Count-1]
$wall = ($last.ms - $first.ms) / 1000.0
$media = $last.clock - $first.clock
$gaps = @()
for ($i = 1; $i -lt $samples.Count; $i++) { $d = $samples[$i].clock - $samples[$i-1].clock; $gaps += $d }
$stalls = ($gaps | Where-Object { $_ -eq 0 }).Count
$maxGap = ($gaps | Measure-Object -Maximum).Maximum
# Pause
$okPause = Invoke-Button "Pausar"
Start-Sleep -Milliseconds 400
# Jump +1 min
$cBefore = Get-Clock
if (-not (Invoke-Button "+1 min")) { }
$jumpMs = Wait-Clock { param($c) ($c - $cBefore) -ge 55 -or ($c - $cBefore) -lt 0 } 3000
Start-Sleep -Milliseconds 400
$cAfterJump = Get-Clock
# Inicio
if (-not (Invoke-Button "Inicio")) { }
$restartMs = Wait-Clock { param($c) $c -le 2 } 3000
Start-Sleep -Milliseconds 200
$cEnd = Get-Clock
$result = "{0},{1},{2},{3:F2},{4:F2},{5},{6},{7:F0},{8},{9},{10},{11},{12},{13}" -f $Label, $playMs, $okPlay, $wall, $media, $samples.Count, $stalls, $maxGap, $jumpMs, $cAfterJump, $restartMs, $cEnd, $okPause, $sw.ElapsedMilliseconds
if (-not (Test-Path $Out)) {
    "label,play_first_advance_ms,play_ok,wall_s,media_advance_s,samples,stall_samples,max_clock_step_s,jump_plus1min_ms,clock_after_jump_s,restart_ms,clock_after_restart_s,pause_ok,total_probe_ms" | Set-Content -Encoding UTF8 $Out
}
Add-Content -Encoding UTF8 $Out $result
Write-Output $result
