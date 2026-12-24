param([int]$ProcId, [int]$Seconds = 10, [string]$Label = "sample", [string]$Out = "es002-tmp/medidas.csv")
$ErrorActionPreference = "SilentlyContinue"
$p = Get-Process -Id $ProcId
$gpuJob = Start-Job -ScriptBlock {
    param($n)
    try { Get-Counter '\GPU Engine(*)\Utilization Percentage' -SampleInterval 1 -MaxSamples $n -ErrorAction Stop }
    catch { $null }
} -ArgumentList $Seconds
$sw = [System.Diagnostics.Stopwatch]::StartNew()
$cpu0 = $p.TotalProcessorTime.TotalSeconds
$ram = @()
for ($i = 0; $i -lt $Seconds; $i++) {
    $target = ($i + 1) * 1000 - 10
    while ($sw.ElapsedMilliseconds -lt $target) { Start-Sleep -Milliseconds 10 }
    $p.Refresh()
    $ram += [pscustomobject]@{ privMB = [math]::Round($p.PrivateMemorySize64 / 1MB, 1); wsMB = [math]::Round($p.WorkingSet64 / 1MB, 1) }
}
$p.Refresh()
$cpu1 = $p.TotalProcessorTime.TotalSeconds
$wall = $sw.Elapsed.TotalSeconds
$priv = $ram | Measure-Object privMB -Minimum -Maximum -Average
$ws = $ram | Measure-Object wsMB -Minimum -Maximum -Average
$cpuSec = $cpu1 - $cpu0
$cores = [Environment]::ProcessorCount
$gpuAvg = "N/A"; $gpuMax = "N/A"
$gpuSamples = @()
$done = Wait-Job $gpuJob -Timeout 12
if ($done -ne $null) {
    $res = Receive-Job $gpuJob
    Remove-Job $gpuJob -Force
    if ($res -ne $null) {
        foreach ($s in $res.CounterSamples) {
            if ($s.InstanceName -match ("pid_" + $ProcId + "_")) { $gpuSamples += [double]$s.CookedValue }
        }
        if ($gpuSamples.Count -gt 0) {
            $gm = $gpuSamples | Measure-Object -Average -Maximum
            $gpuAvg = [math]::Round($gm.Average, 2); $gpuMax = [math]::Round($gm.Maximum, 2)
        }
    }
} else { Stop-Job $gpuJob; Remove-Job $gpuJob -Force }
$line = "{0},{1:F1},{2},{3},{4:F1},{5:F1},{6:F2},{7:F1},{8:F1},{9:F2},{10:F3},{11:F3},{12},{13}" -f `
    $Label, $wall, $cores, $ram.Count, [math]::Round($priv.Minimum,1), [math]::Round($priv.Maximum,1), $priv.Average, [math]::Round($ws.Minimum,1), [math]::Round($ws.Maximum,1), $ws.Average, $cpuSec, ($cpuSec / $wall), $gpuAvg, $gpuMax
if (-not (Test-Path $Out)) {
    "label,wall_s,logical_cores,sample_count,priv_min_mb,priv_max_mb,priv_avg_mb,ws_min_mb,ws_max_mb,ws_avg_mb,cpu_seconds,cpu_cores_used,gpu_avg_pct,gpu_max_pct" | Set-Content -Encoding UTF8 $Out
}
Add-Content -Encoding UTF8 $Out $line
Write-Output $line
