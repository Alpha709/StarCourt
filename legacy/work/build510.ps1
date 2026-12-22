$fx="C:/Windows/Microsoft.NET/Framework64/v4.0.30319"
& "$fx/csc.exe" /nologo /target:winexe /platform:x64 /out:outputs\StarCourt-V5.10\StarCourt.exe /resource:work\v510\original.png,original /resource:work\v510\sleep.png,sleep "/r:$fx/WPF/PresentationCore.dll" "/r:$fx/WPF/WindowsBase.dll" "/r:$fx/WPF/PresentationFramework.dll" "/r:$fx/WPF/UIAutomationClient.dll" "/r:$fx/WPF/UIAutomationTypes.dll" /r:System.Xaml.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll work\v510\StarCourt.cs











