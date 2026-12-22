$ErrorActionPreference='Stop'
$exe=Join-Path (Get-AppxPackage OpenAI.Codex).InstallLocation 'app\ChatGPT.exe'
$dir=New-Item -ItemType Directory -Path (Join-Path $env:TEMP ("StarCourt-"+[guid]::NewGuid()))
$p=Start-Process -FilePath $exe -ArgumentList @("--user-data-dir=`"$($dir.FullName)`"","--remote-debugging-address=127.0.0.1","--remote-debugging-port=0","--no-first-run") -WindowStyle Hidden -PassThru
try {
 for($i=0;$i -lt 24;$i++){Start-Sleep -Milliseconds 500;if($p.HasExited -or (Test-Path "$dir\DevToolsActivePort")){break}}
 if($p.HasExited){throw 'No separate process'}
 $port=[int](Get-Content "$dir\DevToolsActivePort" -First 1)
 $null=Get-NetTCPConnection -OwningProcess $p.Id -State Listen -LocalAddress 127.0.0.1 -LocalPort $port
 Start-Sleep -Seconds 3
 node "$PSScriptRoot\probe.mjs" $dir.FullName
 if($LASTEXITCODE){throw 'CSS test failed'}
}finally{
 if(!$p.HasExited){$null=$p.CloseMainWindow();if(!$p.WaitForExit(2000)){$p.Kill();$p.WaitForExit()}}
}
