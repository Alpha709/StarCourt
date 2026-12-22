$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
New-Item -ItemType Directory -Force controls | Out-Null
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /r:System.Windows.Forms.dll /out:StarCourtLauncher.exe Launcher.cs
if($LASTEXITCODE){throw 'Launcher build failed'}
& .\build-native.ps1
