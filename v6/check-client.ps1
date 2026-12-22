param()
$ErrorActionPreference='Stop'
$package=Get-AppxPackage -Name OpenAI.Codex | Select-Object -First 1
if(!$package){throw 'Codex Store package not found'}
$resources=Join-Path $package.InstallLocation 'app\resources'
$runtime=(Get-Content (Join-Path $resources 'owl-electron-app.json') -Raw | ConvertFrom-Json).runtimeName
Write-Output "Codex $($package.Version) / $runtime"
$bundle=[IO.File]::ReadAllBytes((Join-Path $resources 'webview.asar'))
$source=[Text.Encoding]::ASCII.GetString($bundle)
foreach($marker in @('group/thread-scroll-layout','[container-name:home-main-content]','data-request-input-activity-root','codex-theme-v1:')){
 if(!$source.Contains($marker)){throw "Missing marker: $marker"}
 Write-Output "Found $marker"
}
foreach($mode in 'light','dark'){
 $file=Join-Path $PSScriptRoot "../legacy/outputs/StarCourt-V5.10/StarCourt-$mode.txt"
 $raw=(Get-Content $file -Raw).Trim()
 if(!$raw.StartsWith('codex-theme-v1:')){throw 'Unknown theme format'}
 $data=$raw.Substring('codex-theme-v1:'.Length) | ConvertFrom-Json
 $t=$data.theme
 if($data.variant -ne $mode -or $t.contrast -lt 0 -or $t.contrast -gt 100){throw "Invalid $mode theme"}
 foreach($color in @($t.surface,$t.ink,$t.accent,$t.semanticColors.diffAdded,$t.semanticColors.diffRemoved,$t.semanticColors.skill)){
  if($color -notmatch '^#[a-f0-9]{6}$'){throw "Invalid $mode color"}
 }
 Write-Output "$mode palette OK"
}
