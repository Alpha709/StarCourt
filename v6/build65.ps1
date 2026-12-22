$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$src=Get-Content ..\legacy\work\v510\StarCourt.cs -Encoding UTF8
if($src[544] -notmatch 'DrawScene'){throw 'Base controller changed'}
$src[544]=' if(changing)Veil(d,w,h);'
$src[452]=$src[452].Substring($src[452].IndexOf('if(!IsVisible)'))
$src[48]=$src[48].Replace('showPet,showTop','showPet,showTop,off')
$src[49]=$src[49].Replace('showTop=bool.Parse(v[11]);','showTop=bool.Parse(v[11]);if(v.Length>12)off=bool.Parse(v[12]);')
$src[77]=$src[77].Replace('off=!off;','off=!off;Save();')
$src[82]=$src[82].Replace('Read();','strength=90;scale=100;full=true;Read();')
$src[73]=$src[73].Replace('strength=26;scale=80;full=night','strength=90;scale=100;full=true;night')
$src[75]=$src[75].Replace('退出星庭','结束测试并重启 Codex')
foreach($n in 251,253,259){$src[$n-1]=''}
$src[59]=''
$src[58]=''
$src[61]=''
$src[65]=''
$src[76]=$src[76] -replace '(color|dark|reduce|decor)\.Checked=\w+;',''
$src[260]=' var done=new Button{Content="完成",Foreground=Brushes.White,Background=Ink("#7956A8"),Height=31,BorderThickness=new Thickness(0),Margin=new Thickness(0,12,0,0)};'
$code=($src -join [Environment]::NewLine).Replace('StarCourtV510','StarCourtV65').Replace('5.10','6.5').Replace('龙娘与光环','龙娘').Replace('播放动画','星盘旋转').Replace('暂停动画','暂停星盘')
Set-Content controls\Controller.cs $code -Encoding UTF8
$fx='C:/Windows/Microsoft.NET/Framework64/v4.0.30319'
& "$fx/csc.exe" /nologo /target:winexe /platform:x64 /out:controls\StarCourt65.exe /resource:..\legacy\work\v510\original.png,original /resource:..\legacy\work\v510\sleep.png,sleep "/r:$fx/WPF/PresentationCore.dll" "/r:$fx/WPF/WindowsBase.dll" "/r:$fx/WPF/PresentationFramework.dll" "/r:$fx/WPF/UIAutomationClient.dll" "/r:$fx/WPF/UIAutomationTypes.dll" /r:System.Xaml.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll controls\Controller.cs
if($LASTEXITCODE){throw 'Compile failed'}

