param([int]$ProcId, [int]$Seconds = 8, [string]$Label = "gpu", [string]$Out = "es002-tmp/gpu.csv")
$ErrorActionPreference = "SilentlyContinue"
$c = Get-Counter '\GPU Engine(*)\Utilization Percentage' -SampleInterval 1 -MaxSamples $Seconds -ErrorAction Stop
$samples = @()
foreach ($set in $c) {
    $sum = 0.0
    foreach ($s in $set.CounterSamples) {
        if ($s.InstanceName -match ("pid_" + $ProcId + "_")) { $sum += [double]$s.CookedValue }
    }
    $samples += [math]::Round($sum, 2)
}
$m = $samples | Measure-Object -Average -Maximum -Minimum
$line = "{0},{1},{2:F2},{3:F2},{4:F2}" -f $Label, $samples.Count, $m.Average, $m.Maximum, $m.Minimum
if (-not (Test-Path $Out)) { "label,samples,gpu_avg_pct,gpu_max_pct,gpu_min_pct" | Set-Content -Encoding UTF8 $Out }
Add-Content -Encoding UTF8 $Out $line
Write-Output $line
