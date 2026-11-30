namespace KaiAutoFadePc;
public partial class App : System.Windows.Application {
 System.Threading.Mutex? instance;
 bool owns;
 [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern uint SetThreadExecutionState(uint flags);
 protected override void OnStartup(System.Windows.StartupEventArgs e){instance=new System.Threading.Mutex(true,@"Local\KaiAutoFadePc.SingleInstance",out owns);if(!owns){System.Windows.MessageBox.Show("KaiAutoFade PC is already running.");Shutdown();return;}SetThreadExecutionState(0x80000001u);base.OnStartup(e);}
 protected override void OnExit(System.Windows.ExitEventArgs e){if(owns){SetThreadExecutionState(0x80000000u);instance?.ReleaseMutex();}instance?.Dispose();base.OnExit(e);}
}