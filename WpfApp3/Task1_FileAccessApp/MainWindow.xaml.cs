using System; using System.IO; using System.Threading; using System.Threading.Tasks; using System.Windows;

namespace Task1_FileAccessApp{
public partial class MainWindow:Window{

SemaphoreSlim sem = new SemaphoreSlim(3,3);
ReaderWriterLockSlim rw = new ReaderWriterLockSlim();
string file="data.txt";

public MainWindow(){ InitializeComponent(); Log("Старт приложения"); }

void StartWriteTasks(object s,RoutedEventArgs e){ for(int i=1;i<=5;i++) Task.Run(()=>Write(i)); }

async Task Write(int id){
    Log($"TASK{id} ожидает...");
    await sem.WaitAsync();
    try{
        Log($"TASK{id} пишет...");
        rw.EnterWriteLock();
        File.AppendAllText(file,$"{id} → {DateTime.Now}\n");
        rw.ExitWriteLock();
        await Task.Delay(2000);
        Log($"TASK{id} завершено");
    }finally{ sem.Release(); }
}

void ClearFile(object s,RoutedEventArgs e){
    rw.EnterWriteLock(); File.WriteAllText(file,""); rw.ExitWriteLock();
    Log("Файл очищен 🔥");
}

void ClearLog(object s,RoutedEventArgs e)=>LogBox.Items.Clear();
void Log(string m)=> Dispatcher.Invoke(()=>LogBox.Items.Add(m));

}}