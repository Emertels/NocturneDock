using System;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace NocturneDock;

public partial class App : System.Windows.Application
{
    private static Mutex? instanceMutex;
    private static EventWaitHandle? secondLaunchSignal;
    private RegisteredWaitHandle? secondLaunchWaitHandle;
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
        secondLaunchWaitHandle = ThreadPool.RegisterWaitForSingleObject(
            secondLaunchSignal,
            (_, timedOut) =>
            {
                if (timedOut) return;
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (MainWindow is MainWindow current) current.RevealFromSecondLaunch();
                }), DispatcherPriority.Normal);
            },
            null,
            Timeout.Infinite,
            executeOnlyOnce: false);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        secondLaunchWaitHandle?.Unregister(null);
        secondLaunchWaitHandle = null;
        secondLaunchSignal?.Dispose();
        if (ownsMutex) instanceMutex?.ReleaseMutex();
        instanceMutex?.Dispose();
        base.OnExit(e);
    }
}
