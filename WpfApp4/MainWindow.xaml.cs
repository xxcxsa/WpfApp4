using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
namespace WpfApp4 {
 public partial class MainWindow : Window {
  public MainWindow(){ InitializeComponent(); }
  private async void CalcSum_Click(object s,RoutedEventArgs e){
   Progress.Value=0; Output.Text="Вычисление...";
   long result=await Task.Run(()=>{
    long sum=0;
    for(int i=1;i<=100000000;i++){
     sum+=i;
     if(i%1000000==0) Dispatcher.Invoke(()=>Progress.Value+=1);
    } return sum;
   });
   Output.Text=$"Сумма = {result}";
  }
  private async void LoadData_Click(object s,RoutedEventArgs e){
   Output.Text="Загрузка данных...";
   using HttpClient c=new HttpClient();
   Output.Text=await c.GetStringAsync("https://jsonplaceholder.typicode.com/todos/1");
  }
  private void BlockUI_Click(object s,RoutedEventArgs e){
   Output.Text="UI заблокирован на 5 секунд...";
   System.Threading.Thread.Sleep(5000);
   Output.Text="Операция завершена";
  }
  private void Clear_Click(object s,RoutedEventArgs e){ Progress.Value=0; Output.Clear(); }
 }}