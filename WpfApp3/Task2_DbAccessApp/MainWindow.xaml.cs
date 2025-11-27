using System; using System.Threading; using System.Threading.Tasks; using System.Windows;

namespace Task2_DbAccessApp{
public partial class MainWindow:Window{

SemaphoreSlim sem = new SemaphoreSlim(4,4);
ReaderWriterLockSlim cfg = new ReaderWriterLockSlim();
string conf="SQL=Initial";

public MainWindow(){ InitializeComponent(); }

async Task Connect(int id){
    await sem.WaitAsync();
    try{ Log($"Conn{id}..."); await Task.Delay(2000); Log($"Conn{id} ✓"); }
    finally{ sem.Release(); }
}

void RunDB(object s,RoutedEventArgs e){ for(int i=1;i<=6;i++) Task.Run(()=>Connect(i)); }

void UpdateCfg(object s,RoutedEventArgs e){
    cfg.EnterWriteLock(); conf=$"UPDATED {DateTime.Now}"; cfg.ExitWriteLock();
    Log($"Config → {conf}");
}

void Log(string m)=>Dispatcher.Invoke(()=>LogBox.Items.Add(m));

}}