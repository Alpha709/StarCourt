using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
class Launcher {
 [STAThread] static int Main(string[] args) {
  string dir=AppDomain.CurrentDomain.BaseDirectory;
  string script=Path.Combine(dir,"StarCourt.ps1");
  bool check=args.Length==1 && args[0]=="--check";
  try {
   var start=new ProcessStartInfo {
    FileName=Path.Combine(Environment.SystemDirectory,@"WindowsPowerShell\v1.0\powershell.exe"),
    Arguments="-NoProfile -NonInteractive -File \""+script+"\""+(check?" -CheckOnly":""),
    WorkingDirectory=dir,UseShellExecute=false,CreateNoWindow=true,
    WindowStyle=ProcessWindowStyle.Hidden
   };
   using(var p=Process.Start(start)){
    if(check){p.WaitForExit();return p.ExitCode;}
   }
   return 0;
  }catch(Exception e){if(!check)MessageBox.Show(e.Message,"Codex 星庭");return 1;}
 }
}
