using System.Windows;
namespace X9;
public partial class App:Application{
 protected override void OnStartup(StartupEventArgs e){base.OnStartup(e);
  DispatcherUnhandledException+=(o,a)=>{a.Handled=true;};
  AppDomain.CurrentDomain.UnhandledException+=(o,a)=>{};
  System.Threading.Tasks.TaskScheduler.UnobservedTaskException+=(o,a)=>{a.SetObserved();};
 }
}
