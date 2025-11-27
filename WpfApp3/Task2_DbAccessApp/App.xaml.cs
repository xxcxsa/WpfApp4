using System.Threading;
using System.Windows;

namespace Task2_DbAccessApp{
public partial class App:Application{
static Mutex m=new Mutex(true,"DB_MUTEX",out bool ok);
protected override void OnStartup(StartupEventArgs e){
    if(!ok){ MessageBox.Show("Уже запущено!"); Shutdown(); return; }
    base.OnStartup(e);
}}}
