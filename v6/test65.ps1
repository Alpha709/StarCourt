param([switch]$WithControls)
Add-Type -Name Active -Namespace StarCourtWindow -MemberDefinition '[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern System.IntPtr GetForegroundWindow();'
function Request-Exit($target){
 $target.Refresh()
 if(!$target.MainWindowHandle.ToInt64()){Start-Process -FilePath $exe; Start-Sleep -Seconds 3; $target.Refresh()}
 $shell=New-Object -ComObject WScript.Shell
 $null=$shell.AppActivate($target.Id)
 Start-Sleep -Milliseconds 400
 if(!$target.MainWindowHandle.ToInt64() -or [StarCourtWindow.Active]::GetForegroundWindow() -ne $target.MainWindowHandle){return $false}
 $shell.SendKeys('^q')
 return $true
}
$ErrorActionPreference='Stop'
$log=Join-Path $PSScriptRoot 'test65.log'
function Report-Step($msg){Write-Host $msg; Add-Content $log "$([datetime]::Now.ToString('T')) $msg" -Encoding utf8}
$exe=Join-Path (Get-AppxPackage OpenAI.Codex).InstallLocation 'app\ChatGPT.exe'
$sha=[Security.Cryptography.SHA256]::Create()
try{$cssHash=[BitConverter]::ToString($sha.ComputeHash([IO.File]::ReadAllBytes("$PSScriptRoot\embedded.css"))).Replace('-','')}finally{$sha.Dispose()}
if($cssHash -ne '3BE5CA0E91D7F4154AEA34E7BA557DBC68F6DD71707D6C7F0D8E084CC8EA9F53'){throw 'CSS changed'}
if(Get-Process ChatGPT -ErrorAction SilentlyContinue | Where-Object Path -eq $exe){
 Write-Output 'Codex is still running. Use Ctrl+Q in Codex first, then run this launcher again.'
 exit 1
}
if(Get-Process StarCourt,StarCourt65 -ErrorAction SilentlyContinue){Write-Output 'Exit StarCourt first';exit 1}
Report-Step 'Standalone test started'
$p=$null
try{
 $p=Start-Process -FilePath $exe -ArgumentList '--remote-debugging-address=127.0.0.1','--remote-debugging-port=0' -PassThru
 Report-Step 'Waiting for Codex to finish startup. Open New Chat once the sidebar is ready.'
 Start-Sleep -Seconds 7
 $listeners=@(Get-NetTCPConnection -State Listen -OwningProcess $p.Id -ErrorAction SilentlyContinue)
 if($listeners.Count -ne 1 -or $listeners[0].LocalAddress -ne '127.0.0.1'){throw 'No unique loopback listener'}
 Report-Step 'Waiting for chat/home up to 150s. The 180s preview starts only after CSS matches.'
 if(Get-Process StarCourt,StarCourt65 -ErrorAction SilentlyContinue){throw 'Exit existing StarCourt before testing'}
 if($WithControls){
 [void][Reflection.Assembly]::LoadFrom("$PSScriptRoot\controls\Panel.dll")
 $panelThread=[StarCourt]::StartPanel()
 $controllerId=$PID
 } else {
  [void][Reflection.Assembly]::LoadFrom("$PSScriptRoot\controls\NativeThemeV2.dll")
  $controllerId=0
 }
 $ErrorActionPreference="Continue"
 & 'C:\Program Files\nodejs\node.exe' "$PSScriptRoot\test65.mjs" $listeners[0].LocalPort $controllerId 2>&1 | ForEach-Object {
  if($_ -ceq 'STARCOURT_TOGGLE_NATIVE' -and !$WithControls){
   try {
    $p.Refresh()
    if($p.MainWindowHandle -ne [IntPtr]::Zero -and [StarCourtWindow.Active]::GetForegroundWindow() -eq $p.MainWindowHandle){
     $mode=[StarCourt]::ToggleNative($p.MainWindowHandle)
     Report-Step "Native theme command result $mode"
    }else{Report-Step 'Theme skipped: Codex not focused'}
   }catch{
    $reason=$_.Exception.GetBaseException().GetType().Name
    Report-Step "Theme command failed ($reason). Session retained."
   }
  }else{Report-Step "$_"}
 }
 $result=$LASTEXITCODE; $ErrorActionPreference="Stop"; Report-Step "Result $result"
}catch{Report-Step $_.Exception.Message}
finally{
 if($panelThread){[StarCourt]::StopPanel(); [void]$panelThread.Join(1800)}
 if($p -and !$p.HasExited){
  $p.Refresh()
  if(!(Request-Exit $p) -or !$p.WaitForExit(15000)){Report-Step 'Please fully exit Codex to close test listener.';exit 2}
 }
 Start-Process -FilePath $exe
 Report-Step 'Requested normal launch'
}







