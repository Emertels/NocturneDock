using System.Reflection;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using NocturneDock;
using WpfApplication = System.Windows.Application;
using WpfComboBox = System.Windows.Controls.ComboBox;

internal static class Program
{
    [STAThread]
    private static int Main()
    {
        var app = new WpfApplication { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        Exception? failure = null;
        app.DispatcherUnhandledException += (_, e) => { failure = e.Exception; e.Handled = true; };
        var main = new MainWindow();
        app.MainWindow = main;
        main.Show();
        var openTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
        openTimer.Tick += (_, _) =>
        {
            openTimer.Stop();
            try { typeof(MainWindow).GetMethod("OpenSettings", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(main, null); }
            catch (Exception ex) { failure = ex; app.Shutdown(); }
        };
        openTimer.Start();

        var exerciseTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(120) };
        var started = DateTime.UtcNow;
        var exercised = false;
        exerciseTimer.Tick += (_, _) =>
        {
            try
            {
                var dialog = app.Windows.OfType<Window>().FirstOrDefault(w => w != main);
                if (dialog is not null && dialog.IsVisible && !exercised)
                {
                    dialog.UpdateLayout();
                    foreach (var combo in Descendants<WpfComboBox>(dialog).Where(c => c.Items.Count > 1))
                    {
                        combo.IsDropDownOpen = true;
                        dialog.UpdateLayout();
                        combo.SelectedIndex = (combo.SelectedIndex + 1) % combo.Items.Count;
                        combo.IsDropDownOpen = false;
                    }
                    foreach (var slider in Descendants<Slider>(dialog))
                        slider.Value = Math.Clamp((slider.Minimum + slider.Maximum) / 2, slider.Minimum, slider.Maximum);
                    dialog.UpdateLayout();
                    exercised = true;
                    dialog.Close();
                    exerciseTimer.Stop();
                    main.Close();
                    app.Shutdown();
                }
                else if (DateTime.UtcNow - started > TimeSpan.FromSeconds(12))
                {
                    failure = new TimeoutException("Settings dialog did not open in time.");
                    exerciseTimer.Stop(); main.Close(); app.Shutdown();
                }
            }
            catch (Exception ex)
            {
                failure = ex;
                exerciseTimer.Stop();
                foreach (Window window in app.Windows) window.Close();
                app.Shutdown();
            }
        };
        exerciseTimer.Start();
        app.Run();
        File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "ui-smoke-result.txt"),
            (exercised ? "Settings opened; combo boxes and sliders responded." : "Settings smoke check did not complete.") +
            (failure is null ? string.Empty : Environment.NewLine + failure));
        return exercised && failure is null ? 0 : 1;
    }

    private static IEnumerable<T> Descendants<T>(DependencyObject parent) where T : DependencyObject
    {
        for (var i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);
            if (child is T found) yield return found;
            foreach (var nested in Descendants<T>(child)) yield return nested;
        }
    }
}
