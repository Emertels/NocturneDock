using System.Diagnostics;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace NocturneDock;

public partial class MainWindow
{
    private static readonly (string Name, string Url, string Description, string Icon)[] AboutLinks =
    [
        ("GitHub", "https://github.com/Emertels?tab=repositories", "Veja meus projetos no GitHub.",
            "M3,3 L10,3 L10,18 L3,18 Z M10,3 L17,3 L17,18 L10,18 M5,6 L8,6 M5,9 L8,9 M12,6 L15,6 M12,9 L15,9 M5,12 L8,12 M12,12 L15,12"),
        ("YouTube", "https://www.youtube.com/@emersonteles2379", "Assista aos vídeos do meu canal.",
            "M4,4 L16,4 Q19,4 19,7 L19,13 Q19,16 16,16 L4,16 Q1,16 1,13 L1,7 Q1,4 4,4 Z M8,7 L13,10 L8,13 Z"),
        ("Discord", "https://emertels.github.io/discord", "Entre no meu servidor do Discord.",
            "M6,4 Q10,2 14,4 L16,3 Q19,7 19,14 L15,17 L13,14 Q10,15 7,14 L5,17 L1,14 Q1,7 4,3 Z M7,8 A1.5,1.5 0 1 0 7,11 A1.5,1.5 0 1 0 7,8 M13,8 A1.5,1.5 0 1 0 13,11 A1.5,1.5 0 1 0 13,8"),
        ("Ko-fi", "https://ko-fi.com/emertels", "Apoie meu trabalho no Ko-fi.",
            "M2,5 L14,5 L14,12 Q14,16 8,16 Q2,16 2,12 Z M14,6 L16,6 Q20,6 19,9 Q19,12 14,12 M1,18 L16,18 M5,8 C5,6 8,6 8,8 C8,6 11,6 11,8 Q11,10 8,12 Q5,10 5,8 Z")
    ];

    private void AddAboutLinks(StackPanel about)
    {
        var links = new WrapPanel { Margin = new Thickness(0, 15, 0, 3) };
        foreach (var link in AboutLinks)
        {
            var button = CreateLabelPickerButton(link.Name);
            button.Tag = null; // The content combines a vector icon and a brand name.
            button.Uid = "AboutLink:" + link.Name;
            button.Cursor = Cursors.Hand;
            AutomationProperties.SetName(button, link.Name);
            var content = new StackPanel { Orientation = Orientation.Horizontal };
            var icon = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse(link.Icon), Width = 19, Height = 19,
                Stretch = Stretch.Uniform, StrokeThickness = 1.4,
                StrokeLineJoin = PenLineJoin.Round, StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round, Margin = new Thickness(0, 0, 8, 0)
            };
            icon.SetResourceReference(Shape.StrokeProperty, "SettingsAccent");
            content.Children.Add(icon);
            content.Children.Add(new TextBlock { Text = link.Name, VerticalAlignment = VerticalAlignment.Center });
            button.Content = content;
            var tip = new ToolTip
            {
                Content = Translate(link.Description), Tag = link.Description,
                PlacementTarget = button, Placement = PlacementMode.Custom,
                CustomPopupPlacementCallback = (popupSize, targetSize, offset) =>
                    [new CustomPopupPlacement(new Point(0, -popupSize.Height - 6), PopupPrimaryAxis.Horizontal)],
                Background = new SolidColorBrush(Color.FromRgb(15, 20, 27)),
                Foreground = new SolidColorBrush(Color.FromRgb(225, 232, 238)),
                Padding = new Thickness(10, 7, 10, 7), BorderThickness = new Thickness(1)
            };
            tip.SetResourceReference(Control.BorderBrushProperty, "SettingsAccent");
            var template = new ControlTemplate(typeof(ToolTip));
            var surface = new FrameworkElementFactory(typeof(Border));
            surface.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            surface.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
            surface.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
            surface.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
            surface.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
            surface.AppendChild(new FrameworkElementFactory(typeof(ContentPresenter)));
            template.VisualTree = surface;
            tip.Template = template;
            tip.Opened += (_, _) => tip.Content = Translate(link.Description);
            button.ToolTip = tip;
            ToolTipService.SetInitialShowDelay(button, 250);
            button.Click += (_, _) =>
            {
                try { Process.Start(new ProcessStartInfo(link.Url) { UseShellExecute = true }); }
                catch { ShowDockMessage("Não foi possível abrir o link.", "Nocturne Dock", image: MessageBoxImage.Warning); }
            };
            links.Children.Add(button);
        }
        about.Children.Add(links);
    }
}
