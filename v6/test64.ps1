Add-Type -Name Active -Namespace StarCourt -MemberDefinition '[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern System.IntPtr GetForegroundWindow();'
function Request-Exit($target){
 $target.Refresh()
 if(!$target.MainWindowHandle.ToInt64()){Start-Process -FilePath $exe; Start-Sleep -Seconds 3; $target.Refresh()}
 $shell=New-Object -ComObject WScript.Shell
 $null=$shell.AppActivate($target.Id)
 Start-Sleep -Milliseconds 400
 if(!$target.MainWindowHandle.ToInt64() -or [StarCourt.Active]::GetForegroundWindow() -ne $target.MainWindowHandle){return $false}
 $shell.SendKeys('^q')
 return $true
}
$ErrorActionPreference='Stop'
$log=Join-Path $PSScriptRoot 'test64.log'
function Report-Step($msg){Write-Host $msg; Add-Content $log "$([datetime]::Now.ToString('T')) $msg" -Encoding utf8}
$exe=Join-Path (Get-AppxPackage OpenAI.Codex).InstallLocation 'app\ChatGPT.exe'
if((Get-FileHash "$PSScriptRoot\embedded.css").Hash -ne '3BE5CA0E91D7F4154AEA34E7BA557DBC68F6DD71707D6C7F0D8E084CC8EA9F53'){throw 'CSS changed'}
if(Get-Process ChatGPT -ErrorAction SilentlyContinue | Where-Object Path -eq $exe){
 Write-Output 'Codex is still running. Use Ctrl+Q in Codex first, then run this launcher again.'
 exit 1
}
Report-Step 'Standalone test started'
$p=$null
try{
 $p=Start-Process -FilePath $exe -ArgumentList '--remote-debugging-address=127.0.0.1','--remote-debugging-port=0' -PassThru
 Report-Step 'Waiting for Codex to finish startup. Open New Chat once the sidebar is ready.'
 Start-Sleep -Seconds 7
 $listeners=@(Get-NetTCPConnection -State Listen -OwningProcess $p.Id -ErrorAction SilentlyContinue)
 if($listeners.Count -ne 1 -or $listeners[0].LocalAddress -ne '127.0.0.1'){throw 'No unique loopback listener'}
 Report-Step 'Waiting for chat/home up to 150s. The 45s preview starts only after CSS matches.'
 $ErrorActionPreference="Continue"
 & 'C:\Program Files\nodejs\node.exe' "$PSScriptRoot\test64.mjs" $listeners[0].LocalPort 2>&1 | ForEach-Object {Report-Step "$_"}
 $result=$LASTEXITCODE; $ErrorActionPreference="Stop"; Report-Step "Result $result"
}catch{Report-Step $_.Exception.Message}
finally{
 if($p -and !$p.HasExited){
  $p.Refresh()
  if(!(Request-Exit $p) -or !$p.WaitForExit(15000)){Report-Step 'Please fully exit Codex to close test listener.';exit 2}
 }
 Start-Process -FilePath $exe
 Report-Step 'Requested normal launch'
}




