[void][Reflection.Assembly]::LoadFrom("$PSScriptRoot\controls\Panel.dll")
$t=[StarCourt]::StartPanel()
Start-Sleep -Seconds 4
"Running=$($t.IsAlive) Standalone=$([bool](Get-Process StarCourt65 -ErrorAction SilentlyContinue))"
[StarCourt]::StopPanel()
$t.Join(2500)
