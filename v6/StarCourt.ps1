param([switch]$CheckOnly)
Add-Type -Name Active -Namespace StarCourtWindow -MemberDefinition '[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern System.IntPtr GetForegroundWindow();'
$ErrorActionPreference='Stop'
$log=Join-Path $PSScriptRoot 'StarCourt.log'
function Report-Step($msg){Write-Host $msg; Add-Content $log "$([datetime]::Now.ToString('T')) $msg" -Encoding utf8}
$exe=Join-Path (Get-AppxPackage OpenAI.Codex).InstallLocation 'app\ChatGPT.exe'
$sha=[Security.Cryptography.SHA256]::Create()
try{$cssHash=[BitConverter]::ToString($sha.ComputeHash([IO.File]::ReadAllBytes("$PSScriptRoot\embedded.css"))).Replace('-','')}finally{$sha.Dispose()}
if($cssHash -ne '3BE5CA0E91D7F4154AEA34E7BA557DBC68F6DD71707D6C7F0D8E084CC8EA9F53'){throw 'CSS changed'}

foreach($file in 'test65.mjs','controls\NativeThemeV2.dll','inline.mjs','settings65.mjs','maiden.webp','C:\Program Files\nodejs\node.exe'){
 $path=if([IO.Path]::IsPathRooted($file)){$file}else{Join-Path $PSScriptRoot $file}
 if(!(Test-Path -LiteralPath $path)){throw "Missing $file"}
}
[void][Reflection.Assembly]::LoadFrom("$PSScriptRoot\controls\NativeThemeV2.dll")
if($CheckOnly){Write-Output "Ready: $exe";return}
$lock=New-Object Threading.Mutex($false,'Local\StarCourtDailyLauncher')
try{$owner=$lock.WaitOne(0)}catch [Threading.AbandonedMutexException]{$owner=$true}
if(!$owner -or (Get-Process ChatGPT -ErrorAction SilentlyContinue | Where-Object Path -eq $exe)){
 Start-Process -FilePath $exe
 return
}
try{
 $p=Start-Process -FilePath $exe -ArgumentList '--remote-debugging-address=127.0.0.1','--remote-debugging-port=0' -PassThru
 $limit=[datetime]::Now.AddSeconds(45)
 do{
  Start-Sleep -Milliseconds 800
  if($p.HasExited){return}
  $listeners=@(Get-NetTCPConnection -State Listen -OwningProcess $p.Id -ErrorAction SilentlyContinue | Where-Object LocalAddress -eq '127.0.0.1')
 }until($listeners.Count -eq 1 -or [datetime]::Now -gt $limit)
 if($listeners.Count -ne 1){throw 'No unique local listener'}
 Report-Step 'Daily session started'
 $ErrorActionPreference="Continue"
 & 'C:\Program Files\nodejs\node.exe' "$PSScriptRoot\test65.mjs" $listeners[0].LocalPort 0 daily 2>&1 | ForEach-Object {
  if($_ -ceq 'STARCOURT_TOGGLE_NATIVE'){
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

 if(!$p.HasExited -and !$p.WaitForExit(3000)){
  throw 'Background connection stopped'
 }
}catch{
 Report-Step $_.Exception.Message
 (New-Object -ComObject WScript.Shell).Popup('星庭连接中断。请用 Ctrl+Q 完全退出 Codex 关闭调试端口，再从星庭图标启动。',20,'Codex 星庭',48) | Out-Null
}finally{
 if($owner){$lock.ReleaseMutex()}
 $lock.Dispose()
}
