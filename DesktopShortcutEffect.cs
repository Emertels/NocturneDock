using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace NocturneDock;

public partial class MainWindow
{
    private void ShowDesktopShortcutEffectAt(Point screenPoint)
    {
        if (settings.DisableMinimizeAnimations) return;
        try
        {
            const double size = 112;
            var dpi = VisualTreeHelper.GetDpi(this);
            var canvas = new Canvas { Width = size, Height = size, IsHitTestVisible = false };
            var window = new Window
            {
                Width = size, Height = size,
                Left = screenPoint.X / dpi.DpiScaleX - size / 2,
                Top = screenPoint.Y / dpi.DpiScaleY - size / 2,
                WindowStyle = WindowStyle.None, ResizeMode = ResizeMode.NoResize,
                AllowsTransparency = true, Background = Brushes.Transparent,
                ShowInTaskbar = false, ShowActivated = false, Topmost = true,
                IsHitTestVisible = false, Content = canvas
            };
            var accent = GetPalette().Accent;
            for (var i = 0; i < 12; i++)
            {
                var side = 4 + i % 3 * 2;
                var angle = Math.PI * 2 * i / 12;
                var distance = 25 + i % 3 * 7;
                var rotation = new RotateTransform(i * 15);
                var scale = new ScaleTransform(1, 1);
                var move = new TranslateTransform();
                var transforms = new TransformGroup();
                transforms.Children.Add(rotation);
                transforms.Children.Add(scale);
                transforms.Children.Add(move);
                var square = new Border
                {
                    Width = side, Height = side, CornerRadius = new CornerRadius(1),
                    Background = new SolidColorBrush(Color.FromArgb(180, accent.R, accent.G, accent.B)),
                    BorderBrush = new SolidColorBrush(accent), BorderThickness = new Thickness(.6),
                    RenderTransformOrigin = new Point(.5, .5), RenderTransform = transforms
                };
                Canvas.SetLeft(square, size / 2 - side / 2d);
                Canvas.SetTop(square, size / 2 - side / 2d);
                canvas.Children.Add(square);
                var duration = TimeSpan.FromMilliseconds(430 + i % 3 * 45);
                var easing = new CubicEase { EasingMode = EasingMode.EaseOut };
                move.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(0, Math.Cos(angle) * distance, duration) { EasingFunction = easing });
                move.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, Math.Sin(angle) * distance - 6, duration) { EasingFunction = easing });
                rotation.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation(i * 15, i * 15 + 100, duration));
                scale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(1, .25, duration));
                scale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(1, .25, duration));
                square.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimationUsingKeyFrames
                {
                    KeyFrames = new DoubleKeyFrameCollection
                    {
                        new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.Zero)),
                        new LinearDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(55))),
                        new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(duration))
                    }
                });
            }
            window.Show();
            MakeWindowClickThrough(window);
            var closeTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(600) };
            closeTimer.Tick += (_, _) => { closeTimer.Stop(); window.Close(); };
            closeTimer.Start();
        }
        catch { /* A decorative effect must not interrupt shortcut creation. */ }
    }
}
