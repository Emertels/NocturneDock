using System.Windows;
using System.Windows.Threading;
using System.Threading;

namespace NocturneDock;

public partial class App : System.Windows.Application
{
    private static Mutex? instanceMutex;
    private static EventWaitHandle? secondLaunchSignal;
    private DispatcherTimer? secondLaunchPoller;
    private static bool ownsMutex;

    private void Application_Startup(object sender, StartupEventArgs e)
    {
        secondLaunchSignal = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\NocturneDock_ShowExisting");
        instanceMutex = new Mutex(true, "Local\\NocturneDock_Instance_1", out var firstInstance);
        ownsMutex = firstInstance;
        if (!firstInstance)
        {
            secondLaunchSignal.Set();
            Shutdown();
            return;
        }
        var startHiddenFromWindows = e.Args.Contains("--startup", StringComparer.OrdinalIgnoreCase);
        var main = new MainWindow(startHiddenFromWindows);
        MainWindow = main;
        main.Show();
        secondLaunchPoller = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
        secondLaunchPoller.Tick += (_, _) =>
        {
            try
            {
                if (secondLaunchSignal.WaitOne(0) && MainWindow is MainWindow current) current.RevealFromSecondLaunch();
            }
            catch (ObjectDisposedException) { secondLaunchPoller.Stop(); }
        };
        secondLaunchPoller.Start();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        secondLaunchPoller?.Stop();
        secondLaunchSignal?.Dispose();
        if (ownsMutex) instanceMutex?.ReleaseMutex();
        instanceMutex?.Dispose();
        base.OnExit(e);
    }
}
