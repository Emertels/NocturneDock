using System.Diagnostics;
using System.Collections.Concurrent;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Markup;
using System.Windows.Shell;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Globalization;
using System.Windows.Threading;
using Microsoft.Win32;
using System.IO.Compression;
using WinForms = System.Windows.Forms;
using Color = System.Windows.Media.Color;
using Brush = System.Windows.Media.Brush;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;
using CheckBox = System.Windows.Controls.CheckBox;
using ComboBox = System.Windows.Controls.ComboBox;
using Panel = System.Windows.Controls.Panel;
using TabControl = System.Windows.Controls.TabControl;
using Point = System.Windows.Point;

namespace NocturneDock;

public sealed class DockEntry
{
    public string Path { get; set; } = "";
    public string ShortcutBackupPath { get; set; } = "";
    public string WorkingDirectory { get; set; } = "";
    public string LaunchMode { get; set; } = "Normal";
    public string Name { get; set; } = "";
    public bool IsSeparator { get; set; }
    public string SeparatorStyle { get; set; } = "Fina";
    public string DockletType { get; set; } = "";
    public string IconPath { get; set; } = "";
    public int IconIndex { get; set; }
}

public sealed class DockSettings : System.Text.Json.Serialization.IJsonOnDeserialized
{
    public int ConfigurationVersion { get; set; } = 20;
    public string ProfileName { get; set; } = "Nocturne Dock";
    public bool? IsPrimaryDock { get; set; }
    public bool SaveConfiguration { get; set; } = true;
    public bool ShowTrayIcon { get; set; }
    public bool ExitOnClose { get; set; }
    public bool StartHidden { get; set; }
    public int IconSize { get; set; } = 40;
    public double Opacity { get; set; } = .20;
    public string Edge { get; set; } = "Superior";
    public string FreeDockEdge { get; set; } = "";
    public double Left { get; set; } = -1;
    public double Top { get; set; } = -1;
    public bool Locked { get; set; }
    public bool AlwaysOnTop { get; set; }
    public bool Magnify { get; set; } = true;
    public bool ShowLabels { get; set; }
    public bool ShowShortcutNamePopups { get; set; } = true;
    public bool AutoHide { get; set; } = true;
    public bool ShowSettingsButton { get; set; } = true;
    public bool ShowAddButton { get; set; } = true;
    public bool ShowClock { get; set; } = true;
    public bool ShowRecycleBin { get; set; }
    public bool ClockShowSeconds { get; set; } = true;
    public bool ShowToolTips { get; set; }
    public int ItemSpacing { get; set; }
    public double DockThickness { get; set; }
    public bool SoftBorder { get; set; } = true;
    public int BorderOpacity { get; set; } = 1;
    public string Theme { get; set; } = "Safira";
    public string DockShape { get; set; } = "Retângulo compacto";
    public string Language { get; set; } = DetectSystemLanguage();
    public int HideDelayMilliseconds { get; set; } = 100;
    public int ShowDelayMilliseconds { get; set; } = 100;
    public int HideTransitionMilliseconds { get; set; } = 700;
    public int ShowTransitionMilliseconds { get; set; } = 150;
    public int VisibilityTransitionMilliseconds { get; set; }
    public bool HideAfterLaunch { get; set; }
    public bool StartWithWindows { get; set; } = true;
    public bool BringToFrontOnHover { get; set; } = true;
    public string MonitorDeviceName { get; set; } = "";
    public bool RunningIndicators { get; set; } = true;
    public bool OpaqueMagnification { get; set; } = true;
    public string Quality { get; set; } = "Alta (lento)";
    public string HoverEffect { get; set; } = "Brilho + ampliação bolha";
    public double Magnification { get; set; } = 1.4848484848484849;
    public int MagnificationScale { get; set; } = 2;
    public int MagnificationTime { get; set; } = 500;
    public int MagnificationSpeed { get; set; } = 100;
    public string Layer { get; set; } = "Sempre abaixo";
    public int Offset { get; set; }
    public int VerticalCompensation { get; set; } = -5;
    public string LaunchEffect { get; set; } = "Efeitos UberIcon";
    public int PopupDelayMilliseconds { get; set; } = 500;
    public bool DisableMinimizeAnimations { get; set; }
    public string LabelFont { get; set; } = "Arial";
    public string LabelFontStyle { get; set; } = "Regular";
    public double LabelFontSize { get; set; } = 10.016713091922005;
    public bool LabelShadow { get; set; }
    public bool LabelBorder { get; set; }
    public bool LabelOutline { get; set; }
    public bool LabelBackground { get; set; }
    public int LabelOpacity { get; set; } = 100;
    private int labelBackgroundOpacity = 20;
    private bool hasStoredLabelBackgroundOpacity;
    public int LabelBackgroundOpacity
    {
        get => labelBackgroundOpacity;
        set { labelBackgroundOpacity = value; hasStoredLabelBackgroundOpacity = true; }
    }
    public string LabelColor { get; set; } = "#FF5BA6FF";
    public bool LabelColorCustom { get; set; }
    public string LabelShadowColor { get; set; } = "#FF5BA6FF";
    public bool LabelShadowColorCustom { get; set; }
    public int LabelShadowOpacity { get; set; } = 20;
    public string LabelBorderColor { get; set; } = "#FF5BA6FF";
    public bool LabelBorderColorCustom { get; set; }
    public int LabelBorderOpacity { get; set; } = 20;
    public int LabelUnderlineOpacity { get; set; } = 20;
    public double IconOpacity { get; set; } = 1;
    public bool HoverIconAura { get; set; }
    public bool AutomaticBackupsEnabled { get; set; } = true;
    public string AutomaticBackupFrequency { get; set; } = "Diariamente";
    public string AutomaticBackupTime { get; set; } = "12:00";
    public int BackupRetentionCount { get; set; } = 10;
    public string AutomaticBackupScope { get; set; } = "Todos os docks";
    public string LastAutomaticBackupPeriod { get; set; } = "";
    public List<DockEntry> Entries { get; set; } = new();

    void System.Text.Json.Serialization.IJsonOnDeserialized.OnDeserialized()
    {
        // New profiles use the captured 20% preference; profiles predating this control retain
        // their former alpha of 150/255 instead of silently changing opacity.
        if (!hasStoredLabelBackgroundOpacity) labelBackgroundOpacity = 59;
    }

    private static string DetectSystemLanguage()
    {
        var culture = CultureInfo.CurrentUICulture;
        return culture.TwoLetterISOLanguageName switch
        {
            "en" => "English",
            "es" => "Español",
            "fr" => "Français",
            "de" => "Deutsch",
            "it" => "Italiano",
            "ja" => "日本語",
            "zh" => "简体中文",
            "ru" => "Русский",
            "ko" => "한국어",
            "hi" => "हिन्दी",
            "pt" when culture.Name.Equals("pt-PT", StringComparison.OrdinalIgnoreCase) => "Português (Portugal)",
            "pt" => "Português (Brasil)",
            _ => "English"
        };
    }
}

internal sealed class BackupArchiveManifest
{
    public int FormatVersion { get; set; } = 3;
    public string Product { get; set; } = "Nocturne Dock";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public string Scope { get; set; } = "CurrentDock";
    public List<string> ProfileFiles { get; set; } = new();
    public string PrimaryProfileFile { get; set; } = "";
    public string DefaultSettingsFile { get; set; } = "";
    public Dictionary<string, string> Sha256 { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public partial class MainWindow : Window
{
    private enum RunningIndicatorState { None, Background, Minimized, Window }

    private static readonly object entryDragTraceLock = new();
    private static readonly string entryDragTracePath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "NocturneDock-drag-diagnostic.log");
    private static readonly string[] LabelPresetColors =
    {
        "#FFFFFF", "#E4EBF0", "#5BA6FF", "#50D287", "#B982FF", "#FFC246",
        "#F55569", "#B6CACE", "#FF7A59", "#39C5BB", "#D66DFF", "#000000"
    };

    private SolidColorBrush? settingsAccentBrush;
    private SolidColorBrush? settingsAccentHighlightBrush;
    private SolidColorBrush? settingsAccentSelectedBrush;
    private ToolTip? settingsActionToolTip;
    private ToolTip? addActionToolTip;
    private readonly string settingsFile;
    private bool isPrimary;
    private readonly bool startedByWindowsStartup;
    private readonly string manifestFile = System.IO.Path.Combine(AppContext.BaseDirectory, "NocturneDocks.json");
    private string? newProfileEdge;
    private bool isHidden;
    private double restoreLeft, restoreTop;
    private string hiddenEdge = "";
    private bool visibilityTransitionActive;
    private bool visibilityTransitionHiding;
    private double visibilityTransitionFromLeft, visibilityTransitionFromTop;
    private double visibilityTransitionToLeft, visibilityTransitionToTop;
    private int visibilityTransitionDuration;
    private readonly Stopwatch visibilityTransitionClock = new();
    private DockSettings settings = new();
    private readonly Dictionary<DockEntry, Window> entryPropertiesWindows = new();
    private readonly List<(FrameworkElement Slot, ScaleTransform? Scale, bool IsSeparator, double AxisSize, bool IsClock, TranslateTransform? LabelFollow, ToolTip? NameTip, FrameworkElement? PopupAnchor, TranslateTransform? SeparatorFollow, UIElement? IconVisual, DropShadowEffect? Glow, Popup? FixedLabelPopup)> hoverVisuals = new();
    private readonly Dictionary<DockEntry, string> runningIndicatorProcessNames = new();
    private readonly Dictionary<DockEntry, System.Windows.Shapes.Path> runningIndicatorDots = new();
    private readonly Dictionary<DockEntry, FrameworkElement> dockletDragVisuals = new();
    private readonly List<double> hoverTargetScales = new();
    private readonly List<double> hoverTargetOffsets = new();
    private readonly List<double> hoverTargetOpacities = new();
    private readonly List<double> hoverTargetGlowOpacities = new();
    private readonly DispatcherTimer hoverAnimationTimer = new() { Interval = TimeSpan.FromMilliseconds(16) };
    private long hoverLastTimestamp;
    private int hoverFocusedIndex = -1;
    private bool initialRevealPending = true;
    private int clockTickCount;
    private bool refreshingRunningIndicators;
    private static readonly ConcurrentDictionary<string, BitmapSource> appIconCache = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<string, BitmapSource> imageFileCache = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<string, string?> shortcutTargetCache = new(StringComparer.OrdinalIgnoreCase);
    private double hoverCrossBleed;
    private double hoverMainBleed;
    private double separatorMotionSpace;
    private DockEntry? contextEntry;
    private readonly DispatcherTimer hideTimer = new() { Interval = TimeSpan.FromMilliseconds(700) };
    private readonly DispatcherTimer showTimer = new() { Interval = TimeSpan.FromMilliseconds(80) };
    private readonly DispatcherTimer saveTimer = new() { Interval = TimeSpan.FromMilliseconds(250) };
    private readonly DispatcherTimer settingsRenderTimer = new() { Interval = TimeSpan.FromMilliseconds(32) };
    private readonly DispatcherTimer visibilityTransitionTimer = new() { Interval = TimeSpan.FromMilliseconds(8) };
    private readonly DispatcherTimer entryDragWatchdogTimer = new() { Interval = TimeSpan.FromMilliseconds(75) };
    private IntPtr entryDragMouseHook;
    private LowLevelMouseProc? entryDragMouseHookProc;
    private DockEntry? dragEntry;
    private FrameworkElement? dragSource;
    private List<DockEntry>? dragOriginalEntryOrder;
    private List<UIElement>? dragOriginalVisualOrder;
    private Window? dragPreviewWindow;
    private ToolTip? dragPreviewSourceTip;
    private bool dragPreviewSourceTipWasOpen;
    private Point dragPreviewIconOffset;
    private Size dragPreviewIconSize;
    private Point dragPointerOffset;
    private Point dragStart;
    private bool isReordering;
    private bool dragCaptionTrackingActive;
    private bool dragCtrlPressed;
    private bool completingEntryDrag;
    private bool shiftDockDragPending;
    private bool shiftDockDragging;
    private bool shiftDragCaptureReleasedForMenu;
    private bool entryDragCaptureReleasedForMenu;
    private bool dockLeftMouseDown;
    private Point dockLeftMouseDownScreen;
    private Point dockLeftMouseDownWindow;
    private DispatcherTimer? pendingIconClickTimer;
    private Button? pendingIconClickButton;
    private bool rightClickMenuPending;
    private Point shiftDockDragOrigin;
    private Point shiftDockWindowOrigin;
    private NativeRect shiftDockWindowRectAtDragStart;
    private bool hasShiftDockWindowRectAtDragStart;
    private int shiftDockPointerOffsetX;
    private int shiftDockPointerOffsetY;
    private readonly Dictionary<IntPtr, (int X, int Y)> shiftDockCaptionOffsets = new();
    private Window? dockSnapPreviewWindow;
    private Point? dockSnapPreviewCenter;
    private string? dockSnapPreviewEdge;
    private string? dockSnapPreviewMonitorDeviceName;
    private int? dockSnapPreviewSpacing;
    private string? positionSettingsBeforeDragEdge;
    private string? positionSettingsBeforeDragMonitor;
    private int positionSettingsBeforeDragOffset;
    private int positionSettingsBeforeDragSpacing;
    private bool hasPositionSettingsBeforeDrag;
    private readonly Dictionary<FrameworkElement, TranslateTransform> reorderTranslations = new();
    private FrameworkElement? externalDropMarker;
    private int? externalDropIndex;
    private bool externalFileDragActive;
    private bool contextMenuOpen;
    private bool settingsDialogOpen;
    private Window? settingsWindow;
    private Slider? iconSizeSettingsSlider;
    private ComboBox? positionMonitorSettingsCombo;
    private ComboBox? positionEdgeSettingsCombo;
    private Slider? positionOffsetSettingsSlider;
    private Slider? positionSpacingSettingsSlider;
    private WinForms.Screen[]? positionSettingsScreens;
    private bool positionEdgeEdited;
    private bool positionMonitorEdited;
    private bool positionOffsetEdited;
    private bool positionSpacingEdited;
    private readonly ScaleTransform wheelResizeTransform = new(1, 1);
    private bool syncingWheelSize;
    private bool syncingPositionSettings;
    private bool syncingClockSetting;
    private bool syncingDockItemSettingsControls;
    private CheckBox? showClockSettingsControl;
    private CheckBox? showRecycleBinSettingsControl;
    private CheckBox? showSettingsButtonSettingsControl;
    private CheckBox? showAddButtonSettingsControl;
    private readonly List<Popup> fixedLabelPopups = new();
    private sealed record SliderLabelMetadata(string Caption, Slider Slider, string Unit, Func<double, string>? Formatter);
    private CheckBox? autoHideSettingsControl;
    private bool IsSettingsControlVisible => settings.ShowSettingsButton;
    private bool IsAddControlVisible => settings.ShowAddButton;
    private static bool IsDockEdge(string edge) => edge is "Superior" or "Inferior" or "Esquerda" or "Direita";
    private bool IsAutoHideActive => settings.AutoHide && IsDockEdge(settings.Edge);
    private string DockLayoutEdge => settings.Edge == "Livre"
        ? IsDockEdge(settings.FreeDockEdge) ? settings.FreeDockEdge : "Inferior"
        : settings.Edge;
    private bool IsDockVerticallyArranged => DockLayoutEdge is "Esquerda" or "Direita";
    private string GetDockExitMenuLabel()
        => Application.Current.Windows.OfType<MainWindow>().Count() > 1 ? "Sair deste dock" : "Sair do dock";
    private bool removeDockOnClose;
    private readonly DispatcherTimer clockTimer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly DispatcherTimer backupScheduleTimer = new() { Interval = TimeSpan.FromSeconds(30) };
    private readonly DispatcherTimer revealTimer = new() { Interval = TimeSpan.FromMilliseconds(25) };
    private readonly DispatcherTimer externalDragMonitorTimer = new() { Interval = TimeSpan.FromMilliseconds(100) };
    private WinForms.NotifyIcon? trayIcon;
    private Window? trayPopup;
    private static readonly object BackupLock = new();
    private static bool backupRestoreInProgress;
    private static bool explicitApplicationExitRequested;
    private static readonly string[] SupportedLanguages = { "English", "Español", "Français", "Deutsch", "Italiano", "日本語", "简体中文", "Português (Brasil)", "Português (Portugal)", "Русский", "한국어", "हिन्दी" };
    private static readonly Dictionary<string, string> HindiTranslations = new(StringComparer.Ordinal)
    {
        ["Geral"] = "सामान्य", ["Ícones"] = "आइकन", ["Posição"] = "स्थिति", ["Estilo"] = "शैली", ["Comportamento"] = "व्यवहार", ["Sobre"] = "जानकारी",
        ["Inicialização e dados"] = "स्टार्टअप और डेटा", ["Dock e atalhos"] = "डॉक और शॉर्टकट", ["Idioma"] = "भाषा",
        ["Comportamento ao fechar"] = "बंद करने का व्यवहार", ["Ao clicar no X, escolha entre sair do Dock ou fechar só as configurações e manter o Dock aberto."] = "X पर क्लिक करने पर चुनें कि Dock से बाहर निकलना है या केवल सेटिंग्स बंद करके Dock खुला रखना है।", ["Sair do Nocturne Dock"] = "Nocturne Dock से बाहर निकलें", ["Fechar somente as configurações (manter o Dock aberto)"] = "केवल सेटिंग्स बंद करें (Dock खुला रखें)",
        ["Com o mouse sobre o dock, segure Ctrl e role para cima para aumentar os ícones e a barra, ou para baixo para diminuí-los."] = "डॉक पर माउस रखकर Ctrl दबाएँ और आइकन व डॉक बड़ा करने के लिए ऊपर स्क्रॉल करें, या छोटा करने के लिए नीचे स्क्रॉल करें।",
        ["Retângulo compacto"] = "कॉम्पैक्ट आयत",
        ["Backups"] = "बैकअप", ["Armazenamento das configurações"] = "सेटिंग्स संग्रहण", ["Salva o perfil atual ao lado do executável para manter a instalação portátil."] = "पोर्टेबल उपयोग के लिए वर्तमान प्रोफ़ाइल को ऐप फ़ाइल के पास सहेजें।",
        ["Configurações"] = "सेटिंग्स", ["Configurações do"] = "की सेटिंग्स", ["Tema"] = "थीम", ["Meia-Noite"] = "आधी रात", ["Floresta"] = "वन", ["Ametista"] = "अमेथिस्ट", ["Âmbar"] = "एम्बर", ["Rubi"] = "रूबी",
        ["Tamanho e transparência"] = "आकार और पारदर्शिता", ["A opacidade dos ícones é independente da transparência do fundo do dock."] = "आइकन की अपारदर्शिता डॉक की पृष्ठभूमि की पारदर्शिता से स्वतंत्र है।", ["Superfície do dock"] = "डॉक की सतह", ["A transparência do fundo e a dos ícones são controladas separadamente."] = "पृष्ठभूमि और आइकन की पारदर्शिता अलग-अलग नियंत्रित होती है।", ["Espessura e bordas"] = "मोटाई और किनारे", ["Legendas"] = "लेबल", ["Ocultação automática"] = "स्वचालित रूप से छिपाएँ",
        ["Salvar configurações junto ao dock (portátil)"] = "डॉक के साथ सेटिंग्स सहेजें (पोर्टेबल)", ["Carregar na inicialização do Windows"] = "Windows शुरू होने पर चलाएँ", ["Mostrar ícone na área de notificação"] = "सूचना क्षेत्र में आइकन दिखाएँ",
        ["Mostrar legenda ao passar o mouse"] = "माउस ले जाने पर लेबल दिखाएँ", ["Mostrar o botão de configurações no dock"] = "डॉक पर सेटिंग्स बटन दिखाएँ", ["Mostrar o botão + para adicionar itens"] = "आइटम जोड़ने के लिए + बटन दिखाएँ", ["Mostrar relógio no dock"] = "डॉक पर घड़ी दिखाएँ", ["Mostrar segundos no relógio"] = "घड़ी में सेकंड दिखाएँ", ["Travar ícones e posição"] = "आइकन और स्थिति लॉक करें",
        ["Posição na tela"] = "स्क्रीन पर स्थिति", ["Superior"] = "ऊपर", ["Inferior"] = "नीचे", ["Esquerda"] = "बाएँ", ["Direita"] = "दाएँ", ["Formato da barra"] = "बार का आकार", ["Opacidade do dock"] = "डॉक की अपारदर्शिता",
        ["Borda suave e discreta"] = "हल्का बॉर्डर", ["Mostrar legendas fixas nos ícones"] = "आइकनों पर स्थायी लेबल दिखाएँ", ["Desativar legendas nos ícones"] = "आइकन लेबल छिपाएँ", ["Mostrar dicas ao passar o mouse"] = "माउस ले जाने पर सुझाव दिखाएँ", ["Ocultar o dock quando não estiver em uso"] = "उपयोग न होने पर डॉक छिपाएँ",
        ["Qualidade"] = "गुणवत्ता", ["Baixa (rápido)"] = "कम (तेज़)", ["Média"] = "मध्यम", ["Alta (lento)"] = "उच्च (धीमा)", ["Tamanho dos ícones"] = "आइकन का आकार", ["Espaçamento entre ícones e separadores"] = "आइकन और विभाजकों के बीच दूरी", ["Opacidade dos ícones"] = "आइकन की अपारदर्शिता",
        ["Destacar ícone sob o cursor"] = "कर्सर के नीचे आइकन को हाइलाइट करें", ["Efeito ao passar o mouse"] = "माउस ले जाने पर प्रभाव", ["Nenhum"] = "कोई नहीं", ["Ampliação plana"] = "सपाट आवर्धन", ["Ampliação bolha"] = "बुलबुला आवर्धन", ["Brilho"] = "चमक", ["Brilho + ampliação plana"] = "चमक + सपाट आवर्धन", ["Brilho + ampliação bolha"] = "चमक + बुलबुला आवर्धन", ["Tamanho do ícone ao passar o mouse"] = "माउस ले जाने पर आइकन का आकार", ["Escala da ampliação"] = "आवर्धन का पैमाना", ["Velocidade da transição"] = "संक्रमण की गति",
        ["Tela e alinhamento"] = "स्क्रीन और संरेखण", ["Escolha em qual monitor e em qual borda o dock ficará."] = "चुनें कि डॉक किस मॉनिटर और स्क्रीन के किस किनारे पर रहेगा।", ["Monitor"] = "मॉनिटर", ["Deslocamento"] = "स्थानांतरण", ["Compensação vertical"] = "लंबवत समायोजन", ["Pílula"] = "कैप्सूल", ["Retângulo suave"] = "गोल किनारों वाला आयत", ["Espessura da barra (sem alterar o tamanho dos ícones)"] = "बार की मोटाई (आइकन का आकार बदले बिना)", ["Visibilidade da borda"] = "किनारे की दृश्यता",
        ["Sombra nas legendas"] = "लेबल की छाया", ["Contorno nas legendas"] = "लेबल की रूपरेखा", ["Contorno do fundo nas legendas"] = "लेबल पृष्ठभूमि की रूपरेखा", ["Sublinhar legendas"] = "लेबल रेखांकित करें", ["Fundo nas legendas"] = "लेबल की पृष्ठभूमि", ["Opacidade do contorno do fundo das legendas"] = "लेबल की पृष्ठभूमि की रूपरेखा की अपारदर्शिता", ["Opacidade do sublinhado das legendas"] = "लेबल अंडरलाइन की अपारदर्शिता", ["Opacidade da sombra das legendas"] = "लेबल छाया की अपारदर्शिता", ["Fonte das legendas"] = "लेबल का फ़ॉन्ट", ["O dock permanece visível enquanto menus, configurações ou arraste estiverem ativos."] = "मेनू, सेटिंग्स या खींचने की क्रिया सक्रिय रहने तक डॉक दिखाई देता रहेगा।", ["Duração antes de ocultar"] = "छिपने से पहले की अवधि", ["Atraso para mostrar o dock"] = "डॉक दिखाने में देरी", ["Efeito ao lançar ícone"] = "आइकन खोलने का प्रभाव", ["Efeitos UberIcon"] = "UberIcon प्रभाव", ["Salto"] = "उछाल", ["Atraso das dicas"] = "टूलटिप की देरी", ["Trazer para frente ao posicionar o mouse"] = "माउस ले जाने पर सामने लाएँ", ["Ocultar após iniciar um item"] = "आइटम शुरू होने के बाद छिपाएँ", ["Desativar animações do dock"] = "डॉक एनिमेशन बंद करें",
        ["Fechar"] = "बंद करें", ["As alterações são aplicadas automaticamente"] = "बदलाव अपने आप लागू होते हैं", ["Salvar"] = "सहेजें", ["Cancelar"] = "रद्द करें", ["Abrir"] = "खोलें", ["Renomear item"] = "आइटम का नाम बदलें", ["Aura translúcida ao passar o mouse"] = "माउस ले जाने पर पारदर्शी चमक", ["Remover item"] = "आइटम हटाएँ", ["Propriedades do ícone"] = "आइकन गुण",
        ["Salve ou recupere as configurações de todos os docks."] = "सभी डॉक की सेटिंग्स का बैकअप सहेजें या पुनर्स्थापित करें।", ["Sobreposição"] = "परत क्रम", ["Sempre acima"] = "हमेशा सबसे ऊपर", ["Sempre abaixo"] = "हमेशा सबसे नीचे", ["Normal"] = "सामान्य",
        ["Suavidade da transição"] = "संक्रमण की सहजता", ["Selecione um arquivo ZIP da pasta Backups do programa para restaurar as configurações salvas."] = "सहेजी गई सेटिंग्स को पुनर्स्थापित करने के लिए ऐप के backups फ़ोल्डर से ZIP फ़ाइल चुनें।", ["Selecionar arquivo de backup…"] = "बैकअप फ़ाइल चुनें…", ["Restaurar configurações originais"] = "मूल सेटिंग्स पुनर्स्थापित करें", ["Mostra o estado do aplicativo: aberto, minimizado ou em segundo plano."] = "ऐप की स्थिति दिखाता है: खुला, छोटा किया गया या पृष्ठभूमि में।",
        ["Configurações do Dock…"] = "डॉक सेटिंग्स…", ["Mostrar / ocultar dock"] = "डॉक दिखाएँ / छिपाएँ", ["Adicionar item"] = "आइटम जोड़ें", ["Adicionar separador"] = "विभाजक जोड़ें", ["Arquivo ou aplicativo…"] = "फ़ाइल या ऐप…", ["Pasta…"] = "फ़ोल्डर…", ["Área de trabalho"] = "डेस्कटॉप", ["Ícone em branco"] = "खाली आइकन", ["Separador"] = "विभाजक", ["Lixeira"] = "रीसायकल बिन", ["Relógio"] = "घड़ी", ["Ocultar automaticamente"] = "अपने आप छिपाएँ", ["Travar dock"] = "डॉक लॉक करें", ["Travar ícones"] = "आइकन लॉक करें", ["Destravar ícones"] = "आइकन अनलॉक करें", ["Abrir local do arquivo"] = "फ़ाइल का स्थान खोलें", ["Criar outro dock"] = "दूसरा डॉक बनाएँ", ["Duplicar dock"] = "डॉक की प्रतिलिपि बनाएँ", ["Sair"] = "बाहर निकलें", ["Sair do dock"] = "डॉक से बाहर निकलें", ["Sair deste dock"] = "इस डॉक से बाहर निकलें", ["Sair de todos os docks"] = "सभी डॉक से बाहर निकलें", ["Alterar imagem do ícone…"] = "आइकन की छवि बदलें…", ["Criar backup…"] = "बैकअप बनाएँ…", ["Restaurar arquivo…"] = "फ़ाइल पुनर्स्थापित करें…", ["Restaurar backup local"] = "स्थानीय बैकअप पुनर्स्थापित करें", ["Linha fina"] = "पतली रेखा", ["Linha média"] = "मध्यम रेखा", ["Linha grossa"] = "मोटी रेखा", ["Linha suave"] = "मुलायम रेखा", ["Separador suave"] = "मुलायम विभाजक", ["Pontilhado"] = "बिंदुयुक्त", ["Bolinha"] = "बिंदु", ["Círculo"] = "वृत्त", ["Diamante"] = "हीरा", ["Muito Suave"] = "बहुत मुलायम", ["Suave"] = "मुलायम", ["Fina"] = "पतली"
    };
    private static readonly Dictionary<string, string> PortugalPortugueseTranslations = new(StringComparer.Ordinal)
    {
        ["Idioma"] = "Idioma",
        ["Suavidade da transição"] = "Suavidade da transição",
        ["Selecione um arquivo ZIP da pasta Backups do programa para restaurar as configurações salvas."] = "Selecione um ficheiro ZIP da pasta Backups do programa para restaurar as definições guardadas.",
        ["Selecionar arquivo de backup…"] = "Selecionar ficheiro de cópia de segurança…",
        ["Restaurar configurações originais"] = "Restaurar definições originais",
        ["Mostra o estado do aplicativo: aberto, minimizado ou em segundo plano."] = "Mostra o estado da aplicação: aberta, minimizada ou em segundo plano.",
        ["Geral"] = "Geral",
        ["Ícones"] = "Ícones",
        ["Posição"] = "Posição",
        ["Estilo"] = "Estilo",
        ["Comportamento"] = "Comportamento",
        ["Sobre"] = "Acerca",
        ["Inicialização e dados"] = "Arranque e dados",
        ["Comportamento ao fechar"] = "Comportamento ao fechar",
        ["Ao clicar no X, escolha entre sair do Dock ou fechar só as configurações e manter o Dock aberto."] = "Ao clicar no X, escolha entre sair do Dock ou fechar só as configurações e manter o Dock aberto.",
        ["Sair do Nocturne Dock"] = "Sair do Nocturne Dock",
        ["Fechar somente as configurações (manter o Dock aberto)"] = "Fechar apenas as definições (manter o Dock aberto)",
        ["Retângulo compacto"] = "Retângulo compacto",
        ["Dock e atalhos"] = "Dock e atalhos",
        ["Backup e restauração"] = "Cópia de segurança e restauro",
        ["Tamanho e transparência"] = "Tamanho e transparência",
        ["Ampliação e transição"] = "Ampliação e transição",
        ["Superfície do dock"] = "Superfície do dock",
        ["Espessura e bordas"] = "Espessura e contornos",
        ["Legendas"] = "Rótulos",
        ["Ocultação automática"] = "Ocultação automática",
        ["Sublinhar legendas"] = "Sublinhar rótulos",
        ["Salvar configurações junto ao dock (portátil)"] = "Guardar definições junto ao dock (portátil)",
        ["Carregar na inicialização do Windows"] = "Iniciar com o Windows",
        ["Mostrar ícone na área de notificação"] = "Mostrar ícone na área de notificação",
        ["Iniciar com os docks ocultos (restaurar pela bandeja)"] = "Iniciar com os docks ocultos (restaurar pela área de notificação)",
        ["Mostrar legenda ao passar o mouse"] = "Mostrar a legenda ao passar o rato",
        ["Mostrar segundos no relógio"] = "Mostrar os segundos no relógio",
        ["Travar ícones e posição"] = "Bloquear ícones e posição",
        ["Desativar legendas nos ícones"] = "Ocultar rótulos dos ícones",
        ["Mostrar legendas fixas nos ícones"] = "Mostrar legendas fixas nos ícones",
        ["Tamanho dos ícones"] = "Tamanho dos ícones",
        ["Espaçamento entre ícones e separadores"] = "Espaçamento entre ícones e separadores",
        ["Opacidade dos ícones"] = "Opacidade dos ícones",
        ["A opacidade dos ícones é independente da transparência do fundo do dock."] = "A opacidade dos ícones é independente da transparência do fundo do dock.",
        ["Escolha em qual monitor e em qual borda o dock ficará."] = "Escolha em que monitor e em que margem ficará o dock.",
        ["A transparência do fundo e a dos ícones são controladas separadamente."] = "A transparência do fundo e a dos ícones são controladas separadamente.",
        ["Salve ou recupere as configurações de todos os docks."] = "Guarde ou recupere as definições de todos os docks.",
        ["O dock permanece visível enquanto menus, configurações ou arraste estiverem ativos."] = "O dock permanece visível enquanto os menus, as definições ou o arrastamento estiverem ativos.",
        ["Mostrar dicas ao passar o mouse"] = "Mostrar sugestões ao passar o rato",
        ["Fechar"] = "Fechar",
        ["Salvar"] = "Guardar",
        ["Cancelar"] = "Cancelar",
        ["Salvar backup do Nocturne Dock"] = "Guardar cópia de segurança do Nocturne Dock",
        ["Backup Nocturne Dock|*.zip"] = "Cópia de segurança do Nocturne Dock|*.zip",
        ["Selecionar backup do Nocturne Dock"] = "Selecionar cópia de segurança do Nocturne Dock",
        ["Fixar programa, atalho ou arquivo"] = "Fixar programa, atalho ou ficheiro",
        ["Programas, atalhos e arquivos|*.exe;*.lnk;*.url;*.pdf;*.png;*.jpg;*.txt|Todos os arquivos|*.*"] = "Programas, atalhos e ficheiros|*.exe;*.lnk;*.url;*.pdf;*.png;*.jpg;*.txt|Todos os ficheiros|*.*",
        ["Adicionar vários itens"] = "Adicionar vários itens",
        ["Adicionar arquivo ou aplicativo"] = "Adicionar ficheiro ou aplicação",
        ["Escolha uma pasta"] = "Escolha uma pasta",
        ["Selecionar imagem do ícone"] = "Selecionar imagem do ícone",
        ["Imagens|*.png;*.jpg;*.jpeg;*.bmp;*.ico|Todos os arquivos|*.*"] = "Imagens|*.png;*.jpg;*.jpeg;*.bmp;*.ico|Todos os ficheiros|*.*",
        ["Alterar destino do ícone"] = "Alterar destino do ícone",
        ["Todos os arquivos|*.*"] = "Todos os ficheiros|*.*",
        ["Aplicativo em execução"] = "Aplicação em execução",
        ["As alterações são aplicadas automaticamente"] = "As alterações são aplicadas automaticamente",
        ["sempre acima"] = "sempre acima",
        ["Sempre acima"] = "Sempre no topo",
        ["Sempre abaixo"] = "Sempre atrás",
        ["Inferior"] = "Inferior",
        ["Superior"] = "Superior",
        ["Esquerda"] = "Esquerda",
        ["Direita"] = "Direita",
        ["Pílula"] = "Cápsula",
        ["Retângulo suave"] = "Retângulo arredondado",
        ["Qualidade"] = "Qualidade",
        ["Baixa (rápido)"] = "Baixa (rápida)",
        ["Média"] = "Média",
        ["Alta (lento)"] = "Alta (lenta)",
        ["Nenhum"] = "Nenhum",
        ["Ampliação plana"] = "Ampliação plana",
        ["Ampliação bolha"] = "Ampliação em bolha",
        ["Brilho"] = "Brilho",
        ["Brilho + ampliação plana"] = "Brilho + ampliação plana",
        ["Brilho + ampliação bolha"] = "Brilho + ampliação em bolha",
        ["Normal"] = "Normal",
        ["Tema"] = "Tema",
        ["Formato da barra"] = "Formato da barra",
        ["Opacidade do dock"] = "Opacidade do dock",
        ["Borda suave e discreta"] = "Contorno subtil",
        ["Visibilidade da borda"] = "Visibilidade do contorno",
        ["Sombra nas legendas"] = "Sombra dos rótulos",
        ["Contorno nas legendas"] = "Contorno dos rótulos",
        ["Fonte das legendas"] = "Tipo de letra dos rótulos",
        ["Deslocamento"] = "Deslocamento",
        ["Compensação vertical"] = "Compensação vertical",
        ["Monitor"] = "Monitor",
        ["Posição na tela"] = "Posição no ecrã",
        ["Sobreposição"] = "Sobreposição",
        ["Ocultar o dock quando não estiver em uso"] = "Ocultar o dock quando não estiver a ser utilizado",
        ["Duração antes de ocultar"] = "Tempo antes de ocultar",
        ["Atraso para mostrar o dock"] = "Atraso para mostrar o dock",
        ["Efeito ao lançar ícone"] = "Efeito ao abrir um ícone",
        ["Atraso das dicas"] = "Atraso das sugestões",
        ["Trazer para frente ao posicionar o mouse"] = "Trazer para a frente ao passar o rato",
        ["Ocultar após iniciar um item"] = "Ocultar depois de abrir um item",
        ["Desativar animações do dock"] = "Desativar animações do dock",
        ["Criar backup…"] = "Criar cópia de segurança…",
        ["Restaurar arquivo…"] = "Restaurar ficheiro…",
        ["Restaurar backup local"] = "Restaurar cópia de segurança local",
        ["Adicionar item"] = "Adicionar item",
        ["Arquivo ou aplicativo…"] = "Ficheiro ou aplicação…",
        ["Pasta…"] = "Pasta…",
        ["Área de trabalho"] = "Ambiente de trabalho",
        ["Lixeira"] = "Reciclagem",
        ["Relógio"] = "Relógio",
        ["Configurações do Dock…"] = "Definições do Dock…",
        ["Adicionar separador"] = "Adicionar separador",
        ["Ocultar automaticamente"] = "Ocultar automaticamente",
        ["Travar dock"] = "Manter o dock visível",
        ["Travar ícones"] = "Bloquear ícones",
        ["Destravar ícones"] = "Desbloquear ícones",
        ["Abrir local do arquivo"] = "Abrir localização do ficheiro",
        ["Criar outro dock"] = "Criar outro dock",
        ["Sair do dock"] = "Sair do dock",
        ["Sair deste dock"] = "Sair deste dock",
        ["Sair de todos os docks"] = "Sair de todos os docks",
        ["Duplicar dock"] = "Duplicar dock",
        ["Sair"] = "Sair",
        ["Abrir"] = "Abrir",
        ["Renomear item"] = "Renomear item",
        ["Aura translúcida ao passar o mouse"] = "Realce translúcido ao passar o rato",
        ["Propriedades do ícone"] = "Propriedades do ícone",
        ["Alterar imagem do ícone…"] = "Alterar imagem do ícone…",
        ["Remover item"] = "Remover item",
        ["Duplicar separador"] = "Duplicar separador",
        ["Estilo do separador"] = "Estilo do separador",
        ["Mostrar / ocultar dock"] = "Mostrar / ocultar dock",
        ["Adicionar atalho"] = "Adicionar atalho",
        ["Dock à esquerda"] = "Dock à esquerda",
        ["Dock à direita"] = "Dock à direita",
        ["Dock superior"] = "Dock superior",
        ["Dock inferior"] = "Dock inferior",
        ["Versão 1.1.0 · Dock portátil para Windows · Atalhos, separadores, temas e vários docks independentes. · As opções são aplicadas na hora."] = "Versão 1.1.0 · Dock portátil para Windows · Atalhos, separadores, temas e vários docks independentes. · As opções são aplicadas imediatamente.",
        ["Preto"] = "Preto",
        ["Meia-Noite"] = "Meia-Noite",
        ["Ametista"] = "Ametista",
        ["Floresta"] = "Floresta",
        ["Âmbar"] = "Âmbar",
        ["Rubi"] = "Rubi",
        ["Linha fina"] = "Linha fina",
        ["Linha média"] = "Linha média",
        ["Linha grossa"] = "Linha grossa",
        ["Linha suave"] = "Linha suave",
        ["Separador suave"] = "Separador suave",
        ["Pontilhado"] = "Pontilhado",
        ["Bolinha"] = "Bolinha",
        ["Círculo"] = "Círculo",
        ["Diamante"] = "Losango",
        ["Traço"] = "Traço"
    };
    private static readonly Dictionary<string, string[]> UiTranslations = new(StringComparer.Ordinal)
    {
        ["Geral"] = ["General", "General", "Général", "Allgemein", "Generale", "一般", "常规", "Общие", "일반"],
        ["Mostra o estado do aplicativo: aberto, minimizado ou em segundo plano."] = ["Shows whether an app has an open window, is minimized, or is running in the background.", "Muestra si una aplicación tiene una ventana abierta, está minimizada o se ejecuta en segundo plano.", "Indique si une application a une fenêtre ouverte, est réduite ou s’exécute en arrière-plan.", "Zeigt an, ob eine App ein geöffnetes Fenster hat, minimiert ist oder im Hintergrund läuft.", "Indica se un’app ha una finestra aperta, è ridotta a icona o è in esecuzione in background.", "アプリのウィンドウが開いているか、最小化されているか、バックグラウンドで実行中かを表示します。", "显示应用窗口是否打开、已最小化或正在后台运行。", "Показывает, открыто ли окно приложения, свернуто ли оно или приложение работает в фоновом режиме.", "앱 창이 열려 있는지, 최소화되었는지, 백그라운드에서 실행 중인지 표시합니다."],
        ["Ícones"] = ["Icons", "Iconos", "Icônes", "Symbole", "Icone", "アイコン", "图标", "Значки", "아이콘"],
        ["Posição"] = ["Position", "Posición", "Position", "Position", "Posizione", "位置", "位置", "Положение", "위치"],
        ["Estilo"] = ["Style", "Estilo", "Style", "Stil", "Stile", "スタイル", "样式", "Стиль", "스타일"],
        ["Comportamento"] = ["Behavior", "Comportamiento", "Comportement", "Verhalten", "Comportamento", "動作", "行为", "Поведение", "동작"],
        ["Sobre"] = ["About", "Acerca de", "À propos", "Info", "Informazioni", "情報", "关于", "О программе", "정보"],
        ["Inicialização e dados"] = ["Startup and data", "Inicio y datos", "Démarrage et données", "Start und Daten", "Avvio e dati", "起動とデータ", "启动与数据", "Запуск и данные", "시작 및 데이터"],
        ["Comportamento ao fechar"] = ["When closing", "Al cerrar", "À la fermeture", "Beim Schließen", "Alla chiusura", "終了時の動作", "关闭时", "При закрытии", "닫을 때"],
        ["Ao clicar no X, escolha entre sair do Dock ou fechar só as configurações e manter o Dock aberto."] = ["Choose whether X quits the Dock or closes only settings and keeps the Dock open.", "Elige si la X cierra el Dock o solo la configuración y mantiene el Dock abierto.", "Choisissez si le X ferme le Dock ou uniquement les paramètres en laissant le Dock ouvert.", "Wählen Sie, ob X das Dock beendet oder nur die Einstellungen schließt und das Dock geöffnet lässt.", "Scegli se la X deve chiudere il Dock o solo le impostazioni lasciando il Dock aperto.", "XでDockを終了するか、設定だけを閉じてDockを開いたままにするか選びます。", "选择点击 X 时退出 Dock，或仅关闭设置并保持 Dock 打开。", "Выберите: закрыть Dock или только настройки, оставив Dock открытым.", "X를 눌렀을 때 Dock을 종료할지, 설정만 닫고 Dock은 열어 둘지 선택하세요."],
        ["Sair do Nocturne Dock"] = ["Quit Nocturne Dock", "Salir de Nocturne Dock", "Quitter Nocturne Dock", "Nocturne Dock beenden", "Esci da Nocturne Dock", "Nocturne Dock を終了", "退出 Nocturne Dock", "Выйти из Nocturne Dock", "Nocturne Dock 종료"],
        ["Fechar somente as configurações (manter o Dock aberto)"] = ["Close settings only (keep the Dock open)", "Cerrar solo la configuración (mantener el Dock abierto)", "Fermer uniquement les paramètres (garder le Dock ouvert)", "Nur die Einstellungen schließen (Dock geöffnet lassen)", "Chiudi solo le impostazioni (mantieni il Dock aperto)", "設定のみを閉じる（Dock は開いたまま）", "仅关闭设置（保持 Dock 打开）", "Закрыть только настройки (оставить Dock открытым)", "설정만 닫기 (Dock은 계속 열어 두기)"],
        ["Dock e atalhos"] = ["Dock and shortcuts", "Dock y accesos directos", "Dock et raccourcis", "Dock und Verknüpfungen", "Dock e collegamenti", "Dock とショートカット", "Dock 与快捷方式", "Док и ярлыки", "Dock 및 바로 가기"],
        ["Backup e restauração"] = ["Backup and restore", "Copia y restauración", "Sauvegarde et restauration", "Sicherung und Wiederherstellung", "Backup e ripristino", "バックアップと復元", "备份与还原", "Резервное копирование и восстановление", "백업 및 복원"],
        ["Backups"] = ["Backups", "Copias", "Sauvegardes", "Sicherungen", "Backup", "バックアップ", "备份", "Резервные копии", "백업"],
        ["Armazenamento das configurações"] = ["Settings storage", "Almacenamiento de la configuración", "Stockage des paramètres", "Speicherung der Einstellungen", "Archiviazione delle impostazioni", "設定の保存場所", "设置存储", "Хранение настроек", "설정 저장소"],
        ["Salva o perfil atual ao lado do executável para manter a instalação portátil."] = ["Save the current profile beside the executable to keep the app portable.", "Guarda el perfil actual junto al ejecutable para mantener la aplicación portátil.", "Enregistre le profil actuel à côté de l’exécutable pour garder l’application portable.", "Speichert das aktuelle Profil neben der ausführbaren Datei, damit die App portabel bleibt.", "Salva il profilo corrente accanto all’eseguibile per mantenere l’app portatile.", "現在のプロファイルを実行ファイルの隣に保存し、アプリをポータブルに保ちます。", "将当前配置文件保存在可执行文件旁，以保持应用可移植。", "Сохранять текущий профиль рядом с исполняемым файлом для портативного использования.", "현재 프로필을 실행 파일 옆에 저장해 앱을 포터블로 유지합니다."],
        ["Backups automáticos"] = ["Automatic backups", "Copias automáticas", "Sauvegardes automatiques", "Automatische Sicherungen", "Backup automatici", "自動バックアップ", "自动备份", "Автоматические копии", "자동 백업"],
        ["Os arquivos ficam na pasta Backups, ao lado do programa."] = ["Files are stored in the Backups folder beside the app.", "Los archivos se guardan en la carpeta Backups junto a la aplicación.", "Les fichiers sont enregistrés dans le dossier Backups à côté de l’application.", "Die Dateien werden im Ordner Backups neben der App gespeichert.", "I file vengono salvati nella cartella Backups accanto all’app.", "ファイルはアプリと同じ場所の backups フォルダーに保存されます。", "文件保存在应用旁边的 backups 文件夹中。", "Файлы сохраняются в папке backups рядом с приложением.", "파일은 앱 옆의 backups 폴더에 저장됩니다."],
        ["Fazer backup automático"] = ["Enable automatic backups", "Hacer copias automáticas", "Activer les sauvegardes automatiques", "Automatische Sicherungen aktivieren", "Attiva i backup automatici", "自動バックアップを有効にする", "启用自动备份", "Включить автоматическое копирование", "자동 백업 사용"],
        ["Frequência"] = ["Frequency", "Frecuencia", "Fréquence", "Häufigkeit", "Frequenza", "頻度", "频率", "Частота", "빈도"],
        ["Diariamente"] = ["Daily", "Diariamente", "Chaque jour", "Täglich", "Ogni giorno", "毎日", "每天", "Ежедневно", "매일"],
        ["Mensalmente"] = ["Monthly", "Mensualmente", "Chaque mois", "Monatlich", "Ogni mese", "毎月", "每月", "Ежемесячно", "매월"],
        ["Escopo do backup automático"] = ["Automatic backup scope", "Alcance de la copia automática", "Portée de la sauvegarde automatique", "Umfang der automatischen Sicherung", "Ambito del backup automatico", "自動バックアップの範囲", "自动备份范围", "Область автоматического копирования", "자동 백업 범위"],
        ["Todos os docks"] = ["All docks", "Todos los docks", "Tous les docks", "Alle Docks", "Tutti i dock", "すべての Dock", "所有 Dock", "Все доки", "모든 Dock"],
        ["Dock atual"] = ["Current dock", "Dock actual", "Dock actuel", "Aktuelles Dock", "Dock attuale", "現在の Dock", "当前 Dock", "Текущий док", "현재 Dock"],
        ["Horário do backup"] = ["Backup time", "Hora de la copia", "Heure de sauvegarde", "Sicherungszeit", "Orario del backup", "バックアップ時刻", "备份时间", "Время копирования", "백업 시간"],
        ["Quantidade de backups para manter"] = ["Number of backups to keep", "Cantidad de copias que se conservarán", "Nombre de sauvegardes à conserver", "Anzahl der aufzubewahrenden Sicherungen", "Numero di backup da conservare", "保持するバックアップ数", "保留的备份数量", "Количество хранимых копий", "보관할 백업 수"],
        ["O agendamento automático é configurado no dock principal."] = ["Automatic backup scheduling is configured in the primary dock.", "La programación automática se configura en el dock principal.", "La planification automatique se règle dans le dock principal.", "Der automatische Zeitplan wird im Haupt-Dock festgelegt.", "La pianificazione automatica si configura nel dock principale.", "自動バックアップのスケジュールはメイン Dock で設定します。", "自动备份计划在主 Dock 中设置。", "Расписание автоматического копирования задаётся в основном доке.", "자동 백업 일정은 기본 Dock에서 설정합니다."],
        ["Criar backup manual"] = ["Create a manual backup", "Crear copia manual", "Créer une sauvegarde manuelle", "Manuelle Sicherung erstellen", "Crea un backup manuale", "手動バックアップを作成", "创建手动备份", "Создать копию вручную", "수동 백업 만들기"],
        ["Escolha entre salvar apenas este dock ou incluir todos os docks registrados."] = ["Choose to save this dock only or include every registered dock.", "Elige guardar solo este dock o incluir todos los docks registrados.", "Choisissez d’enregistrer ce dock seul ou tous les docks enregistrés.", "Speichere nur dieses oder alle registrierten Docks.", "Scegli se salvare solo questo dock o tutti i dock registrati.", "この Dock のみ、または登録済みのすべての Dock を保存します。", "选择仅保存此 Dock 或包括所有已注册 Dock。", "Выберите этот док или все зарегистрированные доки.", "현재 Dock만 또는 등록된 모든 Dock을 저장합니다."],
        ["Criar backup do dock atual…"] = ["Back up current dock…", "Crear copia del dock actual…", "Sauvegarder le dock actuel…", "Aktuelles Dock sichern…", "Backup del dock attuale…", "現在の Dock をバックアップ…", "备份当前 Dock…", "Создать копию текущего дока…", "현재 Dock 백업…"],
        ["Criar backup de todos os docks…"] = ["Back up all docks…", "Crear copia de todos los docks…", "Sauvegarder tous les docks…", "Alle Docks sichern…", "Backup di tutti i dock…", "すべての Dock をバックアップ…", "备份所有 Dock…", "Создать копию всех доков…", "모든 Dock 백업…"],
        ["Selecionar arquivo de backup…"] = ["Choose a backup file…", "Seleccionar archivo de copia…", "Choisir un fichier de sauvegarde…", "Sicherungsdatei auswählen…", "Seleziona file di backup…", "バックアップファイルを選択…", "选择备份文件…", "Выбрать файл копии…", "백업 파일 선택…"],
        ["Restaurar configurações originais"] = ["Restore default settings", "Restaurar configuración original", "Restaurer les paramètres d’origine", "Standardeinstellungen wiederherstellen", "Ripristina le impostazioni predefinite", "初期設定に戻す", "恢复默认设置", "Восстановить исходные настройки", "기본 설정 복원"],
        ["Este arquivo já existe. Deseja substituí-lo?"] = ["This file already exists. Replace it?", "Este archivo ya existe. ¿Quieres reemplazarlo?", "Ce fichier existe déjà. Voulez-vous le remplacer ?", "Diese Datei ist bereits vorhanden. Möchten Sie sie ersetzen?", "Questo file esiste già. Vuoi sostituirlo?", "このファイルは既に存在します。置き換えますか？", "此文件已存在。要替换吗？", "Этот файл уже существует. Заменить его?", "이 파일이 이미 있습니다. 바꾸시겠습니까?"],
        ["Restaurar o padrão visual do Nocturne Dock? Os itens e separadores deste dock serão mantidos."] = ["Restore the Nocturne Dock defaults? This dock’s items and separators will be kept.", "¿Restaurar los valores predeterminados de Nocturne Dock? Se conservarán los elementos y separadores.", "Rétablir les paramètres par défaut de Nocturne Dock ? Les éléments et séparateurs seront conservés.", "Nocturne-Dock-Standards wiederherstellen? Elemente und Trenner bleiben erhalten.", "Ripristinare le impostazioni predefinite di Nocturne Dock? Gli elementi e i separatori resteranno.", "Nocturne Dock の既定値に戻しますか？項目と区切りは保持されます。", "恢复 Nocturne Dock 默认设置？此 Dock 的项目和分隔符会保留。", "Восстановить настройки Nocturne Dock? Элементы и разделители этого дока сохранятся.", "Nocturne Dock 기본값을 복원할까요? 이 Dock의 항목과 구분선은 유지됩니다."],
        ["Restaurar o novo padrão do Nocturne Dock?"] = ["Restore the new Nocturne Dock defaults?", "¿Restaurar el nuevo valor predeterminado de Nocturne Dock?", "Rétablir les nouveaux paramètres par défaut de Nocturne Dock ?", "Die neuen Nocturne-Dock-Standardeinstellungen wiederherstellen?", "Ripristinare le nuove impostazioni predefinite di Nocturne Dock?", "Nocturne Dock の新しい既定設定に戻しますか？", "恢复 Nocturne Dock 的新默认设置？", "Восстановить новые настройки Nocturne Dock по умолчанию?", "Nocturne Dock의 새 기본 설정을 복원할까요?"],
        ["Os atalhos e separadores deste dock serão removidos;"] = ["This dock’s shortcuts and separators will be removed;", "Se quitarán los accesos directos y separadores de este dock;", "Les raccourcis et séparateurs de ce dock seront supprimés ;", "Die Verknüpfungen und Trenner dieses Docks werden entfernt;", "I collegamenti e i separatori di questo dock verranno rimossi;", "この Dock のショートカットと区切りは削除されます。", "此 Dock 的快捷方式和分隔符将被删除；", "Ярлыки и разделители этого дока будут удалены;", "이 Dock의 바로 가기와 구분선이 제거됩니다;"],
        ["O relógio do sistema permanecerá."] = ["The system clock will remain.", "El reloj del sistema se conservará.", "L’horloge système sera conservée.", "Die Systemuhr bleibt erhalten.", "L’orologio di sistema verrà mantenuto.", "システム時計はそのまま残ります。", "系统时钟将保留。", "Системные часы останутся.", "시스템 시계는 유지됩니다."],
        ["Backup restaurado."] = ["Backup restored.", "Copia restaurada.", "Sauvegarde restaurée.", "Sicherung wiederhergestellt.", "Backup ripristinato.", "バックアップを復元しました。", "备份已恢复。", "Резервная копия восстановлена.", "백업을 복원했습니다."],
        ["O Nocturne Dock vai reiniciar para carregar os docks e as preferências."] = ["Nocturne Dock will restart to load the docks and preferences.", "Nocturne Dock se reiniciará para cargar los docks y las preferencias.", "Nocturne Dock va redémarrer pour charger les docks et les préférences.", "Nocturne Dock wird neu gestartet, um die Docks und Einstellungen zu laden.", "Nocturne Dock verrà riavviato per caricare i dock e le preferenze.", "Dock と設定を読み込むため、Nocturne Dock を再起動します。", "Nocturne Dock 将重新启动以加载 Dock 和首选项。", "Nocturne Dock перезапустится для загрузки доков и настроек.", "Dock과 기본 설정을 불러오도록 Nocturne Dock이 다시 시작됩니다."],
        ["O Nocturne Dock vai reiniciar"] = ["Nocturne Dock will restart", "Nocturne Dock se reiniciará", "Nocturne Dock va redémarrer", "Nocturne Dock wird neu gestartet", "Nocturne Dock verrà riavviato", "Nocturne Dock を再起動します", "Nocturne Dock 将重新启动", "Nocturne Dock перезапустится", "Nocturne Dock이 다시 시작됩니다"],
        ["para carregar os Docks e as preferências."] = ["to load the docks and preferences.", "para cargar los docks y las preferencias.", "pour charger les docks et les préférences.", "um die Docks und Einstellungen zu laden.", "per caricare i dock e le preferenze.", "Dock と設定を読み込みます。", "以加载 Dock 和首选项。", "для загрузки доков и настроек.", "Dock과 기본 설정을 불러옵니다."],
        ["Sair totalmente ao fechar o programa"] = ["Exit the app when closing", "Salir completamente al cerrar la aplicación", "Quitter l’application à la fermeture", "App beim Schließen beenden", "Esci dall’app alla chiusura", "閉じるときにアプリを終了", "关闭时退出应用", "Завершать приложение при закрытии", "닫을 때 앱 종료"],
        ["Tamanho e transparência"] = ["Size and transparency", "Tamaño y transparencia", "Taille et transparence", "Größe und Transparenz", "Dimensioni e trasparenza", "サイズと透明度", "大小和透明度", "Размер и прозрачность", "크기 및 투명도"],
        ["A opacidade dos ícones é independente da transparência do fundo do dock."] = ["Icon opacity is independent from dock background transparency.", "La opacidad de los iconos es independiente de la transparencia del fondo del dock.", "L’opacité des icônes est indépendante de la transparence du fond du dock.", "Die Symboldeckkraft ist unabhängig von der Transparenz des Dock-Hintergrunds.", "L’opacità delle icone è indipendente dalla trasparenza dello sfondo del dock.", "アイコンの不透明度は Dock 背景の透明度とは別に設定できます。", "图标不透明度与 Dock 背景透明度分别控制。", "Непрозрачность значков настраивается независимо от прозрачности фона дока.", "아이콘 불투명도는 Dock 배경 투명도와 별도로 조절됩니다."],
        ["Ampliação e transição"] = ["Magnification and transition", "Ampliación y transición", "Agrandissement et transition", "Vergrößerung und Übergang", "Ingrandimento e transizione", "拡大と遷移", "放大与过渡", "Увеличение и переход", "확대 및 전환"],
        ["Superfície do dock"] = ["Dock surface", "Superficie del dock", "Surface du dock", "Dock-Oberfläche", "Superficie del dock", "Dock の見た目", "Dock 外观", "Вид дока", "Dock 표면"],
        ["Espessura e bordas"] = ["Thickness and borders", "Grosor y bordes", "Épaisseur et bordures", "Dicke und Rahmen", "Spessore e bordi", "厚さと境界線", "厚度和边框", "Толщина и границы", "두께 및 테두리"],
        ["Legendas"] = ["Labels", "Etiquetas", "Libellés", "Beschriftungen", "Etichette", "ラベル", "标签", "Подписи", "레이블"],
        ["Ocultação automática"] = ["Auto-hide", "Ocultación automática", "Masquage automatique", "Automatisch ausblenden", "Nascondi automaticamente", "自動的に隠す", "自动隐藏", "Автоскрытие", "자동 숨기기"],
        ["A ocultação automática só funciona quando o Dock está encostado a uma das bordas da tela."] = ["Auto-hide only works when the Dock is against one of the screen edges.", "La ocultación automática solo funciona cuando el Dock está pegado a uno de los bordes de la pantalla.", "Le masquage automatique fonctionne uniquement lorsque le Dock est contre l’un des bords de l’écran.", "Automatisches Ausblenden funktioniert nur, wenn das Dock an einer Bildschirmkante liegt.", "La scomparsa automatica funziona solo quando il Dock è a ridosso di un bordo dello schermo.", "自動非表示は、Dock が画面のいずれかの端に接している場合のみ機能します。", "自动隐藏仅在 Dock 紧贴屏幕边缘时生效。", "Автоскрытие работает, только если Dock прилегает к одному из краёв экрана.", "자동 숨기기는 Dock이 화면 가장자리 중 하나에 붙어 있을 때만 작동합니다."],
        ["Idioma"] = ["Language", "Idioma", "Langue", "Sprache", "Lingua", "言語", "语言", "Язык", "언어"],
        ["Suavidade da transição"] = ["Transition smoothness", "Suavidad de la transición", "Fluidité de la transition", "Übergangsglätte", "Fluidità della transizione", "遷移の滑らかさ", "过渡平滑度", "Плавность перехода", "전환 부드러움"],
        ["Sempre acima"] = ["Always on top", "Siempre delante", "Toujours au premier plan", "Immer im Vordergrund", "Sempre in primo piano", "常に最前面", "始终置顶", "Всегда поверх окон", "항상 위에"],
        ["Sempre abaixo"] = ["Always below", "Siempre detrás", "Toujours à l’arrière-plan", "Immer im Hintergrund", "Sempre in secondo piano", "常に最背面", "始终置底", "Всегда позади окон", "항상 아래에"],
        ["Selecione um arquivo ZIP da pasta Backups do programa para restaurar as configurações salvas."] = ["Select a ZIP file from the app’s Backups folder to restore saved settings.", "Selecciona un archivo ZIP de la carpeta Backups de la aplicación para restaurar la configuración guardada.", "Sélectionnez un fichier ZIP dans le dossier Backups de l’application pour restaurer les paramètres enregistrés.", "Wähle eine ZIP-Datei aus dem backups-Ordner der App, um gespeicherte Einstellungen wiederherzustellen.", "Seleziona un file ZIP dalla cartella Backups dell’app per ripristinare le impostazioni salvate.", "保存した設定を復元するには、アプリの backups フォルダーから ZIP ファイルを選択してください。", "选择应用 backups 文件夹中的 ZIP 文件以恢复已保存的设置。", "Выберите ZIP-файл из папки backups приложения, чтобы восстановить сохранённые настройки.", "저장된 설정을 복원하려면 앱의 backups 폴더에서 ZIP 파일을 선택하세요."],
        ["Salvar configurações junto ao dock (portátil)"] = ["Save settings beside the dock (portable)", "Guardar ajustes junto al dock (portable)", "Enregistrer les réglages avec le dock (portable)", "Einstellungen beim Dock speichern (portabel)", "Salva le impostazioni accanto al dock (portatile)", "設定を Dock と同じ場所に保存（ポータブル）", "将设置保存在 Dock 旁（便携版）", "Сохранять настройки рядом с доком (портативно)", "Dock 옆에 설정 저장(포터블)"],
        ["Carregar na inicialização do Windows"] = ["Start with Windows", "Iniciar con Windows", "Lancer au démarrage de Windows", "Mit Windows starten", "Avvia con Windows", "Windows 起動時に開始", "随 Windows 启动", "Запускать вместе с Windows", "Windows 시작 시 실행"],
        ["Mostrar ícone na área de notificação"] = ["Show notification area icon", "Mostrar icono en el área de notificación", "Afficher l’icône de notification", "Symbol im Infobereich anzeigen", "Mostra l’icona nell’area di notifica", "通知領域にアイコンを表示", "显示通知区域图标", "Показывать значок в области уведомлений", "알림 영역 아이콘 표시"],
        ["Iniciar com os docks ocultos (restaurar pela bandeja)"] = ["Start with docks hidden (restore from tray)", "Iniciar con los docks ocultos (restaurar desde la bandeja)", "Démarrer avec les docks masqués (restaurer depuis la zone de notification)", "Docks ausgeblendet starten (über Infobereich wiederherstellen)", "Avvia con i dock nascosti (ripristina dall’area di notifica)", "Dock を非表示で起動（通知領域から復元）", "启动时隐藏 Dock（从托盘恢复）", "Запускать со скрытыми доками (восстановить из трея)", "Dock을 숨긴 상태로 시작(트레이에서 복원)"],
        ["Indicadores de aplicativos em execução"] = ["Running app indicators", "Indicadores de aplicaciones en ejecución", "Indicateurs des applications en cours", "Laufende Anwendungen anzeigen", "Indicatori delle app in esecuzione", "実行中のアプリを表示", "显示正在运行的应用", "Индикаторы запущенных приложений", "실행 중인 앱 표시"],
        ["Mostrar legenda ao passar o mouse"] = ["Show label on hover", "Mostrar la etiqueta al pasar el cursor", "Afficher la légende au survol", "Beschriftung beim Überfahren anzeigen", "Mostra l’etichetta al passaggio del mouse", "ホバー時にラベルを表示", "悬停时显示标签", "Показывать подпись при наведении", "마우스를 올리면 레이블 표시"],
        ["Mostrar o botão de configurações no dock"] = ["Show settings button on dock", "Mostrar botón de configuración en el dock", "Afficher le bouton des paramètres", "Einstellungsschaltfläche im Dock anzeigen", "Mostra il pulsante impostazioni nel dock", "Dock に設定ボタンを表示", "在 Dock 上显示设置按钮", "Показывать кнопку настроек на доке", "Dock에 설정 버튼 표시"],
        ["Mostrar o botão + para adicionar itens"] = ["Show the + button to add items", "Mostrar el botón + para añadir elementos", "Afficher le bouton + pour ajouter des éléments", "Die Schaltfläche + zum Hinzufügen von Elementen anzeigen", "Mostra il pulsante + per aggiungere elementi", "項目追加用の＋ボタンを表示", "显示用于添加项目的 + 按钮", "Показывать кнопку + для добавления элементов", "항목 추가 + 버튼 표시"],
        ["Mostrar relógio no dock"] = ["Show clock on dock", "Mostrar reloj en el dock", "Afficher l’horloge sur le dock", "Uhr im Dock anzeigen", "Mostra l’orologio nel dock", "Dock に時計を表示", "在 Dock 上显示时钟", "Показывать часы на доке", "Dock에 시계 표시"],
        ["Mostrar segundos no relógio"] = ["Show seconds on the clock", "Mostrar segundos en el reloj", "Afficher les secondes sur l’horloge", "Sekunden in der Uhr anzeigen", "Mostra i secondi nell’orologio", "時計に秒を表示", "时钟显示秒", "Показывать секунды на часах", "시계에 초 표시"],
        ["Travar ícones e posição"] = ["Lock icons and position", "Bloquear iconos y posición", "Verrouiller les icônes et la position", "Symbole und Position sperren", "Blocca icone e posizione", "アイコンと位置を固定", "锁定图标和位置", "Закрепить значки и положение", "아이콘 및 위치 잠금"],
        ["Sobreposição"] = ["Layering", "Superposición", "Superposition", "Ebenenposition", "Livello", "重なり順", "叠放顺序", "Расположение по слоям", "겹침 순서"],
        ["Criar backup…"] = ["Create backup…", "Crear copia…", "Créer une sauvegarde…", "Sicherung erstellen…", "Crea backup…", "バックアップを作成…", "创建备份…", "Создать резервную копию…", "백업 만들기…"],
        ["Restaurar arquivo…"] = ["Restore file…", "Restaurar archivo…", "Restaurer un fichier…", "Datei wiederherstellen…", "Ripristina file…", "ファイルから復元…", "从文件还原…", "Восстановить из файла…", "파일에서 복원…"],
        ["Restaurar backup local"] = ["Restore local backup", "Restaurar copia local", "Restaurer la sauvegarde locale", "Lokale Sicherung wiederherstellen", "Ripristina backup locale", "ローカルバックアップを復元", "还原本地备份", "Восстановить локальную копию", "로컬 백업 복원"],
        ["Qualidade"] = ["Quality", "Calidad", "Qualité", "Qualität", "Qualità", "画質", "质量", "Качество", "품질"],
        ["Baixa (rápido)"] = ["Low (fast)", "Baja (rápido)", "Basse (rapide)", "Niedrig (schnell)", "Bassa (veloce)", "低（高速）", "低（快速）", "Низкое (быстро)", "낮음(빠름)"],
        ["Média"] = ["Medium", "Media", "Moyenne", "Mittel", "Media", "中", "中", "Среднее", "중간"],
        ["Alta (lento)"] = ["High (slow)", "Alta (lenta)", "Élevée (lente)", "Hoch (langsam)", "Alta (lenta)", "高（低速）", "高（较慢）", "Высокое (медленно)", "높음(느림)"],
        ["Tamanho dos ícones"] = ["Icon size", "Tamaño de los iconos", "Taille des icônes", "Symbolgröße", "Dimensione icone", "アイコンサイズ", "图标大小", "Размер значков", "아이콘 크기"],
        ["Espaçamento entre ícones e separadores"] = ["Spacing between icons and separators", "Espacio entre iconos y separadores", "Espacement entre les icônes et les séparateurs", "Abstand zwischen Symbolen und Trennlinien", "Spaziatura tra icone e separatori", "アイコンと区切りの間隔", "图标与分隔符间距", "Интервал между значками и разделителями", "아이콘과 구분선 간격"],
        ["Opacidade dos ícones"] = ["Icon opacity", "Opacidad de los iconos", "Opacité des icônes", "Symboldeckkraft", "Opacità icone", "アイコンの不透明度", "图标不透明度", "Непрозрачность значков", "아이콘 불투명도"],
        ["Destacar ícone sob o cursor"] = ["Highlight icon under pointer", "Resaltar el icono bajo el cursor", "Mettre en évidence l’icône sous le curseur", "Symbol unter dem Mauszeiger hervorheben", "Evidenzia l’icona sotto il puntatore", "ポインター下のアイコンを強調", "突出显示光标下的图标", "Выделять значок под указателем", "포인터 아래 아이콘 강조"],
        ["Efeito ao passar o mouse"] = ["Hover effect", "Efecto al pasar el cursor", "Effet au survol", "Mauseffekt", "Effetto al passaggio del mouse", "ホバー効果", "悬停效果", "Эффект при наведении", "마우스 오버 효과"],
        ["Nenhum"] = ["None", "Ninguno", "Aucun", "Keiner", "Nessuno", "なし", "无", "Нет", "없음"],
        ["Ampliação plana"] = ["Flat magnification", "Ampliación plana", "Agrandissement simple", "Flache Vergrößerung", "Ingrandimento semplice", "平面拡大", "平面放大", "Плоское увеличение", "평면 확대"],
        ["Ampliação bolha"] = ["Bubble magnification", "Ampliación de burbuja", "Agrandissement en bulle", "Blasenvergrößerung", "Ingrandimento a bolla", "バブル拡大", "气泡放大", "Увеличение пузырьком", "버블 확대"],
        ["Brilho"] = ["Glow", "Brillo", "Lueur", "Leuchten", "Bagliore", "光彩", "发光", "Свечение", "광택"],
        ["Brilho + ampliação plana"] = ["Glow + flat magnification", "Brillo + ampliación plana", "Lueur + agrandissement simple", "Leuchten + flache Vergrößerung", "Bagliore + ingrandimento semplice", "光彩＋平面拡大", "发光 + 平面放大", "Свечение + плоское увеличение", "광택 + 평면 확대"],
        ["Brilho + ampliação bolha"] = ["Glow + bubble magnification", "Brillo + ampliación de burbuja", "Lueur + agrandissement en bulle", "Leuchten + Blasenvergrößerung", "Bagliore + ingrandimento a bolla", "光彩＋バブル拡大", "发光 + 气泡放大", "Свечение + увеличение пузырьком", "광택 + 버블 확대"],
        ["Intensidade da ampliação"] = ["Magnification strength", "Intensidad de ampliación", "Intensité de l’agrandissement", "Vergrößerungsstärke", "Intensità dell’ingrandimento", "拡大の強さ", "放大强度", "Сила увеличения", "확대 강도"],
        ["Escala da ampliação"] = ["Magnification scale", "Escala de ampliación", "Échelle d’agrandissement", "Vergrößerungsfaktor", "Scala ingrandimento", "拡大率", "放大比例", "Масштаб увеличения", "확대 배율"],
        ["Velocidade da transição"] = ["Transition speed", "Velocidad de transición", "Vitesse de transition", "Übergangsgeschwindigkeit", "Velocità di transizione", "遷移速度", "过渡速度", "Скорость перехода", "전환 속도"],
        ["Tela e alinhamento"] = ["Screen and alignment", "Pantalla y alineación", "Écran et alignement", "Bildschirm und Ausrichtung", "Schermo e allineamento", "画面と配置", "屏幕与对齐", "Экран и выравнивание", "화면 및 정렬"],
        ["Escolha em qual monitor e em qual borda o dock ficará."] = ["Choose the monitor and screen edge for the dock.", "Elige el monitor y el borde de pantalla del dock.", "Choisissez l’écran et le bord où placer le dock.", "Wählen Sie Monitor und Bildschirmrand für das Dock.", "Scegli il monitor e il bordo dello schermo per il dock.", "Dock を配置するモニターと画面端を選択します。", "选择 Dock 所在的显示器和屏幕边缘。", "Выберите монитор и край экрана для дока.", "Dock을 배치할 모니터와 화면 가장자리를 선택하세요."],
        ["Monitor"] = ["Monitor", "Monitor", "Écran", "Monitor", "Monitor", "モニター", "显示器", "Монитор", "모니터"],
        ["Posição na tela"] = ["Screen position", "Posición en pantalla", "Position à l’écran", "Bildschirmposition", "Posizione sullo schermo", "画面上の位置", "屏幕位置", "Положение на экране", "화면 위치"],
        ["Deslocamento"] = ["Offset", "Desplazamiento", "Décalage", "Versatz", "Offset", "オフセット", "偏移", "Смещение", "오프셋"],
        ["Compensação vertical"] = ["Vertical adjustment", "Ajuste vertical", "Réglage vertical", "Vertikaler Ausgleich", "Regolazione verticale", "垂直補正", "垂直补偿", "Вертикальная компенсация", "세로 보정"],
        ["Tema"] = ["Theme", "Tema", "Thème", "Design", "Tema", "テーマ", "主题", "Тема", "테마"],
        ["Formato da barra"] = ["Dock shape", "Forma de la barra", "Forme du dock", "Dock-Form", "Forma del dock", "Dock の形状", "Dock 形状", "Форма дока", "Dock 모양"],
        ["Pílula"] = ["Pill", "Cápsula", "Pilule", "Kapsel", "Capsula", "ピル型", "胶囊形", "Капсула", "알약형"],
        ["Retângulo suave"] = ["Soft rectangle", "Rectángulo suave", "Rectangle doux", "Abgerundetes Rechteck", "Rettangolo arrotondato", "角丸長方形", "柔和圆角矩形", "Мягкий прямоугольник", "둥근 직사각형"],
        ["Retângulo compacto"] = ["Compact rectangle", "Rectángulo compacto", "Rectangle compact", "Kompaktes Rechteck", "Rettangolo compatto", "コンパクトな長方形", "紧凑矩形", "Компактный прямоугольник", "컴팩트 직사각형"],
        ["Opacidade do dock"] = ["Dock opacity", "Opacidad del dock", "Opacité du dock", "Dock-Deckkraft", "Opacità del dock", "Dock の不透明度", "Dock 不透明度", "Непрозрачность дока", "Dock 불투명도"],
        ["Espessura da barra (sem alterar o tamanho dos ícones)"] = ["Dock thickness (icon size unchanged)", "Grosor de la barra (sin cambiar el tamaño de los iconos)", "Épaisseur du dock (sans modifier la taille des icônes)", "Dock-Dicke (Symbolgröße bleibt gleich)", "Spessore del dock (senza modificare le icone)", "バーの太さ（アイコンサイズは変更しません）", "Dock 厚度（不改变图标大小）", "Толщина дока (размер значков не меняется)", "Dock 두께(아이콘 크기와 별도)"],
        ["Borda suave e discreta"] = ["Subtle soft border", "Borde suave y discreto", "Bordure douce et discrète", "Dezenter weicher Rahmen", "Bordo morbido e discreto", "控えめな柔らかい境界線", "柔和低调的边框", "Мягкая ненавязчивая граница", "은은한 부드러운 테두리"],
        ["Visibilidade da borda"] = ["Border visibility", "Visibilidad del borde", "Visibilité de la bordure", "Rahmensichtbarkeit", "Visibilità del bordo", "境界線の表示", "边框可见度", "Видимость границы", "테두리 표시 정도"],
        ["Desativar legendas nos ícones"] = ["Hide icon labels", "Desactivar etiquetas de iconos", "Masquer les libellés des icônes", "Symbolbeschriftungen ausblenden", "Nascondi etichette icone", "アイコンラベルを非表示", "隐藏图标标签", "Скрыть подписи значков", "아이콘 레이블 숨기기"],
        ["Mostrar legendas fixas nos ícones"] = ["Show fixed icon labels", "Mostrar etiquetas fijas en los iconos", "Afficher les légendes fixes sous les icônes", "Feste Symbolbeschriftungen anzeigen", "Mostra etichette fisse sotto le icone", "アイコンに固定ラベルを表示", "显示图标固定标签", "Показывать постоянные подписи значков", "아이콘에 고정 레이블 표시"],
        ["Sombra nas legendas"] = ["Label shadow", "Sombra de etiquetas", "Ombre des libellés", "Beschriftungsschatten", "Ombra etichette", "ラベルの影", "标签阴影", "Тень подписей", "레이블 그림자"],
        ["Contorno nas legendas"] = ["Label outline", "Contorno de etiquetas", "Contour des libellés", "Beschriftungsumriss", "Contorno etichette", "ラベルの輪郭", "标签轮廓", "Контур подписей", "레이블 윤곽선"],
        ["Contorno do fundo nas legendas"] = ["Label background outline", "Contorno del fondo de las etiquetas", "Contour du fond des libellés", "Umrandung des Beschriftungshintergrunds", "Contorno dello sfondo delle etichette", "ラベル背景の輪郭", "标签背景轮廓", "Контур фона подписей", "레이블 배경 윤곽선"],
        ["Sublinhar legendas"] = ["Underline labels", "Subrayar etiquetas", "Souligner les libellés", "Beschriftungen unterstreichen", "Sottolinea etichette", "ラベルに下線を付ける", "为标签添加下划线", "Подчеркнуть подписи", "레이블에 밑줄 표시"],
        ["Fundo nas legendas"] = ["Label background", "Fondo de las etiquetas", "Fond des libellés", "Beschriftungshintergrund", "Sfondo etichette", "ラベルの背景", "标签背景", "Фон подписей", "레이블 배경"],
        ["Opacidade do contorno do fundo das legendas"] = ["Label background outline opacity", "Opacidad del contorno del fondo de las etiquetas", "Opacité du contour du fond des libellés", "Deckkraft des Hintergrundrahmens der Beschriftungen", "Opacità del contorno dello sfondo delle etichette", "ラベル背景の枠線の不透明度", "标签背景轮廓不透明度", "Непрозрачность контура фона подписей", "레이블 배경 윤곽선 불투명도"],
        ["Opacidade do sublinhado das legendas"] = ["Label underline opacity", "Opacidad del subrayado de las etiquetas", "Opacité du soulignement des libellés", "Deckkraft der Beschriftungsunterstreichung", "Opacità della sottolineatura delle etichette", "ラベル下線の不透明度", "标签下划线不透明度", "Непрозрачность подчеркивания подписей", "레이블 밑줄 불투명도"],
        ["Opacidade da sombra das legendas"] = ["Label shadow opacity", "Opacidad de la sombra de las etiquetas", "Opacité de l’ombre des libellés", "Deckkraft des Beschriftungsschattens", "Opacità dell’ombra delle etichette", "ラベルの影の不透明度", "标签阴影不透明度", "Непрозрачность тени подписей", "레이블 그림자 불투명도"],
        ["Fonte das legendas"] = ["Label font", "Fuente de etiquetas", "Police des libellés", "Beschriftungsschrift", "Carattere etichette", "ラベルのフォント", "标签字体", "Шрифт подписей", "레이블 글꼴"],
        ["Ocultar o dock quando não estiver em uso"] = ["Hide the dock when not in use", "Ocultar el dock cuando no se use", "Masquer le dock lorsqu’il n’est pas utilisé", "Dock bei Nichtbenutzung ausblenden", "Nascondi il dock quando non è in uso", "未使用時に Dock を隠す", "不使用时隐藏 Dock", "Скрывать док, когда он не используется", "사용하지 않을 때 Dock 숨기기"],
        ["O dock permanece visível enquanto menus, configurações ou arraste estiverem ativos."] = ["The dock stays visible while menus, settings, or dragging are active.", "El dock permanece visible mientras se usan menús, ajustes o arrastre.", "Le dock reste visible pendant les menus, réglages ou déplacements.", "Das Dock bleibt bei Menüs, Einstellungen und Ziehen sichtbar.", "Il dock resta visibile durante menu, impostazioni e trascinamento.", "メニュー、設定、ドラッグ中は Dock が表示されます。", "菜单、设置或拖动时 Dock 会保持显示。", "Док остается видимым во время меню, настроек и перетаскивания.", "메뉴, 설정 또는 드래그 중에는 Dock이 표시됩니다."],
        ["Duração ao ocultar o dock"] = ["Hide transition duration", "Duración al ocultar el dock", "Durée de masquage du dock", "Ausblenddauer des Docks", "Durata di chiusura del dock", "Dock の非表示時間", "Dock 隐藏时长", "Длительность скрытия дока", "Dock 숨김 전환 시간"],
        ["Duração ao mostrar o dock"] = ["Show transition duration", "Duración al mostrar el dock", "Durée d’affichage du dock", "Anzeigedauer des Docks", "Durata di visualizzazione del dock", "Dock の表示時間", "Dock 显示时长", "Длительность показа дока", "Dock 표시 전환 시간"],
        ["Atraso antes de ocultar"] = ["Delay before hiding", "Tiempo antes de ocultar", "Délai avant masquage", "Verzögerung vor dem Ausblenden", "Attesa prima di nascondere", "非表示までの時間", "隐藏前延迟", "Задержка перед скрытием", "숨기기 전 지연"],
        ["Atraso antes de mostrar"] = ["Delay before showing", "Tiempo antes de mostrar", "Délai avant affichage", "Verzögerung vor dem Anzeigen", "Attesa prima di mostrare", "表示までの時間", "显示前延迟", "Задержка перед показом", "표시 전 지연"],
        ["Efeito ao lançar ícone"] = ["Launch effect", "Efecto al abrir un icono", "Effet au lancement", "Starteffekt", "Effetto all’avvio", "起動エフェクト", "启动效果", "Эффект запуска", "실행 효과"],
        ["Efeitos UberIcon"] = ["UberIcon effects", "Efectos UberIcon", "Effets UberIcon", "UberIcon-Effekte", "Effetti UberIcon", "UberIcon 効果", "UberIcon 效果", "Эффекты UberIcon", "UberIcon 효과"],
        ["Salto"] = ["Bounce", "Salto", "Rebond", "Sprung", "Rimbalzo", "バウンス", "弹跳", "Прыжок", "바운스"],
        ["Atraso das dicas"] = ["Tooltip delay", "Retraso de información", "Délai des info-bulles", "Tooltip-Verzögerung", "Ritardo suggerimenti", "ツールチップの遅延", "提示延迟", "Задержка подсказок", "도움말 지연"],
        ["Trazer para frente ao posicionar o mouse"] = ["Bring to front on hover", "Traer al frente al pasar el cursor", "Mettre au premier plan au survol", "Beim Überfahren nach vorne holen", "Porta in primo piano al passaggio", "ホバー時に前面へ", "悬停时置于前台", "Выводить вперед при наведении", "마우스 오버 시 앞으로 가져오기"],
        ["Ocultar após iniciar um item"] = ["Hide after launching an item", "Ocultar después de abrir un elemento", "Masquer après le lancement d’un élément", "Nach dem Start eines Elements ausblenden", "Nascondi dopo l’avvio di un elemento", "項目の起動後に隠す", "启动项目后隐藏", "Скрывать после запуска элемента", "항목 실행 후 숨기기"],
        ["Desativar animações do dock"] = ["Disable dock animations", "Desactivar animaciones del dock", "Désactiver les animations du dock", "Dock-Animationen deaktivieren", "Disattiva animazioni dock", "Dock アニメーションを無効化", "禁用 Dock 动画", "Отключить анимацию дока", "Dock 애니메이션 끄기"],
        ["Minimizar"] = ["Minimize", "Minimizar", "Réduire", "Minimieren", "Riduci a icona", "最小化", "最小化", "Свернуть", "최소화"],
        ["Maximizar"] = ["Maximize", "Maximizar", "Agrandir", "Maximieren", "Ingrandisci", "最大化", "最大化", "Развернуть", "최대화"],
        ["Restaurar"] = ["Restore", "Restaurar", "Restaurer", "Wiederherstellen", "Ripristina", "元に戻す", "还原", "Восстановить", "복원"],
        ["Fechar"] = ["Close", "Cerrar", "Fermer", "Schließen", "Chiudi", "閉じる", "关闭", "Закрыть", "닫기"],
        ["Salvar"] = ["Save", "Guardar", "Enregistrer", "Speichern", "Salva", "保存", "保存", "Сохранить", "저장"],
        ["Cancelar"] = ["Cancel", "Cancelar", "Annuler", "Abbrechen", "Annulla", "キャンセル", "取消", "Отмена", "취소"],
        ["Salvar backup do Nocturne Dock"] = ["Save Nocturne Dock backup", "Guardar copia de seguridad de Nocturne Dock", "Enregistrer la sauvegarde de Nocturne Dock", "Nocturne-Dock-Sicherung speichern", "Salva backup di Nocturne Dock", "Nocturne Dock のバックアップを保存", "保存 Nocturne Dock 备份", "Сохранить резервную копию Nocturne Dock", "Nocturne Dock 백업 저장"],
        ["Backup Nocturne Dock|*.zip"] = ["Nocturne Dock backup|*.zip", "Copia de seguridad de Nocturne Dock|*.zip", "Sauvegarde Nocturne Dock|*.zip", "Nocturne-Dock-Sicherung|*.zip", "Backup Nocturne Dock|*.zip", "Nocturne Dock バックアップ|*.zip", "Nocturne Dock 备份|*.zip", "Резервная копия Nocturne Dock|*.zip", "Nocturne Dock 백업|*.zip"],
        ["Selecionar backup do Nocturne Dock"] = ["Select Nocturne Dock backup", "Seleccionar copia de seguridad de Nocturne Dock", "Sélectionner la sauvegarde de Nocturne Dock", "Nocturne-Dock-Sicherung auswählen", "Seleziona backup di Nocturne Dock", "Nocturne Dock のバックアップを選択", "选择 Nocturne Dock 备份", "Выбрать резервную копию Nocturne Dock", "Nocturne Dock 백업 선택"],
        ["Fixar programa, atalho ou arquivo"] = ["Pin a program, shortcut, or file", "Fijar programa, acceso directo o archivo", "Épingler un programme, un raccourci ou un fichier", "Programm, Verknüpfung oder Datei anheften", "Aggiungi programma, collegamento o file", "プログラム、ショートカット、またはファイルを固定", "固定程序、快捷方式或文件", "Закрепить программу, ярлык или файл", "프로그램, 바로 가기 또는 파일 고정"],
        ["Programas, atalhos e arquivos|*.exe;*.lnk;*.url;*.pdf;*.png;*.jpg;*.txt|Todos os arquivos|*.*"] = ["Programs, shortcuts, and files|*.exe;*.lnk;*.url;*.pdf;*.png;*.jpg;*.txt|All files|*.*", "Programas, accesos directos y archivos|*.exe;*.lnk;*.url;*.pdf;*.png;*.jpg;*.txt|Todos los archivos|*.*", "Programmes, raccourcis et fichiers|*.exe;*.lnk;*.url;*.pdf;*.png;*.jpg;*.txt|Tous les fichiers|*.*", "Programme, Verknüpfungen und Dateien|*.exe;*.lnk;*.url;*.pdf;*.png;*.jpg;*.txt|Alle Dateien|*.*", "Programmi, collegamenti e file|*.exe;*.lnk;*.url;*.pdf;*.png;*.jpg;*.txt|Tutti i file|*.*", "プログラム、ショートカット、ファイル|*.exe;*.lnk;*.url;*.pdf;*.png;*.jpg;*.txt|すべてのファイル|*.*", "程序、快捷方式和文件|*.exe;*.lnk;*.url;*.pdf;*.png;*.jpg;*.txt|所有文件|*.*", "Программы, ярлыки и файлы|*.exe;*.lnk;*.url;*.pdf;*.png;*.jpg;*.txt|Все файлы|*.*", "프로그램, 바로 가기 및 파일|*.exe;*.lnk;*.url;*.pdf;*.png;*.jpg;*.txt|모든 파일|*.*"],
        ["Adicionar arquivo ou aplicativo"] = ["Add file or application", "Añadir archivo o aplicación", "Ajouter un fichier ou une application", "Datei oder Anwendung hinzufügen", "Aggiungi file o applicazione", "ファイルまたはアプリを追加", "添加文件或应用", "Добавить файл или приложение", "파일 또는 앱 추가"],
        ["Escolha uma pasta"] = ["Choose a folder", "Elige una carpeta", "Choisir un dossier", "Ordner auswählen", "Scegli una cartella", "フォルダーを選択", "选择文件夹", "Выберите папку", "폴더 선택"],
        ["Selecionar imagem do ícone"] = ["Select icon image", "Seleccionar imagen del icono", "Sélectionner l’image de l’icône", "Symbolbild auswählen", "Seleziona immagine icona", "アイコン画像を選択", "选择图标图像", "Выбрать изображение значка", "아이콘 이미지 선택"],
        ["Imagens|*.png;*.jpg;*.jpeg;*.bmp;*.ico|Todos os arquivos|*.*"] = ["Images|*.png;*.jpg;*.jpeg;*.bmp;*.ico|All files|*.*", "Imágenes|*.png;*.jpg;*.jpeg;*.bmp;*.ico|Todos los archivos|*.*", "Images|*.png;*.jpg;*.jpeg;*.bmp;*.ico|Tous les fichiers|*.*", "Bilder|*.png;*.jpg;*.jpeg;*.bmp;*.ico|Alle Dateien|*.*", "Immagini|*.png;*.jpg;*.jpeg;*.bmp;*.ico|Tutti i file|*.*", "画像|*.png;*.jpg;*.jpeg;*.bmp;*.ico|すべてのファイル|*.*", "图像|*.png;*.jpg;*.jpeg;*.bmp;*.ico|所有文件|*.*", "Изображения|*.png;*.jpg;*.jpeg;*.bmp;*.ico|Все файлы|*.*", "이미지|*.png;*.jpg;*.jpeg;*.bmp;*.ico|모든 파일|*.*"],
        ["Alterar destino do ícone"] = ["Change icon target", "Cambiar destino del icono", "Modifier la cible de l’icône", "Symbolziel ändern", "Modifica destinazione icona", "アイコンのリンク先を変更", "更改图标目标", "Изменить цель значка", "아이콘 대상 변경"],
        ["Todos os arquivos|*.*"] = ["All files|*.*", "Todos los archivos|*.*", "Tous les fichiers|*.*", "Alle Dateien|*.*", "Tutti i file|*.*", "すべてのファイル|*.*", "所有文件|*.*", "Все файлы|*.*", "모든 파일|*.*"],
        ["Aplicativo em execução"] = ["Application is running", "La aplicación está en ejecución", "L’application est en cours d’exécution", "Anwendung wird ausgeführt", "L’applicazione è in esecuzione", "アプリは実行中です", "应用正在运行", "Приложение запущено", "앱 실행 중"],
        ["As alterações são aplicadas automaticamente"] = ["Changes are applied automatically", "Los cambios se aplican automáticamente", "Les modifications sont appliquées automatiquement", "Änderungen werden automatisch übernommen", "Le modifiche vengono applicate automaticamente", "変更は自動的に適用されます", "更改会自动应用", "Изменения применяются автоматически", "변경 사항이 자동 적용됩니다"],
        ["Adicionar item"] = ["Add item", "Añadir elemento", "Ajouter un élément", "Element hinzufügen", "Aggiungi elemento", "項目を追加", "添加项目", "Добавить элемент", "항목 추가"],
        ["Adicionar separador"] = ["Add separator", "Añadir separador", "Ajouter un séparateur", "Trennlinie hinzufügen", "Aggiungi separatore", "区切りを追加", "添加分隔符", "Добавить разделитель", "구분선 추가"],
        ["Arquivo ou aplicativo…"] = ["File or application…", "Archivo o aplicación…", "Fichier ou application…", "Datei oder Anwendung…", "File o applicazione…", "ファイルまたはアプリ…", "文件或应用…", "Файл или приложение…", "파일 또는 앱…"],
        ["Pasta…"] = ["Folder…", "Carpeta…", "Dossier…", "Ordner…", "Cartella…", "フォルダー…", "文件夹…", "Папка…", "폴더…"],
        ["Área de trabalho"] = ["Desktop", "Escritorio", "Bureau", "Desktop", "Desktop", "デスクトップ", "桌面", "Рабочий стол", "바탕 화면"],
        ["Ícone em branco"] = ["Blank icon", "Icono en blanco", "Icône vierge", "Leeres Symbol", "Icona vuota", "空のアイコン", "空白图标", "Пустой значок", "빈 아이콘"],
        ["Separador"] = ["Separator", "Separador", "Séparateur", "Trennlinie", "Separatore", "区切り", "分隔符", "Разделитель", "구분선"],
        ["Lixeira"] = ["Recycle Bin", "Papelera", "Corbeille", "Papierkorb", "Cestino", "ごみ箱", "回收站", "Корзина", "휴지통"],
        ["Relógio"] = ["Clock", "Reloj", "Horloge", "Uhr", "Orologio", "時計", "时钟", "Часы", "시계"],
        ["Configurações do Dock…"] = ["Dock settings…", "Configuración del dock…", "Paramètres du dock…", "Dock-Einstellungen…", "Impostazioni dock…", "Dock の設定…", "Dock 设置…", "Настройки дока…", "Dock 설정…"],
        ["Superior"] = ["Top", "Superior", "Haut", "Oben", "In alto", "上", "顶部", "Сверху", "위쪽"],
        ["Inferior"] = ["Bottom", "Inferior", "Bas", "Unten", "In basso", "下", "底部", "Снизу", "아래쪽"],
        ["Esquerda"] = ["Left", "Izquierda", "Gauche", "Links", "Sinistra", "左", "左侧", "Слева", "왼쪽"],
        ["Direita"] = ["Right", "Derecha", "Droite", "Rechts", "Destra", "右", "右侧", "Справа", "오른쪽"],
        ["Ocultar automaticamente"] = ["Auto-hide", "Ocultar automáticamente", "Masquage automatique", "Automatisch ausblenden", "Nascondi automaticamente", "自動的に隠す", "自动隐藏", "Автоскрытие", "자동 숨기기"],
        ["Duração da transição"] = ["Transition duration", "Duración de la transición", "Durée de la transition", "Übergangsdauer", "Durata della transizione", "切り替え時間", "过渡时长", "Длительность перехода", "전환 시간"],
        ["0 ms = instantâneo"] = ["0 ms = instant", "0 ms = instantáneo", "0 ms = instantané", "0 ms = sofort", "0 ms = istantaneo", "0 ms = 即時", "0 毫秒 = 即时", "0 мс = мгновенно", "0ms = 즉시"],
        ["Travar dock"] = ["Keep dock visible", "Mantener dock visible", "Garder le dock visible", "Dock sichtbar fixieren", "Mantieni il dock visibile", "ドックを固定表示", "固定显示 Dock", "Закрепить док на экране", "Dock 항상 표시"],
        ["Mostrar dicas ao passar o mouse"] = ["Show tooltips on hover", "Mostrar información al pasar el cursor", "Afficher les info-bulles au survol", "Tooltips beim Überfahren anzeigen", "Mostra suggerimenti al passaggio", "ホバー時にヒントを表示", "悬停时显示提示", "Показывать подсказки при наведении", "마우스 오버 시 툴팁 표시"],
        ["Não foi possível criar o atalho."] = ["Could not create the shortcut.", "No se pudo crear el acceso directo.", "Impossible de créer le raccourci.", "Die Verknüpfung konnte nicht erstellt werden.", "Impossibile creare il collegamento.", "ショートカットを作成できませんでした。", "无法创建快捷方式。", "Не удалось создать ярлык.", "바로 가기를 만들 수 없습니다."],
        ["Este item não tem um arquivo ou aplicativo associado."] = ["This item has no associated file or app.", "Este elemento no tiene un archivo o una aplicación asociados.", "Aucun fichier ni application n’est associé à cet élément.", "Diesem Element ist keine Datei und keine App zugeordnet.", "Questo elemento non è associato a un file o a un'app.", "この項目には関連付けられたファイルやアプリがありません。", "此项目没有关联的文件或应用。", "С этим элементом не связан файл или приложение.", "이 항목에 연결된 파일이나 앱이 없습니다."],
        ["Travar ícones"] = ["Lock icons", "Bloquear iconos", "Verrouiller les icônes", "Symbole sperren", "Blocca icone", "アイコンを固定", "锁定图标", "Закрепить значки", "아이콘 잠금"],
        ["Destravar ícones"] = ["Unlock icons", "Desbloquear iconos", "Déverrouiller les icônes", "Symbole entsperren", "Sblocca icone", "アイコンの固定を解除", "解锁图标", "Открепить значки", "아이콘 잠금 해제"],
        ["Abrir local do arquivo"] = ["Open file location", "Abrir ubicación del archivo", "Ouvrir l’emplacement du fichier", "Dateispeicherort öffnen", "Apri percorso file", "ファイルの場所を開く", "打开文件所在位置", "Открыть расположение файла", "파일 위치 열기"],
        ["Criar outro dock"] = ["Create another dock", "Crear otro dock", "Créer un autre dock", "Weiteres Dock erstellen", "Crea un altro dock", "別の Dock を作成", "创建另一个 Dock", "Создать еще один док", "다른 Dock 만들기"],
        ["Sair do dock"] = ["Exit dock", "Salir del dock", "Quitter le dock", "Dock beenden", "Esci dal dock", "Dock を終了", "退出 Dock", "Закрыть док", "Dock 종료"],
        ["Sair deste dock"] = ["Exit this dock", "Salir de este dock", "Quitter ce dock", "Dieses Dock schließen", "Esci da questo dock", "この Dock を終了", "退出此 Dock", "Закрыть этот док", "이 Dock 종료"],
        ["Sair de todos os docks"] = ["Exit all docks", "Salir de todos los docks", "Quitter tous les docks", "Alle Docks schließen", "Esci da tutti i dock", "すべての Dock を終了", "退出所有 Dock", "Закрыть все доки", "모든 Dock 종료"],
        ["Duplicar dock"] = ["Duplicate dock", "Duplicar dock", "Dupliquer le dock", "Dock duplizieren", "Duplica dock", "Dock を複製", "复制 Dock", "Дублировать док", "Dock 복제"],
        ["Sair"] = ["Exit", "Salir", "Quitter", "Beenden", "Esci", "終了", "退出", "Выход", "종료"],
        ["Abrir"] = ["Open", "Abrir", "Ouvrir", "Öffnen", "Apri", "開く", "打开", "Открыть", "열기"],
        ["Renomear item"] = ["Rename item", "Renombrar elemento", "Renommer l’élément", "Element umbenennen", "Rinomina elemento", "項目名を変更", "重命名项目", "Переименовать элемент", "항목 이름 바꾸기"],
        ["Aura translúcida ao passar o mouse"] = ["Translucent hover aura", "Aura translúcida al pasar el cursor", "Aura translucide au survol", "Transparenter Hover-Schimmer", "Alone traslucido al passaggio del mouse", "ホバー時に半透明の光彩", "悬停时显示半透明光晕", "Полупрозрачное свечение при наведении", "마우스 오버 시 반투명 강조"],
        ["Propriedades do ícone"] = ["Icon properties", "Propiedades del icono", "Propriétés de l’icône", "Symboleigenschaften", "Proprietà icona", "アイコンのプロパティ", "图标属性", "Свойства значка", "아이콘 속성"],
        ["Alterar imagem do ícone…"] = ["Change icon image…", "Cambiar imagen del icono…", "Changer l’image de l’icône…", "Symbolbild ändern…", "Cambia immagine icona…", "アイコン画像を変更…", "更改图标图像…", "Изменить изображение значка…", "아이콘 이미지 변경…"],
        ["Remover item"] = ["Remove item", "Eliminar elemento", "Supprimer l’élément", "Element entfernen", "Rimuovi elemento", "項目を削除", "删除项目", "Удалить элемент", "항목 제거"],
        ["Duplicar separador"] = ["Duplicate separator", "Duplicar separador", "Dupliquer le séparateur", "Trennlinie duplizieren", "Duplica separatore", "区切りを複製", "复制分隔符", "Дублировать разделитель", "구분선 복제"],
        ["Estilo do separador"] = ["Separator style", "Estilo del separador", "Style du séparateur", "Trennlinienstil", "Stile separatore", "区切りのスタイル", "分隔符样式", "Стиль разделителя", "구분선 스타일"],
        ["Mostrar / ocultar dock"] = ["Show / hide dock", "Mostrar / ocultar dock", "Afficher / masquer le dock", "Dock anzeigen / ausblenden", "Mostra / nascondi dock", "Dock を表示／非表示", "显示/隐藏 Dock", "Показать / скрыть док", "Dock 표시 / 숨기기"],
        ["Configurações"] = ["Settings", "Configuración", "Paramètres", "Einstellungen", "Impostazioni", "設定", "设置", "Настройки", "설정"],
        ["Configurações do"] = ["Settings for", "Configuración de", "Paramètres de", "Einstellungen für", "Impostazioni di", "設定：", "设置：", "Настройки:", "설정:"],
        ["Adicionar atalho"] = ["Add shortcut", "Añadir acceso directo", "Ajouter un raccourci", "Verknüpfung hinzufügen", "Aggiungi collegamento", "ショートカットを追加", "添加快捷方式", "Добавить ярлык", "바로 가기 추가"],
        ["Adicionar vários itens"] = ["Add multiple items", "Añadir varios elementos", "Ajouter plusieurs éléments", "Mehrere Elemente hinzufügen", "Aggiungi più elementi", "複数の項目を追加", "添加多个项目", "Добавить несколько элементов", "여러 항목 추가"],
        ["arraste para reposicionar · clique com o botão direito para opções"] = ["drag to move · right-click for options", "arrastra para mover · clic derecho para opciones", "glisser pour déplacer · clic droit pour les options", "zum Verschieben ziehen · Rechtsklick für Optionen", "trascina per spostare · clic destro per le opzioni", "ドラッグで移動 · 右クリックでオプション", "拖动以移动 · 右键打开选项", "перетащите для перемещения · правый щелчок для параметров", "드래그하여 이동 · 오른쪽 클릭으로 옵션"],
        ["Dock à esquerda"] = ["Dock on the left", "Dock a la izquierda", "Dock à gauche", "Dock links", "Dock a sinistra", "左側の Dock", "左侧 Dock", "Док слева", "왼쪽 Dock"],
        ["Dock à direita"] = ["Dock on the right", "Dock a la derecha", "Dock à droite", "Dock rechts", "Dock a destra", "右側の Dock", "右侧 Dock", "Док справа", "오른쪽 Dock"],
        ["Dock superior"] = ["Top dock", "Dock superior", "Dock supérieur", "Oberes Dock", "Dock superiore", "上部 Dock", "顶部 Dock", "Док сверху", "위쪽 Dock"],
        ["Dock inferior"] = ["Bottom dock", "Dock inferior", "Dock inférieur", "Unteres Dock", "Dock inferiore", "下部 Dock", "底部 Dock", "Док снизу", "아래쪽 Dock"],
        ["Versão 1.1.0 · Dock portátil para Windows · Atalhos, separadores, temas e vários docks independentes. · As opções são aplicadas na hora."] = ["Version 1.1.0 · Portable dock for Windows · Shortcuts, separators, themes, and multiple independent docks. · Changes apply immediately.", "Versión 1.1.0 · Dock portátil para Windows · Accesos directos, separadores, temas y varios docks independientes. · Los cambios se aplican al instante.", "Version 1.1.0 · Dock portable pour Windows · Raccourcis, séparateurs, thèmes et plusieurs docks indépendants. · Modifications appliquées immédiatement.", "Version 1.1.0 · Portables Dock für Windows · Verknüpfungen, Trennlinien, Designs und mehrere unabhängige Docks. · Änderungen werden sofort übernommen.", "Versione 1.1.0 · Dock portatile per Windows · Collegamenti, separatori, temi e dock indipendenti. · Le modifiche sono applicate subito.", "バージョン 1.1.0 · Windows 用ポータブル Dock · ショートカット、区切り、テーマ、複数の独立した Dock。· 変更はすぐに適用されます。", "版本 1.1.0 · Windows 便携 Dock · 快捷方式、分隔符、主题和多个独立 Dock。· 更改会立即应用。", "Версия 1.1.0 · Портативный док для Windows · Ярлыки, разделители, темы и несколько независимых доков. · Изменения применяются сразу.", "버전 1.1.0 · Windows용 포터블 Dock · 바로 가기, 구분선, 테마 및 여러 독립 Dock. · 변경 사항이 즉시 적용됩니다."],
        ["Dicas rápidas"] = ["Quick tips", "Consejos rápidos", "Conseils rapides", "Kurze Tipps", "Suggerimenti rapidi", "使い方のヒント", "快速提示", "Краткие советы", "빠른 팁"],
        ["Com o mouse sobre o dock, segure Ctrl e role para cima para aumentar os ícones e a barra, ou para baixo para diminuí-los."] = ["With the pointer over the dock, hold Ctrl and scroll up to enlarge the icons and dock, or scroll down to shrink them.", "Con el cursor sobre el dock, mantén Ctrl y desplaza hacia arriba para ampliar los iconos y la barra, o hacia abajo para reducirlos.", "Avec le pointeur sur le dock, maintenez Ctrl et faites défiler vers le haut pour agrandir les icônes et le dock, ou vers le bas pour les réduire.", "Bewegen Sie den Mauszeiger über das Dock, halten Sie Strg gedrückt und scrollen Sie nach oben, um Symbole und Dock zu vergrößern, oder nach unten, um sie zu verkleinern.", "Con il puntatore sul dock, tieni premuto Ctrl e scorri verso l’alto per ingrandire le icone e il dock, oppure verso il basso per ridurli.", "ポインターを Dock 上に置き、Ctrl を押しながら上にスクロールするとアイコンと Dock が大きくなり、下にスクロールすると小さくなります。", "将鼠标指针放在 Dock 上，按住 Ctrl 并向上滚动可放大图标和 Dock，向下滚动可缩小。", "Наведите указатель на док, удерживайте Ctrl и прокрутите вверх, чтобы увеличить значки и док, или вниз, чтобы уменьшить их.", "포인터를 Dock 위에 두고 Ctrl을 누른 채 위로 스크롤하면 아이콘과 Dock이 커지고, 아래로 스크롤하면 작아집니다."],
        ["Segure Ctrl + Shift e arraste qualquer parte do dock para movê-lo; solte perto de uma borda para encaixá-lo e mudar sua orientação."] = ["Hold Ctrl + Shift and drag anywhere on the dock to move it; release near an edge to snap it there and change its orientation.", "Mantén Ctrl + Shift y arrastra cualquier parte del dock para moverlo; suéltalo cerca de un borde para acoplarlo y cambiar su orientación.", "Maintenez Ctrl + Maj et faites glisser une partie du dock pour la déplacer ; relâchez près du bord pour l’ancrer et changer son orientation.", "Halte Strg + Umschalt gedrückt und ziehe einen beliebigen Teil des Docks; lasse es nahe einem Rand los, damit es einrastet und die Ausrichtung wechselt.", "Tieni premuti Ctrl + Maiusc e trascina una parte del dock; rilascialo vicino al bordo per agganciarlo e cambiarne l’orientamento.", "Ctrl + Shift を押しながら Dock のどこでもドラッグして移動します。端の近くで離すと吸着して向きが変わります。", "按住 Ctrl + Shift 并拖动 Dock 任意位置；在边缘附近松开即可吸附并改变方向。", "Удерживайте Ctrl + Shift и перетащите док; отпустите у края, чтобы закрепить и изменить ориентацию.", "Ctrl + Shift를 누른 채 Dock의 아무 곳이나 끌어 이동하세요. 가장자리에서 놓으면 방향이 바뀝니다."],
        ["Clique em + para adicionar um arquivo ou aplicativo ao dock."] = ["Click + to add a file or app to the dock.", "Haz clic en + para añadir un archivo o una aplicación al dock.", "Cliquez sur + pour ajouter un fichier ou une application au dock.", "Klicken Sie auf +, um eine Datei oder App zum Dock hinzuzufügen.", "Fai clic su + per aggiungere un file o un’app al dock.", "+ をクリックしてファイルやアプリを Dock に追加します。", "点击 + 将文件或应用添加到 Dock。", "Нажмите +, чтобы добавить файл или приложение в док.", "+를 눌러 파일이나 앱을 Dock에 추가하세요."],
        ["Arraste arquivos e pastas do Explorador para o dock para fixá-los."] = ["Drag files and folders from File Explorer onto the dock to pin them.", "Arrastra archivos y carpetas del Explorador al dock para fijarlos.", "Faites glisser des fichiers et dossiers de l’Explorateur vers le dock pour les épingler.", "Ziehen Sie Dateien und Ordner aus dem Explorer auf das Dock, um sie anzuheften.", "Trascina file e cartelle da Esplora file al dock per fissarli.", "エクスプローラーからファイルやフォルダーを Dock にドラッグして登録します。", "将文件资源管理器中的文件和文件夹拖到 Dock 上即可固定。", "Перетащите файлы и папки из Проводника на док, чтобы закрепить их.", "파일 탐색기에서 파일과 폴더를 Dock으로 끌어 고정하세요."],
        ["Arraste os ícones dentro do dock para reordená-los. Arraste um ícone para fora para removê-lo."] = ["Drag icons within the dock to reorder them. Drag an icon out of the dock to remove it.", "Arrastra los iconos dentro del dock para reordenarlos. Arrastra uno fuera para quitarlo.", "Faites glisser les icônes dans le dock pour les réorganiser. Faites-en glisser une hors du dock pour la supprimer.", "Ziehen Sie Symbole im Dock, um sie neu anzuordnen. Ziehen Sie ein Symbol aus dem Dock, um es zu entfernen.", "Trascina le icone nel dock per riordinarle. Trascina un’icona fuori dal dock per rimuoverla.", "Dock 内でアイコンをドラッグすると並べ替えられます。外へドラッグすると削除されます。", "在 Dock 内拖动图标可重新排序；拖出 Dock 可将其移除。", "Перетаскивайте значки внутри дока, чтобы менять порядок. Перетащите значок за пределы дока, чтобы удалить его.", "Dock 안에서 아이콘을 끌어 순서를 바꾸고, Dock 밖으로 끌어 제거하세요."],
        ["Segure Ctrl enquanto arrasta um ícone para fora do dock para criar um atalho na área de trabalho; o item original permanece no dock."] = ["Hold Ctrl while dragging an icon out of the dock to create a desktop shortcut; the original stays on the dock.", "Mantén Ctrl mientras arrastras un icono fuera del dock para crear un acceso directo en el escritorio; el original permanece en el dock.", "Maintenez Ctrl en faisant glisser une icône hors du dock pour créer un raccourci sur le Bureau ; l’original reste dans le dock.", "Halten Sie beim Ziehen eines Symbols aus dem Dock die Strg-Taste gedrückt, um eine Desktopverknüpfung zu erstellen. Das Original bleibt im Dock.", "Tieni premuto Ctrl mentre trascini un’icona fuori dal dock per creare un collegamento sul desktop; l’originale resta nel dock.", "Ctrl キーを押しながらアイコンを Dock の外へドラッグすると、デスクトップにショートカットを作成できます。元の項目は Dock に残ります。", "按住 Ctrl 将图标拖出 Dock，可在桌面创建快捷方式；原项目仍保留在 Dock 中。", "Удерживайте Ctrl и перетащите значок за пределы дока, чтобы создать ярлык на рабочем столе; исходный элемент останется в доке.", "Ctrl 키를 누른 채 아이콘을 Dock 밖으로 끌면 바탕 화면에 바로 가기가 만들어지고 원래 항목은 Dock에 남습니다."],
        ["Separadores são removidos ao arrastá-los para fora do dock, com ou sem Ctrl."] = ["Separators are removed when dragged out of the dock, with or without Ctrl.", "Los separadores se quitan al arrastrarlos fuera del dock, con Ctrl o sin él.", "Les séparateurs sont supprimés lorsqu’on les fait glisser hors du dock, avec ou sans Ctrl.", "Trennlinien werden beim Ziehen aus dem Dock entfernt, mit oder ohne Strg.", "I separatori vengono rimossi trascinandoli fuori dal dock, con o senza Ctrl.", "区切りは Ctrl キーの有無にかかわらず、Dock の外へドラッグすると削除されます。", "无论是否按住 Ctrl，将分隔符拖出 Dock 都会将其移除。", "Разделители удаляются при перетаскивании за пределы дока независимо от Ctrl.", "구분선은 Ctrl 키를 누르거나 누르지 않은 상태로 Dock 밖에 끌면 제거됩니다."],
        ["Clique com o botão direito em um ícone para alterar o destino, trocar a imagem ou removê-lo. No separador, escolha o estilo."] = ["Right-click an icon to change its target, image, or remove it. Right-click a separator to choose its style.", "Haz clic derecho en un icono para cambiar su destino, imagen o quitarlo. En un separador, elige el estilo.", "Cliquez avec le bouton droit sur une icône pour modifier sa cible, son image ou la supprimer. Sur un séparateur, choisissez son style.", "Klicken Sie mit der rechten Maustaste auf ein Symbol, um Ziel oder Bild zu ändern oder es zu entfernen. Beim Trennstrich können Sie den Stil wählen.", "Fai clic destro su un’icona per cambiarne destinazione o immagine oppure rimuoverla. Sul separatore puoi scegliere lo stile.", "アイコンを右クリックすると、リンク先や画像の変更、削除ができます。区切りを右クリックするとスタイルを選べます。", "右键单击图标可更改目标、图像或将其移除；右键单击分隔符可选择样式。", "Щёлкните значок правой кнопкой, чтобы изменить цель, изображение или удалить его. Для разделителя можно выбрать стиль.", "아이콘을 오른쪽 클릭해 대상이나 이미지를 바꾸거나 제거하세요. 구분선을 오른쪽 클릭하면 스타일을 선택할 수 있습니다."],
        ["No menu do dock, crie um dock novo com as predefinições ou duplique o atual com suas configurações e itens."] = ["From the dock menu, create a new dock with defaults or duplicate the current one with its settings and items.", "Desde el menú del dock, crea uno nuevo con los valores predeterminados o duplica el actual con sus ajustes y elementos.", "Dans le menu du dock, créez un nouveau dock avec les réglages par défaut ou dupliquez celui-ci avec ses paramètres et éléments.", "Erstellen Sie im Dock-Menü ein neues Dock mit Standardeinstellungen oder duplizieren Sie das aktuelle mit seinen Einstellungen und Elementen.", "Dal menu del dock, crea un nuovo dock con le impostazioni predefinite oppure duplica quello attuale con le sue impostazioni e i suoi elementi.", "Dock メニューから既定設定の新しい Dock を作成するか、現在の設定と項目を引き継いで複製できます。", "在 Dock 菜单中，可按默认设置新建 Dock，或复制当前 Dock 的设置和项目。", "В меню дока создайте новый док с настройками по умолчанию или дублируйте текущий вместе с его настройками и элементами.", "Dock 메뉴에서 기본 설정으로 새 Dock을 만들거나 현재 설정과 항목을 복제할 수 있습니다."],
        ["Use as abas Ícones, Posição, Estilo e Comportamento para ajustar aparência, local e animações."] = ["Use the Icons, Position, Style, and Behavior tabs to adjust appearance, placement, and animations.", "Usa las pestañas Iconos, Posición, Estilo y Comportamiento para ajustar la apariencia, ubicación y animaciones.", "Utilisez les onglets Icônes, Position, Style et Comportement pour régler l’apparence, l’emplacement et les animations.", "Passen Sie Darstellung, Position und Animationen in den Registerkarten Symbole, Position, Stil und Verhalten an.", "Usa le schede Icone, Posizione, Stile e Comportamento per regolare aspetto, posizione e animazioni.", "アイコン、位置、スタイル、動作の各タブで、外観、配置、アニメーションを調整できます。", "使用“图标”“位置”“样式”和“行为”选项卡调整外观、位置和动画。", "Настройте внешний вид, положение и анимации на вкладках «Значки», «Положение», «Стиль» и «Поведение».", "아이콘, 위치, 스타일, 동작 탭에서 모양과 위치, 애니메이션을 조정하세요."],
        ["Na aba Backups, escolha o horário, o escopo e a retenção das cópias automáticas; ao passar de 10, a mais antiga é removida."] = ["In Backups, set the schedule, scope, and retention. Once there are more than 10, the oldest automatic backup is removed.", "En Copias, configura el horario, alcance y retención. Al superar 10, se elimina la copia automática más antigua.", "Dans Sauvegardes, définissez l’horaire, la portée et la conservation. Au-delà de 10, la plus ancienne copie automatique est supprimée.", "Legen Sie unter Sicherungen Zeitplan, Umfang und Aufbewahrung fest. Bei mehr als 10 wird die älteste automatische Sicherung gelöscht.", "In Backup, imposta orario, ambito e conservazione. Oltre 10 copie, viene rimossa la più vecchia.", "バックアップでスケジュール、範囲、保存数を設定できます。10 件を超えると最も古い自動バックアップが削除されます。", "在“备份”中设置计划、范围和保留数量；超过 10 个时会删除最旧的自动备份。", "На вкладке резервного копирования задайте время, область и срок хранения. При превышении 10 удаляется самая старая копия.", "백업 탭에서 일정, 범위, 보관 수를 설정하세요. 10개를 넘으면 가장 오래된 자동 백업이 삭제됩니다."],
        ["Normal"] = ["Normal", "Normal", "Normal", "Normal", "Normale", "通常", "普通", "Обычный", "보통"],
        ["Executar"] = ["Run", "Ejecutar", "Exécuter", "Ausführen", "Esegui", "実行", "运行", "Запуск", "실행"],
        ["Minimizado"] = ["Minimized", "Minimizado", "Réduit", "Minimiert", "Ridotto", "最小化", "最小化", "Свернуто", "최소화"],
        ["Maximizado"] = ["Maximized", "Maximizado", "Agrandie", "Maximiert", "Massimizzato", "最大化", "最大化", "Развернуто", "최대화"],
        ["Preto"] = ["Black", "Negro", "Noir", "Schwarz", "Nero", "ブラック", "黑色", "Черный", "검정"],
        ["Meia-Noite"] = ["Midnight", "Medianoche", "Minuit", "Mitternacht", "Mezzanotte", "真夜中", "午夜", "Полночь", "한밤중"],
        ["Ametista"] = ["Amethyst", "Amatista", "Améthyste", "Amethyst", "Ametista", "アメジスト", "紫水晶", "Аметист", "자수정"],
        ["Floresta"] = ["Forest", "Bosque", "Forêt", "Wald", "Foresta", "フォレスト", "森林", "Лес", "숲"],
        ["Âmbar"] = ["Amber", "Ámbar", "Ambre", "Bernstein", "Ambra", "琥珀", "琥珀色", "Янтарный", "호박색"],
        ["Rubi"] = ["Ruby", "Rubí", "Rubis", "Rubin", "Rubino", "ルビー", "红宝石", "Рубиновый", "루비"],
        ["Linha fina"] = ["Thin line", "Línea fina", "Ligne fine", "Dünne Linie", "Linea sottile", "細線", "细线", "Тонкая линия", "가는 선"],
        ["Linha média"] = ["Medium line", "Línea media", "Ligne moyenne", "Mittlere Linie", "Linea media", "中線", "中线", "Средняя линия", "중간 선"],
        ["Linha grossa"] = ["Thick line", "Línea gruesa", "Ligne épaisse", "Dicke Linie", "Linea spessa", "太線", "粗线", "Толстая линия", "굵은 선"],
        ["Linha suave"] = ["Soft line", "Línea suave", "Ligne douce", "Weiche Linie", "Linea morbida", "柔らかい線", "柔和线", "Мягкая линия", "부드러운 선"],
        ["Separador suave"] = ["Soft separator", "Separador suave", "Séparateur doux", "Sanfter Trenner", "Separatore morbido", "ソフトセパレーター", "柔和分隔线", "Мягкий разделитель", "부드러운 구분선"],
        ["Muito Suave"] = ["Very soft", "Muy suave", "Très doux", "Sehr weich", "Molto tenue", "とても柔らかい", "极柔和", "Очень мягкий", "매우 부드럽게"],
        ["Suave"] = ["Soft", "Suave", "Doux", "Weich", "Morbido", "柔らかい", "柔和", "Мягкий", "부드럽게"],
        ["Fina"] = ["Thin", "Fina", "Fine", "Dünn", "Sottile", "細い", "细", "Тонкая", "얇게"],
        ["Pontilhado"] = ["Dotted", "Punteado", "Pointillé", "Gepunktet", "Punteggiato", "点線", "点状", "Точечный", "점선"],
        ["Bolinha"] = ["Dots", "Puntos", "Points", "Punkte", "Puntini", "ドット", "圆点", "Точки", "점"],
        ["Círculo"] = ["Circle", "Círculo", "Cercle", "Kreis", "Cerchio", "円", "圆形", "Круг", "원"],
        ["Diamante"] = ["Diamond", "Diamante", "Losange", "Raute", "Diamante", "ひし形", "菱形", "Ромб", "다이아몬드"],
        ["Ícones do Windows ou arquivo manual."] = ["Windows icons or browse for a file.", "Iconos de Windows o busca un archivo.", "Icônes Windows ou choisir un fichier.", "Windows-Symbole oder Datei auswählen.", "Icone di Windows o cerca un file.", "Windows アイコンまたはファイルを選択。", "Windows 图标或浏览文件。", "Значки Windows или выберите файл.", "Windows 아이콘 또는 파일 찾아보기."],
        ["Arraste um ícone aqui para trocar."] = ["Drop an icon here to replace it.", "Arrastra un icono aquí para cambiarlo.", "Glissez une icône ici pour la remplacer.", "Symbol hier ablegen, um es zu ersetzen.", "Trascina qui un'icona per sostituirla.", "ここにアイコンをドロップして置き換えます。", "将图标拖到此处以替换。", "Перетащите значок сюда, чтобы заменить его.", "아이콘을 여기로 끌어 바꾸세요."],
        ["Traço"] = ["Dash", "Trazo", "Tiret", "Strich", "Tratto", "ダッシュ", "短划线", "Штрих", "대시"]
    };

    static MainWindow()
    {
        var hindi = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Executar"] = "चलाएँ", ["Minimizado"] = "न्यूनतम", ["Maximizado"] = "अधिकतम",
            ["Ampliação e transição"] = "आवर्धन और संक्रमण", ["Backup e restauração"] = "बैकअप और पुनर्स्थापना",
            ["Duração da transição"] = "संक्रमण की अवधि", ["Duração ao ocultar o dock"] = "डॉक छिपाने की अवधि", ["Duração ao mostrar o dock"] = "डॉक दिखाने की अवधि", ["Atraso antes de ocultar"] = "छिपाने से पहले की देरी", ["Atraso antes de mostrar"] = "दिखाने से पहले की देरी", ["0 ms = instantâneo"] = "0 ms = तुरंत",
            ["Indicadores de aplicativos em execução"] = "चल रहे ऐप के संकेतक", ["Iniciar com os docks ocultos (restaurar pela bandeja)"] = "डॉक छिपाकर शुरू करें (ट्रे से वापस लाएँ)",
            ["Mostrar o botão de configurações no dock"] = "डॉक पर सेटिंग्स बटन दिखाएँ", ["Mostrar o botão + para adicionar itens"] = "आइटम जोड़ने के लिए + बटन दिखाएँ",
            ["Mostrar relógio no dock"] = "डॉक पर घड़ी दिखाएँ",
            ["Adicionar atalho"] = "शॉर्टकट जोड़ें", ["Duplicar separador"] = "विभाजक की प्रतिलिपि बनाएँ", ["Estilo do separador"] = "विभाजक की शैली",
        ["Não foi possível criar o atalho na área de trabalho."] = "डेस्कटॉप पर शॉर्टकट नहीं बनाया जा सका।", ["Não foi possível criar o atalho."] = "शॉर्टकट नहीं बनाया जा सका।", ["Este item não tem um arquivo ou aplicativo associado."] = "इस आइटम से कोई फ़ाइल या ऐप जुड़ा नहीं है।", ["Preto"] = "काला",
            ["Dock à esquerda"] = "बाईं ओर डॉक", ["Dock à direita"] = "दाईं ओर डॉक", ["Dock superior"] = "ऊपर डॉक", ["Dock inferior"] = "नीचे डॉक",
            ["arraste para reposicionar · clique com o botão direito para opções"] = "स्थान बदलने के लिए खींचें · विकल्पों के लिए दायाँ क्लिक करें",
            ["Ícones do Windows ou arquivo manual."] = "Windows आइकन या फ़ाइल चुनें।", ["Arraste um ícone aqui para trocar."] = "बदलने के लिए आइकन यहाँ खींचें।",
            ["Versão 1.1.0 · Dock portátil para Windows · Atalhos, separadores, temas e vários docks independentes. · As opções são aplicadas na hora."] = "संस्करण 1.1.0 · Windows के लिए पोर्टेबल डॉक · शॉर्टकट, विभाजक, थीम और कई स्वतंत्र डॉक · बदलाव तुरंत लागू होते हैं।"
        };
        foreach (var pair in hindi) HindiTranslations.TryAdd(pair.Key, pair.Value);

        var portugal = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Executar"] = "Executar", ["Minimizado"] = "Minimizado", ["Maximizado"] = "Maximizado",
            ["Muito Suave"] = "Muito suave", ["Suave"] = "Suave", ["Fina"] = "Fina", ["Média"] = "Média", ["Destacar ícone sob o cursor"] = "Realçar ícone sob o cursor", ["arraste para reposicionar · clique com o botão direito para opções"] = "arraste para reposicionar · clique com o botão direito para opções",
            ["Backups"] = "Cópias de segurança", ["Armazenamento das configurações"] = "Armazenamento das definições", ["Salva o perfil atual ao lado do executável para manter a instalação portátil."] = "Guarda o perfil atual junto ao executável para manter a aplicação portátil.",
            ["Configurações"] = "Definições", ["Configurações do"] = "Definições do", ["Efeito ao passar o mouse"] = "Efeito ao passar o rato", ["Efeitos UberIcon"] = "Efeitos UberIcon",
            ["Duração da transição"] = "Duração da transição", ["Duração ao ocultar o dock"] = "Duração ao ocultar o dock", ["Duração ao mostrar o dock"] = "Duração ao mostrar o dock", ["Atraso antes de ocultar"] = "Atraso antes de ocultar", ["Atraso antes de mostrar"] = "Atraso antes de mostrar", ["0 ms = instantâneo"] = "0 ms = instantâneo",
            ["Escala da ampliação"] = "Escala da ampliação", ["Espessura da barra (sem alterar o tamanho dos ícones)"] = "Espessura da barra (sem alterar o tamanho dos ícones)",
            ["Ícone em branco"] = "Ícone em branco", ["Indicadores de aplicativos em execução"] = "Indicadores de aplicações em execução",
            ["Mostrar relógio no dock"] = "Mostrar o relógio no dock",
            ["Escolha o que acontece ao clicar no X da janela de configurações."] = "Escolha o que acontece ao clicar no X da janela de definições.",
            ["Segure Ctrl + Shift e arraste qualquer parte do dock para movê-lo; solte perto de uma borda para encaixá-lo e mudar sua orientação."] = "Mantenha Ctrl + Shift premido e arraste qualquer zona do dock; solte junto a um rebordo para o encaixar e alterar a orientação.",
            ["Com o mouse sobre o dock, segure Ctrl e role para cima para aumentar os ícones e a barra, ou para baixo para diminuí-los."] = "Com o cursor sobre o dock, mantenha Ctrl premido e use a roda do rato para cima para aumentar os ícones e a barra ou para baixo para os reduzir.",
            ["Mostrar o botão + para adicionar itens"] = "Mostrar o botão + para adicionar itens", ["Mostrar o botão de configurações no dock"] = "Mostrar o botão de definições no dock",
            ["Não foi possível criar o atalho na área de trabalho."] = "Não foi possível criar o atalho no ambiente de trabalho.", ["Não foi possível criar o atalho."] = "Não foi possível criar o atalho.", ["Este item não tem um arquivo ou aplicativo associado."] = "Este item não tem um ficheiro ou aplicação associados.", ["Salto"] = "Salto", ["Separador"] = "Separador",
            ["Velocidade da transição"] = "Velocidade da transição", ["Tamanho do ícone ao passar o mouse"] = "Tamanho do ícone ao passar o rato", ["Tela e alinhamento"] = "Ecrã e alinhamento",
            ["Sublinhar legendas"] = "Sublinhar rótulos", ["Fundo nas legendas"] = "Fundo dos rótulos",
            ["Contorno do fundo nas legendas"] = "Contorno do fundo dos rótulos",
            ["Opacidade do contorno do fundo das legendas"] = "Opacidade do contorno do fundo dos rótulos", ["Opacidade do sublinhado das legendas"] = "Opacidade do sublinhado dos rótulos", ["Opacidade da sombra das legendas"] = "Opacidade da sombra dos rótulos",
            ["Ícones do Windows ou arquivo manual."] = "Ícones do Windows ou procurar um ficheiro.", ["Arraste um ícone aqui para trocar."] = "Arraste um ícone para aqui para o substituir."
        };
        foreach (var pair in portugal) PortugalPortugueseTranslations.TryAdd(pair.Key, pair.Value);
        CompleteTranslations();
    }

    public MainWindow() : this(false) { }

    public MainWindow(bool startHiddenFromWindows) : this(ResolveStartupPrimaryProfile(), true, null, null, startHiddenFromWindows) { }

    private MainWindow(string settingsName, bool primary, string? profileName, string? edge, bool startHiddenFromWindows = false)
    {
        settingsFile = System.IO.Path.Combine(AppContext.BaseDirectory, settingsName);
        isPrimary = primary;
        startedByWindowsStartup = startHiddenFromWindows;
        newProfileEdge = edge;
        settings = DockDefaults.Create(profileName ?? "Nocturne Dock", edge ?? "Superior", primary);
        InitializeComponent();
        settingsActionToolTip = CreateCenteredActionToolTip(SettingsButton);
        addActionToolTip = CreateCenteredActionToolTip(AddButton);
        Closed += (_, _) => HandleDockIdentityClosed();
        SettingsButton.Tag = new DockEntry { Name = "Configurações", DockletType = "__SettingsButton" };
        AddButton.Tag = new DockEntry { Name = "Adicionar", DockletType = "__AddButton" };
        SettingsButton.PreviewMouseLeftButtonDown += BeginEntryDrag;
        AddButton.PreviewMouseLeftButtonDown += BeginEntryDrag;
        DockRoot.RenderTransform = wheelResizeTransform;
        PreviewMouseLeftButtonDown += BeginShiftDockDrag;
        PreviewMouseMove += MoveEntryDrag;
        PreviewMouseLeftButtonUp += DockItems_MouseLeftButtonUp;
        LostMouseCapture += HandleLostMouseCapture;
        PreviewMouseRightButtonDown += (_, _) => { rightClickMenuPending = true; hoverAnimationTimer.Stop(); };
        PreviewMouseRightButtonUp += (_, _) => Dispatcher.BeginInvoke(new Action(() => { if (!contextMenuOpen) rightClickMenuPending = false; }), DispatcherPriority.Background);
        PreviewMouseWheel += HandleDockScaleWheel;
        DockScroll.PreviewMouseWheel += (_, e) => e.Handled = true;
        hideTimer.Tick += (_, _) => { hideTimer.Stop(); if (IsAutoHideActive && !contextMenuOpen && !settingsDialogOpen && dragEntry is null && !shiftDockDragPending && !externalFileDragActive && !Shell.IsMouseOver && !IsPointerNearRevealEdge()) HideDock(); };
        showTimer.Tick += (_, _) => { showTimer.Stop(); if (isHidden) ShowDock(); };
        saveTimer.Tick += (_, _) => { saveTimer.Stop(); SaveSettings(); };
        settingsRenderTimer.Tick += (_, _) => { settingsRenderTimer.Stop(); ApplyAppearance(); RenderItems(); };
        visibilityTransitionTimer.Tick += (_, _) => AdvanceVisibilityTransition();
        entryDragWatchdogTimer.Tick += (_, _) => CheckEntryDragWatchdog();
        hoverAnimationTimer.Tick += (_, _) => AdvanceHoverMagnification();
        externalDragMonitorTimer.Tick += (_, _) => MonitorExternalFileDrag();
        DockScroll.MouseMove += UpdateHoverMagnification;
        DockScroll.MouseLeave += ClearHoverMagnification;
        clockTimer.Tick += (_, _) => UpdateClockDocklets();
        backupScheduleTimer.Tick += (_, _) => RunScheduledBackupIfDue();
        revealTimer.Tick += (_, _) => CheckRevealPointer();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        try { if (File.Exists(settingsFile)) settings = JsonSerializer.Deserialize<DockSettings>(File.ReadAllText(settingsFile)) ?? new(); }
        catch { settings = new(); }
        var freeDockOrientationMigrated = false;
        var needsStartupSave = false;
        if (IsDockEdge(settings.Edge) && settings.FreeDockEdge != settings.Edge)
        {
            settings.FreeDockEdge = settings.Edge;
            freeDockOrientationMigrated = true;
        }
        else if (settings.Edge == "Livre" && !IsDockEdge(settings.FreeDockEdge))
        {
            var screen = WinForms.Screen.AllScreens.FirstOrDefault(item => item.DeviceName == settings.MonitorDeviceName)
                ?? WinForms.Screen.PrimaryScreen ?? WinForms.Screen.AllScreens[0];
            var dpi = VisualTreeHelper.GetDpi(this);
            var bounds = screen.WorkingArea;
            var area = new Rect(bounds.X / dpi.DpiScaleX, bounds.Y / dpi.DpiScaleY, bounds.Width / dpi.DpiScaleX, bounds.Height / dpi.DpiScaleY);
            var left = settings.Left >= 0 ? settings.Left : area.Left + area.Width / 2;
            var top = settings.Top >= 0 ? settings.Top : area.Top + area.Height / 2;
            settings.FreeDockEdge = new[]
            {
                (Edge: "Esquerda", Distance: Math.Abs(left - area.Left)),
                (Edge: "Direita", Distance: Math.Abs(area.Right - left)),
                (Edge: "Superior", Distance: Math.Abs(top - area.Top)),
                (Edge: "Inferior", Distance: Math.Abs(area.Bottom - top))
            }.MinBy(item => item.Distance).Edge;
            freeDockOrientationMigrated = true;
        }
        var labelFontSizeWasClamped = settings.LabelFontSize is < 8 or > 12;
        var dockThicknessWasClamped = settings.DockThickness is < 0 or > 5;
        var duplicateCaptionModesWereNormalized = settings.ShowLabels && settings.ShowShortcutNamePopups;
        var labelOpacitiesWereClamped = settings.LabelOpacity is < 0 or > 100
            || settings.LabelBackgroundOpacity is < 0 or > 100
            || settings.LabelBorderOpacity is < 0 or > 100
            || settings.LabelShadowOpacity is < 0 or > 100
            || settings.LabelUnderlineOpacity is < 0 or > 100;
        if (duplicateCaptionModesWereNormalized) settings.ShowShortcutNamePopups = false;
        settings.LabelFontSize = Math.Clamp(settings.LabelFontSize, 8, 12);
        settings.DockThickness = Math.Clamp(settings.DockThickness, 0, 5);
        settings.LabelBorderOpacity = Math.Clamp(settings.LabelBorderOpacity, 0, 100);
        settings.LabelShadowOpacity = Math.Clamp(settings.LabelShadowOpacity, 0, 100);
        settings.LabelOpacity = Math.Clamp(settings.LabelOpacity, 0, 100);
        settings.LabelBackgroundOpacity = Math.Clamp(settings.LabelBackgroundOpacity, 0, 100);
        settings.LabelUnderlineOpacity = Math.Clamp(settings.LabelUnderlineOpacity, 0, 100);
        if (freeDockOrientationMigrated || labelFontSizeWasClamped || dockThicknessWasClamped || labelOpacitiesWereClamped || duplicateCaptionModesWereNormalized) needsStartupSave = true;
        settings.Magnification = Math.Clamp(settings.Magnification, 1, 3);
        settings.MagnificationScale = Math.Clamp(settings.MagnificationScale, 2, 10);
        settings.MagnificationSpeed = Math.Clamp(settings.MagnificationSpeed, 1, 100);
        if (settings.VisibilityTransitionMilliseconds > 0 && settings.HideTransitionMilliseconds == 0 && settings.ShowTransitionMilliseconds == 0)
        {
            settings.HideTransitionMilliseconds = settings.VisibilityTransitionMilliseconds;
            settings.ShowTransitionMilliseconds = settings.VisibilityTransitionMilliseconds;
            settings.VisibilityTransitionMilliseconds = 0;
            needsStartupSave = true;
        }
        if (settings.Language == "Português do Brasil") settings.Language = "Português (Brasil)";
        var shortcutCacheChanged = false;
        foreach (var entry in settings.Entries.Where(item => !item.IsSeparator && item.DockletType.Length == 0))
        {
            var extension = System.IO.Path.GetExtension(entry.Path);
            if (!extension.Equals(".lnk", StringComparison.OrdinalIgnoreCase) && !extension.Equals(".url", StringComparison.OrdinalIgnoreCase)) continue;
            var existingBackup = ResolveShortcutBackup(entry.ShortcutBackupPath);
            if (!string.IsNullOrWhiteSpace(existingBackup) && File.Exists(existingBackup)) continue;
            var source = File.Exists(entry.Path) ? entry.Path : FindMatchingShortcut(entry.Name, extension);
            if (string.IsNullOrWhiteSpace(source)) continue;
            var backup = CacheShortcutFile(source);
            if (string.IsNullOrWhiteSpace(backup)) continue;
            entry.ShortcutBackupPath = backup;
            shortcutCacheChanged = true;
        }
        if (shortcutCacheChanged) needsStartupSave = true;
        if (settings.ConfigurationVersion < 2)
        {
            settings.Theme = "Preto"; settings.IconSize = Math.Min(settings.IconSize, 34); settings.Opacity = Math.Min(settings.Opacity, .80); settings.ConfigurationVersion = 2;
        }
        if (settings.ConfigurationVersion < 3)
        {
            settings.ConfigurationVersion = 3;
            needsStartupSave = true;
        }
        if (settings.ConfigurationVersion < 4)
        {
            settings.ItemSpacing = 0;
            settings.ConfigurationVersion = 4;
            needsStartupSave = true;
        }
        if (settings.ConfigurationVersion < 5)
        {
            settings.ConfigurationVersion = 5;
            needsStartupSave = true;
        }
        if (settings.ConfigurationVersion < 6)
        {
            settings.IconSize = Math.Min(settings.IconSize, 28);
            settings.ConfigurationVersion = 6;
            needsStartupSave = true;
        }
        if (settings.ConfigurationVersion < 7)
        {
            // Earlier versions inserted this shortcut automatically; users can now add it explicitly.
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            settings.Entries.RemoveAll(item => !item.IsSeparator && item.DockletType.Length == 0
                && item.Name.Equals("Área de trabalho", StringComparison.OrdinalIgnoreCase)
                && item.Path.Equals(desktop, StringComparison.OrdinalIgnoreCase));
            settings.ConfigurationVersion = 7;
            needsStartupSave = true;
        }
        var normalizedTheme = settings.Theme switch
        {
            "Safira" or "Floresta" or "Ametista" or "Âmbar" or "Rubi" or "Quartzo Rosa" or "Citrino" => settings.Theme,
            "Meia-Noite" => "Safira",
            // Replace legacy theme names with the five current accent presets.
            "Preto" or "Midnight" => "Safira",
            _ => "Safira"
        };
        if (settings.Theme != normalizedTheme || settings.ConfigurationVersion < 8)
        {
            settings.Theme = normalizedTheme;
            settings.ConfigurationVersion = 8;
            needsStartupSave = true;
        }
        if (settings.ConfigurationVersion < 9)
        {
            settings.ConfigurationVersion = 9;
            needsStartupSave = true;
        }
        if (settings.ConfigurationVersion < 10)
        {
            // The old slider stored a -15 offset against a 5 px base margin.
            // Convert it to the new direct spacing value while preserving the
            // value previously shown to the user.
            settings.VerticalCompensation = Math.Clamp(settings.VerticalCompensation + 10, -5, 95);
            settings.ConfigurationVersion = 10;
            needsStartupSave = true;
        }
        if (settings.ConfigurationVersion < 11)
        {
            // Recycle Bin used to be added as an ordinary item. Preserve its
            // visibility when migrating, then manage it as a unique docklet.
            settings.ShowRecycleBin = settings.Entries.Any(entry => entry.DockletType == "Lixeira");
            settings.ConfigurationVersion = 11;
            needsStartupSave = true;
        }
        if (settings.ConfigurationVersion < 12)
        {
            settings.ConfigurationVersion = 12;
            needsStartupSave = true;
        }
        if (settings.ConfigurationVersion < 13)
        {
            settings.ConfigurationVersion = 13;
            needsStartupSave = true;
        }
        if (settings.ConfigurationVersion < 14)
        {
            // Before the dedicated underline control existed, this opacity
            // value also drove the underline. Preserve its visible strength
            // for existing profiles while giving outline and underline
            // independent controls from now on.
            settings.LabelUnderlineOpacity = settings.LabelBorderOpacity;
            settings.ConfigurationVersion = 14;
            needsStartupSave = true;
        }
        if (settings.ConfigurationVersion < 15)
        {
            // Older profiles stored the theme's original Sapphire blue as
            // the default border color. Treat that value as theme-linked;
            // preserve any other color as a deliberate manual choice.
            var originalDefaultBorderColor = Color.FromRgb(91, 166, 255);
            settings.LabelBorderColorCustom = ParseLabelColor(settings.LabelBorderColor, originalDefaultBorderColor) != originalDefaultBorderColor;
            settings.ConfigurationVersion = 15;
            needsStartupSave = true;
        }
        if (settings.ConfigurationVersion < 16)
        {
            // Legacy black was the default shadow color. Let the default
            // shadow use the theme accent so the enabled effect is visible;
            // keep any manually chosen color intact.
            settings.LabelShadowColorCustom = ParseLabelColor(settings.LabelShadowColor, Colors.Black) != Colors.Black;
            settings.ConfigurationVersion = 16;
            needsStartupSave = true;
        }
        if (settings.ConfigurationVersion < 17)
        {
            // Existing non-default caption colors were chosen manually;
            // the original pale blue-gray default now follows the theme.
            var originalDefaultLabelColor = Color.FromRgb(182, 202, 206);
            settings.LabelColorCustom = ParseLabelColor(settings.LabelColor, originalDefaultLabelColor) != originalDefaultLabelColor;
            settings.ConfigurationVersion = 17;
            needsStartupSave = true;
        }
        if (settings.ConfigurationVersion < 18)
        {
            // Older profiles sometimes stored the current theme accent as a
            // literal default caption color. Treat that value as theme-linked
            // so text follows future theme changes, preserving other custom colors.
            var originalDefaultLabelColor = Color.FromRgb(182, 202, 206);
            var storedLabelColor = ParseLabelColor(settings.LabelColor, originalDefaultLabelColor);
            settings.LabelColorCustom = storedLabelColor != originalDefaultLabelColor
                && storedLabelColor != GetPalette().Accent;
            settings.ConfigurationVersion = 18;
            needsStartupSave = true;
        }        if (settings.ConfigurationVersion < 19)
        {
            // A profile may have changed themes before this migration while
            // still storing the previous theme accent as its text color.
            // Recognize every built-in accent as a theme-linked default.
            var originalDefaultLabelColor = Color.FromRgb(182, 202, 206);
            var storedLabelColor = ParseLabelColor(settings.LabelColor, originalDefaultLabelColor);
            var themeAccentColors = new[]
            {
                Color.FromRgb(91, 166, 255), Color.FromRgb(80, 210, 135),
                Color.FromRgb(185, 130, 255), Color.FromRgb(255, 194, 70),
                Color.FromRgb(245, 85, 105), Color.FromRgb(255, 112, 183),
                Color.FromRgb(255, 140, 61)
            };
            settings.LabelColorCustom = storedLabelColor != originalDefaultLabelColor
                && !themeAccentColors.Contains(storedLabelColor);
            settings.ConfigurationVersion = 19;
            needsStartupSave = true;
        }
        if (settings.ConfigurationVersion < 20)
        {
            // Missing values deserialize to 100%, preserving existing caption
            // appearance while making the new overall opacity backup-safe.
            settings.LabelOpacity = Math.Clamp(settings.LabelOpacity, 0, 100);
            settings.ConfigurationVersion = 20;
            needsStartupSave = true;
        }
        if (NormalizeSystemDockletEntries()) needsStartupSave = true;
        if (needsStartupSave) SaveSettings();
        if (!File.Exists(settingsFile) && newProfileEdge is not null) settings.Edge = newProfileEdge;
        RefreshDockIdentity();
        Topmost = settings.AlwaysOnTop;
        ApplyAppearance();
        if (isPrimary) ApplyStartupSetting();
        RenderItems();
        UpdateLayout();
        ApplyDockPosition(GetWorkArea(), IsDockVerticallyArranged, Math.Clamp(settings.DockThickness, 0, 5));
        clockTimer.Start();
        if (isPrimary) SetupTrayIcon();
        var shouldStartHidden = isPrimary && startedByWindowsStartup && settings.StartHidden && (settings.ShowTrayIcon || !settings.ExitOnClose);
        initialRevealPending = false;
        if (shouldStartHidden)
        {
            Opacity = 0;
            Hide();
        }
        else if (!isHidden)
        {
            Opacity = 1;
        }
        if (isPrimary)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!IsLoaded) return;
                LoadOtherDocks();
                ReconcileDockIdentities();
                backupScheduleTimer.Start();
                Dispatcher.BeginInvoke(new Action(RunScheduledBackupIfDue), DispatcherPriority.Background);
            }), DispatcherPriority.Loaded);
        }
        else
        {
            ReconcileDockIdentities();
        }
        if (IsAutoHideActive)
        {
            revealTimer.Start();
            Dispatcher.BeginInvoke(() => { if (!Shell.IsMouseOver && !IsPointerNearRevealEdge()) HideDock(); }, DispatcherPriority.Background);
        }
    }

    private void LoadOtherDocks()
    {
        try
        {
            if (!File.Exists(manifestFile)) return;
            var profiles = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(manifestFile)) ?? new();
            foreach (var name in profiles.Where(n => !string.IsNullOrWhiteSpace(n) && IsDockProfileBackupFile(n)
                && string.Equals(n, System.IO.Path.GetFileName(n), StringComparison.Ordinal)
                && !n.Equals(System.IO.Path.GetFileName(settingsFile), StringComparison.OrdinalIgnoreCase)).Distinct(StringComparer.OrdinalIgnoreCase))
                if (File.Exists(System.IO.Path.Combine(AppContext.BaseDirectory, name))) new MainWindow(name, false, null, null).Show();
        }
        catch { }
    }

    private void SaveDockManifest(string profileFile)
    {
        try
        {
            var names = File.Exists(manifestFile) ? JsonSerializer.Deserialize<List<string>>(File.ReadAllText(manifestFile)) ?? new() : new();
            if (names.Contains(profileFile, StringComparer.OrdinalIgnoreCase)) return;
            names.Add(profileFile);
            File.WriteAllText(manifestFile, JsonSerializer.Serialize(names, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex) { ShowDockMessage("Não foi possível registrar este dock.\n" + ex.Message, "Nocturne Dock", image: MessageBoxImage.Error); }
    }

    private void SaveSettings()
    {
        if (backupRestoreInProgress) return;
        RefreshDockIdentity();
        if (settings.SaveConfiguration)
        {
            try { File.WriteAllText(settingsFile, JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true })); }
            catch (Exception ex) { ShowDockMessage("Não consegui salvar o arquivo NocturneDock.json ao lado do programa.\n" + ex.Message, "Nocturne Dock", image: MessageBoxImage.Error); }
        }
        PruneShortcutCache();
    }

    private void PruneShortcutCache()
    {
        var cacheDirectory = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppContext.BaseDirectory, "Shortcuts"))
            .TrimEnd(System.IO.Path.DirectorySeparatorChar, System.IO.Path.AltDirectorySeparatorChar);
        if (!Directory.Exists(cacheDirectory)) return;

        try
        {
            var referencedFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            void KeepReference(string shortcutBackupPath)
            {
                if (string.IsNullOrWhiteSpace(shortcutBackupPath)) return;
                var resolved = ResolveShortcutBackup(shortcutBackupPath);
                if (string.IsNullOrWhiteSpace(resolved)) return;
                var fullPath = System.IO.Path.GetFullPath(resolved);
                if (string.Equals(System.IO.Path.GetDirectoryName(fullPath), cacheDirectory, StringComparison.OrdinalIgnoreCase))
                    referencedFiles.Add(fullPath);
            }

            // Include all live docks first, so unsaved settings and secondary
            // docks being opened cannot lose a shortcut they still use.
            foreach (var dock in Application.Current.Windows.OfType<MainWindow>())
                foreach (var entry in dock.settings.Entries)
                    KeepReference(entry.ShortcutBackupPath);

            // Also preserve shortcuts referenced by profiles that are currently
            // closed. If any profile cannot be read, skip cleanup rather than
            // risk deleting a cache file whose reference is unknown.
            foreach (var profilePath in Directory.EnumerateFiles(AppContext.BaseDirectory, "NocturneDock*.json", SearchOption.TopDirectoryOnly))
            {
                if (System.IO.Path.GetFileName(profilePath).Equals("NocturneDocks.json", StringComparison.OrdinalIgnoreCase)) continue;
                DockSettings? profile;
                try { profile = JsonSerializer.Deserialize<DockSettings>(File.ReadAllText(profilePath)); }
                catch { return; }
                if (profile is null) return;
                foreach (var entry in profile.Entries)
                    KeepReference(entry.ShortcutBackupPath);
            }

            lock (BackupLock)
            {
                foreach (var path in Directory.EnumerateFiles(cacheDirectory, "*", SearchOption.TopDirectoryOnly))
                {
                    var extension = System.IO.Path.GetExtension(path);
                    if (!extension.Equals(".lnk", StringComparison.OrdinalIgnoreCase)
                        && !extension.Equals(".url", StringComparison.OrdinalIgnoreCase)) continue;
                    if (!Guid.TryParseExact(System.IO.Path.GetFileNameWithoutExtension(path), "N", out _)) continue;
                    if (referencedFiles.Contains(System.IO.Path.GetFullPath(path))) continue;
                    try { File.Delete(path); } catch { }
                }
            }
        }
        catch { }
    }

    private string BackupDirectory
    {
        get
        {
            var appDirectory = AppContext.BaseDirectory;
            var canonicalPath = System.IO.Path.Combine(appDirectory, "Backups");
            var directories = Directory.EnumerateDirectories(appDirectory).ToArray();
            var canonicalDirectory = directories.FirstOrDefault(path =>
                string.Equals(System.IO.Path.GetFileName(path), "Backups", StringComparison.Ordinal));
            if (canonicalDirectory is not null) return canonicalPath;

            var legacyDirectory = directories.FirstOrDefault(path =>
                string.Equals(System.IO.Path.GetFileName(path), "backups", StringComparison.Ordinal));
            if (legacyDirectory is null) return canonicalPath;

            // Windows treats a case-only rename as the same path. Rename through a
            // temporary sibling so existing ZIPs are retained and the casing changes.
            var temporaryPath = System.IO.Path.Combine(appDirectory, $".Backups-rename-{Guid.NewGuid():N}");
            try
            {
                Directory.Move(legacyDirectory, temporaryPath);
                Directory.Move(temporaryPath, canonicalPath);
                return canonicalPath;
            }
            catch
            {
                // If the volume prevents migration, continue using the existing folder
                // instead of making the user's backups appear unavailable.
                if (Directory.Exists(temporaryPath))
                {
                    try { Directory.Move(temporaryPath, legacyDirectory); } catch { }
                }
                return legacyDirectory;
            }
        }
    }

    private IEnumerable<string> GetBackupFiles(bool allDocks)
    {
        var files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var defaultsPath = System.IO.Path.Combine(AppContext.BaseDirectory, DockDefaults.FileName);
        DockSettings? persistedDefaults = null;
        if (File.Exists(defaultsPath))
        {
            try { persistedDefaults = JsonSerializer.Deserialize<DockSettings>(File.ReadAllText(defaultsPath)); }
            catch { }
        }
        if (!DockDefaults.IsValid(persistedDefaults))
        {
            var defaults = DockDefaults.Load();
            File.WriteAllText(defaultsPath, JsonSerializer.Serialize(defaults, new JsonSerializerOptions { WriteIndented = true }), new UTF8Encoding(false));
        }
        files.Add(defaultsPath);
        if (allDocks)
        {
            foreach (var path in Directory.EnumerateFiles(AppContext.BaseDirectory, "NocturneDock*.json", SearchOption.TopDirectoryOnly)) files.Add(path);
            if (File.Exists(manifestFile)) files.Add(manifestFile);
        }
        else if (File.Exists(settingsFile)) files.Add(settingsFile);

        var shortcutDirectory = System.IO.Path.Combine(AppContext.BaseDirectory, "Shortcuts");
        if (allDocks && Directory.Exists(shortcutDirectory))
            foreach (var path in Directory.EnumerateFiles(shortcutDirectory, "*", SearchOption.AllDirectories)
                .Where(path => new[] { ".lnk", ".url" }.Contains(System.IO.Path.GetExtension(path), StringComparer.OrdinalIgnoreCase))) files.Add(path);
        else
            foreach (var entry in settings.Entries)
            {
                var cachedShortcut = ResolveShortcutBackup(entry.ShortcutBackupPath);
                if (!string.IsNullOrWhiteSpace(cachedShortcut) && File.Exists(cachedShortcut)) files.Add(cachedShortcut);
            }
        return files;
    }

    private static bool IsDockProfileBackupFile(string path)
    {
        var filename = System.IO.Path.GetFileName(path);
        return filename.StartsWith("NocturneDock", StringComparison.OrdinalIgnoreCase)
            && filename.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
            && !filename.Equals("NocturneDocks.json", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsSafeBackupRelativePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || System.IO.Path.IsPathRooted(path)) return false;
        var normalized = path.Replace('\\', '/');
        return !normalized.Contains(':')
            && normalized.Split('/').All(part => part.Length > 0 && part is not "." and not "..");
    }

    private static string GetBackupEntryHash(ZipArchiveEntry entry)
    {
        using var input = entry.Open();
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(input));
    }

    private static bool TryGetBackupIconAssetPath(string archivePath, out string relativePath)
    {
        relativePath = "";
        var normalized = archivePath.Replace('\\', '/');
        const string prefix = "IconAssets/";
        if (!normalized.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return false;
        var filename = normalized[prefix.Length..];
        if (filename.Length != 68 || !filename.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) return false;
        if (!filename[..64].All(Uri.IsHexDigit)) return false;
        relativePath = System.IO.Path.Combine("IconAssets", filename);
        return true;
    }

    private static byte[] EncodeBackupIcon(DockEntry entry, string iconPath)
    {
        var extension = System.IO.Path.GetExtension(iconPath);
        var bitmap = new[] { ".png", ".jpg", ".jpeg", ".bmp", ".ico" }.Contains(extension, StringComparer.OrdinalIgnoreCase)
            ? GetImage(iconPath)
            : GetAppIcon(iconPath, entry.IconIndex);
        if (bitmap is null)
            throw new InvalidDataException("Não foi possível incluir o ícone personalizado no backup.\n" + entry.Name);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var buffer = new MemoryStream();
        encoder.Save(buffer);
        return buffer.ToArray();
    }

    private static void AddBackupProfile(ZipArchive archive, string profileName, DockSettings sourceSettings)
    {
        // Snapshot the complete persisted model so unsaved UI state is included
        // without changing the live profile or its external icon paths.
        var backupSettings = JsonSerializer.Deserialize<DockSettings>(JsonSerializer.Serialize(sourceSettings))
            ?? throw new InvalidDataException("Não foi possível preparar o perfil para o backup.\n" + profileName);

        foreach (var entry in backupSettings.Entries)
        {
            AddBackupShortcut(archive, entry);
            if (string.IsNullOrWhiteSpace(entry.IconPath)) continue;
            var sourceIcon = System.IO.Path.IsPathRooted(entry.IconPath)
                ? entry.IconPath
                : System.IO.Path.GetFullPath(System.IO.Path.Combine(AppContext.BaseDirectory, entry.IconPath));
            if (!File.Exists(sourceIcon))
                throw new InvalidDataException("Não foi possível incluir o ícone personalizado no backup.\n" + entry.Name);

            var iconBytes = EncodeBackupIcon(entry, sourceIcon);
            var assetName = "IconAssets/" + Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(iconBytes)).ToLowerInvariant() + ".png";
            if (archive.GetEntry(assetName) is null)
            {
                var asset = archive.CreateEntry(assetName, CompressionLevel.Optimal);
                using var output = asset.Open();
                output.Write(iconBytes);
            }
            entry.IconPath = assetName;
            entry.IconIndex = 0;
        }

        var profileEntry = archive.CreateEntry(profileName, CompressionLevel.Optimal);
        using var writer = new StreamWriter(profileEntry.Open(), new UTF8Encoding(false));
        writer.Write(JsonSerializer.Serialize(backupSettings, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static string RewriteBackupIconPaths(string json, string? assetValidationRoot = null)
    {
        var root = System.Text.Json.Nodes.JsonNode.Parse(json);
        if (root is not System.Text.Json.Nodes.JsonObject profile
            || profile["Entries"] is not System.Text.Json.Nodes.JsonArray entries) return json;
        foreach (var entry in entries.OfType<System.Text.Json.Nodes.JsonObject>())
        {
            if (entry["IconPath"] is not System.Text.Json.Nodes.JsonValue value
                || !value.TryGetValue<string>(out var iconPath)
                || !TryGetBackupIconAssetPath(iconPath, out var relativePath)) continue;

            var absolutePath = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppContext.BaseDirectory, relativePath));
            var validationPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(assetValidationRoot ?? AppContext.BaseDirectory, relativePath));
            if (!File.Exists(validationPath))
                throw new InvalidDataException("O backup referencia um ícone que não está presente.\n" + iconPath);
            entry["IconPath"] = absolutePath;
        }
        RewriteBackupShortcutPaths(profile, assetValidationRoot);
        return root.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
    }

    private string CreateBackupArchive(bool allDocks, string archivePath)
    {
        lock (BackupLock)
        {
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(archivePath)!);
            var temporary = archivePath + ".tmp-" + Guid.NewGuid().ToString("N");
            try
            {
            var root = System.IO.Path.GetFullPath(AppContext.BaseDirectory);
            var liveDocks = Application.Current.Windows.OfType<MainWindow>()
                .Where(dock => allDocks || ReferenceEquals(dock, this))
                .ToList();
            var backupFiles = GetBackupFiles(allDocks).ToList();
            var profilePaths = backupFiles.Where(IsDockProfileBackupFile)
                .Concat(liveDocks.Select(dock => dock.settingsFile))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            var primaryProfileFile = liveDocks.FirstOrDefault(dock => dock.isPrimary) is { } primaryDock
                ? System.IO.Path.GetFileName(primaryDock.settingsFile) : "";
            var includedProfiles = new List<string>();
            if (profilePaths.Count == 0) throw new InvalidDataException("Não há perfis do Nocturne Dock para incluir no backup.");
            using (var archive = ZipFile.Open(temporary, ZipArchiveMode.Create))
                foreach (var path in backupFiles)
                {
                    if (IsDockProfileBackupFile(path) || string.Equals(System.IO.Path.GetFullPath(path), manifestFile, StringComparison.OrdinalIgnoreCase)) continue;
                    var fullPath = System.IO.Path.GetFullPath(path);
                    var relativePath = System.IO.Path.GetRelativePath(root, fullPath);
                    if (!IsSafeBackupRelativePath(relativePath) || !File.Exists(fullPath)) continue;
                    archive.CreateEntryFromFile(fullPath, relativePath.Replace('\\', '/'), CompressionLevel.Optimal);
                }
            using (var archive = ZipFile.Open(temporary, ZipArchiveMode.Update))
                foreach (var profilePath in profilePaths)
                {
                    var fullPath = System.IO.Path.GetFullPath(profilePath);
                    if (!IsSafeBackupRelativePath(System.IO.Path.GetRelativePath(root, fullPath))) continue;
                    var profileName = System.IO.Path.GetFileName(fullPath);
                    var liveDock = liveDocks.FirstOrDefault(dock => string.Equals(
                        System.IO.Path.GetFullPath(dock.settingsFile), fullPath, StringComparison.OrdinalIgnoreCase));
                    DockSettings? profile = liveDock?.settings;
                    if (profile is null && File.Exists(fullPath))
                    {
                        try { profile = JsonSerializer.Deserialize<DockSettings>(File.ReadAllText(fullPath)); }
                        catch (Exception ex) { throw new InvalidDataException("Não foi possível ler o perfil para o backup.\n" + profileName, ex); }
                    }
                    if (profile is null) continue;
                    AddBackupProfile(archive, profileName, profile);
                    includedProfiles.Add(profileName);
                    if (profile.IsPrimaryDock == true && primaryProfileFile.Length == 0) primaryProfileFile = profileName;
                }
            using (var archive = ZipFile.Open(temporary, ZipArchiveMode.Update))
            {
                if (allDocks) AddBackupDockRegistry(archive, includedProfiles, liveDocks.Select(dock => System.IO.Path.GetFileName(dock.settingsFile)), primaryProfileFile);
                var manifest = new BackupArchiveManifest
                {
                    FormatVersion = 3,
                    PrimaryProfileFile = primaryProfileFile,
                    DefaultSettingsFile = archive.GetEntry(DockDefaults.FileName) is null ? "" : DockDefaults.FileName,
                    Scope = allDocks ? "AllDocks" : "CurrentDock",
                    ProfileFiles = archive.Entries
                        .Where(entry => IsDockProfileBackupFile(entry.FullName))
                        .Select(entry => System.IO.Path.GetFileName(entry.FullName))
                        .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                        .ToList()
                };
                foreach (var entry in archive.Entries)
                    manifest.Sha256[entry.FullName.Replace('\\', '/')] = GetBackupEntryHash(entry);

                var metadata = archive.CreateEntry("BackupManifest.json", CompressionLevel.Optimal);
                using var writer = new StreamWriter(metadata.Open(), new UTF8Encoding(false));
                writer.Write(JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true }));
            }
            File.Move(temporary, archivePath, true);
            return archivePath;
            }
            finally { try { if (File.Exists(temporary)) File.Delete(temporary); } catch { } }
        }
    }

    private void SaveDockConfigsForBackup(bool allDocks)
    {
        foreach (Window window in Application.Current.Windows)
            if (window is MainWindow dock && (allDocks || ReferenceEquals(dock, this))) dock.SaveSettings();
        if (allDocks) SaveSettings();
    }

    private void ExportBackup(bool allDocks)
    {
        SaveDockConfigsForBackup(allDocks);
        Directory.CreateDirectory(BackupDirectory);
        var name = allDocks ? "NocturneDock-all-docks" : $"NocturneDock-{System.IO.Path.GetFileNameWithoutExtension(settingsFile)}";
        var dialog = new SaveFileDialog
        {
            Title = Translate("Salvar backup do Nocturne Dock"),
            Filter = Translate("Backup Nocturne Dock|*.zip"),
            FileName = $"{name}-{DateTime.Now:yyyyMMdd-HHmm}.zip",
            InitialDirectory = BackupDirectory,
            DefaultExt = ".zip",
            AddExtension = true,
            OverwritePrompt = false,
            RestoreDirectory = true
        };
        if (dialog.ShowDialog(this) == true)
        {
            if (File.Exists(dialog.FileName))
            {
                var selectedPath = dialog.FileName;
                ShowDockMessage(Translate("Este arquivo já existe. Deseja substituí-lo?"), "Salvar backup do Nocturne Dock", MessageBoxButton.YesNo, MessageBoxImage.Question, modal: false,
                    onCompleted: answer => { if (answer == MessageBoxResult.Yes) CreateAndNotifyBackup(allDocks, selectedPath); });
                return;
            }
            CreateAndNotifyBackup(allDocks, dialog.FileName);
        }
    }

    private void CreateAndNotifyBackup(bool allDocks, string path)
    {
        try { CreateBackupArchive(allDocks, path); ShowDockMessage("Backup criado.", "Nocturne Dock", image: MessageBoxImage.Information, modal: false); }
        catch (Exception ex) { ShowDockMessage("Não foi possível criar o backup.\n" + ex.Message, "Nocturne Dock", image: MessageBoxImage.Error); }
    }

    private void RunScheduledBackupIfDue()
    {
        if (backupRestoreInProgress || !isPrimary || !settings.AutomaticBackupsEnabled || !TimeSpan.TryParseExact(settings.AutomaticBackupTime, @"hh\:mm", System.Globalization.CultureInfo.InvariantCulture, out var backupTime)) return;
        var now = DateTime.Now;
        if (now.TimeOfDay < backupTime) return;
        var period = settings.AutomaticBackupFrequency == "Mensalmente" ? now.ToString("yyyy-MM") : now.ToString("yyyy-MM-dd");
        if (settings.LastAutomaticBackupPeriod == period) return;
        var allDocks = settings.AutomaticBackupScope != "Dock atual";
        SaveDockConfigsForBackup(allDocks);
        settings.LastAutomaticBackupPeriod = period;
        SaveSettings();
        try
        {
            Directory.CreateDirectory(BackupDirectory);
            var archivePath = System.IO.Path.Combine(BackupDirectory, $"NocturneDock-backup-{now:yyyyMMdd-HHmmss}.zip");
            CreateBackupArchive(allDocks, archivePath);
            var retention = Math.Clamp(settings.BackupRetentionCount, 1, 50);
            foreach (var oldBackup in Directory.EnumerateFiles(BackupDirectory, "NocturneDock-backup-*.zip")
                .OrderByDescending(File.GetLastWriteTimeUtc).Skip(retention))
                try { File.Delete(oldBackup); } catch { }
        }
        catch (Exception ex) { ShowDockMessage("Não foi possível criar o backup automático.\n" + ex.Message, "Nocturne Dock", image: MessageBoxImage.Error); }
    }

    private void RestoreBackup()
    {
        Directory.CreateDirectory(BackupDirectory);
        var dialog = new OpenFileDialog
        {
            Title = Translate("Selecionar backup do Nocturne Dock"),
            Filter = Translate("Backup Nocturne Dock|*.zip"),
            InitialDirectory = BackupDirectory
        };
        if (dialog.ShowDialog(this) != true) return;
        backupRestoreInProgress = true;
        try
        {
            RestoreBackupArchive(dialog.FileName);
            var restoredMessage = Translate("Backup restaurado.") + "\n"
                + Translate("O Nocturne Dock vai reiniciar") + "\n"
                + Translate("para carregar os Docks e as preferências.");
            ShowDockMessage(restoredMessage, "Nocturne Dock", image: MessageBoxImage.Information, modal: false,
                onCompleted: result => { if (result == MessageBoxResult.OK) RestartAfterBackupRestore(); });
        }
        catch (Exception ex) { backupRestoreInProgress = false; ShowDockMessage("Não foi possível restaurar este backup.\n" + ex.Message, "Nocturne Dock", image: MessageBoxImage.Error); }
    }

    private void RestartAfterBackupRestore()
    {
        var executable = Environment.ProcessPath!;
        var restartScript = "Wait-Process -Id " + Environment.ProcessId.ToString(CultureInfo.InvariantCulture)
            + " -ErrorAction SilentlyContinue; Start-Process -FilePath '" + executable.Replace("'", "''")
            + "' -WorkingDirectory '" + AppContext.BaseDirectory.Replace("'", "''") + "'";
        var restart = new ProcessStartInfo("powershell.exe") { UseShellExecute = false, CreateNoWindow = true };
        foreach (var argument in new[] { "-NoProfile", "-NonInteractive", "-WindowStyle", "Hidden", "-EncodedCommand", Convert.ToBase64String(Encoding.Unicode.GetBytes(restartScript)) })
            restart.ArgumentList.Add(argument);
        Process.Start(restart);
        explicitApplicationExitRequested = true;
        Application.Current.Shutdown();
    }

    private static (string RelativePath, string StagedPath, int Order) StageBackupEntry(ZipArchiveEntry entry, string relativePath, int order, string stagingRoot)
    {
        if (!IsSafeBackupRelativePath(relativePath)) throw new InvalidDataException("O backup contém um caminho inválido.");
        var stagedPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(stagingRoot, relativePath.Replace('/', System.IO.Path.DirectorySeparatorChar)));
        var root = System.IO.Path.GetFullPath(stagingRoot) + System.IO.Path.DirectorySeparatorChar;
        if (!stagedPath.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("O caminho do backup está fora da área de restauração.");
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(stagedPath)!);
        using var input = entry.Open(); using var output = File.Create(stagedPath); input.CopyTo(output);
        return (relativePath, stagedPath, order);
    }

    private static void CommitRestoredFiles(List<(string RelativePath, string StagedPath, int Order)> stagedFiles, string stagingRoot)
    {
        var applicationRoot = System.IO.Path.GetFullPath(AppContext.BaseDirectory).TrimEnd(System.IO.Path.DirectorySeparatorChar) + System.IO.Path.DirectorySeparatorChar;
        var rollbackRoot = System.IO.Path.Combine(stagingRoot, "Rollback");
        var committed = new List<(string Destination, string? RollbackPath)>();
        try
        {
            foreach (var file in stagedFiles.OrderBy(file => file.Order).ThenBy(file => file.RelativePath, StringComparer.OrdinalIgnoreCase))
            {
                var destination = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppContext.BaseDirectory, file.RelativePath.Replace('/', System.IO.Path.DirectorySeparatorChar)));
                if (!destination.StartsWith(applicationRoot, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("O caminho do backup está fora da pasta do aplicativo.");
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(destination)!);
                string? rollbackPath = null;
                if (File.Exists(destination))
                {
                    rollbackPath = System.IO.Path.Combine(rollbackRoot, file.RelativePath.Replace('/', System.IO.Path.DirectorySeparatorChar));
                    Directory.CreateDirectory(System.IO.Path.GetDirectoryName(rollbackPath)!);
                    File.Copy(destination, rollbackPath, true);
                }
                var destinationTemp = destination + ".restore-" + Guid.NewGuid().ToString("N");
                try
                {
                    File.Copy(file.StagedPath, destinationTemp, true);
                    File.Move(destinationTemp, destination, true);
                }
                finally { try { if (File.Exists(destinationTemp)) File.Delete(destinationTemp); } catch { } }
                committed.Add((destination, rollbackPath));
            }
        }
        catch
        {
            foreach (var (destination, rollbackPath) in committed.AsEnumerable().Reverse())
            {
                try
                {
                    if (rollbackPath is not null && File.Exists(rollbackPath)) File.Copy(rollbackPath, destination, true);
                    else if (File.Exists(destination)) File.Delete(destination);
                }
                catch { }
            }
            throw;
        }
    }

    private void RestoreDefaultSettings()
    {
        var answer = ShowDockMessage(Translate("Restaurar o novo padrão do Nocturne Dock?") + "\n"
            + Translate("Os atalhos e separadores deste dock serão removidos;") + "\n"
            + Translate("O relógio do sistema permanecerá."), "Restaurar configurações originais", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;
        var reset = DockDefaults.Create(settings.ProfileName, "Superior", isPrimary);
        settings = reset;
        ApplyAppearance(); RenderItems(); ApplyStartupSetting(); SetupTrayIcon(); SaveSettings();
        settingsWindow?.Close();
        Dispatcher.BeginInvoke(new Action(() => OpenSettings()), DispatcherPriority.Background);
    }

    private void SetupTrayIcon()
    {
        if (!isPrimary || !settings.ShowTrayIcon) { if (trayPopup is not null) CloseTrayPopup(trayPopup); trayIcon?.Dispose(); trayIcon = null; return; }
        if (trayIcon is null)
        {
            var ico = System.IO.Path.Combine(AppContext.BaseDirectory, "NocturneDock.ico");
            trayIcon = new WinForms.NotifyIcon { Text = "Nocturne Dock", Icon = File.Exists(ico) ? new System.Drawing.Icon(ico) : System.Drawing.SystemIcons.Application, Visible = true };
            trayIcon.MouseUp += (_, e) => { if (e.Button == WinForms.MouseButtons.Right) Dispatcher.BeginInvoke(ShowTrayPopup); };
            trayIcon.DoubleClick += (_, _) => Dispatcher.Invoke(RestoreDocksFromTray);
        }
        trayIcon.Visible = true;
    }

    private void RestoreDocksFromTray()
    {
        foreach (var dock in Application.Current.Windows.OfType<MainWindow>())
        {
            if (dock.Visibility != Visibility.Visible) dock.Show();
            if (dock.isHidden) dock.ShowDock();
        }
        Activate();
    }

    private static void ExitApplication()
    {
        explicitApplicationExitRequested = true;
        Application.Current.Shutdown();
    }

    private void ExitDockFromMenu()
    {
        // Closing the only primary Dock normally means "minimize to tray",
        // so route its explicit exit command around the ordinary close policy.
        // With several docks, keep the per-dock command scoped to this window;
        // the separate "Sair de todos os docks" command exits the whole app.
        if (Application.Current.Windows.OfType<MainWindow>().Count() <= 1)
            ExitApplication();
        else
        {
            explicitDockExitRequested = true;
            Close();
        }
    }

    private void ShowTrayPopup()
    {
        if (trayPopup is not null) CloseTrayPopup(trayPopup);
        var popup = new Window
        {
            Width = 190, Height = 122, WindowStyle = WindowStyle.None, AllowsTransparency = true,
            Background = Brushes.Transparent, ResizeMode = ResizeMode.NoResize, ShowInTaskbar = false,
            ShowActivated = true, Topmost = true, WindowStartupLocation = WindowStartupLocation.Manual
        };
        var trayAccent = GetPalette().Accent;
        var frame = new Border
        {
            Background = new SolidColorBrush(Color.FromRgb(13, 18, 25)),
            BorderBrush = new SolidColorBrush(Color.FromArgb(120, trayAccent.R, trayAccent.G, trayAccent.B)),
            BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(6)
        };
        var items = new StackPanel();
        frame.Child = items;
        popup.Content = frame;
        AddTrayPopupItem(items, popup, "Mostrar / ocultar dock", ToggleVisibility);
        AddTrayPopupItem(items, popup, "Configurações", () => OpenSettings());
        AddTrayPopupItem(items, popup, "Sair", ExitApplication);
        popup.Deactivated += (_, _) => Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() =>
        {
            if (ReferenceEquals(trayPopup, popup) && popup.IsVisible) CloseTrayPopup(popup);
        }));
        popup.Closed += (_, _) => { if (ReferenceEquals(trayPopup, popup)) trayPopup = null; };
        trayPopup = popup;

        var cursor = WinForms.Cursor.Position;
        var dpi = VisualTreeHelper.GetDpi(this);
        var scaleX = 1 / Math.Max(.1, dpi.DpiScaleX);
        var scaleY = 1 / Math.Max(.1, dpi.DpiScaleY);
        var cursorDip = new Point(cursor.X * scaleX, cursor.Y * scaleY);
        var screen = WinForms.Screen.FromPoint(cursor);
        var left = cursorDip.X - popup.Width;
        var top = cursorDip.Y - popup.Height - 8;
        var minLeft = screen.WorkingArea.Left * scaleX;
        var maxLeft = screen.WorkingArea.Right * scaleX - popup.Width;
        var minTop = screen.WorkingArea.Top * scaleY;
        var maxTop = screen.WorkingArea.Bottom * scaleY - popup.Height;
        popup.Left = Math.Clamp(left, minLeft, Math.Max(minLeft, maxLeft));
        popup.Top = Math.Clamp(top, minTop, Math.Max(minTop, maxTop));
        popup.Show();
        popup.Activate();
    }

    private void CloseTrayPopup(Window popup)
    {
        if (!ReferenceEquals(trayPopup, popup)) return;
        trayPopup = null;
        if (popup.IsVisible) popup.Close();
    }

    private void AddTrayPopupItem(Panel parent, Window popup, string label, Action action)
    {
        var button = new Button
        {
            Content = Translate(label), Height = 34, Padding = new Thickness(10, 0, 8, 0),
            HorizontalContentAlignment = HorizontalAlignment.Left, VerticalContentAlignment = VerticalAlignment.Center,
            Background = Brushes.Transparent, Foreground = new SolidColorBrush(Color.FromRgb(220, 229, 232)),
            BorderThickness = new Thickness(0), FontFamily = new System.Windows.Media.FontFamily("Segoe UI"), FontSize = 12,
            Cursor = System.Windows.Input.Cursors.Hand
        };
        var template = new ControlTemplate(typeof(Button));
        var surface = new FrameworkElementFactory(typeof(Border));
        surface.Name = "TrayItemSurface";
        surface.SetValue(Border.BackgroundProperty, Brushes.Transparent);
        surface.SetValue(Border.BorderBrushProperty, Brushes.Transparent);
        surface.SetValue(Border.BorderThicknessProperty, new Thickness(1));
        surface.SetValue(Border.CornerRadiusProperty, new CornerRadius(7));
        var content = new FrameworkElementFactory(typeof(ContentPresenter));
        content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Left);
        content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
        content.SetValue(ContentPresenter.MarginProperty, new Thickness(8, 0, 6, 0));
        surface.AppendChild(content);
        template.VisualTree = surface;
        var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
        var accent = GetPalette().Accent;
        hover.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(58, accent.R, accent.G, accent.B)), "TrayItemSurface"));
        hover.Setters.Add(new Setter(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(95, accent.R, accent.G, accent.B)), "TrayItemSurface"));
        template.Triggers.Add(hover);
        button.Template = template;
        button.Click += (_, _) => { CloseTrayPopup(popup); action(); };
        parent.Children.Add(button);
    }

    private void ToggleVisibility()
    {
        // In auto-hide mode the tray icon is a reliable reveal path. Treating a
        // visible-but-slid-offscreen dock as a normal visible window used to hide
        // its HWND again, making it appear stuck until the app was restarted.
        if (settings.AutoHide)
        {
            if (Visibility != Visibility.Visible) Show();
            WindowState = WindowState.Normal;
            if (isHidden) ShowDock();
            else
            {
                var workArea = GetWorkArea();
                var outsideWorkArea = Left + Width <= workArea.Left || Left >= workArea.Right
                    || Top + Height <= workArea.Top || Top >= workArea.Bottom;
                if (outsideWorkArea)
                {
                    ApplyAppearance();
                    restoreLeft = Left;
                    restoreTop = Top;
                    isHidden = false;
                }
            }
            Activate();
            return;
        }
        if (Visibility == Visibility.Visible) Hide();
        else { Show(); WindowState = WindowState.Normal; Activate(); }
    }

    internal void RevealFromSecondLaunch()
    {
        // A second launch is the desktop-shortcut fallback when the tray icon
        // is hidden or disabled. Restore every profile hidden by the close-to-
        // tray action, not only the primary dock.
        foreach (var dock in Application.Current.Windows.OfType<MainWindow>())
        {
            dock.hideTimer.Stop();
            if (dock.Visibility != Visibility.Visible) dock.Show();
            dock.WindowState = WindowState.Normal;
            if (dock.isHidden) dock.ShowDock();
        }
        Activate();
    }

    private void QueueSave() { saveTimer.Stop(); saveTimer.Start(); }

    private bool NormalizeSystemDockletEntries()
    {
        // Keep one clock entry even while hidden so toggling the docklet does
        // not remove and recreate the surrounding icon tree.
        var changed = NormalizeUniqueDocklet("Relógio", true,
            new DockEntry { Name = "Relógio", DockletType = "Relógio" });
        changed |= NormalizeUniqueDocklet("Lixeira", settings.ShowRecycleBin,
            new DockEntry { Name = "Lixeira", Path = "shell:RecycleBinFolder", DockletType = "Lixeira" });

        // System docklets form the tail of the item list. Settings is rendered
        // before DockItems and the + button after it, so this keeps user-added
        // items in their insertion order, followed by Recycle Bin, clock, +.
        var systemItems = settings.Entries
            .Where(item => item.DockletType is "Lixeira" or "Relógio")
            .OrderBy(item => item.DockletType == "Lixeira" ? 0 : 1)
            .ToArray();
        var orderedItems = settings.Entries
            .Where(item => item.DockletType is not ("Lixeira" or "Relógio"))
            .Concat(systemItems)
            .ToArray();
        if (!settings.Entries.SequenceEqual(orderedItems))
        {
            settings.Entries = orderedItems.ToList();
            changed = true;
        }
        return changed;
    }

    private void AddDockEntryBeforeSystemDocklets(DockEntry entry)
    {
        var insertionIndex = settings.Entries.FindIndex(item => item.DockletType is "Lixeira" or "Relógio");
        if (insertionIndex < 0) settings.Entries.Add(entry);
        else settings.Entries.Insert(insertionIndex, entry);
    }

    private bool NormalizeUniqueDocklet(string dockletType, bool visible, DockEntry defaultEntry)
    {
        var matches = settings.Entries.Where(item => item.DockletType == dockletType).ToArray();
        var changed = false;
        if (!visible)
        {
            foreach (var item in matches) changed |= settings.Entries.Remove(item);
            return changed;
        }
        if (matches.Length == 0)
        {
            settings.Entries.Add(defaultEntry);
            return true;
        }
        for (var index = 1; index < matches.Length; index++)
            changed |= settings.Entries.Remove(matches[index]);
        return changed;
    }

    private void SetDockItemCheckbox(CheckBox? control, bool value)
    {
        // The General tab can be unloaded while another tab is selected. Keep
        // its control model synchronized anyway so returning to General never
        // shows a stale checked state after a docklet was dragged away.
        if (control is null) return;
        syncingDockItemSettingsControls = true;
        syncingClockSetting = ReferenceEquals(control, showClockSettingsControl);
        try { control.IsChecked = value; }
        finally { syncingClockSetting = false; syncingDockItemSettingsControls = false; }
    }

    private void RemoveDockEntry(DockEntry entry)
    {
        var systemControlRemoved = entry.DockletType switch
        {
            "__SettingsButton" => true,
            "__AddButton" => true,
            "Relógio" => true,
            "Lixeira" => true,
            _ => false
        };
        if (!systemControlRemoved && !settings.Entries.Remove(entry)) return;

        switch (entry.DockletType)
        {
            case "__SettingsButton":
                settings.ShowSettingsButton = false;
                SetDockItemCheckbox(showSettingsButtonSettingsControl, false);
                break;
            case "__AddButton":
                settings.ShowAddButton = false;
                SetDockItemCheckbox(showAddButtonSettingsControl, false);
                break;
            case "Relógio":
                settings.ShowClock = false;
                SetDockItemCheckbox(showClockSettingsControl, false);
                break;
            case "Lixeira":
                settings.ShowRecycleBin = false;
                SetDockItemCheckbox(showRecycleBinSettingsControl, false);
                break;
        }
        if (systemControlRemoved) NormalizeSystemDockletEntries();
        ApplyAppearance();
        RenderItems();
        QueueSave();
    }

    private ToolTip CreateCenteredActionToolTip(FrameworkElement target)
    {
        var tip = new ToolTip
        {
            Placement = System.Windows.Controls.Primitives.PlacementMode.Relative,
            PlacementTarget = target
        };
        target.ToolTip = tip;
        return tip;
    }

    private void SetCenteredActionToolTip(FrameworkElement target, ToolTip tip, string text)
    {
        tip.Content = text;
        tip.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        var tipWidth = Math.Max(tip.ActualWidth, tip.DesiredSize.Width);
        if (tipWidth <= 0) return;

        // These two action tips are anchored to the action itself, not to the
        // pointer. Measure the localized text before it opens so hovering does
        // not trigger popup repositioning or a layout pass under the cursor.
        var targetWidth = target.ActualWidth > 0 ? target.ActualWidth : target.Width;
        var targetHeight = target.ActualHeight > 0 ? target.ActualHeight : target.Height;
        tip.HorizontalOffset = (targetWidth - tipWidth) / 2;
        tip.VerticalOffset = targetHeight + 6;
    }

    private void ApplyAppearance()
    {
        RefreshDockIdentity();
        // Keep window opacity independent: only the dock surface uses this setting.
        if (!isHidden && !initialRevealPending) Opacity = 1;
        Topmost = settings.Layer == "Sempre acima";
        SynchronizeOpenCaptionZOrder();
        var palette = GetPalette();
        var dockCornerRadius = settings.DockShape switch
        {
            "Retângulo suave" => new CornerRadius(14),
            "Retângulo compacto" => new CornerRadius(7),
            _ => new CornerRadius(28)
        };
        Shell.CornerRadius = dockCornerRadius;
        DockSurface.CornerRadius = dockCornerRadius;
        var alpha = (byte)Math.Clamp((int)Math.Round(settings.Opacity * 255), 0, 255);
        DockSurface.Background = new SolidColorBrush(Color.FromArgb(alpha, palette.Background.R, palette.Background.G, palette.Background.B));
        var borderAlpha = settings.SoftBorder ? (byte)Math.Clamp((int)Math.Round(settings.BorderOpacity / 100d * 255), 0, 255) : (byte)0;
        DockSurface.BorderBrush = new SolidColorBrush(Color.FromArgb(borderAlpha, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        DockSurface.BorderThickness = new Thickness(settings.SoftBorder && borderAlpha > 0 ? 1 : 0);
        foreach (var dot in runningIndicatorDots.Values)
        {
            dot.ToolTip = settings.ShowToolTips ? Translate("Aplicativo em execução") : null;
        }
        SettingsButton.Visibility = IsSettingsControlVisible ? Visibility.Visible : Visibility.Collapsed;
        AddButton.Visibility = IsAddControlVisible ? Visibility.Visible : Visibility.Collapsed;
        if (settingsActionToolTip is not null) SetCenteredActionToolTip(SettingsButton, settingsActionToolTip, Translate("Configurações"));
        if (addActionToolTip is not null) SetCenteredActionToolTip(AddButton, addActionToolTip, Translate("Adicionar vários itens"));
        ToolTipService.SetIsEnabled(SettingsButton, settings.ShowToolTips);
        ToolTipService.SetIsEnabled(AddButton, settings.ShowToolTips);
        SettingsButton.Foreground = new SolidColorBrush(palette.Accent); AddButton.Foreground = new SolidColorBrush(palette.Accent);
        SettingsButton.Resources["DockAccentHover"] = new SolidColorBrush(Color.FromArgb(37, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        AddButton.Resources["DockAccentHover"] = new SolidColorBrush(Color.FromArgb(37, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        SettingsButton.Resources["DockAccentPressed"] = new SolidColorBrush(Color.FromArgb(69, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        AddButton.Resources["DockAccentPressed"] = new SolidColorBrush(Color.FromArgb(69, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        SettingsButton.Resources["DockAccentHoverBorder"] = new SolidColorBrush(Color.FromArgb(80, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        AddButton.Resources["DockAccentHoverBorder"] = new SolidColorBrush(Color.FromArgb(80, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        SettingsButton.Resources["DockAccentPressedBorder"] = new SolidColorBrush(Color.FromArgb(128, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        AddButton.Resources["DockAccentPressedBorder"] = new SolidColorBrush(Color.FromArgb(128, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        var accent = new SolidColorBrush(palette.Accent);
        // WPF may freeze brushes after they are inserted into a resource
        // dictionary. Settings controls call ApplyAppearance for every live
        // change, so mutating those shared brushes here can terminate the app.
        // Theme changes replace the resources with fresh brushes in the theme
        // selection handler instead.
        var vertical = IsDockVerticallyArranged;
        var spacing = Math.Clamp(settings.ItemSpacing, 0, 16);
        // Keep the dock surface close to the icon row. Captions live in
        // separate popups below the dock and never contribute to its height.
        var dockPadding = Math.Clamp(settings.DockThickness, 0, 5);
        Shell.Padding = vertical
            ? new Thickness(3 + dockPadding, 1, 3 + dockPadding, 1)
            : new Thickness(3, 1 + dockPadding, 3, 1 + dockPadding);
        var workArea = GetWorkArea();
        var maximumFittingIconSize = GetMaximumFittingIconSize(workArea);
        if (iconSizeSettingsSlider is { IsLoaded: true } availableSizeSlider
            && availableSizeSlider.Maximum != maximumFittingIconSize)
            availableSizeSlider.Maximum = maximumFittingIconSize;
        if (settings.IconSize > maximumFittingIconSize)
        {
            settings.IconSize = maximumFittingIconSize;
            if (iconSizeSettingsSlider is { IsLoaded: true } sizeSlider)
                sizeSlider.Value = maximumFittingIconSize;
            QueueSave();
        }
        var size = settings.IconSize;
        // Hidden system docklets are excluded from measurement so the dock
        // contracts to the last visible shortcut.
        var visibleEntries = settings.Entries
            .Where(entry => (settings.ShowClock || entry.DockletType != "Relógio")
                && (settings.ShowRecycleBin || entry.DockletType != "Lixeira"))
            .ToList();
        var entryLayouts = visibleEntries.Where(entry => !entry.IsSeparator).ToDictionary(entry => entry, entry => MeasureEntryLayout(entry));
        var itemButtonWidth = Math.Max(Math.Max(28, size + 4), entryLayouts.Values.Select(layout => layout.ButtonWidth).DefaultIfEmpty(0).Max());
        var itemButtonHeight = Math.Max(size + 2, entryLayouts.Values.Select(layout => layout.ButtonHeight).DefaultIfEmpty(size + 2).Max());
        hoverCrossBleed = GetHoverCrossBleed(size);
        hoverMainBleed = GetHoverMainBleed(size);
        separatorMotionSpace = Math.Min(8, Math.Max(2, size * .12));
        double MainAxisSize(DockEntry entry)
        {
            if (!entry.IsSeparator) return (vertical ? entryLayouts[entry].ButtonHeight : entryLayouts[entry].ButtonWidth) + spacing * 2;
            // Both orientations reserve the 12 px main-axis width/height used
            // by the separator container. The 26 px cross-axis dimension must
            // not add spacing to a horizontal dock.
            return 12 + 2 * (spacing + separatorMotionSpace);
        }
        var itemsExtent = visibleEntries.Sum(entry => MainAxisSize(entry));
        var horizontalChrome = (IsSettingsControlVisible ? 30 : 0) + (IsAddControlVisible ? 30 : 0) + 6;
        var verticalChrome = (IsSettingsControlVisible ? 30 : 0) + (IsAddControlVisible ? 30 : 0) + 2;
        var dockWidth = vertical
            ? Math.Max(40, itemButtonWidth + 6 + dockPadding * 2)
            : Math.Max(68, itemsExtent + horizontalChrome + hoverMainBleed * 2);
        var dockHeight = vertical
            ? Math.Max(68, itemsExtent + verticalChrome + hoverMainBleed * 2)
            : Math.Max(30, Math.Max(itemButtonHeight, 26) + 2 + dockPadding * 2);
        Width = dockWidth + (vertical ? hoverCrossBleed * 2 : hoverMainBleed * 2);
        Height = dockHeight + (vertical ? hoverMainBleed * 2 : hoverCrossBleed * 2);
        DockSurface.Width = dockWidth;
        DockSurface.Height = dockHeight;
        DockSurface.HorizontalAlignment = vertical
            ? DockLayoutEdge == "Esquerda" ? HorizontalAlignment.Left : HorizontalAlignment.Right
            : HorizontalAlignment.Center;
        DockSurface.VerticalAlignment = vertical
            ? VerticalAlignment.Center
            : DockLayoutEdge == "Superior" ? VerticalAlignment.Top : VerticalAlignment.Bottom;
        Shell.Width = Width;
        Shell.Height = Height;
        Shell.HorizontalAlignment = HorizontalAlignment.Stretch;
        Shell.VerticalAlignment = VerticalAlignment.Stretch;
        DockLayout.Width = vertical ? Math.Max(1, dockWidth - 2 * (3 + dockPadding)) : Math.Max(1, dockWidth - 6);
        DockLayout.Height = vertical ? Math.Max(1, dockHeight - 2) : Math.Max(1, dockHeight - 2 * (1 + dockPadding));
        DockLayout.HorizontalAlignment = vertical
            ? DockLayoutEdge == "Esquerda" ? HorizontalAlignment.Left : HorizontalAlignment.Right
            : HorizontalAlignment.Center;
        DockLayout.VerticalAlignment = vertical
            ? VerticalAlignment.Center
            : DockLayoutEdge == "Superior" ? VerticalAlignment.Top : VerticalAlignment.Bottom;
        DockItems.Orientation = vertical ? Orientation.Vertical : Orientation.Horizontal;
        DockItems.Margin = vertical
            ? new Thickness(0, hoverMainBleed, 0, hoverMainBleed)
            : new Thickness(hoverMainBleed, 0, hoverMainBleed, 0);
        DockItems.HorizontalAlignment = HorizontalAlignment.Center;
        DockItems.VerticalAlignment = vertical
            ? VerticalAlignment.Top
            : DockLayoutEdge == "Superior" ? VerticalAlignment.Top : VerticalAlignment.Bottom;
        DockScroll.HorizontalContentAlignment = HorizontalAlignment.Center;
        DockScroll.VerticalContentAlignment = vertical ? VerticalAlignment.Top : VerticalAlignment.Center;
        DockItems.RenderTransform = vertical
            ? new TranslateTransform(DockLayoutEdge == "Esquerda" ? -hoverCrossBleed / 2 : hoverCrossBleed / 2, 0)
            : Transform.Identity;
        SettingsButton.HorizontalAlignment = vertical ? HorizontalAlignment.Center : HorizontalAlignment.Stretch;
        AddButton.HorizontalAlignment = vertical ? HorizontalAlignment.Center : HorizontalAlignment.Stretch;
        if (!vertical && DockLayoutEdge == "Superior")
        {
            var actionTopOffset = (size - SettingsButton.Height) / 2;
            SettingsButton.VerticalAlignment = AddButton.VerticalAlignment = VerticalAlignment.Top;
            SettingsButton.Margin = AddButton.Margin = new Thickness(1, actionTopOffset, 1, 0);
        }
        else
        {
            SettingsButton.VerticalAlignment = AddButton.VerticalAlignment = VerticalAlignment.Center;
            SettingsButton.Margin = AddButton.Margin = new Thickness(1, 0, 1, 0);
        }
        DockPanel.SetDock(SettingsButton, vertical ? Dock.Top : Dock.Left);
        DockPanel.SetDock(AddButton, vertical ? Dock.Bottom : Dock.Right);
        DockPanel.SetDock(DockScroll, vertical ? Dock.Top : Dock.Left);
        DockScroll.Width = vertical
            ? Math.Max(1, dockWidth - 6 - dockPadding * 2 + hoverCrossBleed)
            : Math.Max(1, dockWidth - horizontalChrome);
        DockScroll.Height = vertical
            ? Math.Max(1, dockHeight - verticalChrome)
            : Math.Max(1, dockHeight - 2 * (1 + dockPadding) + hoverCrossBleed);
        DockScroll.Margin = vertical
            ? DockLayoutEdge == "Esquerda"
                ? new Thickness(0, 0, -hoverCrossBleed, 0)
                : new Thickness(-hoverCrossBleed, 0, 0, 0)
            : DockLayoutEdge == "Superior"
                ? new Thickness(0, 0, 0, -hoverCrossBleed)
                : new Thickness(0, -hoverCrossBleed, 0, 0);
        Panel.SetZIndex(DockScroll, 0);
        Panel.SetZIndex(SettingsButton, 1);
        Panel.SetZIndex(AddButton, 1);
        // Keep the window and dock surface aligned to the selected monitor/edge.
        ApplyDockPosition(workArea, vertical, dockPadding);
    }

    private int GetMaximumFittingIconSize(Rect workArea)
    {
        const int largestSupportedSize = 50;
        const int smallestSupportedSize = 16;
        var vertical = IsDockVerticallyArranged;
        var availableLength = Math.Max(1, (vertical ? workArea.Height : workArea.Width) - 12);
        var spacing = Math.Clamp(settings.ItemSpacing, 0, 16);
        var entries = settings.Entries
            .Where(entry => (settings.ShowClock || entry.DockletType != "Relógio")
                && (settings.ShowRecycleBin || entry.DockletType != "Lixeira"))
            .ToArray();
        var controlsLength = (IsSettingsControlVisible ? 30 : 0) + (IsAddControlVisible ? 30 : 0) + (vertical ? 2 : 6);

        bool Fits(int candidateSize)
        {
            var separatorMotion = Math.Min(8, Math.Max(2, candidateSize * .12));
            var itemLength = 0d;
            foreach (var entry in entries)
            {
                if (entry.IsSeparator)
                {
                    itemLength += 12 + 2 * (spacing + separatorMotion);
                    continue;
                }

                var entryLength = candidateSize + 4d;
                if (entry.DockletType == "Relógio")
                {
                    var clock = new TextBlock
                    {
                        Text = settings.ClockShowSeconds ? "88:88:88" : "88:88",
                        FontSize = Math.Max(11, candidateSize * .34),
                        FontFamily = new System.Windows.Media.FontFamily("Segoe UI")
                    };
                    clock.Measure(new Size(1000, 100));
                    entryLength = Math.Max(entryLength, Math.Ceiling(clock.DesiredSize.Width + 10));
                }
                itemLength += entryLength + 2 * spacing;
            }

            var hoverBleed = GetHoverMainBleed(candidateSize);
            var total = itemLength + controlsLength + 2 * hoverBleed + 8;
            return total <= availableLength;
        }

        for (var candidate = largestSupportedSize; candidate >= smallestSupportedSize; candidate--)
            if (Fits(candidate)) return candidate;
        return smallestSupportedSize;
    }

    private void ApplyDockPosition(Rect area, bool vertical, double dockPadding)
    {
        _ = dockPadding;
        if (settings.Edge == "Livre" && settings.Left >= 0 && settings.Top >= 0)
        {
            Left = settings.Left - (vertical ? hoverCrossBleed : hoverMainBleed);
            Top = settings.Top - (vertical ? hoverMainBleed : hoverCrossBleed);
            return;
        }

        var horizontalOffset = (area.Width - Width) * Math.Clamp(settings.Offset, -100, 100) / 200d;
        var verticalOffset = (area.Height - Height) * Math.Clamp(settings.Offset, -100, 100) / 200d;
        var edgeSpacing = Math.Clamp(5 + settings.VerticalCompensation, 0, 100);
        switch (settings.Edge)
        {
            case "Superior":
                Left = area.Left + (area.Width - Width) / 2 + horizontalOffset;
                Top = area.Top + edgeSpacing;
                break;
            case "Esquerda":
                Left = area.Left + edgeSpacing;
                Top = area.Top + (area.Height - Height) / 2 + verticalOffset;
                break;
            case "Direita":
                Left = area.Right - Width - edgeSpacing;
                Top = area.Top + (area.Height - Height) / 2 + verticalOffset;
                break;
            default:
                Left = area.Left + (area.Width - Width) / 2 + horizontalOffset;
                Top = area.Bottom - Height - edgeSpacing;
                break;
        }
        if (settings.Layer == "Sempre abaixo" && IsLoaded)
            SetWindowPos(new WindowInteropHelper(this).Handle, new IntPtr(1), 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0010);
    }

    private Rect GetWorkArea()
    {
        try
        {
            var screen = WinForms.Screen.AllScreens.FirstOrDefault(item => item.DeviceName == settings.MonitorDeviceName) ?? WinForms.Screen.PrimaryScreen ?? WinForms.Screen.AllScreens[0];
            var dpi = VisualTreeHelper.GetDpi(this);
            var bounds = screen.WorkingArea;
            return new Rect(bounds.X / dpi.DpiScaleX, bounds.Y / dpi.DpiScaleY, bounds.Width / dpi.DpiScaleX, bounds.Height / dpi.DpiScaleY);
        }
        catch { return SystemParameters.WorkArea; }
    }

    [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hwnd, IntPtr insertAfter, int x, int y, int cx, int cy, uint flags);

    private (Color Background, Color Accent) GetPalette() => settings.Theme switch
    {
        "Safira" or "Meia-Noite" => (Color.FromRgb(7, 8, 11), Color.FromRgb(91, 166, 255)),
        "Floresta" => (Color.FromRgb(7, 8, 11), Color.FromRgb(80, 210, 135)),
        "Ametista" => (Color.FromRgb(7, 8, 11), Color.FromRgb(185, 130, 255)),
        "Âmbar" => (Color.FromRgb(7, 8, 11), Color.FromRgb(255, 194, 70)),
        "Rubi" => (Color.FromRgb(7, 8, 11), Color.FromRgb(245, 85, 105)),
        "Quartzo Rosa" => (Color.FromRgb(7, 8, 11), Color.FromRgb(255, 112, 183)),
        "Citrino" => (Color.FromRgb(7, 8, 11), Color.FromRgb(255, 140, 61)),
        _ => (Color.FromRgb(7, 8, 11), Color.FromRgb(91, 166, 255))
    };

    private string Translate(string portuguese)
    {
        string translated;
        if (settings.Language == "Português (Brasil)" && portuguese == "Muito Suave")
            translated = "Muito suave";
        else if (settings.Language == "Português (Portugal)")
            translated = PortugalPortugueseTranslations.TryGetValue(portuguese, out var pt) ? pt : portuguese;
        else if (settings.Language == "हिन्दी")
            translated = HindiTranslations.TryGetValue(portuguese, out var hindi) ? hindi
                : UiTranslations.TryGetValue(portuguese, out var englishFallback) ? englishFallback[0] : portuguese;
        else if (!UiTranslations.TryGetValue(portuguese, out var translations)) translated = portuguese;
        else translated = settings.Language switch
        {
            "English" => translations[0],
            "Español" => translations[1],
            "Français" => translations[2],
            "Deutsch" => translations[3],
            "Italiano" => translations[4],
            "日本語" => translations[5],
            "简体中文" => translations[6],
            "Русский" => translations[7],
            "한국어" => translations[8],
            _ => portuguese
        };
        return System.Text.RegularExpressions.Regex.Replace(translated, @"\bdock(s)?\b", match => "Dock" + (match.Groups[1].Success ? "s" : ""), System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    }

    private string ComboValue(ComboBox combo)
    {
        if (combo.Tag is not string[] originalChoices) return combo.SelectedItem?.ToString() ?? "";
        var displayed = combo.SelectedItem?.ToString();
        return originalChoices.FirstOrDefault(choice => string.Equals(Translate(choice), displayed, StringComparison.Ordinal))
            ?? originalChoices.FirstOrDefault()
            ?? "";
    }

    private void TranslateMenuItems(IEnumerable<MenuItem> items)
    {
        foreach (var item in items)
        {
            if (item.Header is string header) item.Header = Translate(header);
            TranslateMenuItems(item.Items.OfType<MenuItem>());
        }
    }

    private static string FormatDockLabel(string name)
    {
        var words = name.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return words.Length > 1 ? string.Join(Environment.NewLine, words) : name.Trim();
    }

    private static double LabelFontScaleFromPoints(double points)
        => 1 + (Math.Clamp(points, 8, 12) - 8) * 9d / 4d;

    private static double LabelFontPointsFromScale(double scale)
        => Math.Clamp(8 + (Math.Clamp(scale, 1, 10) - 1) * 4d / 9d, 8, 12);

    private static double DockThicknessToSliderValue(double thickness)
        => Math.Clamp(Math.Clamp(thickness, 0, 5) * 2d, 0, 10);

    private static double DockThicknessFromSliderValue(double sliderValue)
        => Math.Clamp(Math.Clamp(sliderValue, 0, 10) * .5, 0, 5);

    private double GetDockLabelMaxWidth()
        => Math.Max(120, GetWorkArea().Width - 32);

    private Point GetDockCaptionPlacement(FrameworkElement target, Size popupSize, Size targetSize, string edge, double gap, double expansion = 0, Rect? visualBoundsInTarget = null)
    {
        var hoverExpansion = Math.Max(0, expansion);
        var anchorBounds = visualBoundsInTarget ?? new Rect(new Point(), targetSize);
        var preferred = edge switch
        {
            "Superior" => new Point(anchorBounds.Left + (anchorBounds.Width - popupSize.Width) / 2, anchorBounds.Bottom + gap + hoverExpansion),
            "Inferior" => new Point(anchorBounds.Left + (anchorBounds.Width - popupSize.Width) / 2, anchorBounds.Top - popupSize.Height - gap - hoverExpansion),
            "Esquerda" => new Point(anchorBounds.Right + gap + hoverExpansion, anchorBounds.Top + (anchorBounds.Height - popupSize.Height) / 2),
            _ => new Point(anchorBounds.Left - popupSize.Width - gap - hoverExpansion, anchorBounds.Top + (anchorBounds.Height - popupSize.Height) / 2)
        };
        preferred = KeepCaptionOutsideDockSurface(target, popupSize, preferred, edge, gap);

        return ClampCaptionPlacementToWorkArea(target, popupSize, preferred);
    }

    private Point ClampCaptionPlacementToWorkArea(FrameworkElement target, Size popupSize, Point preferred)
    {
        try
        {
            var targetPixels = target.PointToScreen(new Point(0, 0));
            var dpi = VisualTreeHelper.GetDpi(target);
            var targetLeft = targetPixels.X / dpi.DpiScaleX;
            var targetTop = targetPixels.Y / dpi.DpiScaleY;
            var screen = WinForms.Screen.FromPoint(new System.Drawing.Point(
                (int)Math.Round(targetPixels.X), (int)Math.Round(targetPixels.Y)));
            var bounds = screen.WorkingArea;
            var area = new Rect(bounds.X / dpi.DpiScaleX, bounds.Y / dpi.DpiScaleY,
                bounds.Width / dpi.DpiScaleX, bounds.Height / dpi.DpiScaleY);
            var minLeft = area.Left + 4;
            var minTop = area.Top + 4;
            var maxLeft = Math.Max(minLeft, area.Right - popupSize.Width - 4);
            var maxTop = Math.Max(minTop, area.Bottom - popupSize.Height - 4);
            var left = Math.Clamp(targetLeft + preferred.X, minLeft, maxLeft);
            var top = Math.Clamp(targetTop + preferred.Y, minTop, maxTop);
            return new Point(left - targetLeft, top - targetTop);
        }
        catch
        {
            return preferred;
        }
    }


    private Point KeepCaptionOutsideDockSurface(FrameworkElement target, Size popupSize, Point preferred, string edge, double gap)
    {
        if (edge is not ("Esquerda" or "Direita")) return preferred;
        try
        {
            var targetOrigin = target.TransformToAncestor(DockRoot).Transform(new Point());
            var surfaceBounds = DockSurface.TransformToAncestor(DockRoot)
                .TransformBounds(new Rect(new Point(), DockSurface.RenderSize));
            var surfaceLeft = surfaceBounds.Left - targetOrigin.X;
            var surfaceRight = surfaceBounds.Right - targetOrigin.X;
            preferred.X = edge == "Esquerda"
                ? Math.Max(preferred.X, surfaceRight + gap)
                : Math.Min(preferred.X, surfaceLeft - popupSize.Width - gap);
        }
        catch (InvalidOperationException) { }
        return preferred;
    }
    private double GetHoverScale()
    {
        if (settings.DisableMinimizeAnimations || !settings.Magnify || !HoverUsesMagnification) return 1;
        return Math.Clamp(1 + (settings.Magnification - 1) * (settings.MagnificationScale / 2d), 1, 3);
    }

    private bool HoverUsesGlow => settings.HoverEffect is "Brilho" or "Brilho + ampliação plana" or "Brilho + ampliação bolha";
    private bool HoverUsesFlatMagnification => settings.HoverEffect is "Ampliação plana" or "Brilho + ampliação plana";
    private bool HoverUsesBubbleMagnification => settings.HoverEffect is "Ampliação bolha" or "Brilho + ampliação bolha";
    private bool HoverUsesMagnification => HoverUsesFlatMagnification || HoverUsesBubbleMagnification;

    private double GetHoverProximity(double distance, double radius)
    {
        if (HoverUsesBubbleMagnification)
        {
            // Keep the peak centered on the icon under the pointer. Neighboring
            // icons begin growing as the pointer approaches them, not while it
            // is resting at the center of the current icon.
            var bubbleRadius = Math.Max(1, settings.IconSize * .62);
            var normalized = distance / bubbleRadius;
            return Math.Clamp(Math.Exp(-.5 * normalized * normalized), 0, 1);
        }

        return Math.Clamp(1 - distance / radius, 0, 1);
    }

    private bool TryGetHoverBounds(int index, out Rect bounds)
    {
        bounds = Rect.Empty;
        var slot = hoverVisuals[index].Slot;
        try
        {
            if (slot.ActualWidth <= 0 || slot.ActualHeight <= 0) return false;
            bounds = slot.TransformToAncestor(DockItems).TransformBounds(new Rect(new Point(), slot.RenderSize));
            return !bounds.IsEmpty;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    private int FindHoveredIconIndex(Point pointer)
    {
        // Decide focus from each item's unscaled layout slot, never from the
        // rendered icon's transformed hit area. Otherwise adjacent enlarged
        // icons can take turns claiming the same pointer and visibly tremble.
        var vertical = DockItems.Orientation == Orientation.Vertical;
        var pointerAxis = vertical ? pointer.Y : pointer.X;
        var candidate = -1;
        var candidateDistance = double.PositiveInfinity;
        for (var index = 0; index < hoverVisuals.Count; index++)
        {
            if (hoverVisuals[index].IsSeparator || !TryGetHoverBounds(index, out var bounds) || !bounds.Contains(pointer)) continue;
            var center = vertical ? bounds.Top + bounds.Height / 2 : bounds.Left + bounds.Width / 2;
            var distance = Math.Abs(pointerAxis - center);
            if (distance >= candidateDistance) continue;
            candidate = index;
            candidateDistance = distance;
        }

        if (candidate >= 0)
        {
            hoverFocusedIndex = candidate;
            return candidate;
        }

        // Retain the last item only while the pointer crosses its narrow layout
        // gap. A short tolerance avoids focus sticking to a previous icon.
        if (hoverFocusedIndex >= 0 && hoverFocusedIndex < hoverVisuals.Count
            && !hoverVisuals[hoverFocusedIndex].IsSeparator
            && TryGetHoverBounds(hoverFocusedIndex, out var previousBounds))
        {
            var gapTolerance = Math.Clamp(settings.ItemSpacing + 3, 4, 10);
            previousBounds.Inflate(gapTolerance, gapTolerance);
            if (previousBounds.Contains(pointer)) return hoverFocusedIndex;
        }

        hoverFocusedIndex = -1;
        return -1;
    }

    private static double MagnificationToSlider(double magnification)
        => Math.Clamp(Math.Round(1 + (Math.Clamp(magnification, 1, 3) - 1) * 49.5), 1, 100);

    private static double MagnificationFromSlider(double value)
        => 1 + (Math.Clamp(value, 1, 100) - 1) * (2d / 99d);

    private static double GetMagnificationSpeedFactor(int speed)
    {
        var value = Math.Clamp(speed, 1, 100);
        return value <= 50
            ? 5 * Math.Pow(1d / 5, (value - 1) / 49d)
            : Math.Pow(.12, (value - 50) / 50d);
    }

    private double GetHoverCrossBleed(int iconSize)
    {
        var extraScale = Math.Max(0, GetHoverScale() - 1);
        // The whole enlargement is drawn inward from the screen edge. Extend the
        // transparent window in that direction so WPF's top-level HWND won't clip it.
        return extraScale <= 0 ? 0 : Math.Ceiling(iconSize * extraScale * 1.1) + 4;
    }

    private double GetHoverMainBleed(int iconSize)
    {
        var halfGrowth = Math.Max(16, iconSize - 4) * Math.Max(0, GetHoverScale() - 1) * .5;
        return halfGrowth <= 0 ? 0 : Math.Ceiling(halfGrowth * 1.1) + 2;
    }

    private void HandleDockScaleWheel(object sender, MouseWheelEventArgs e)
    {
        if (!(Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))) return;
        e.Handled = true;
        if (!Shell.IsMouseOver) return;
        var notches = Math.Max(1, Math.Abs(e.Delta) / 120);
        var direction = Math.Sign(e.Delta);
        if (direction == 0) return;
        var maxIconSize = GetMaximumFittingIconSize(GetWorkArea());
        var newSize = Math.Clamp(settings.IconSize + direction * notches * 2, 16, maxIconSize);
        if (newSize == settings.IconSize) return;
        var currentVisualIconSize = settings.IconSize * wheelResizeTransform.ScaleX;
        settings.IconSize = newSize;
        if (iconSizeSettingsSlider is { IsLoaded: true } sizeSlider)
        {
            syncingWheelSize = true;
            try { sizeSlider.Value = newSize; }
            finally { syncingWheelSize = false; }
        }
        // Render sharp icons once for the new target size, then ease the dock
        // visually from its current apparent size to the updated layout.
        ApplyAppearance();
        RenderItems();
        AnimateWheelResize(currentVisualIconSize, newSize);
        if (shiftDockDragging)
        {
            UpdateLayout();
            UpdateDockSnapPreview(GetCurrentCursorScreenPosition(PointToScreen(e.GetPosition(this))));
        }
        QueueSave();
    }

    private void AnimateWheelResize(double currentVisualIconSize, int targetIconSize)
    {
        var startScale = Math.Clamp(currentVisualIconSize / Math.Max(1, targetIconSize), .5, 2);
        wheelResizeTransform.BeginAnimation(ScaleTransform.ScaleXProperty, null);
        wheelResizeTransform.BeginAnimation(ScaleTransform.ScaleYProperty, null);
        wheelResizeTransform.ScaleX = wheelResizeTransform.ScaleY = startScale;
        DockRoot.RenderTransformOrigin = DockLayoutEdge switch
        {
            "Superior" => new Point(.5, 0),
            "Inferior" => new Point(.5, 1),
            "Esquerda" => new Point(0, .5),
            "Direita" => new Point(1, .5),
            _ => new Point(.5, .5)
        };
        var animation = new DoubleAnimation(startScale, 1, TimeSpan.FromMilliseconds(145))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            FillBehavior = FillBehavior.Stop
        };
        animation.Completed += (_, _) =>
        {
            wheelResizeTransform.BeginAnimation(ScaleTransform.ScaleXProperty, null);
            wheelResizeTransform.BeginAnimation(ScaleTransform.ScaleYProperty, null);
            wheelResizeTransform.ScaleX = wheelResizeTransform.ScaleY = 1;
        };
        wheelResizeTransform.BeginAnimation(ScaleTransform.ScaleXProperty, animation, HandoffBehavior.SnapshotAndReplace);
        wheelResizeTransform.BeginAnimation(ScaleTransform.ScaleYProperty, animation, HandoffBehavior.SnapshotAndReplace);
    }

    private void UpdateHoverMagnification(object sender, MouseEventArgs e)
    {
        if (contextMenuOpen || rightClickMenuPending || dragEntry is not null || shiftDockDragPending) return;
        var isVertical = DockItems.Orientation == Orientation.Vertical;
        var pointer = e.GetPosition(DockItems);
        var pointerAxis = isVertical ? pointer.Y : pointer.X;
        var isMagnificationEffect = HoverUsesMagnification;
        var radius = Math.Max(1, settings.IconSize * 3.1);
        var maximumScale = GetHoverScale();
        if (hoverTargetScales.Count != hoverVisuals.Count)
        {
            hoverTargetScales.Clear();
            hoverTargetScales.AddRange(hoverVisuals.Select(visual => visual.Scale?.ScaleX ?? 1d));
        }
        if (hoverTargetOffsets.Count != hoverVisuals.Count)
        {
            hoverTargetOffsets.Clear();
            hoverTargetOffsets.AddRange(hoverVisuals.Select(_ => 0d));
        }
        if (hoverTargetOpacities.Count != hoverVisuals.Count)
        {
            hoverTargetOpacities.Clear();
            hoverTargetOpacities.AddRange(hoverVisuals.Select(visual => visual.IconVisual?.Opacity ?? settings.IconOpacity));
        }
        if (hoverTargetGlowOpacities.Count != hoverVisuals.Count)
        {
            hoverTargetGlowOpacities.Clear();
            hoverTargetGlowOpacities.AddRange(hoverVisuals.Select(visual => visual.Glow?.Opacity ?? 0));
        }

        var focusedIndex = settings.HoverEffect == "Nenhum" ? -1 : FindHoveredIconIndex(pointer);
        if (focusedIndex < 0) hoverFocusedIndex = -1;
        var pointerInsideItems = new Rect(new Point(), DockItems.RenderSize).Contains(pointer);
        var bubbleActive = !settings.DisableMinimizeAnimations && HoverUsesBubbleMagnification && pointerInsideItems;
        var emphasizeFocus = settings.OpaqueMagnification && settings.HoverEffect != "Nenhum";
        var normalOpacity = Math.Clamp(settings.IconOpacity, 0, 1);
        for (var index = 0; index < hoverVisuals.Count; index++)
        {
            var visual = hoverVisuals[index];
            var bounds = TryGetHoverBounds(index, out var slotBounds) ? slotBounds : Rect.Empty;
            var center = bounds.IsEmpty
                ? (isVertical ? visual.AxisSize / 2 : visual.AxisSize / 2)
                : isVertical ? bounds.Top + bounds.Height / 2 : bounds.Left + bounds.Width / 2;
            if (visual.SeparatorFollow is { } separatorFollow)
                center -= isVertical ? separatorFollow.Y : separatorFollow.X;
            var distance = Math.Abs(pointerAxis - center);
            var proximity = HoverUsesFlatMagnification
                ? index == focusedIndex ? 1d : 0d
                : bubbleActive
                    ? GetHoverProximity(distance, radius)
                    : 0d;
            var scale = visual.IsSeparator || !settings.Magnify || !isMagnificationEffect ? 1
                : visual.IsClock ? 1 + Math.Min(.07, maximumScale - 1) * proximity
                : 1 + (maximumScale - 1) * proximity;
            hoverTargetScales[index] = scale;
            var offset = 0d;
            if (visual.IsSeparator && visual.SeparatorFollow is not null && settings.Magnify && bubbleActive)
            {
                // The bubble effect moves separators with the expanding group;
                // flat magnification and glow leave the rest of the dock still.
                var separatorRadius = Math.Max(1, settings.IconSize * 1.9);
                var signedDistance = Math.Clamp((center - pointerAxis) / separatorRadius, -1, 1);
                var influence = Math.Clamp(1 - Math.Abs(signedDistance), 0, 1);
                influence = influence * influence * (3 - 2 * influence);
                var movement = Math.Min(10, Math.Max(3, settings.IconSize * .22));
                offset = movement * Math.Clamp(signedDistance * influence * 2, -1, 1);
            }
            hoverTargetOffsets[index] = offset;

            var opacity = normalOpacity;
            if (emphasizeFocus && visual.IconVisual is not null && index != focusedIndex)
                opacity *= .88;
            hoverTargetOpacities[index] = opacity;

            hoverTargetGlowOpacities[index] = visual.IsSeparator
                ? visual.Slot.IsMouseOver ? .35 : 0
                : HoverUsesGlow && index == focusedIndex && visual.Glow is not null ? .82 : 0;
        }

        // Glow follows the live hit-test state exactly: only the icon currently
        // under the pointer is lit, with no fade left on previously hovered icons.
        for (var index = 0; index < hoverVisuals.Count; index++)
            ApplyHoverGlow(index, hoverTargetGlowOpacities[index]);

        if (settings.DisableMinimizeAnimations || settings.MagnificationTime <= 0)
        {
            hoverAnimationTimer.Stop();
            for (var index = 0; index < hoverVisuals.Count; index++)
            {
                ApplyHoverScale(index, hoverTargetScales[index]);
                ApplyHoverOffset(index, hoverTargetOffsets[index]);
                ApplyHoverOpacity(index, hoverTargetOpacities[index]);
                ApplyHoverGlow(index, hoverTargetGlowOpacities[index]);
            }
            RefreshOpenCaptionPlacements();
            return;
        }
        if (!hoverAnimationTimer.IsEnabled)
        {
            hoverLastTimestamp = Stopwatch.GetTimestamp();
            hoverAnimationTimer.Start();
        }
    }

    private void AdvanceHoverMagnification()
    {
        if (settings.DisableMinimizeAnimations || hoverVisuals.Count == 0)
        {
            hoverAnimationTimer.Stop();
            return;
        }
        if (hoverTargetScales.Count != hoverVisuals.Count)
        {
            hoverTargetScales.Clear();
            hoverTargetScales.AddRange(hoverVisuals.Select(visual => visual.Scale?.ScaleX ?? 1d));
        }
        if (hoverTargetOffsets.Count != hoverVisuals.Count)
        {
            hoverTargetOffsets.Clear();
            hoverTargetOffsets.AddRange(hoverVisuals.Select(_ => 0d));
        }
        if (hoverTargetOpacities.Count != hoverVisuals.Count)
        {
            hoverTargetOpacities.Clear();
            hoverTargetOpacities.AddRange(hoverVisuals.Select(visual => visual.IconVisual?.Opacity ?? settings.IconOpacity));
        }
        if (hoverTargetGlowOpacities.Count != hoverVisuals.Count)
        {
            hoverTargetGlowOpacities.Clear();
            hoverTargetGlowOpacities.AddRange(hoverVisuals.Select(visual => visual.Glow?.Opacity ?? 0));
        }
        var now = Stopwatch.GetTimestamp();
        var elapsed = Math.Max(0, (now - hoverLastTimestamp) / (double)Stopwatch.Frequency);
        hoverLastTimestamp = now;
        var speedFactor = GetMagnificationSpeedFactor(settings.MagnificationSpeed);
        var baseDuration = Math.Clamp(settings.MagnificationTime * .65 * speedFactor, 65, 420) / 1000d;
        var settled = true;
        for (var index = 0; index < hoverVisuals.Count; index++)
        {
            var current = hoverVisuals[index].Scale?.ScaleX ?? 1d;
            var target = hoverTargetScales[index];
            var duration = baseDuration * (hoverVisuals[index].IsClock ? 1.35 : 1);
            var amount = duration <= 0 ? 1 : 1 - Math.Pow(.05, elapsed / duration);
            var next = current + (target - current) * amount;
            if (Math.Abs(target - next) < .001) next = target;
            else settled = false;
            ApplyHoverScale(index, next);

            var currentOpacity = hoverVisuals[index].IconVisual?.Opacity ?? settings.IconOpacity;
            var targetOpacity = index < hoverTargetOpacities.Count ? hoverTargetOpacities[index] : settings.IconOpacity;
            var nextOpacity = currentOpacity + (targetOpacity - currentOpacity) * amount;
            if (Math.Abs(targetOpacity - nextOpacity) < .003) nextOpacity = targetOpacity;
            else if (hoverVisuals[index].IconVisual is not null) settled = false;
            ApplyHoverOpacity(index, nextOpacity);

            var move = hoverVisuals[index].SeparatorFollow;
            if (move is not null)
            {
                var vertical = DockItems.Orientation == Orientation.Vertical;
                var currentOffset = vertical ? move.Y : move.X;
                var targetOffset = hoverTargetOffsets[index];
                var nextOffset = currentOffset + (targetOffset - currentOffset) * amount;
                if (Math.Abs(targetOffset - nextOffset) < .02) nextOffset = targetOffset;
                else settled = false;
                ApplyHoverOffset(index, nextOffset);
            }

        }
        RefreshOpenCaptionPlacements();
        if (settled) hoverAnimationTimer.Stop();
    }

    private void ApplyHoverScale(int index, double scale)
    {
        var visual = hoverVisuals[index];
        if (visual.Scale is null) return;
        var smoothScale = Math.Round(scale, 4);
        if (Math.Abs(visual.Scale.ScaleX - smoothScale) < .0005 && Math.Abs(visual.Scale.ScaleY - smoothScale) < .0005) return;
        visual.Scale.ScaleX = smoothScale;
        visual.Scale.ScaleY = smoothScale;
    }

    private void RefreshOpenCaptionPlacements()
    {
        foreach (var visual in hoverVisuals)
        {
            if (visual.FixedLabelPopup is { IsOpen: true } fixedLabelPopup)
            {
                RefreshFixedCaptionPlacement(fixedLabelPopup);
                if (fixedLabelPopup.PlacementTarget is FrameworkElement target)
                    MoveCaptionWindowToPlacement(target, fixedLabelPopup.Child as Visual,
                        fixedLabelPopup.HorizontalOffset, fixedLabelPopup.VerticalOffset);
            }
            if (visual.NameTip is { IsOpen: true } tip && visual.PopupAnchor is { } anchor)
            {
                UpdateShortcutNamePopupPlacement(visual.Slot, anchor, tip, visual.FixedLabelPopup);
                if (tip.PlacementTarget is FrameworkElement target)
                    MoveCaptionWindowToPlacement(target, tip, tip.HorizontalOffset, tip.VerticalOffset);
            }
        }
    }

    private void RefreshFixedCaptionPlacement(Popup popup)
    {
        if (popup.PlacementTarget is not FrameworkElement target
            || popup.Tag is not FrameworkElement captionAnchor
            || popup.Child is not FrameworkElement content) return;

        var popupWidth = Math.Max(content.ActualWidth, content.DesiredSize.Width);
        var popupHeight = Math.Max(content.ActualHeight, content.DesiredSize.Height);
        if (popupWidth <= 0 || popupHeight <= 0) return;

        Rect anchorBounds;
        try
        {
            anchorBounds = captionAnchor.TransformToAncestor(target)
                .TransformBounds(new Rect(new Point(), captionAnchor.RenderSize));
        }
        catch (InvalidOperationException)
        {
            anchorBounds = new Rect(new Point(), target.RenderSize);
        }

        var expansion = 0d;
        if (DockLayoutEdge is "Esquerda" or "Direita")
        {
            // Side docks grow toward the screen center. First find the resting
            // caption position outside the full dock surface, then add the
            // icon's live expansion. Applying expansion before the surface
            // constraint pins captions in place when the clock widens the dock.
            var unscaledSize = captionAnchor.RenderSize;
            if (unscaledSize.Width > 0 && unscaledSize.Height > 0)
            {
                expansion = Math.Max(0, anchorBounds.Width - unscaledSize.Width);
                var unscaledLeft = DockLayoutEdge == "Esquerda"
                    ? anchorBounds.Left
                    : anchorBounds.Right - unscaledSize.Width;
                var unscaledTop = anchorBounds.Top + (anchorBounds.Height - unscaledSize.Height) / 2;
                anchorBounds = new Rect(unscaledLeft, unscaledTop, unscaledSize.Width, unscaledSize.Height);
            }
        }

        var point = GetDockCaptionPlacement(target, new Size(popupWidth, popupHeight), target.RenderSize,
            DockLayoutEdge, 6, visualBoundsInTarget: anchorBounds);
        if (expansion > 0)
        {
            point.X += DockLayoutEdge == "Esquerda" ? expansion : -expansion;
            point = ClampCaptionPlacementToWorkArea(target, new Size(popupWidth, popupHeight), point);
        }
        if (Math.Abs(popup.HorizontalOffset - point.X) > .01) popup.HorizontalOffset = point.X;
        if (Math.Abs(popup.VerticalOffset - point.Y) > .01) popup.VerticalOffset = point.Y;
    }

    private static void MoveCaptionWindowToPlacement(FrameworkElement target, Visual? popupVisual, double horizontalOffset, double verticalOffset)
    {
        if (popupVisual is null || PresentationSource.FromVisual(popupVisual) is not HwndSource source || source.Handle == IntPtr.Zero)
            return;

        try
        {
            // Popup HWNDs do not reliably follow an owner HWND while it is
            // being moved under mouse capture. Place them from the target's
            // current screen transform instead of nudging offsets and forcing
            // a WPF layout pass (which made labels shimmer during drags).
            var screenPoint = target.PointToScreen(new Point(horizontalOffset, verticalOffset));
            var left = (int)Math.Round(screenPoint.X);
            var top = (int)Math.Round(screenPoint.Y);
            if (GetWindowRect(source.Handle, out var currentRect)
                && currentRect.Left == left && currentRect.Top == top) return;
            const uint flags = 0x0001 | 0x0004 | 0x0010 | 0x0200; // no size, z-order, activation, or owner z-order change
            SetWindowPos(source.Handle, IntPtr.Zero, left, top, 0, 0, flags);
        }
        catch (InvalidOperationException) { }
        catch (ArgumentException) { }
    }

    private void ApplyHoverOpacity(int index, double opacity)
    {
        var icon = hoverVisuals[index].IconVisual;
        if (icon is not null)
        {
            var target = Math.Clamp(opacity, 0, 1);
            if (Math.Abs(icon.Opacity - target) >= .001) icon.Opacity = target;
        }
    }

    private void ApplyHoverGlow(int index, double opacity)
    {
        if (index < 0 || index >= hoverVisuals.Count) return;
        var glow = hoverVisuals[index].Glow;
        if (glow is null) return;
        var target = Math.Clamp(opacity, 0, .75);
        if (Math.Abs(glow.Opacity - target) >= .003) glow.Opacity = target;
    }

    private void UpdateShortcutNamePopupPlacement(FrameworkElement slot, FrameworkElement anchor, ToolTip tip, Popup? floatingLabel = null)
    {
        if (tip.ActualWidth <= 0 || tip.ActualHeight <= 0 || slot.ActualWidth <= 0 || slot.ActualHeight <= 0) return;
        Rect anchorBounds;
        if (floatingLabel?.Child is FrameworkElement floatingLabelContent)
        {
            var labelWidth = Math.Max(floatingLabelContent.ActualWidth, floatingLabelContent.DesiredSize.Width);
            var labelHeight = Math.Max(floatingLabelContent.ActualHeight, floatingLabelContent.DesiredSize.Height);
            const double labelGap = 6;
            anchorBounds = DockLayoutEdge switch
            {
                "Superior" => new Rect((slot.ActualWidth - labelWidth) / 2, slot.ActualHeight + labelGap, labelWidth, labelHeight),
                "Inferior" => new Rect((slot.ActualWidth - labelWidth) / 2, -labelHeight - labelGap, labelWidth, labelHeight),
                "Esquerda" => new Rect(slot.ActualWidth + labelGap, (slot.ActualHeight - labelHeight) / 2, labelWidth, labelHeight),
                _ => new Rect(-labelWidth - labelGap, (slot.ActualHeight - labelHeight) / 2, labelWidth, labelHeight)
            };
        }
        else try
        {
            anchorBounds = anchor.TransformToAncestor(slot).TransformBounds(new Rect(new Point(0, 0), anchor.RenderSize));
        }
        catch (InvalidOperationException)
        {
            anchorBounds = new Rect((slot.ActualWidth - anchor.ActualWidth) / 2,
                (slot.ActualHeight - anchor.ActualHeight) / 2, anchor.ActualWidth, anchor.ActualHeight);
        }

        const double gap = 6;
        var layoutEdge = DockLayoutEdge;
        if (layoutEdge is "Esquerda" or "Direita")
        {
            tip.HorizontalOffset = layoutEdge == "Esquerda"
                ? anchorBounds.Right + gap
                : anchorBounds.Left - tip.ActualWidth - gap;
            tip.VerticalOffset = anchorBounds.Top + (anchorBounds.Height - tip.ActualHeight) / 2;
        }
        else
        {
            tip.HorizontalOffset = anchorBounds.Left + (anchorBounds.Width - tip.ActualWidth) / 2;
            tip.VerticalOffset = layoutEdge == "Superior"
                ? anchorBounds.Bottom + gap
                : anchorBounds.Top - tip.ActualHeight - gap;
        }
        var captionPosition = KeepCaptionOutsideDockSurface(slot, new Size(tip.ActualWidth, tip.ActualHeight), new Point(tip.HorizontalOffset, tip.VerticalOffset), layoutEdge, gap);
        tip.HorizontalOffset = captionPosition.X;
        tip.VerticalOffset = captionPosition.Y;
        KeepTooltipInsideWorkArea(slot, tip);
    }

    private void OpenShortcutNameTip(ToolTip tip)
    {
        foreach (var otherTip in hoverVisuals.Select(visual => visual.NameTip).OfType<ToolTip>())
        {
            if (ReferenceEquals(otherTip, tip) || !otherTip.IsOpen) continue;
            otherTip.Tag = (otherTip.Tag is int oldGeneration ? oldGeneration : 0) + 1;
            otherTip.IsOpen = false;
            if (otherTip.Content is UIElement otherContent)
            {
                otherContent.BeginAnimation(UIElement.OpacityProperty, null);
                otherContent.Opacity = 0;
            }
        }

        tip.Tag = (tip.Tag is int generation ? generation : 0) + 1;
        if (tip.Content is UIElement content)
        {
            content.BeginAnimation(UIElement.OpacityProperty, null);
            content.Opacity = 1;
        }
        tip.IsOpen = true;
    }

    private void CloseShortcutNameTip(ToolTip tip)
    {
        if (!tip.IsOpen) return;
        var content = tip.Content as UIElement;
        var generation = (tip.Tag is int previousGeneration ? previousGeneration : 0) + 1;
        tip.Tag = generation;
        if (settings.DisableMinimizeAnimations || content is null)
        {
            tip.IsOpen = false;
            if (content is not null)
            {
                content.BeginAnimation(UIElement.OpacityProperty, null);
                content.Opacity = 0;
            }
            return;
        }

        var fade = new DoubleAnimation(0, TimeSpan.FromMilliseconds(140))
        {
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut },
            // Hold opacity at zero until the popup is closed. Stop would
            // restore the base opacity to 1 for a frame and flash the caption.
            FillBehavior = FillBehavior.HoldEnd
        };
        fade.Completed += (_, _) =>
        {
            if (tip.Tag is not int currentGeneration || currentGeneration != generation) return;
            tip.IsOpen = false;
            content.BeginAnimation(UIElement.OpacityProperty, null);
            content.Opacity = 0;
        };
        content.BeginAnimation(UIElement.OpacityProperty, fade, HandoffBehavior.SnapshotAndReplace);
    }

    private void KeepTooltipInsideWorkArea(FrameworkElement target, ToolTip tip)
    {
        try
        {
            var targetPixels = target.PointToScreen(new Point(0, 0));
            var dpi = VisualTreeHelper.GetDpi(target);
            var targetLeft = targetPixels.X / dpi.DpiScaleX;
            var targetTop = targetPixels.Y / dpi.DpiScaleY;
            var screen = WinForms.Screen.FromPoint(new System.Drawing.Point(
                (int)Math.Round(targetPixels.X), (int)Math.Round(targetPixels.Y)));
            var bounds = screen.WorkingArea;
            var area = new Rect(bounds.X / dpi.DpiScaleX, bounds.Y / dpi.DpiScaleY,
                bounds.Width / dpi.DpiScaleX, bounds.Height / dpi.DpiScaleY);
            var minLeft = area.Left + 4;
            var minTop = area.Top + 4;
            var maxLeft = Math.Max(minLeft, area.Right - tip.ActualWidth - 4);
            var maxTop = Math.Max(minTop, area.Bottom - tip.ActualHeight - 4);
            var left = Math.Clamp(targetLeft + tip.HorizontalOffset, minLeft, maxLeft);
            var top = Math.Clamp(targetTop + tip.VerticalOffset, minTop, maxTop);
            tip.HorizontalOffset = left - targetLeft;
            tip.VerticalOffset = top - targetTop;
        }
        catch { }
    }

    private void ApplyHoverOffset(int index, double offset)
    {
        var move = hoverVisuals[index].SeparatorFollow;
        if (move is null) return;
        // Disabling animation also disables the separator's bubble displacement.
        if (settings.DisableMinimizeAnimations) offset = 0;
        var smoothOffset = Math.Round(offset, 3);
        if (IsDockVerticallyArranged)
        {
            if (Math.Abs(move.X) >= .001) move.X = 0;
            if (Math.Abs(move.Y - smoothOffset) >= .001) move.Y = smoothOffset;
        }
        else
        {
            if (Math.Abs(move.X - smoothOffset) >= .001) move.X = smoothOffset;
            if (Math.Abs(move.Y) >= .001) move.Y = 0;
        }
    }

    private void ClearHoverMagnification(object sender, MouseEventArgs e)
    {
        if (contextMenuOpen || rightClickMenuPending || dragEntry is not null || shiftDockDragPending) return;
        ResetHoverMagnification();
    }

    private double RestingIconOpacity => Math.Clamp(settings.IconOpacity, 0, 1)
        * (settings.OpaqueMagnification && settings.HoverEffect != "Nenhum" ? .88 : 1);

    private void ResetHoverMagnification()
    {
        hoverAnimationTimer.Stop();
        hoverFocusedIndex = -1;
        hoverTargetScales.Clear();
        hoverTargetScales.AddRange(hoverVisuals.Select(_ => 1d));
        hoverTargetOffsets.Clear();
        hoverTargetOffsets.AddRange(hoverVisuals.Select(_ => 0d));
        hoverTargetOpacities.Clear();
        hoverTargetOpacities.AddRange(hoverVisuals.Select(_ => RestingIconOpacity));
        hoverTargetGlowOpacities.Clear();
        hoverTargetGlowOpacities.AddRange(hoverVisuals.Select(_ => 0d));
        for (var index = 0; index < hoverVisuals.Count; index++)
        {
            ApplyHoverScale(index, 1);
            ApplyHoverOffset(index, 0);
            ApplyHoverOpacity(index, RestingIconOpacity);
            ApplyHoverGlow(index, 0);
        }
        RefreshOpenCaptionPlacements();
    }

    private (double ButtonWidth, double LabelWidth, double ButtonHeight) MeasureEntryLayout(DockEntry entry)
    {
        var width = Math.Max(28, settings.IconSize + 4d);
        if (entry.DockletType == "Relógio")
        {
            var clockFontSize = Math.Max(11, settings.IconSize * .34);
            var clockMeasure = new TextBlock
            {
                Text = settings.ClockShowSeconds ? "88:88:88" : "88:88",
                FontSize = clockFontSize,
                FontFamily = new System.Windows.Media.FontFamily("Segoe UI")
            };
            clockMeasure.Measure(new Size(1000, 100));
            width = Math.Max(width, Math.Ceiling(clockMeasure.DesiredSize.Width + 10));
        }

        var labelWidth = 0d;
        var showEntryLabel = settings.ShowLabels && entry.DockletType != "Relógio";
        if (showEntryLabel)
        {
            var maxLabelWidth = GetDockLabelMaxWidth();
            var measure = new TextBlock
            {
                Text = FormatDockLabel(entry.Name),
                FontSize = Math.Clamp(settings.LabelFontSize, 8, 12),
                FontWeight = GetLabelFontWeight(),
                FontStyle = GetLabelFontStyle(),
                FontFamily = new System.Windows.Media.FontFamily(settings.LabelFont),
                TextWrapping = TextWrapping.WrapWithOverflow,
                TextTrimming = TextTrimming.None
            };
            measure.Measure(new Size(maxLabelWidth, 10000));
            // Captions are drawn in separate transparent popups. Keep their
            // measurement out of the dock's width and height calculations.
            labelWidth = Math.Max(72, Math.Ceiling(measure.DesiredSize.Width + 16));
        }
        return (width, labelWidth, settings.IconSize + 2);
    }

    private FontWeight GetLabelFontWeight() => settings.LabelFontStyle.Contains("Negrito", StringComparison.OrdinalIgnoreCase)
        ? FontWeights.Bold
        : FontWeights.Normal;

    private System.Windows.FontStyle GetLabelFontStyle() => settings.LabelFontStyle.Contains("Itálico", StringComparison.OrdinalIgnoreCase)
        ? FontStyles.Italic
        : FontStyles.Normal;
    private void RenderItems()
    {
        hoverAnimationTimer.Stop();
        foreach (var labelPopup in fixedLabelPopups) labelPopup.IsOpen = false;
        fixedLabelPopups.Clear();
        hoverVisuals.Clear();
        hoverFocusedIndex = -1;
        hoverTargetScales.Clear();
        hoverTargetOffsets.Clear();
        hoverTargetOpacities.Clear();
        hoverTargetGlowOpacities.Clear();
        runningIndicatorProcessNames.Clear();
        runningIndicatorDots.Clear();
        dockletDragVisuals.Clear();
        reorderTranslations.Clear();
        DockItems.Children.Clear();
        if (NormalizeSystemDockletEntries()) QueueSave();
        var visibleItems = settings.Entries.Where(entry => settings.ShowRecycleBin || entry.DockletType != "Lixeira").ToArray();
        var itemLayouts = visibleItems.Where(entry => !entry.IsSeparator).ToDictionary(entry => entry, entry => MeasureEntryLayout(entry));
        var sharedButtonHeight = Math.Max(settings.IconSize + 2, itemLayouts.Values.Select(layout => layout.ButtonHeight).DefaultIfEmpty(settings.IconSize + 2).Max());
        foreach (var entry in settings.Entries)
        {
            if (!settings.ShowRecycleBin && entry.DockletType == "Lixeira") continue;
            if (entry.IsSeparator)
            {
                var vertical = IsDockVerticallyArranged;
                var shape = CreateSeparator(entry, vertical);
                var sepSpacing = Math.Clamp(settings.ItemSpacing, 0, 16) + separatorMotionSpace;
                var alignSeparatorWithTopIcons = !vertical && DockLayoutEdge == "Superior";
                var separatorCrossOffset = (settings.IconSize - 26) / 2;
                var sep = new Border { Width = vertical ? 26 : 12, Height = vertical ? 12 : 26, Background = Brushes.Transparent, Child = shape, Tag = entry, Margin = vertical ? new Thickness(0, sepSpacing, 0, sepSpacing) : alignSeparatorWithTopIcons ? new Thickness(sepSpacing, separatorCrossOffset, sepSpacing, 0) : new Thickness(sepSpacing, 0, sepSpacing, 0), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = alignSeparatorWithTopIcons ? VerticalAlignment.Top : VerticalAlignment.Center };
                sep.ToolTip = settings.ShowToolTips ? $"{Translate(entry.SeparatorStyle)} · {Translate("arraste para reposicionar · clique com o botão direito para opções")}" : null;
                sep.PreviewMouseLeftButtonDown += BeginEntryDrag;
                sep.MouseRightButtonUp += (_, e) =>
                {
                    var settingsAnchor = CaptureMenuAnchorScreen(sep, e);
                    var menu = new ContextMenu(); var styles = new MenuItem { Header = "Estilo do separador" };
                    foreach (var style in SeparatorStyles) AddMenuEntry(styles, style, (_, _) => { entry.SeparatorStyle = style; SaveSettings(); RenderItems(); });
                    menu.Items.Add(styles);
                    MenuItem(menu, "Configurações do Dock…", (_, _) => OpenSettings(settingsAnchor));
                    MenuItem(menu, "Duplicar separador", (_, _) =>
                    {
                        var sourceIndex = settings.Entries.IndexOf(entry);
                        if (sourceIndex < 0) return;
                        settings.Entries.Insert(sourceIndex + 1, new DockEntry
                        {
                            Name = entry.Name,
                            IsSeparator = true,
                            SeparatorStyle = entry.SeparatorStyle
                        });
                        SaveSettings(); ApplyAppearance(); RenderItems();
                    });
                    MenuItem(menu, "Remover item", (_, _) => RemoveDockEntry(entry));
                    ApplyMenuTheme(menu); menu.IsOpen = true; e.Handled = true;
                };
                DockItems.Children.Add(sep);
                var separatorFollow = new TranslateTransform();
                sep.RenderTransform = separatorFollow;
                var separatorGlow = new DropShadowEffect
                {
                    Color = GetPalette().Accent, BlurRadius = 7, ShadowDepth = 0,
                    Opacity = 0, RenderingBias = RenderingBias.Quality
                };
                sep.Child.Effect = separatorGlow;
                sep.MouseEnter += (_, _) =>
                {
                    if (dragEntry is null && !shiftDockDragPending && !contextMenuOpen && !rightClickMenuPending
                        && sep.Child.Effect is DropShadowEffect liveGlow)
                        liveGlow.Opacity = .35;
                };
                sep.MouseLeave += (_, _) => { if (sep.Child.Effect is DropShadowEffect liveGlow) liveGlow.Opacity = 0; };
                hoverVisuals.Add((sep, null, true, vertical ? sep.Height : sep.Width, false, null, null, null, separatorFollow, null, separatorGlow, null));
                continue;
            }
            var itemVertical = IsDockVerticallyArranged;
            var spacing = Math.Clamp(settings.ItemSpacing, 0, 16);
            var entryLayout = itemLayouts[entry];
            var itemButtonHeight = itemVertical ? entryLayout.ButtonHeight : sharedButtonHeight;
            var tipText = new TextBlock
            {
                Text = FormatDockLabel(entry.Name), Foreground = ParseLabelBrush(),
                FontFamily = new System.Windows.Media.FontFamily(settings.LabelFont),
                FontSize = Math.Clamp(settings.LabelFontSize, 8, 12),
                FontWeight = GetLabelFontWeight(), FontStyle = GetLabelFontStyle(),
                TextAlignment = TextAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center,
                TextWrapping = TextWrapping.WrapWithOverflow, TextTrimming = TextTrimming.None,
                MaxWidth = GetDockLabelMaxWidth(), MaxHeight = double.PositiveInfinity, ClipToBounds = false
            };
            if (settings.LabelShadow) tipText.Effect = new DropShadowEffect
            {
                Color = GetLabelShadowColor(), BlurRadius = 5, ShadowDepth = 2,
                Opacity = Math.Clamp(settings.LabelShadowOpacity, 0, 100) / 100d, RenderingBias = RenderingBias.Quality
            };
            if (settings.LabelBorder)
            {
                var underlineColor = GetPalette().Accent;
                var underlineAlpha = (byte)Math.Clamp((int)Math.Round(Math.Clamp(settings.LabelUnderlineOpacity, 0, 100) * 255 / 100d), 0, 255);
                tipText.TextDecorations = new TextDecorationCollection
                {
                    new TextDecoration(TextDecorationLocation.Underline,
                        new Pen(new SolidColorBrush(Color.FromArgb(underlineAlpha, underlineColor.R, underlineColor.G, underlineColor.B)), 1.2), 1, 0, 0)
                };
            }
            var tipOutlineColor = GetLabelOutlineColor();
            var tipOutlineAlpha = (byte)Math.Clamp((int)Math.Round(Math.Clamp(settings.LabelBorderOpacity, 0, 100) * 255 / 100d), 0, 255);
            var tipContainer = new Border
            {
                Background = GetLabelBackgroundBrush(),
                Opacity = Math.Clamp(settings.LabelOpacity, 0, 100) / 100d,
                BorderBrush = new SolidColorBrush(Color.FromArgb(tipOutlineAlpha, tipOutlineColor.R, tipOutlineColor.G, tipOutlineColor.B)),
                // Keep the outline's layout space stable at 0% opacity so that
                // changing its opacity never nudges the caption popup.
                BorderThickness = settings.LabelOutline ? new Thickness(1) : new Thickness(0),
                CornerRadius = new CornerRadius(6), Padding = new Thickness(6, 2, 6, 2),
                HorizontalAlignment = HorizontalAlignment.Center, Child = tipText, ClipToBounds = false,
                MaxHeight = double.PositiveInfinity, IsHitTestVisible = false
            };
            var nameTip = new ToolTip
            {
                Content = tipContainer, Background = Brushes.Transparent, BorderBrush = Brushes.Transparent,
                BorderThickness = new Thickness(0), Padding = new Thickness(0), HorizontalContentAlignment = HorizontalAlignment.Center,
                Placement = System.Windows.Controls.Primitives.PlacementMode.Relative,
                HorizontalOffset = 0, VerticalOffset = 4, StaysOpen = true,
                Opacity = Math.Clamp(settings.LabelOpacity, 0, 100) / 100d
            };
            var button = new Button { Style = (Style)FindResource("DockButton"), ToolTip = settings.ShowShortcutNamePopups ? nameTip : null, Tag = entry,
                Width = entryLayout.ButtonWidth, Height = itemButtonHeight, Padding = new Thickness(0), ClipToBounds = false,
                Margin = itemVertical ? new Thickness(0, spacing, 0, spacing) : new Thickness(spacing, 0, spacing, 0),
                Visibility = entry.DockletType == "Relógio" && !settings.ShowClock ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible };
            var stack = new StackPanel { Height = itemButtonHeight, VerticalAlignment = VerticalAlignment.Top };
            FrameworkElement tooltipTarget = button;
            var itemPath = File.Exists(entry.Path) || Directory.Exists(entry.Path) ? entry.Path : ResolveShortcutBackup(entry.ShortcutBackupPath) ?? entry.Path;
            var iconSource = string.IsNullOrWhiteSpace(entry.IconPath) ? itemPath : entry.IconPath;
            BitmapSource? appIcon = null;
            if (entry.DockletType.Length == 0 && !string.IsNullOrWhiteSpace(iconSource))
            {
                var extension = System.IO.Path.GetExtension(iconSource).ToLowerInvariant();
                appIcon = new[] { ".png", ".jpg", ".jpeg", ".bmp", ".ico" }.Contains(extension) ? GetImage(iconSource) : GetAppIcon(iconSource, string.IsNullOrWhiteSpace(entry.IconPath) ? 0 : entry.IconIndex);
                if (appIcon is null && !string.IsNullOrWhiteSpace(entry.IconPath)) appIcon = GetAppIcon(entry.IconPath, entry.IconIndex);
            }
            Border? clockSurface = null;
            var clockFontSize = Math.Max(11, settings.IconSize * .34);
            var shortcutTarget = System.IO.Path.GetExtension(itemPath).Equals(".lnk", StringComparison.OrdinalIgnoreCase)
                ? ResolveShortcutTarget(itemPath)
                : null;
            var isDefaultFolderIcon = string.IsNullOrWhiteSpace(entry.IconPath)
                && (Directory.Exists(itemPath) || (!string.IsNullOrWhiteSpace(shortcutTarget) && Directory.Exists(shortcutTarget)));
            UIElement iconVisual = entry.DockletType == "Relógio"
                ? new TextBlock { Text = GetClockText(), FontSize = clockFontSize, Foreground = new SolidColorBrush(GetPalette().Accent), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Center, Tag = entry }
                : entry.DockletType == "Lixeira"
                    ? new TextBlock { Text = "♲", FontSize = settings.IconSize * .56, Foreground = new SolidColorBrush(GetPalette().Accent), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
                    : isDefaultFolderIcon
                        ? CreateThemedFolderIcon()
                    : appIcon != null
                        ? CreateDockIconImage(appIcon)
                        : new TextBlock { Text = string.IsNullOrWhiteSpace(entry.Path) ? "＋" : GetGlyph(entry), FontSize = settings.IconSize * .53, Foreground = new SolidColorBrush(GetPalette().Accent), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Center };
            iconVisual.Opacity = RestingIconOpacity;
            DropShadowEffect? hoverGlow = null;
            if (HoverUsesGlow)
            {
                hoverGlow = new DropShadowEffect
                {
                    Color = GetPalette().Accent,
                    BlurRadius = Math.Clamp(settings.IconSize * .58, 12, 34),
                    ShadowDepth = 0,
                    Opacity = 0,
                    RenderingBias = RenderingBias.Quality
                };
                iconVisual.Effect = hoverGlow;
            }
            var iconScaleTransform = new ScaleTransform(1, 1);
            if (entry.DockletType == "Relógio")
            {
                iconVisual.RenderTransform = iconScaleTransform;
                iconVisual.RenderTransformOrigin = itemVertical
                    ? new Point(DockLayoutEdge == "Esquerda" ? 0 : 1, .5)
                    : new Point(.5, DockLayoutEdge == "Superior" ? 0 : 1);
                var clockMeasure = new TextBlock { Text = settings.ClockShowSeconds ? "88:88:88" : "88:88", FontSize = clockFontSize, FontFamily = new System.Windows.Media.FontFamily("Segoe UI") };
                clockMeasure.Measure(new Size(1000, 100));
                clockSurface = new Border { MinWidth = Math.Ceiling(clockMeasure.DesiredSize.Width + 10), Padding = new Thickness(3, 2, 3, 2), CornerRadius = new CornerRadius(7), Background = Brushes.Transparent, BorderBrush = Brushes.Transparent, BorderThickness = new Thickness(1), Child = iconVisual, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                clockSurface.MouseEnter += (_, _) =>
                {
                    if (dragEntry is not null || shiftDockDragPending) return;
                    var clockAccent = GetPalette().Accent;
                    clockSurface.Background = new SolidColorBrush(Color.FromArgb(19, clockAccent.R, clockAccent.G, clockAccent.B));
                    clockSurface.BorderBrush = new SolidColorBrush(Color.FromArgb(38, clockAccent.R, clockAccent.G, clockAccent.B));
                };
                clockSurface.MouseLeave += (_, _) =>
                {
                    clockSurface.Background = Brushes.Transparent;
                    clockSurface.BorderBrush = Brushes.Transparent;
                };
                dockletDragVisuals[entry] = clockSurface;
                tooltipTarget = clockSurface;
                var clockSlot = new Grid { Width = entryLayout.ButtonWidth, Height = itemVertical || DockLayoutEdge != "Superior" ? itemButtonHeight : settings.IconSize + 2, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, ClipToBounds = false };
                clockSurface.HorizontalAlignment = HorizontalAlignment.Center;
                clockSlot.Children.Add(clockSurface);
                stack.Children.Add(clockSlot);
            }
            else
            {
                var iconHostSize = settings.IconSize;
                var auraRadius = Math.Clamp(iconHostSize * .28, 7, 14);
                var iconHost = new Border { Width = iconHostSize, Height = iconHostSize, CornerRadius = new CornerRadius(auraRadius), Background = Brushes.Transparent, BorderBrush = Brushes.Transparent, BorderThickness = new Thickness(0), Child = iconVisual, SnapsToDevicePixels = false, UseLayoutRounding = false, RenderTransform = iconScaleTransform };
                if (entry.DockletType == "Lixeira") dockletDragVisuals[entry] = iconHost;
                iconHost.RenderTransformOrigin = itemVertical
                    ? new Point(DockLayoutEdge == "Esquerda" ? 0 : 1, .5)
                    : new Point(.5, DockLayoutEdge == "Superior" ? 0 : 1);
                if (settings.HoverIconAura)
                {
                    iconHost.MouseEnter += (_, _) =>
                    {
                        if (dragEntry is not null || shiftDockDragPending) return;
                        var aura = GetPalette().Accent;
                        iconHost.Background = new SolidColorBrush(Color.FromArgb(36, aura.R, aura.G, aura.B));
                        iconHost.BorderBrush = new SolidColorBrush(Color.FromArgb(55, aura.R, aura.G, aura.B));
                        iconHost.BorderThickness = new Thickness(1);
                    };
                    iconHost.MouseLeave += (_, _) => { iconHost.Background = Brushes.Transparent; iconHost.BorderBrush = Brushes.Transparent; iconHost.BorderThickness = new Thickness(0); };
                }
                tooltipTarget = iconHost;
                // Keep one DIP of clear space around the icon cell. The tiny
                // running-state glyph sits at its upper edge; this inset
                // prevents WPF/DPI rounding from cropping it on any dock edge.
                var iconSlot = new Grid { Width = settings.IconSize, Height = settings.IconSize, Margin = new Thickness(0, 1, 0, 1), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, ClipToBounds = false };
                iconSlot.Children.Add(iconHost);
                if (settings.RunningIndicators && entry.DockletType.Length == 0)
                {
                    var runningDot = new System.Windows.Shapes.Path
                    {
                        // Inset the painted shape inside its layout bounds. A
                        // marker touching its bounds can be clipped by fractional
                        // DPI rounding when the dock is attached to a screen edge.
                        Width = 8,
                        Height = 8,
                        Data = new EllipseGeometry(new Rect(1.5, 1.5, 5, 5)),
                        Fill = new SolidColorBrush(Color.FromRgb(75, 163, 255)),
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Top,
                        // Anchor every state near the top-center. The inset
                        // geometry keeps its full painted shape visible.
                        Margin = new Thickness(0, 1, 0, 0),
                        SnapsToDevicePixels = true,
                        UseLayoutRounding = true,
                        IsHitTestVisible = false,
                        Visibility = Visibility.Collapsed,
                        ToolTip = settings.ShowToolTips ? Translate("Mostra o estado do aplicativo: aberto, minimizado ou em segundo plano.") : null
                    };
                    iconSlot.Children.Add(runningDot);
                    runningIndicatorDots[entry] = runningDot;
                    var processName = GetEntryProcessName(entry);
                    if (!string.IsNullOrWhiteSpace(processName)) runningIndicatorProcessNames[entry] = processName;
                }
                stack.Children.Add(iconSlot);
            }
            var captionAnchor = tooltipTarget;
            TranslateTransform? labelFollowTransform = null;
            Border? labelContainer = null;
            Popup? labelPopup = null;
            if (settings.ShowLabels && entry.DockletType != "Relógio")
            {
                var label = new TextBlock
                {
                    Text = FormatDockLabel(entry.Name), Foreground = ParseLabelBrush(),
                    FontSize = Math.Clamp(settings.LabelFontSize, 8, 12), FontWeight = GetLabelFontWeight(),
                    FontStyle = GetLabelFontStyle(), FontFamily = new System.Windows.Media.FontFamily(settings.LabelFont),
                    MaxWidth = GetDockLabelMaxWidth(),
                    TextWrapping = TextWrapping.WrapWithOverflow, TextTrimming = TextTrimming.None,
                    TextAlignment = TextAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center
                };
                System.Windows.Media.TextOptions.SetTextFormattingMode(label, TextFormattingMode.Display);
                System.Windows.Media.TextOptions.SetTextRenderingMode(label, TextRenderingMode.Grayscale);
                System.Windows.Media.TextOptions.SetTextHintingMode(label, TextHintingMode.Fixed);
                if (settings.LabelShadow) label.Effect = new DropShadowEffect
                {
                    Color = GetLabelShadowColor(),
                    BlurRadius = 5, ShadowDepth = 2,
                    Opacity = Math.Clamp(settings.LabelShadowOpacity, 0, 100) / 100d,
                    RenderingBias = RenderingBias.Quality
                };
                if (settings.LabelBorder)
                {
                    var underlineColor = GetPalette().Accent;
                    var underlineAlpha = (byte)Math.Clamp((int)Math.Round(Math.Clamp(settings.LabelUnderlineOpacity, 0, 100) * 255 / 100d), 0, 255);
                    var underlineBrush = new SolidColorBrush(Color.FromArgb(underlineAlpha, underlineColor.R, underlineColor.G, underlineColor.B));
                    var underline = new TextDecoration(TextDecorationLocation.Underline, new Pen(underlineBrush, 1.2), 1, 0, 0);
                    label.TextDecorations = new TextDecorationCollection { underline };
                }
                label.SnapsToDevicePixels = true; label.UseLayoutRounding = true;
                var labelBackgroundBrush = GetLabelBackgroundBrush();
                var labelBorderColor = GetLabelOutlineColor();
                var labelBorderAlpha = (byte)Math.Clamp((int)Math.Round(Math.Clamp(settings.LabelBorderOpacity, 0, 100) * 255 / 100d), 0, 255);
                labelContainer = new Border
                {
                    Background = labelBackgroundBrush,
                    Opacity = Math.Clamp(settings.LabelOpacity, 0, 100) / 100d,
                    BorderBrush = new SolidColorBrush(Color.FromArgb(labelBorderAlpha, labelBorderColor.R, labelBorderColor.G, labelBorderColor.B)),
                    // Keep the outline's layout space stable at 0% opacity so that
                    // changing its opacity never nudges the caption popup.
                    BorderThickness = settings.LabelOutline ? new Thickness(1) : new Thickness(0),
                    CornerRadius = new CornerRadius(6), Padding = new Thickness(6, 2, 6, 2),
                    HorizontalAlignment = HorizontalAlignment.Center, Child = label, IsHitTestVisible = false,
                    ClipToBounds = false, MaxHeight = double.PositiveInfinity
                };
                label.MaxHeight = double.PositiveInfinity;
                label.ClipToBounds = false;
                labelPopup = new Popup
                {
                    Child = labelContainer, PlacementTarget = button,
                    Placement = System.Windows.Controls.Primitives.PlacementMode.Relative,
                    AllowsTransparency = true, StaysOpen = true, Focusable = false,
                    IsHitTestVisible = false, Tag = captionAnchor
                };
                labelPopup.Opened += (_, _) =>
                {
                    RefreshFixedCaptionPlacement(labelPopup);
                    SynchronizeCaptionWindowZOrder(labelPopup.Child as Visual);
                };
                fixedLabelPopups.Add(labelPopup);
                button.Loaded += (_, _) => labelPopup.IsOpen = settings.ShowLabels && !isHidden;
            }
            var popupAnchor = labelContainer ?? tooltipTarget;
            if (labelContainer is not null) tooltipTarget = labelContainer;
            nameTip.PlacementTarget = button;
            nameTip.Opened += (_, _) =>
            {
                UpdateShortcutNamePopupPlacement(button, popupAnchor, nameTip, labelPopup);
                SynchronizeCaptionWindowZOrder(nameTip);
            };
            button.Content = stack; button.Click += (_, _) => QueueIconLaunch(button); button.MouseRightButtonUp += EntryMenu;
            button.PreviewMouseDoubleClick += (_, e) =>
            {
                if (entry.DockletType.Length != 0) return;
                pendingIconClickTimer?.Stop(); pendingIconClickButton = null;
                e.Handled = true;
                EditIconImage(entry);
            };
            // Open explicitly so WPF's tooltip service cannot dismiss the
            // temporary caption during pointer movement within the icon.
            ToolTipService.SetIsEnabled(button, false);
            button.MouseEnter += (_, _) =>
            {
                Panel.SetZIndex(button, 10);
            };
            button.MouseLeave += (_, _) => Panel.SetZIndex(button, 0);
            // Track the transformed icon hit area itself, not the unscaled
            // button rectangle, so the caption stays open over the enlarged
            // portion of the icon and closes only after leaving the icon.
            captionAnchor.MouseEnter += (_, _) =>
            {
                if (settings.ShowShortcutNamePopups && dragEntry is null && !shiftDockDragPending)
                    OpenShortcutNameTip(nameTip);
            };
            captionAnchor.MouseLeave += (_, _) => CloseShortcutNameTip(nameTip);
            if (clockSurface is not null)
            {
                clockSurface.Background = Brushes.Transparent;
            }
            button.PreviewMouseLeftButtonDown += BeginEntryDrag;
            DockItems.Children.Add(button);
            hoverVisuals.Add((button, iconScaleTransform, false, itemVertical ? button.Height : button.Width, entry.DockletType == "Relógio", labelFollowTransform, nameTip, popupAnchor, null, iconVisual, hoverGlow, labelPopup));
        }
        RefreshRunningIndicators();
    }

    private SolidColorBrush ParseLabelBrush()
    {
        return new SolidColorBrush(GetLabelTextColor());
    }

    private Color GetLabelTextColor()
        => settings.LabelColorCustom
            ? ParseLabelColor(settings.LabelColor, Color.FromRgb(228, 235, 240))
            : GetPalette().Accent;

    private void SynchronizeCaptionWindowZOrder(Visual? visual)
    {
        if (visual is null) return;
        try
        {
            if (PresentationSource.FromVisual(visual) is not HwndSource source || source.Handle == IntPtr.Zero) return;
            var insertAfter = Topmost ? new IntPtr(-1) : new IntPtr(-2); // HWND_TOPMOST / HWND_NOTOPMOST
            const uint flags = 0x0001 | 0x0002 | 0x0010 | 0x0200; // no size, move, activation, or owner z-order change
            SetWindowPos(source.Handle, insertAfter, 0, 0, 0, 0, flags);
        }
        catch { }
    }

    private void SynchronizeOpenCaptionZOrder()
    {
        foreach (var popup in fixedLabelPopups.Where(popup => popup.IsOpen))
            SynchronizeCaptionWindowZOrder(popup.Child as Visual);
        foreach (var tip in hoverVisuals.Select(visual => visual.NameTip).OfType<ToolTip>().Where(tip => tip.IsOpen))
            SynchronizeCaptionWindowZOrder(tip);
    }

    private void RefreshDockThemeVisuals(Color previousAccent)
    {
        var accent = GetPalette().Accent;
        Brush Recolor(Brush brush)
        {
            if (brush is SolidColorBrush solid && solid.Color.R == previousAccent.R
                && solid.Color.G == previousAccent.G && solid.Color.B == previousAccent.B)
                return new SolidColorBrush(Color.FromArgb(solid.Color.A, accent.R, accent.G, accent.B));
            return brush;
        }
        for (var index = 0; index < hoverVisuals.Count; index++)
        {
            var visual = hoverVisuals[index];
            if (visual.Glow is { } glow)
            {
                if (glow.IsFrozen) glow = glow.Clone();
                glow.Color = accent;
                visual.Glow = glow;
            }
            if (visual.IsSeparator && visual.Slot is Border separator && separator.Tag is DockEntry entry)
            {
                var shape = CreateSeparator(entry, IsDockVerticallyArranged);
                shape.Effect = visual.Glow;
                separator.Child = shape;
            }
            else if (visual.IconVisual is { } icon)
            {
                if (icon is TextBlock glyph) glyph.Foreground = new SolidColorBrush(accent);
                else if (icon is Viewbox folder)
                {
                    var replacement = (Viewbox)CreateThemedFolderIcon();
                    var drawing = replacement.Child;
                    replacement.Child = null;
                    folder.Child = drawing;
                }
                if (visual.Glow is not null) icon.Effect = visual.Glow;
            }
            foreach (var label in FindVisualChildren<TextBlock>(visual.Slot))
                if (label.Text == "●") label.Foreground = new SolidColorBrush(accent);
            foreach (var border in FindVisualChildren<Border>(visual.Slot))
            {
                border.Background = Recolor(border.Background);
                border.BorderBrush = Recolor(border.BorderBrush);
            }
            hoverVisuals[index] = visual;
        }
        RefreshExistingDockLabels();
        RefreshOpenCaptionPlacements();
    }

    private Brush GetLabelBackgroundBrush()
    {
        var alpha = (byte)Math.Clamp((int)Math.Round(Math.Clamp(settings.LabelBackgroundOpacity, 0, 100) * 255 / 100d), 0, 255);
        return settings.LabelBackground
            ? new SolidColorBrush(Color.FromArgb(alpha, 7, 8, 11))
            : Brushes.Transparent;
    }

    private void RefreshExistingDockLabels()
    {
        var maxWidth = GetDockLabelMaxWidth();
        var foreground = ParseLabelBrush();
        var labelFont = new System.Windows.Media.FontFamily(settings.LabelFont);
        var fontSize = Math.Clamp(settings.LabelFontSize, 8, 12);
        var fontWeight = GetLabelFontWeight();
        var fontStyle = GetLabelFontStyle();
        var outlineColor = GetLabelOutlineColor();
        var outlineAlpha = (byte)Math.Clamp((int)Math.Round(Math.Clamp(settings.LabelBorderOpacity, 0, 100) * 255 / 100d), 0, 255);
        var underlineAlpha = (byte)Math.Clamp((int)Math.Round(Math.Clamp(settings.LabelUnderlineOpacity, 0, 100) * 255 / 100d), 0, 255);
        var underlineColor = GetPalette().Accent;
        var shadowColor = GetLabelShadowColor();
        var background = GetLabelBackgroundBrush();

        foreach (var popup in fixedLabelPopups)
        {
            if (popup.Child is not Border container || container.Child is not TextBlock label) continue;
            label.FontFamily = labelFont;
            label.FontSize = fontSize;
            label.FontWeight = fontWeight;
            label.FontStyle = fontStyle;
            label.Foreground = foreground;
            label.TextTrimming = TextTrimming.None;
            // Give the caption the available screen width. A per-icon width
            // caused long names to wrap in the middle of words.
            label.MaxWidth = maxWidth;
            label.TextDecorations = settings.LabelBorder
                ? new TextDecorationCollection { new TextDecoration(TextDecorationLocation.Underline, new Pen(new SolidColorBrush(Color.FromArgb(underlineAlpha, underlineColor.R, underlineColor.G, underlineColor.B)), 1.2), 1, 0, 0) }
                : null;
            label.Effect = settings.LabelShadow
                ? new DropShadowEffect { Color = shadowColor, BlurRadius = 5, ShadowDepth = 2, Opacity = Math.Clamp(settings.LabelShadowOpacity, 0, 100) / 100d, RenderingBias = RenderingBias.Quality }
                : null;
            container.Background = background;
            container.Opacity = Math.Clamp(settings.LabelOpacity, 0, 100) / 100d;
            container.BorderBrush = new SolidColorBrush(Color.FromArgb(outlineAlpha, outlineColor.R, outlineColor.G, outlineColor.B));
            container.BorderThickness = settings.LabelOutline ? new Thickness(1) : new Thickness(0);
            label.InvalidateMeasure();
            container.InvalidateMeasure();
            popup.InvalidateMeasure();
            if (popup.IsOpen) popup.UpdateLayout();
        }

        foreach (var visual in hoverVisuals)
        {
            if (visual.NameTip?.Content is not Border tipContainer || tipContainer.Child is not TextBlock tipText) continue;
            tipText.FontFamily = labelFont;
            tipText.FontSize = fontSize;
            tipText.FontWeight = fontWeight;
            tipText.FontStyle = fontStyle;
            tipText.Foreground = foreground;
            tipText.TextTrimming = TextTrimming.None;
            tipText.MaxWidth = maxWidth;
            tipText.TextWrapping = TextWrapping.WrapWithOverflow;
            visual.NameTip.Opacity = Math.Clamp(settings.LabelOpacity, 0, 100) / 100d;
            tipText.TextDecorations = settings.LabelBorder
                ? new TextDecorationCollection { new TextDecoration(TextDecorationLocation.Underline, new Pen(new SolidColorBrush(Color.FromArgb(underlineAlpha, underlineColor.R, underlineColor.G, underlineColor.B)), 1.2), 1, 0, 0) }
                : null;
            tipText.Effect = settings.LabelShadow
                ? new DropShadowEffect { Color = shadowColor, BlurRadius = 5, ShadowDepth = 2, Opacity = Math.Clamp(settings.LabelShadowOpacity, 0, 100) / 100d, RenderingBias = RenderingBias.Quality }
                : null;
            tipContainer.Background = background;
            tipContainer.Opacity = Math.Clamp(settings.LabelOpacity, 0, 100) / 100d;
            tipContainer.BorderBrush = new SolidColorBrush(Color.FromArgb(outlineAlpha, outlineColor.R, outlineColor.G, outlineColor.B));
            tipContainer.BorderThickness = settings.LabelOutline ? new Thickness(1) : new Thickness(0);
            tipText.InvalidateMeasure();
            tipContainer.InvalidateMeasure();
            visual.NameTip.InvalidateMeasure();
            if (visual.NameTip.IsOpen && visual.PopupAnchor is not null)
            {
                visual.NameTip.UpdateLayout();
                UpdateShortcutNamePopupPlacement(visual.Slot, visual.PopupAnchor, visual.NameTip, visual.FixedLabelPopup);
            }
        }
    }

    private static Color ParseLabelColor(string value, Color fallback)
    {
        try { return (Color)ColorConverter.ConvertFromString(value); }
        catch { return fallback; }
    }

    private Color GetLabelOutlineColor()
        => settings.LabelBorderColorCustom
            ? ParseLabelColor(settings.LabelBorderColor, GetPalette().Accent)
            : GetPalette().Accent;

    private Color GetLabelShadowColor()
        => settings.LabelShadowColorCustom
            ? ParseLabelColor(settings.LabelShadowColor, GetPalette().Accent)
            : GetPalette().Accent;

    private static bool TryParseLabelColor(string value, out Color color)
    {
        try
        {
            color = (Color)ColorConverter.ConvertFromString(value);
            return true;
        }
        catch
        {
            color = Colors.Transparent;
            return false;
        }
    }

    private Window CreateLabelPickerWindow(Window owner, string title, double width, double height, out StackPanel body)
    {
        var palette = GetPalette();
        var dark = new SolidColorBrush(Color.FromRgb(12, 15, 20));
        var panel = new SolidColorBrush(Color.FromRgb(20, 25, 32));
        var text = new SolidColorBrush(Color.FromRgb(224, 231, 236));
        var muted = new SolidColorBrush(Color.FromRgb(145, 160, 170));
        var accentSoft = new SolidColorBrush(Color.FromArgb(62, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        var window = new Window
        {
            Title = title, Width = width, Height = height, Owner = owner,
            WindowStartupLocation = WindowStartupLocation.Manual, WindowStyle = WindowStyle.None,
            ResizeMode = ResizeMode.NoResize, ShowInTaskbar = false, Topmost = true,
            Tag = "NocturneDock.LabelPicker",
            Background = dark, Foreground = text
        };
        window.Resources[typeof(ScrollBar)] = CreateModernScrollBarStyle(palette.Accent);
        window.Resources[SystemColors.WindowBrushKey] = panel;
        window.Resources[SystemColors.WindowTextBrushKey] = text;
        window.Resources[SystemColors.ControlBrushKey] = panel;
        window.Resources[SystemColors.ControlTextBrushKey] = text;
        window.Resources[SystemColors.HighlightBrushKey] = accentSoft;
        window.Resources[SystemColors.HighlightTextBrushKey] = text;
        window.Resources["SettingsAccent"] = new SolidColorBrush(palette.Accent);
        window.Resources["SettingsAccentHighlight"] = new SolidColorBrush(Color.FromArgb(30, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        window.Resources["SettingsAccentSelected"] = accentSoft;
        WindowChrome.SetWindowChrome(window, new WindowChrome
        {
            CaptionHeight = 36, ResizeBorderThickness = new Thickness(0),
            CornerRadius = new CornerRadius(12), GlassFrameThickness = new Thickness(0),
            UseAeroCaptionButtons = false
        });

        var frame = new Border
        {
            Background = dark,
            BorderBrush = new SolidColorBrush(Color.FromArgb(105, palette.Accent.R, palette.Accent.G, palette.Accent.B)),
            BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(1),
            Tag = "LabelPickerFrame"
        };
        var root = new DockPanel { Margin = new Thickness(12, 0, 12, 12) };
        frame.Child = root;
        window.Content = frame;
        var titleBar = new Grid { Height = 36, Margin = new Thickness(3, 0, 3, 6), Background = Brushes.Transparent };
        titleBar.ColumnDefinitions.Add(new ColumnDefinition());
        titleBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var titleText = new TextBlock
        {
            Text = title, Foreground = new SolidColorBrush(palette.Accent), FontWeight = FontWeights.SemiBold,
            FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0),
            Tag = "LabelPickerTitle"
        };
        titleBar.Children.Add(titleText);
        var close = new Button
        {
            Content = "×", Width = 26, Height = 26, Margin = new Thickness(0, 0, 2, 0),
            Background = new SolidColorBrush(Color.FromArgb(55, 235, 75, 88)),
            Foreground = new SolidColorBrush(Color.FromRgb(255, 160, 168)),
            BorderBrush = new SolidColorBrush(Color.FromArgb(95, 235, 75, 88)),
            BorderThickness = new Thickness(1), Padding = new Thickness(0), FontSize = 15, Cursor = Cursors.Hand,
            Focusable = false
        };
        var closeTemplate = new ControlTemplate(typeof(Button));
        var closeFace = new FrameworkElementFactory(typeof(Border));
        closeFace.Name = "CloseFace";
        closeFace.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
        closeFace.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
        closeFace.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
        closeFace.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
        var closeContent = new FrameworkElementFactory(typeof(ContentPresenter));
        closeContent.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        closeContent.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
        closeFace.AppendChild(closeContent); closeTemplate.VisualTree = closeFace;
        var closeHover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
        closeHover.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(145, 235, 75, 88)), "CloseFace"));
        closeHover.Setters.Add(new Setter(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(210, 255, 105, 115)), "CloseFace"));
        closeTemplate.Triggers.Add(closeHover);
        close.Template = closeTemplate;
        close.Click += (_, _) => window.Close();
        Grid.SetColumn(close, 1); titleBar.Children.Add(close);
        titleBar.MouseLeftButtonDown += (_, e) =>
        {
            if (e.ButtonState == MouseButtonState.Pressed) { try { window.DragMove(); } catch { } }
        };
        WindowChrome.SetIsHitTestVisibleInChrome(close, true);
        DockPanel.SetDock(titleBar, Dock.Top); root.Children.Add(titleBar);
        body = new StackPanel { Margin = new Thickness(1, 0, 1, 2) };
        root.Children.Add(body);
        PlaceLabelPickerWindow(window, owner);
        return window;
    }

    private void RefreshOpenLabelPickerThemes(Color accent)
    {
        var highlight = new SolidColorBrush(Color.FromArgb(43, accent.R, accent.G, accent.B));
        var selected = new SolidColorBrush(Color.FromArgb(76, accent.R, accent.G, accent.B));
        var selectedHover = new SolidColorBrush(Color.FromArgb(105, accent.R, accent.G, accent.B));
        foreach (var window in Application.Current.Windows.OfType<Window>()
                     .Where(candidate => Equals(candidate.Tag, "NocturneDock.LabelPicker")))
        {
            var accentBrush = new SolidColorBrush(accent);
            window.Resources["SettingsAccent"] = accentBrush;
            window.Resources["SettingsAccentHighlight"] = highlight;
            window.Resources["SettingsAccentSelected"] = selected;
            window.Resources["SettingsAccentSelectedHover"] = selectedHover;
            window.Resources[SystemColors.ControlLightBrushKey] = accentBrush;
            window.Resources[SystemColors.HighlightBrushKey] = selected;
            window.Resources[typeof(ScrollBar)] = CreateModernScrollBarStyle(accent);

            foreach (var element in FindSettingsChildren<DependencyObject>(window))
            {
                if (element is Border { Tag: "LabelPickerFrame" } frame)
                    frame.BorderBrush = new SolidColorBrush(Color.FromArgb(105, accent.R, accent.G, accent.B));
                else if (element is TextBlock { Tag: "LabelPickerTitle" } title)
                    title.Foreground = accentBrush;
                else if (!settings.LabelColorCustom && element is TextBox { Tag: "LabelFontColorEditor" } fontColorEditor)
                    fontColorEditor.Text = accent.ToString();
                else if (!settings.LabelShadowColorCustom && element is TextBox { Tag: "LabelShadowColorEditor" } shadowColorEditor)
                    shadowColorEditor.Text = accent.ToString();
                else if (!settings.LabelBorderColorCustom && element is TextBox { Tag: "LabelBorderColorEditor" } borderColorEditor)
                    borderColorEditor.Text = accent.ToString();

                switch (element)
                {
                    case ComboBox combo:
                        combo.Resources["SettingsAccent"] = accentBrush;
                        combo.Resources["SettingsAccentHighlight"] = highlight;
                        combo.Resources["SettingsAccentSelected"] = selected;
                        combo.Resources[SystemColors.ControlLightBrushKey] = accentBrush;
                        combo.Resources[SystemColors.HighlightBrushKey] = selected;
                        combo.Resources[typeof(ScrollBar)] = CreateModernScrollBarStyle(accent);
                        break;
                    case ListBox list:
                        list.Resources["SettingsAccent"] = accentBrush;
                        list.Resources["SettingsAccentHighlight"] = highlight;
                        list.Resources["SettingsAccentSelected"] = selected;
                        list.Resources["SettingsAccentSelectedHover"] = selectedHover;
                        list.Resources[typeof(ScrollBar)] = CreateModernScrollBarStyle(accent);
                        break;
                    case Slider slider:
                        slider.Foreground = accentBrush;
                        slider.Resources[SystemColors.ControlLightBrushKey] = accentBrush;
                        slider.Resources[SystemColors.HighlightBrushKey] = accentBrush;
                        var rail = Color.FromRgb(49, 59, 68);
                        var sliderStyle = new Style(typeof(Slider));
                        sliderStyle.Setters.Add(new Setter(Control.TemplateProperty, CreateSliderTemplate(accent, rail)));
                        slider.Style = sliderStyle;
                        break;
                    case TextBox textBox:
                        textBox.CaretBrush = accentBrush;
                        break;
                }
            }
        }
    }

    private void PlaceLabelPickerWindow(Window window, Window owner)
    {
        var area = GetWorkArea();
        var left = owner.Left + owner.Width + 8;
        if (left + window.Width > area.Right) left = owner.Left - window.Width - 8;
        var maxLeft = Math.Max(area.Left, area.Right - window.Width);
        var maxTop = Math.Max(area.Top, area.Bottom - window.Height);
        window.Left = Math.Clamp(left, area.Left, maxLeft);
        window.Top = Math.Clamp(owner.Top + owner.Height - window.Height, area.Top, maxTop);
    }

    private Button CreateLabelPickerButton(string title)
    {
        var accent = GetPalette().Accent;
        var idle = new SolidColorBrush(Color.FromArgb(42, 145, 158, 171));
        var border = new SolidColorBrush(Color.FromArgb(92, 145, 158, 171));
        var button = new Button
        {
            Content = Translate(title), Tag = title, Padding = new Thickness(12, 7, 12, 7),
            Margin = new Thickness(0, 4, 7, 4), Background = idle,
            Foreground = new SolidColorBrush(Color.FromRgb(225, 232, 238)),
            BorderBrush = border, BorderThickness = new Thickness(1), Cursor = Cursors.Hand
        };
        var template = new ControlTemplate(typeof(Button));
        var surface = new FrameworkElementFactory(typeof(Border));
        surface.Name = "PickerButtonSurface";
        surface.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
        surface.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
        surface.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
        surface.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
        var content = new FrameworkElementFactory(typeof(ContentPresenter));
        content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
        content.SetValue(ContentPresenter.MarginProperty, new TemplateBindingExtension(Control.PaddingProperty));
        surface.AppendChild(content); template.VisualTree = surface;
        var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
        hover.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("SettingsAccentHighlight"), "PickerButtonSurface"));
        hover.Setters.Add(new Setter(Border.BorderBrushProperty, new DynamicResourceExtension("SettingsAccent"), "PickerButtonSurface"));
        template.Triggers.Add(hover); button.Template = template;
        return button;
    }

    private Button CreateBackupActionButton(string title)
    {
        var button = CreateLabelPickerButton(title);
        button.Padding = new Thickness(12, 6, 12, 6);
        button.Margin = new Thickness(0);
        button.Background = new SolidColorBrush(Color.FromRgb(26, 35, 42));
        button.BorderBrush = Brushes.Transparent;
        button.SetResourceReference(Control.ForegroundProperty, "SettingsAccent");
        return button;
    }

    private static TextBox CreateBackupTimeInput(string value)
    {
        var input = new TextBox
        {
            Text = value, Tag = "AutomaticBackupTime", Width = 60, Height = 30, FontSize = 12,
            HorizontalAlignment = HorizontalAlignment.Left, TextAlignment = TextAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center, Padding = new Thickness(6, 0, 6, 0),
            Margin = new Thickness(0, 3, 0, 10), FocusVisualStyle = null,
            Background = new SolidColorBrush(Color.FromRgb(26, 35, 42)),
            Foreground = new SolidColorBrush(Color.FromRgb(218, 225, 230)),
            BorderBrush = new SolidColorBrush(Color.FromRgb(57, 70, 81)),
            BorderThickness = new Thickness(1), SelectionOpacity = 1
        };
        var formattingTime = false;
        var suppressAutoSeparator = false;
        input.PreviewKeyDown += (_, e) => suppressAutoSeparator = e.Key is Key.Back or Key.Delete;
        input.PreviewTextInput += (_, e) =>
        {
            suppressAutoSeparator = false;
            e.Handled = e.Text.Any(character => character < '0' || character > '9');
        };
        DataObject.AddPastingHandler(input, (_, _) => suppressAutoSeparator = false);
        input.TextChanged += (_, _) =>
        {
            if (formattingTime || suppressAutoSeparator) return;

            var currentText = input.Text;
            var digitsBeforeCaret = currentText.Take(input.CaretIndex).Count(character => character >= '0' && character <= '9');
            var digits = new string(currentText.Where(character => character >= '0' && character <= '9').Take(4).ToArray());
            var formatted = digits.Length < 2 ? digits : digits.Insert(2, ":");
            if (formatted == currentText) return;

            formattingTime = true;
            input.Text = formatted;
            input.CaretIndex = Math.Clamp(digitsBeforeCaret + (digitsBeforeCaret >= 2 && digits.Length >= 2 ? 1 : 0), 0, formatted.Length);
            formattingTime = false;
        };
        input.SetResourceReference(TextBox.CaretBrushProperty, "SettingsAccent");
        input.SetResourceReference(TextBox.SelectionBrushProperty, "SettingsAccentSelected");
        var surface = new FrameworkElementFactory(typeof(Border), "BackupTimeSurface");
        surface.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
        surface.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
        surface.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
        surface.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
        surface.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
        var content = new FrameworkElementFactory(typeof(ScrollViewer), "PART_ContentHost");
        content.SetValue(UIElement.FocusableProperty, false);
        surface.AppendChild(content);
        var template = new ControlTemplate(typeof(TextBox)) { VisualTree = surface };
        foreach (var property in new[] { UIElement.IsMouseOverProperty, UIElement.IsKeyboardFocusWithinProperty })
        {
            var highlight = new Trigger { Property = property, Value = true };
            highlight.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("SettingsAccentHighlight"), "BackupTimeSurface"));
            highlight.Setters.Add(new Setter(Border.BorderBrushProperty, new DynamicResourceExtension("SettingsAccent"), "BackupTimeSurface"));
            template.Triggers.Add(highlight);
        }
        var disabled = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
        disabled.Setters.Add(new Setter(UIElement.OpacityProperty, .45, "BackupTimeSurface"));
        template.Triggers.Add(disabled);
        input.Template = template;
        return input;
    }

    private Button CreateLabelColorSwatch(string colorValue, double size)
    {
        var accent = GetPalette().Accent;
        var button = new Button
        {
            Width = size, Height = size, Margin = new Thickness(0, 0, 6, 6), Padding = new Thickness(2),
            Background = Brushes.Transparent, BorderBrush = Brushes.Transparent, BorderThickness = new Thickness(1),
            Content = new Border
            {
                CornerRadius = new CornerRadius(5),
                Background = new SolidColorBrush(ParseLabelColor(colorValue, Colors.White)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(110, 180, 195, 208)),
                BorderThickness = new Thickness(1)
            },
            ToolTip = colorValue, Cursor = Cursors.Hand, Focusable = false
        };
        var template = new ControlTemplate(typeof(Button));
        var frame = new FrameworkElementFactory(typeof(Border));
        frame.Name = "SwatchFrame";
        frame.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
        frame.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
        frame.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
        frame.SetValue(Border.CornerRadiusProperty, new CornerRadius(7));
        frame.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
        var content = new FrameworkElementFactory(typeof(ContentPresenter));
        content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
        content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Stretch);
        frame.AppendChild(content); template.VisualTree = frame;
        var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
        hover.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("SettingsAccentHighlight"), "SwatchFrame"));
        hover.Setters.Add(new Setter(Border.BorderBrushProperty, new DynamicResourceExtension("SettingsAccent"), "SwatchFrame"));
        template.Triggers.Add(hover); button.Template = template;
        return button;
    }

    private TextBox CreateLabelPickerTextBox(string value, double width)
        => new()
        {
            Text = value, Width = width, Padding = new Thickness(9, 6, 9, 6),
            Background = new SolidColorBrush(Color.FromRgb(24, 30, 38)),
            Foreground = new SolidColorBrush(Color.FromRgb(226, 233, 239)),
            BorderBrush = new SolidColorBrush(Color.FromRgb(56, 69, 80)),
            BorderThickness = new Thickness(1), CaretBrush = new SolidColorBrush(GetPalette().Accent)
        };

    private void ShowLabelFontPicker(
        Window owner,
        Action<(string Family, string Style, double Size, string Color)> onLiveChange)
    {
        var window = CreateLabelPickerWindow(owner, "Selecionar fonte e cor", 450, 520, out var body);
        var labelBrush = new SolidColorBrush(Color.FromRgb(196, 207, 215));
        void AddCaption(string key, double top = 7)
            => body.Children.Add(new TextBlock { Text = Translate(key), Foreground = labelBrush, FontSize = 11, Margin = new Thickness(1, top, 0, 4) });

        AddCaption("Família da fonte", 2);
        var families = Fonts.SystemFontFamilies.Select(item => item.Source).Distinct(StringComparer.CurrentCultureIgnoreCase)
            .OrderBy(item => item, StringComparer.CurrentCultureIgnoreCase).ToArray();
        var familyList = new ListBox
        {
            Height = 126, Background = new SolidColorBrush(Color.FromRgb(18, 23, 30)),
            Foreground = new SolidColorBrush(Color.FromRgb(224, 231, 236)),
            BorderBrush = new SolidColorBrush(Color.FromRgb(52, 64, 74)), BorderThickness = new Thickness(1),
            Padding = new Thickness(3), ItemsSource = families
        };
        ScrollViewer.SetVerticalScrollBarVisibility(familyList, ScrollBarVisibility.Auto);
        ScrollViewer.SetHorizontalScrollBarVisibility(familyList, ScrollBarVisibility.Disabled);
        familyList.Resources[typeof(ScrollBar)] = CreateModernScrollBarStyle(GetPalette().Accent);
        var familyItemStyle = new Style(typeof(ListBoxItem));
        familyItemStyle.Setters.Add(new Setter(Control.ForegroundProperty, new SolidColorBrush(Color.FromRgb(224, 231, 236))));
        familyItemStyle.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(7, 4, 7, 4)));
        familyItemStyle.Setters.Add(new Setter(Control.FocusVisualStyleProperty, null));
        var familyItemTemplate = new ControlTemplate(typeof(ListBoxItem));
        var familyFrame = new FrameworkElementFactory(typeof(Border), "FamilyItemFrame");
        familyFrame.SetValue(Border.BackgroundProperty, Brushes.Transparent);
        familyFrame.SetValue(Border.CornerRadiusProperty, new CornerRadius(5));
        familyFrame.SetValue(Border.PaddingProperty, new Thickness(7, 4, 7, 4));
        var familyContent = new FrameworkElementFactory(typeof(ContentPresenter));
        familyContent.SetValue(ContentPresenter.ContentSourceProperty, "Content");
        familyContent.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
        familyContent.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
        familyFrame.AppendChild(familyContent);
        familyItemTemplate.VisualTree = familyFrame;
        var hoveredFamily = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
        hoveredFamily.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("SettingsAccentHighlight"), "FamilyItemFrame"));
        familyItemTemplate.Triggers.Add(hoveredFamily);
        var selectedFamily = new Trigger { Property = ListBoxItem.IsSelectedProperty, Value = true };
        selectedFamily.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("SettingsAccentSelected"), "FamilyItemFrame"));
        familyItemTemplate.Triggers.Add(selectedFamily);
        var selectedHoveredFamily = new MultiTrigger();
        selectedHoveredFamily.Conditions.Add(new Condition(ListBoxItem.IsSelectedProperty, true));
        selectedHoveredFamily.Conditions.Add(new Condition(UIElement.IsMouseOverProperty, true));
        selectedHoveredFamily.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("SettingsAccentSelectedHover"), "FamilyItemFrame"));
        familyItemTemplate.Triggers.Add(selectedHoveredFamily);
        familyItemStyle.Setters.Add(new Setter(Control.TemplateProperty, familyItemTemplate));
        familyList.ItemContainerStyle = familyItemStyle;
        familyList.Resources["SettingsAccentHighlight"] = new SolidColorBrush(Color.FromArgb(43, GetPalette().Accent.R, GetPalette().Accent.G, GetPalette().Accent.B));
        familyList.Resources["SettingsAccentSelected"] = new SolidColorBrush(Color.FromArgb(76, GetPalette().Accent.R, GetPalette().Accent.G, GetPalette().Accent.B));
        familyList.Resources["SettingsAccentSelectedHover"] = new SolidColorBrush(Color.FromArgb(105, GetPalette().Accent.R, GetPalette().Accent.G, GetPalette().Accent.B));
        familyList.SelectedItem = families.FirstOrDefault(item => item.Equals(settings.LabelFont, StringComparison.CurrentCultureIgnoreCase))
            ?? families.FirstOrDefault(item => item.Equals("Segoe UI", StringComparison.CurrentCultureIgnoreCase));
        body.Children.Add(familyList);

        var fontStyles = new[] { "Regular", "Negrito", "Itálico", "Negrito e itálico" };
        var fontStyle = Combo(body, "Estilo da fonte", fontStyles,
            fontStyles.Contains(settings.LabelFontStyle) ? settings.LabelFontStyle : "Negrito");

        AddCaption("Tamanho da fonte");
        var sizeRow = new DockPanel { Margin = new Thickness(0, 0, 0, 2) };
        var fontSliderAccent = GetPalette().Accent;
        var fontSliderRail = Color.FromRgb(49, 59, 68);
        var fontSize = new Slider { Minimum = 1, Maximum = 10, SmallChange = .1, LargeChange = 1, TickFrequency = .1, IsSnapToTickEnabled = false, Value = LabelFontScaleFromPoints(settings.LabelFontSize), Foreground = new SolidColorBrush(fontSliderAccent), Background = new SolidColorBrush(fontSliderRail), Margin = new Thickness(0, 4, 8, 4) };
        var fontSliderStyle = new Style(typeof(Slider));
        fontSliderStyle.Setters.Add(new Setter(Control.TemplateProperty, CreateSliderTemplate(fontSliderAccent, fontSliderRail)));
        fontSize.Style = fontSliderStyle;
        var sizeValue = new TextBlock { Foreground = labelBrush, VerticalAlignment = VerticalAlignment.Center, MinWidth = 36, TextAlignment = TextAlignment.Right };
        DockPanel.SetDock(sizeValue, Dock.Right); sizeRow.Children.Add(sizeValue); sizeRow.Children.Add(fontSize); body.Children.Add(sizeRow);

        AddCaption("Cor da fonte");
        var colorRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 4) };
        var fontColor = CreateLabelPickerTextBox(GetLabelTextColor().ToString(), 112);
        fontColor.Tag = "LabelFontColorEditor";
        var colorPreview = new Border { Width = 31, Height = 31, Margin = new Thickness(8, 0, 0, 0), CornerRadius = new CornerRadius(7), BorderThickness = new Thickness(1), BorderBrush = new SolidColorBrush(Color.FromRgb(56, 69, 80)) };
        colorRow.Children.Add(fontColor); colorRow.Children.Add(colorPreview); body.Children.Add(colorRow);

        AddCaption("Pré-visualização da legenda");
        var previewText = new TextBlock { Text = "Nocturne Dock", Foreground = new SolidColorBrush(GetLabelTextColor()), TextAlignment = TextAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        var preview = new Border { Height = 58, Opacity = Math.Clamp(settings.LabelOpacity, 0, 100) / 100d, Background = new SolidColorBrush(Color.FromRgb(16, 20, 27)), BorderBrush = new SolidColorBrush(Color.FromArgb(70, GetPalette().Accent.R, GetPalette().Accent.G, GetPalette().Accent.B)), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Child = previewText };
        body.Children.Add(preview);

        var swatches = new WrapPanel { Width = 12 * (28 + 6), Margin = new Thickness(0, 5, 0, 2) };
        var lastLiveSelection = (settings.LabelFont, settings.LabelFontStyle,
            Math.Clamp(settings.LabelFontSize, 8, 12), GetLabelTextColor().ToString());
        void UpdatePreview()
        {
            var family = familyList.SelectedItem as string ?? "Segoe UI";
            var chosenStyle = ComboValue(fontStyle);
            var selectedSize = LabelFontPointsFromScale(fontSize.Value);
            var selectedScale = fontSize.Value;
            var selectedColor = ParseLabelColor(fontColor.Text, Color.FromRgb(228, 235, 240));
            sizeValue.Text = selectedScale.ToString("0.0", System.Globalization.CultureInfo.CurrentCulture);
            colorPreview.Background = new SolidColorBrush(selectedColor);
            previewText.FontFamily = new System.Windows.Media.FontFamily(family);
            previewText.FontWeight = chosenStyle.Contains("Negrito", StringComparison.OrdinalIgnoreCase) ? FontWeights.Bold : FontWeights.Normal;
            previewText.FontStyle = chosenStyle.Contains("Itálico", StringComparison.OrdinalIgnoreCase) ? FontStyles.Italic : FontStyles.Normal;
            previewText.FontSize = selectedSize;
            previewText.Foreground = new SolidColorBrush(selectedColor);
            preview.Opacity = Math.Clamp(settings.LabelOpacity, 0, 100) / 100d;
            if (!TryParseLabelColor(fontColor.Text, out var liveColor)) return;
            var selection = (family, chosenStyle, selectedSize, liveColor.ToString());
            if (selection != lastLiveSelection)
            {
                lastLiveSelection = selection;
                onLiveChange(selection);
            }
        }
        foreach (var sample in LabelPresetColors)
        {
            var swatch = CreateLabelColorSwatch(sample, 28);
            swatch.Click += (_, _) => { fontColor.Text = sample; UpdatePreview(); };
            swatches.Children.Add(swatch);
        }
        body.Children.Add(swatches);
        familyList.SelectionChanged += (_, _) => UpdatePreview(); fontStyle.SelectionChanged += (_, _) => UpdatePreview();
        fontSize.ValueChanged += (_, _) => UpdatePreview(); fontColor.TextChanged += (_, _) => UpdatePreview();
        UpdatePreview();

        var footer = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 9, 0, 0) };
        var ok = CreateLabelPickerButton("OK");
        ok.Margin = new Thickness(0, 4, 0, 4);
        ok.Click += (_, _) => window.Close();
        footer.Children.Add(ok); body.Children.Add(footer);
        window.Show();
        window.Activate();
    }

    private void ShowLabelColorPicker(Window owner, string titleKey, string initialColor, string editorTag, Action<string> onColorChanged)
    {
        var window = CreateLabelPickerWindow(owner, Translate(titleKey), 320, 205, out var body);
        var caption = new TextBlock { Text = Translate("Cor hexadecimal"), Foreground = new SolidColorBrush(Color.FromRgb(196, 207, 215)), FontSize = 11, Margin = new Thickness(0, 2, 0, 5) };
        body.Children.Add(caption);
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        var colorText = CreateLabelPickerTextBox(initialColor, 112);
        colorText.Tag = editorTag;
        var preview = new Border { Width = 34, Height = 31, Margin = new Thickness(8, 0, 0, 0), CornerRadius = new CornerRadius(7), BorderThickness = new Thickness(1), BorderBrush = new SolidColorBrush(Color.FromRgb(56, 69, 80)) };
        var selectedColor = ParseLabelColor(initialColor, GetPalette().Accent);
        row.Children.Add(colorText); row.Children.Add(preview); body.Children.Add(row);
        var swatches = new WrapPanel
        {
            Width = 6 * (28 + 6), HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 12, 0, 0)
        };
        var lastAppliedColor = selectedColor;
        void UpdateColorPreview()
        {
            if (!TryParseLabelColor(colorText.Text, out var parsedColor)) return;
            selectedColor = parsedColor;
            preview.Background = new SolidColorBrush(selectedColor);
            if (selectedColor == lastAppliedColor) return;
            lastAppliedColor = selectedColor;
            onColorChanged(selectedColor.ToString());
        }
        foreach (var sample in LabelPresetColors)
        {
            var swatch = CreateLabelColorSwatch(sample, 28);
            swatch.Click += (_, _) => colorText.Text = sample;
            swatches.Children.Add(swatch);
        }
        body.Children.Add(swatches); colorText.TextChanged += (_, _) => UpdateColorPreview(); UpdateColorPreview();
        window.Show();
        window.Activate();
    }

    private Image CreateDockIconImage(BitmapSource source)
    {
        source = NormalizeDockIconBounds(source);
        var image = new Image
        {
            // Reserve the same inset on every shortcut so resource icons with
            // unusual canvas bounds stay centered and cannot clip at the top.
            Source = source, Width = Math.Max(16, settings.IconSize - 8), Height = Math.Max(16, settings.IconSize - 8),
            Stretch = Stretch.Uniform, HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center, SnapsToDevicePixels = true, UseLayoutRounding = true
        };
        var scalingMode = settings.Quality switch
        {
            "Baixa (rápido)" => BitmapScalingMode.LowQuality,
            "Média" => BitmapScalingMode.Fant,
            _ => BitmapScalingMode.HighQuality
        };
        RenderOptions.SetBitmapScalingMode(image, scalingMode);
        return image;
    }

    private static BitmapSource NormalizeDockIconBounds(BitmapSource source)
    {
        try
        {
            // Executable icons often include different transparent padding.
            // Fit their visible artwork, rather than the whole source canvas,
            // into the common dock icon cell so adjacent shortcuts look
            // centered and similarly sized.
            var pixels = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
            var stride = checked(pixels.PixelWidth * 4);
            var data = new byte[checked(stride * pixels.PixelHeight)];
            pixels.CopyPixels(data, stride, 0);
            var left = pixels.PixelWidth;
            var top = pixels.PixelHeight;
            var right = -1;
            var bottom = -1;
            for (var y = 0; y < pixels.PixelHeight; y++)
            {
                var row = y * stride;
                for (var x = 0; x < pixels.PixelWidth; x++)
                {
                    if (data[row + x * 4 + 3] < 20) continue;
                    if (x < left) left = x;
                    if (x > right) right = x;
                    if (y < top) top = y;
                    if (y > bottom) bottom = y;
                }
            }
            if (right < left || bottom < top) return source;

            // Ignore tiny empty margins while retaining a little breathing
            // room, keeping the visible icon from touching its cell edges.
            var pad = Math.Max(1, (int)Math.Round(Math.Max(right - left + 1, bottom - top + 1) * .025));
            left = Math.Max(0, left - pad);
            top = Math.Max(0, top - pad);
            right = Math.Min(pixels.PixelWidth - 1, right + pad);
            bottom = Math.Min(pixels.PixelHeight - 1, bottom + pad);
            if (left == 0 && top == 0 && right == pixels.PixelWidth - 1 && bottom == pixels.PixelHeight - 1)
                return source;

            var cropped = new CroppedBitmap(pixels, new Int32Rect(left, top, right - left + 1, bottom - top + 1));
            if (cropped.CanFreeze) cropped.Freeze();
            return cropped;
        }
        catch { return source; }
    }

    private FrameworkElement CreateThemedFolderIcon()
    {
        var accent = GetPalette().Accent;
        static Color Mix(Color color, Color target, double amount) => Color.FromRgb(
            (byte)(color.R + (target.R - color.R) * amount),
            (byte)(color.G + (target.G - color.G) * amount),
            (byte)(color.B + (target.B - color.B) * amount));
        var backColor = Mix(accent, Colors.White, .18);
        var frontColor = Mix(accent, Colors.White, .04);
        var viewbox = new Viewbox { Width = Math.Max(20, settings.IconSize - 7), Height = Math.Max(20, settings.IconSize - 7), Stretch = Stretch.Uniform };
        var canvas = new Canvas { Width = 48, Height = 48 };
        var back = new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse("M5,13 C5,10.8 6.8,9 9,9 H19 C20.5,9 21.4,9.8 22.5,11.4 L24.4,14 H39 C41.2,14 43,15.8 43,18 V34.5 C43,37 41,39 38.5,39 H9.5 C7,39 5,37 5,34.5 Z"),
            Fill = new SolidColorBrush(backColor), Stroke = new SolidColorBrush(Mix(accent, Colors.White, .45)), StrokeThickness = 1.2
        };
        var front = new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse("M5.8,19 H42.2 L40,34.5 C39.7,36.5 38.1,38 36.1,38 H11.9 C9.9,38 8.3,36.5 8,34.5 Z"),
            Fill = new LinearGradientBrush(Mix(frontColor, Colors.White, .12), Mix(accent, Colors.Black, .18), 90),
            Stroke = new SolidColorBrush(Color.FromArgb(100, 255, 255, 255)), StrokeThickness = .7
        };
        canvas.Children.Add(back); canvas.Children.Add(front); viewbox.Child = canvas;
        return viewbox;
    }

    private static void AnimateScale(FrameworkElement element, double scale, int durationMilliseconds = 130)
    {
        var transform = element.RenderTransform as ScaleTransform;
        if (transform is null || transform.IsFrozen) { transform = new ScaleTransform(1, 1); element.RenderTransform = transform; }
        var duration = TimeSpan.FromMilliseconds(Math.Clamp(durationMilliseconds, 80, 700));
        var easing = new CubicEase { EasingMode = EasingMode.EaseOut };
        transform.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(scale, duration) { EasingFunction = easing });
        transform.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(scale, duration) { EasingFunction = easing });
    }

    private static string GetEntryProcessName(DockEntry entry)
    {
        try
        {
            // IconPath is commonly a .ico/PNG chosen by the user. Process
            // detection must follow the shortcut destination, not its artwork.
            var path = File.Exists(entry.Path) || Directory.Exists(entry.Path)
                ? entry.Path
                : ResolveShortcutBackup(entry.ShortcutBackupPath) ?? entry.Path;
            if (System.IO.Path.GetExtension(path).Equals(".lnk", StringComparison.OrdinalIgnoreCase))
            {
                var target = ResolveShortcutTarget(path);
                if (!string.IsNullOrWhiteSpace(target)
                    && System.IO.Path.GetExtension(target).Equals(".exe", StringComparison.OrdinalIgnoreCase))
                    return System.IO.Path.GetFileNameWithoutExtension(target);

                // Packaged Windows apps use an AppUserModelID in the .lnk and
                // legitimately have an empty WScript TargetPath. In that case
                // the display name often matches the app's process name.
                return System.IO.Path.GetFileNameWithoutExtension(entry.Name.Trim());
            }
            path = Environment.ExpandEnvironmentVariables(path.Trim().Trim('"'));
            if (!System.IO.Path.GetExtension(path).Equals(".exe", StringComparison.OrdinalIgnoreCase)) return "";
            return System.IO.Path.GetFileNameWithoutExtension(path);
        }
        catch { return ""; }
    }

    private static string? GetRunningExecutablePath(string displayName)
    {
        var processName = System.IO.Path.GetFileNameWithoutExtension(displayName.Trim());
        if (string.IsNullOrWhiteSpace(processName)) return null;
        try
        {
            foreach (var process in Process.GetProcessesByName(processName))
            {
                using (process)
                {
                    try
                    {
                        var executable = process.MainModule?.FileName;
                        if (!string.IsNullOrWhiteSpace(executable)
                            && System.IO.Path.GetExtension(executable).Equals(".exe", StringComparison.OrdinalIgnoreCase))
                            return executable;
                    }
                    catch { }
                }
            }
        }
        catch { }
        return null;
    }

    private static bool IsAccessDenied(Exception exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (current is UnauthorizedAccessException) return true;
            if (current is System.ComponentModel.Win32Exception { NativeErrorCode: 5 }) return true;
        }
        return false;
    }

    private void RefreshRunningIndicators()
    {
        if (refreshingRunningIndicators || !settings.RunningIndicators || runningIndicatorDots.Count == 0) return;
        refreshingRunningIndicators = true;
        var states = new Dictionary<string, RunningIndicatorState>(StringComparer.OrdinalIgnoreCase);
        void RecordState(Process process, RunningIndicatorState state)
        {
            var identities = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            AddRunningProcessIdentities(process, identities);
            foreach (var identity in identities)
            {
                if (!states.TryGetValue(identity, out var existing) || (int)state > (int)existing)
                    states[identity] = state;
            }
        }
        try
        {
            // Use top-level window state to distinguish a visible window from
            // a minimized one. Keep the callback short and inspect each process
            // only once so indicator refreshes do not interfere with hover.
            var visibleWindowStates = new Dictionary<uint, RunningIndicatorState>();
            EnumWindowsCallback collectWindows = (window, _) =>
            {
                if (IsWindowVisible(window) || IsIconic(window))
                {
                    GetWindowThreadProcessId(window, out var processId);
                    if (processId != 0)
                    {
                        var state = IsIconic(window) ? RunningIndicatorState.Minimized : RunningIndicatorState.Window;
                        if (!visibleWindowStates.TryGetValue(processId, out var existing) || (int)state > (int)existing)
                            visibleWindowStates[processId] = state;
                    }
                }
                return true;
            };
            EnumWindows(collectWindows, IntPtr.Zero);
            foreach (var (processId, state) in visibleWindowStates)
            {
                try
                {
                    using var process = Process.GetProcessById((int)processId);
                    RecordState(process, state);
                }
                catch { }
            }

            // A few apps keep their process alive in the notification area
            // without a visible top-level window. Mark those as background
            // activity, but only look up process names referenced by this dock.
            foreach (var processName in runningIndicatorProcessNames.Values
                .Where(name => !string.IsNullOrWhiteSpace(name)).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                try
                {
                    foreach (var process in Process.GetProcessesByName(System.IO.Path.GetFileNameWithoutExtension(processName)))
                    {
                        using (process) RecordState(process, RunningIndicatorState.Background);
                    }
                }
                catch { }
            }
        }
        catch { }
        finally { refreshingRunningIndicators = false; }

        foreach (var (entry, dot) in runningIndicatorDots)
        {
            var state = runningIndicatorProcessNames.TryGetValue(entry, out var processName)
                && states.TryGetValue(processName, out var detectedState)
                    ? detectedState
                    : RunningIndicatorState.None;
            if (state == RunningIndicatorState.None)
            {
                dot.Visibility = Visibility.Collapsed;
                continue;
            }

            var markerColor = state switch
            {
                RunningIndicatorState.Window => Color.FromRgb(80, 210, 138),
                RunningIndicatorState.Minimized => Color.FromRgb(255, 194, 70),
                _ => Color.FromRgb(245, 75, 90)
            };
            var markerGeometry = state switch
            {
                RunningIndicatorState.Window => (Width: 8d, Height: 8d, Geometry: (Geometry)new RectangleGeometry(new Rect(1.5, 1.5, 5, 5))),
                RunningIndicatorState.Minimized => (Width: 8d, Height: 8d, Geometry: (Geometry)new RectangleGeometry(new Rect(1.5, 3, 5, 2))),
                _ => (Width: 8d, Height: 8d, Geometry: (Geometry)Geometry.Parse("M4,1 L7,7 L1,7 Z"))
            };
            dot.Width = markerGeometry.Width;
            dot.Height = markerGeometry.Height;
            dot.Data = markerGeometry.Geometry;
            dot.Fill = new SolidColorBrush(markerColor);
            dot.Visibility = Visibility.Visible;
        }
    }

    private static void AddRunningProcessIdentities(Process process, HashSet<string> identities)
    {
        if (!string.IsNullOrWhiteSpace(process.ProcessName)) identities.Add(process.ProcessName);
        try
        {
            var executablePath = process.MainModule?.FileName;
            if (string.IsNullOrWhiteSpace(executablePath)) return;

            // Packaged desktop apps can expose a process name unrelated to the
            // Start menu shortcut label (for example, ChatGPT.exe inside the
            // OpenAI.Codex package). Add the package identity as an alias so a
            // .lnk whose shell target is an AppsFolder AUMID can still match.
            var pathParts = executablePath.Split(System.IO.Path.DirectorySeparatorChar, System.IO.Path.AltDirectorySeparatorChar);
            var windowsAppsIndex = Array.FindIndex(pathParts, part => part.Equals("WindowsApps", StringComparison.OrdinalIgnoreCase));
            if (windowsAppsIndex < 0 || windowsAppsIndex + 1 >= pathParts.Length) return;

            var packageName = pathParts[windowsAppsIndex + 1];
            var versionlessName = packageName.Split('_', 2)[0];
            if (string.IsNullOrWhiteSpace(versionlessName)) return;
            identities.Add(versionlessName);

            var publisherSeparator = versionlessName.LastIndexOf('.');
            if (publisherSeparator >= 0 && publisherSeparator + 1 < versionlessName.Length)
                identities.Add(versionlessName[(publisherSeparator + 1)..]);
        }
        catch (System.ComponentModel.Win32Exception) { }
        catch (InvalidOperationException) { }
        catch (System.ArgumentException) { }
    }

    private static readonly string[] SeparatorStyles = { "Muito Suave", "Suave", "Fina", "Média", "Pontilhado", "Bolinha", "Círculo", "Diamante", "Traço", "Brilho" };

    private FrameworkElement CreateSeparator(DockEntry entry, bool vertical)
    {
        var accent = new SolidColorBrush(GetPalette().Accent);
        var length = Math.Max(26, settings.IconSize - 4);
        FrameworkElement shape = entry.SeparatorStyle switch
        {
            "Muito Suave" or "Separador suave" => CreateSoftSeparator(vertical, length, GetPalette().Accent),
            "Suave" or "Linha suave" => new Border { Width = vertical ? length : 1, Height = vertical ? 1 : length, Background = new SolidColorBrush(Color.FromArgb(70, GetPalette().Accent.R, GetPalette().Accent.G, GetPalette().Accent.B)), CornerRadius = new CornerRadius(.5) },
            "Média" or "Linha média" or "Linha grossa" => new Border { Width = vertical ? length : 2, Height = vertical ? 2 : length, Background = accent, CornerRadius = new CornerRadius(1) },
            "Fina" or "Linha fina" => new Border { Width = vertical ? length : 1, Height = vertical ? 1 : length, Background = accent, CornerRadius = new CornerRadius(.5) },
            "Pontilhado" => DottedSeparator(vertical, accent),
            "Bolinha" => new Ellipse { Width = 6, Height = 6, Fill = accent },
            "Círculo" => new Ellipse { Width = 10, Height = 10, Stroke = accent, StrokeThickness = 1.5 },
            "Diamante" => new Polygon { Width = 9, Height = 9, Fill = accent, Points = new PointCollection { new(4.5,0), new(9,4.5), new(4.5,9), new(0,4.5) } },
            "Traço" => new Border { Width = vertical ? 12 : 2, Height = vertical ? 2 : 12, Background = accent, CornerRadius = new CornerRadius(2) },
            "Brilho" => new TextBlock { Text = "✧", FontSize = 16, Foreground = accent, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center },
            _ => new Border { Width = vertical ? length : 1, Height = vertical ? 1 : length, Background = new SolidColorBrush(Color.FromArgb(160, GetPalette().Accent.R, GetPalette().Accent.G, GetPalette().Accent.B)), CornerRadius = new CornerRadius(1) }
        };
        shape.HorizontalAlignment = HorizontalAlignment.Center; shape.VerticalAlignment = VerticalAlignment.Center;
        return shape;
    }

    private static FrameworkElement CreateSoftSeparator(bool vertical, int length, Color accent)
    {
        var gradient = new LinearGradientBrush
        {
            StartPoint = vertical ? new Point(0, 0) : new Point(0, 0),
            EndPoint = vertical ? new Point(1, 0) : new Point(0, 1)
        };
        gradient.GradientStops.Add(new GradientStop(Color.FromArgb(0, accent.R, accent.G, accent.B), 0));
        gradient.GradientStops.Add(new GradientStop(Color.FromArgb(24, accent.R, accent.G, accent.B), .12));
        gradient.GradientStops.Add(new GradientStop(Color.FromArgb(78, accent.R, accent.G, accent.B), .5));
        gradient.GradientStops.Add(new GradientStop(Color.FromArgb(24, accent.R, accent.G, accent.B), .88));
        gradient.GradientStops.Add(new GradientStop(Color.FromArgb(0, accent.R, accent.G, accent.B), 1));
        return new Border
        {
            Width = vertical ? length : 1,
            Height = vertical ? 1 : length,
            Background = gradient,
            CornerRadius = new CornerRadius(.5),
            SnapsToDevicePixels = true,
            UseLayoutRounding = true
        };
    }
    private static FrameworkElement DottedSeparator(bool vertical, Brush brush)
    {
        var panel = new StackPanel { Orientation = vertical ? Orientation.Horizontal : Orientation.Vertical, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        for (var n = 0; n < 3; n++) panel.Children.Add(new Ellipse { Width = 3, Height = 3, Fill = brush, Margin = new Thickness(1.5) });
        return panel;
    }

    private static string GetGlyph(DockEntry entry)
    {
        var ext = System.IO.Path.GetExtension(entry.Path).ToLowerInvariant();
        if (Directory.Exists(entry.Path)) return "▰";
        return ext switch { ".lnk" => "↗", ".url" => "◎", ".exe" => "◈", ".pdf" => "▤", ".png" or ".jpg" or ".jpeg" => "▧", _ => "✦" };
    }

    private static BitmapSource? GetAppIcon(string path, int iconIndex = 0, int resourceSize = 256)
    {
        try
        {
            var originalCacheKey = BuildFileCacheKey(path, iconIndex, resourceSize);
            if (originalCacheKey is not null && appIconCache.TryGetValue(originalCacheKey, out var cachedOriginal)) return cachedOriginal;
            if (System.IO.Path.GetExtension(path).Equals(".lnk", StringComparison.OrdinalIgnoreCase))
            {
                // Store apps and web apps often have no filesystem TargetPath;
                // their shortcut carries a standalone .ico in IconLocation.
                var shortcutIcon = GetShortcutIconImage(path);
                if (shortcutIcon is not null)
                {
                    if (originalCacheKey is not null) appIconCache[originalCacheKey] = shortcutIcon;
                    return shortcutIcon;
                }

                var target = ResolveShortcutTarget(path);
                // Never ask the shell for the .lnk's own icon: that includes the
                // shortcut-arrow overlay. If the shortcut is temporarily unreadable,
                // let the caller use its normal fallback glyph instead.
                if (string.IsNullOrWhiteSpace(target) || !File.Exists(target)) return null;
                path = target;
            }
            if (!File.Exists(path) && !Directory.Exists(path)) return null;
            var extension = System.IO.Path.GetExtension(path);
            if (new[] { ".exe", ".dll", ".icl", ".cpl" }.Contains(extension, StringComparer.OrdinalIgnoreCase))
            {
                var executableIcon = ExtractResourceIcon(path, iconIndex, resourceSize);
                if (executableIcon is not null)
                {
                    if (originalCacheKey is not null) appIconCache[originalCacheKey] = executableIcon;
                    return executableIcon;
                }
            }
            var shellImage = GetHighResolutionShellImage(path);
            if (shellImage is not null)
            {
                if (originalCacheKey is not null) appIconCache[originalCacheKey] = shellImage;
                return shellImage;
            }
            var info = new ShellFileInfo { DisplayName = string.Empty, TypeName = string.Empty };
            // Ask the shell for the target's native icon, including standard folder
            // artwork for directory shortcuts, without a shortcut-arrow overlay.
            if (SHGetFileInfo(path, 0, ref info, (uint)Marshal.SizeOf<ShellFileInfo>(), 0x100) == IntPtr.Zero || info.Icon == IntPtr.Zero) return null;
            try
            {
                var source = Imaging.CreateBitmapSourceFromHIcon(info.Icon, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                source.Freeze();
                if (originalCacheKey is not null) appIconCache[originalCacheKey] = source;
                return source;
            }
            finally { DestroyIcon(info.Icon); }
        }
        catch { return null; }
    }

    private static string? BuildFileCacheKey(string path, int iconIndex = 0, int resourceSize = 0)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            long ticks = File.Exists(path)
                ? File.GetLastWriteTimeUtc(path).Ticks
                : Directory.Exists(path) ? Directory.GetLastWriteTimeUtc(path).Ticks : -1;
            return ticks < 0 ? null : $"{path}|{iconIndex}|{resourceSize}|{ticks}";
        }
        catch { return null; }
    }

    private static string? ResolveShortcutTarget(string shortcutPath)
    {
        var cacheKey = BuildFileCacheKey(shortcutPath);
        if (cacheKey is not null && shortcutTargetCache.TryGetValue(cacheKey, out var cachedTarget)) return cachedTarget;
        object? shell = null;
        object? shortcut = null;
        try
        {
            var shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType is null) return null;
            shell = Activator.CreateInstance(shellType);
            if (shell is null) return null;
            shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { shortcutPath });
            if (shortcut is null) return null;
            var target = shortcut.GetType().InvokeMember("TargetPath", BindingFlags.GetProperty, null, shortcut, null) as string;
            var resolved = string.IsNullOrWhiteSpace(target) ? null : Environment.ExpandEnvironmentVariables(target);
            if (cacheKey is not null) shortcutTargetCache[cacheKey] = resolved;
            return resolved;
        }
        catch { return null; }
        finally
        {
            try { if (shortcut is not null && Marshal.IsComObject(shortcut)) Marshal.ReleaseComObject(shortcut); } catch { }
            try { if (shell is not null && Marshal.IsComObject(shell)) Marshal.ReleaseComObject(shell); } catch { }
        }
    }

    private static string? ResolveShortcutArguments(string shortcutPath)
    {
        object? shell = null;
        object? shortcut = null;
        try
        {
            var shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType is null) return null;
            shell = Activator.CreateInstance(shellType);
            if (shell is null) return null;
            shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { shortcutPath });
            if (shortcut is null) return null;
            return shortcut.GetType().InvokeMember("Arguments", BindingFlags.GetProperty, null, shortcut, null) as string ?? "";
        }
        catch { return null; }
        finally
        {
            try { if (shortcut is not null && Marshal.IsComObject(shortcut)) Marshal.ReleaseComObject(shortcut); } catch { }
            try { if (shell is not null && Marshal.IsComObject(shell)) Marshal.ReleaseComObject(shell); } catch { }
        }
    }

    private static string? ResolveShortcutWorkingDirectory(string shortcutPath)
    {
        object? shell = null;
        object? shortcut = null;
        try
        {
            var shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType is null) return null;
            shell = Activator.CreateInstance(shellType);
            if (shell is null) return null;
            shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { shortcutPath });
            if (shortcut is null) return null;
            var value = shortcut.GetType().InvokeMember("WorkingDirectory", BindingFlags.GetProperty, null, shortcut, null) as string;
            return string.IsNullOrWhiteSpace(value) ? null : Environment.ExpandEnvironmentVariables(value);
        }
        catch { return null; }
        finally
        {
            try { if (shortcut is not null && Marshal.IsComObject(shortcut)) Marshal.ReleaseComObject(shortcut); } catch { }
            try { if (shell is not null && Marshal.IsComObject(shell)) Marshal.ReleaseComObject(shell); } catch { }
        }
    }

    private static BitmapSource? GetShortcutIconImage(string shortcutPath)
    {
        object? shell = null;
        object? shortcut = null;
        try
        {
            var shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType is null) return null;
            shell = Activator.CreateInstance(shellType);
            if (shell is null) return null;
            shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { shortcutPath });
            if (shortcut is null) return null;
            var rawLocation = shortcut.GetType().InvokeMember("IconLocation", BindingFlags.GetProperty, null, shortcut, null) as string;
            if (string.IsNullOrWhiteSpace(rawLocation)) return null;
            var location = Environment.ExpandEnvironmentVariables(rawLocation.Trim().Trim('"'));
            var iconIndex = 0;
            var comma = location.LastIndexOf(',');
            if (comma >= 0 && int.TryParse(location[(comma + 1)..].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedIndex))
            {
                iconIndex = parsedIndex;
                location = location[..comma].Trim().Trim('"');
            }
            var iconFile = ResolveShortcutIconFile(shortcutPath, location);
            if (iconFile is null) return null;
            if (System.IO.Path.GetExtension(iconFile).Equals(".ico", StringComparison.OrdinalIgnoreCase)) return GetImage(iconFile);
            if (!new[] { ".exe", ".dll", ".icl", ".cpl" }.Contains(System.IO.Path.GetExtension(iconFile), StringComparer.OrdinalIgnoreCase)) return null;

            return ExtractResourceIcon(iconFile, Math.Max(0, iconIndex));
        }
        catch { return null; }
        finally
        {
            try { if (shortcut is not null && Marshal.IsComObject(shortcut)) Marshal.ReleaseComObject(shortcut); } catch { }
            try { if (shell is not null && Marshal.IsComObject(shell)) Marshal.ReleaseComObject(shell); } catch { }
        }
    }

    private static string? ResolveShortcutIconFile(string shortcutPath, string iconLocation)
    {
        if (string.IsNullOrWhiteSpace(iconLocation)) return null;
        var expanded = Environment.ExpandEnvironmentVariables(iconLocation.Trim().Trim('"'));
        var candidates = new List<string> { expanded };
        if (!System.IO.Path.IsPathRooted(expanded))
        {
            var shortcutDirectory = System.IO.Path.GetDirectoryName(shortcutPath);
            if (!string.IsNullOrWhiteSpace(shortcutDirectory)) candidates.Add(System.IO.Path.Combine(shortcutDirectory, expanded));
            if (!string.IsNullOrWhiteSpace(Environment.SystemDirectory)) candidates.Add(System.IO.Path.Combine(Environment.SystemDirectory, expanded));
            var windowsDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            if (!string.IsNullOrWhiteSpace(windowsDirectory))
            {
                candidates.Add(System.IO.Path.Combine(windowsDirectory, "System32", expanded));
                candidates.Add(System.IO.Path.Combine(windowsDirectory, expanded));
            }
            candidates.Add(System.IO.Path.Combine(AppContext.BaseDirectory, expanded));
        }

        foreach (var candidate in candidates)
        {
            try
            {
                if (File.Exists(candidate)) return System.IO.Path.GetFullPath(candidate);
            }
            catch { }
        }
        return null;
    }

    private static string CacheShortcutFile(string source)
    {
        try
        {
            var extension = System.IO.Path.GetExtension(source);
            if (!extension.Equals(".lnk", StringComparison.OrdinalIgnoreCase) && !extension.Equals(".url", StringComparison.OrdinalIgnoreCase)) return "";
            var cacheDirectory = System.IO.Path.Combine(AppContext.BaseDirectory, "Shortcuts");
            Directory.CreateDirectory(cacheDirectory);
            var fullSource = System.IO.Path.GetFullPath(source);
            var fullCache = System.IO.Path.GetFullPath(cacheDirectory) + System.IO.Path.DirectorySeparatorChar;
            if (fullSource.StartsWith(fullCache, StringComparison.OrdinalIgnoreCase))
                return System.IO.Path.GetRelativePath(AppContext.BaseDirectory, fullSource);
            var backup = System.IO.Path.Combine(cacheDirectory, Guid.NewGuid().ToString("N") + extension);
            File.Copy(fullSource, backup, false);
            return System.IO.Path.GetRelativePath(AppContext.BaseDirectory, backup);
        }
        catch { return ""; }
    }

    private static string? ResolveShortcutBackup(string backupPath)
    {
        if (string.IsNullOrWhiteSpace(backupPath)) return null;
        try { return System.IO.Path.IsPathRooted(backupPath) ? backupPath : System.IO.Path.Combine(AppContext.BaseDirectory, backupPath); }
        catch { return null; }
    }

    private static string? FindMatchingShortcut(string name, string extension)
    {
        try
        {
            var safeName = string.Join("_", name.Split(System.IO.Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries)).Trim();
            if (string.IsNullOrWhiteSpace(safeName)) return null;
            var searchName = safeName + extension;
            var roots = new[]
            {
                Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu),
                Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory)
            }.Where(Directory.Exists).Distinct(StringComparer.OrdinalIgnoreCase);
            foreach (var root in roots)
            {
                try
                {
                    var match = Directory.EnumerateFiles(root, searchName, SearchOption.AllDirectories).FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(match)) return match;
                }
                catch { }
            }
        }
        catch { }
        return null;
    }

    private static DockEntry CreateDockEntry(string path, string name)
    {
        var entry = new DockEntry { Path = path, Name = name };
        entry.ShortcutBackupPath = CacheShortcutFile(path);
        return entry;
    }

    private static BitmapSource? GetImage(string path)
    {
        try
        {
            var cacheKey = BuildFileCacheKey(path);
            if (cacheKey is not null && imageFileCache.TryGetValue(cacheKey, out var cachedImage)) return cachedImage;
            if (!File.Exists(path)) return null;
            if (System.IO.Path.GetExtension(path).Equals(".ico", StringComparison.OrdinalIgnoreCase))
            {
                using var stream = File.OpenRead(path);
                var decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
                var frame = decoder.Frames.OrderByDescending(candidate => candidate.PixelWidth * candidate.PixelHeight).FirstOrDefault();
                if (frame is null) return null;
                if (frame.CanFreeze) frame.Freeze();
                if (cacheKey is not null) imageFileCache[cacheKey] = frame;
                return frame;
            }
            var image = new BitmapImage(); image.BeginInit(); image.CacheOption = BitmapCacheOption.OnLoad; image.UriSource = new Uri(path); image.EndInit(); image.Freeze();
            if (cacheKey is not null) imageFileCache[cacheKey] = image;
            return image;
        }
        catch { return null; }
    }

    private static BitmapSource? GetHighResolutionShellImage(string path)
    {
        IShellItemImageFactory? factory = null;
        IntPtr bitmap = IntPtr.Zero;
        try
        {
            var iid = typeof(IShellItemImageFactory).GUID;
            if (SHCreateItemFromParsingName(path, IntPtr.Zero, ref iid, out factory) < 0 || factory is null) return null;
            var size = new NativeSize { Width = 256, Height = 256 };
            const uint iconOnlyAndAllowLarger = 0x4 | 0x1;
            if (factory.GetImage(size, iconOnlyAndAllowLarger, out bitmap) < 0 || bitmap == IntPtr.Zero) return null;
            var source = Imaging.CreateBitmapSourceFromHBitmap(bitmap, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            source.Freeze();
            return source;
        }
        catch { return null; }
        finally
        {
            if (bitmap != IntPtr.Zero) DeleteObject(bitmap);
            try { if (factory is not null && Marshal.IsComObject(factory)) Marshal.ReleaseComObject(factory); } catch { }
        }
    }

    private static BitmapSource? ExtractResourceIcon(string path, int iconIndex, int size = 256)
    {
        var icons = new IntPtr[1];
        try
        {
            if (PrivateExtractIcons(path, iconIndex, size, size, icons, IntPtr.Zero, 1, 0) > 0 && icons[0] != IntPtr.Zero)
            {
                var source = Imaging.CreateBitmapSourceFromHIcon(icons[0], Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                source.Freeze();
                return source;
            }
        }
        catch { }
        finally { if (icons[0] != IntPtr.Zero) DestroyIcon(icons[0]); }

        var largeIcons = new IntPtr[1];
        try
        {
            if (ExtractIconEx(path, iconIndex, largeIcons, null, 1) == 0 || largeIcons[0] == IntPtr.Zero) return null;
            var source = Imaging.CreateBitmapSourceFromHIcon(largeIcons[0], Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            source.Freeze();
            return source;
        }
        catch { return null; }
        finally { if (largeIcons[0] != IntPtr.Zero) DestroyIcon(largeIcons[0]); }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeSize { public int Width; public int Height; }

    [ComImport, Guid("BCC18B79-BA16-442F-80C4-8A59C30C463B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IShellItemImageFactory
    {
        [PreserveSig] int GetImage(NativeSize size, uint flags, out IntPtr bitmap);
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct ShellFileInfo { public IntPtr Icon; public int IconIndex; public uint Attributes; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string DisplayName; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)] public string TypeName; }
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr SHGetFileInfo(string path, uint attributes, ref ShellFileInfo info, uint size, uint flags);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHChangeNotify")] private static extern void SHChangeNotify(uint eventId, uint flags, string path, IntPtr item2);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = true)] private static extern int SHCreateItemFromParsingName(string path, IntPtr bindContext, ref Guid interfaceId, out IShellItemImageFactory imageFactory);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "ExtractIconExW")]
    private static extern uint ExtractIconEx(string file, int iconIndex, [Out] IntPtr[] largeIcons, IntPtr[]? smallIcons, uint iconCount);
    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "PrivateExtractIconsW", SetLastError = true)] private static extern uint PrivateExtractIcons(string file, int iconIndex, int width, int height, [Out] IntPtr[] iconHandles, IntPtr resourceIds, uint iconCount, uint flags);
    [DllImport("user32.dll")] private static extern bool DestroyIcon(IntPtr icon);
    [DllImport("user32.dll")] private static extern uint GetDoubleClickTime();
    [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "PickIconDlg", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)] private static extern bool PickIconDlg(IntPtr owner, StringBuilder iconPath, uint iconPathLength, ref int iconIndex);
    [StructLayout(LayoutKind.Sequential)] private struct NativeRect { public int Left; public int Top; public int Right; public int Bottom; }
    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr hwnd, out NativeRect rect);
    [DllImport("user32.dll")] private static extern bool ShowWindowAsync(IntPtr hwnd, int command);
    [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern bool IsZoomed(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int virtualKey);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hwnd);
    [DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint processId);
    private delegate bool EnumWindowsCallback(IntPtr hwnd, IntPtr lParam);
    [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsCallback callback, IntPtr lParam);
    private delegate IntPtr LowLevelMouseProc(int code, IntPtr message, IntPtr data);
    [StructLayout(LayoutKind.Sequential)] private struct LowLevelMouseData { public NativePoint Point; public uint MouseData; public uint Flags; public uint Time; public IntPtr ExtraInfo; }
    [DllImport("user32.dll", EntryPoint = "SetWindowsHookExW", SetLastError = true)] private static extern IntPtr SetWindowsHookEx(int hookType, LowLevelMouseProc callback, IntPtr module, uint threadId);
    [DllImport("user32.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool UnhookWindowsHookEx(IntPtr hook);
    [DllImport("user32.dll")] private static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr message, IntPtr data);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern IntPtr GetModuleHandle(string? moduleName);
    [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr objectHandle);

    private static async Task ApplyLaunchWindowModeAsync(Process process, string mode, string requestedPath)
    {
        var command = mode switch
        {
            "Minimizado" => 7, // SW_SHOWMINNOACTIVE
            "Maximizado" => 3, // SW_SHOWMAXIMIZED
            _ => 1             // SW_SHOWNORMAL
        };
        var processId = process.Id;
        var processName = "";
        string? imagePath = null;
        try
        {
            processName = process.ProcessName;
            process.Refresh();
            imagePath = process.MainModule?.FileName;
        }
        catch { }
        if (string.IsNullOrWhiteSpace(imagePath) && string.Equals(System.IO.Path.GetExtension(requestedPath), ".exe", StringComparison.OrdinalIgnoreCase))
            imagePath = requestedPath;
        if (string.IsNullOrWhiteSpace(processName) && !string.IsNullOrWhiteSpace(imagePath))
            processName = System.IO.Path.GetFileNameWithoutExtension(imagePath);

        // Some apps briefly honor the requested state and then restore their
        // main window as their startup sequence completes. Keep reconciling
        // the window state for a short startup grace period. Look for all
        // top-level windows in the launched process, including a same-image
        // instance that the app may have reused, rather than trusting the
        // first MainWindowHandle exposed by Process.
        for (var attempt = 0; attempt < 50; attempt++)
        {
            try
            {
                var candidateIds = new HashSet<uint>();
                if (!process.HasExited) candidateIds.Add((uint)processId);
                if (!string.IsNullOrWhiteSpace(processName))
                {
                    foreach (var candidate in Process.GetProcessesByName(processName))
                    {
                        using (candidate)
                        {
                            try
                            {
                                if (string.IsNullOrWhiteSpace(imagePath)
                                    || string.Equals(System.IO.Path.GetFullPath(candidate.MainModule?.FileName ?? ""), System.IO.Path.GetFullPath(imagePath), StringComparison.OrdinalIgnoreCase))
                                    candidateIds.Add((uint)candidate.Id);
                            }
                            catch { }
                        }
                    }
                }

                EnumWindows((window, _) =>
                {
                    if (!IsWindowVisible(window)) return true;
                    GetWindowThreadProcessId(window, out var ownerProcessId);
                    if (!candidateIds.Contains(ownerProcessId)) return true;
                    var alreadyInRequestedState = mode switch
                    {
                        "Minimizado" => IsIconic(window),
                        "Maximizado" => IsZoomed(window),
                        _ => true
                    };
                    if (!alreadyInRequestedState) ShowWindowAsync(window, command);
                    return true;
                }, IntPtr.Zero);
                if (!string.Equals(mode, "Minimizado", StringComparison.Ordinal)) return;
            }
            catch { return; }
            await Task.Delay(100).ConfigureAwait(false);
        }
    }

    private void LaunchEntry(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is not DockEntry entry) return;
        if (entry.DockletType == "Relógio")
        {
            try { Process.Start(new ProcessStartInfo("ms-settings:dateandtime") { UseShellExecute = true }); }
            catch
            {
                try { Process.Start(new ProcessStartInfo("explorer.exe", "ms-settings:dateandtime") { UseShellExecute = true }); }
                catch (Exception ex) { ShowDockMessage("Não foi possível abrir as configurações de Data e Hora do Windows.\n" + ex.Message, "Nocturne Dock", image: MessageBoxImage.Error); }
            }
            return;
        }
        var launchPath = File.Exists(entry.Path) || Directory.Exists(entry.Path) ? entry.Path : ResolveShortcutBackup(entry.ShortcutBackupPath) ?? entry.Path;
        if (string.IsNullOrWhiteSpace(launchPath)) { EditEntry(entry); return; }
        try
        {
            if (entry.DockletType == "Lixeira") Process.Start(new ProcessStartInfo("explorer.exe", "shell:RecycleBinFolder") { UseShellExecute = true });
            else
            {
                var mode = entry.LaunchMode;
                var startPath = Environment.ExpandEnvironmentVariables(launchPath);
                var startInfo = new ProcessStartInfo(startPath) { UseShellExecute = true };
                if (!string.Equals(mode, "Normal", StringComparison.Ordinal)
                    && string.Equals(System.IO.Path.GetExtension(startPath), ".lnk", StringComparison.OrdinalIgnoreCase))
                {
                    var target = ResolveShortcutTarget(startPath);
                    if (!string.IsNullOrWhiteSpace(target) && File.Exists(target))
                    {
                        startInfo = new ProcessStartInfo(Environment.ExpandEnvironmentVariables(target)) { UseShellExecute = true };
                        startInfo.Arguments = ResolveShortcutArguments(startPath) ?? "";
                    }
                }
                startInfo.WindowStyle = entry.LaunchMode switch
                {
                    "Minimizado" => ProcessWindowStyle.Minimized,
                    "Maximizado" => ProcessWindowStyle.Maximized,
                    _ => ProcessWindowStyle.Normal
                };
                if (!string.IsNullOrWhiteSpace(entry.WorkingDirectory))
                    startInfo.WorkingDirectory = Environment.ExpandEnvironmentVariables(entry.WorkingDirectory);
                var launchedProcess = Process.Start(startInfo);
                if (launchedProcess is not null && !string.Equals(mode, "Normal", StringComparison.Ordinal))
                    _ = ApplyLaunchWindowModeAsync(launchedProcess, mode, startInfo.FileName);
            }
            if (settings.LaunchEffect != "Nenhum" && !settings.DisableMinimizeAnimations) AnimateScale((FrameworkElement)sender, settings.LaunchEffect == "Salto" ? 1.35 : 1.18);
            if (settings.HideAfterLaunch && IsAutoHideActive && !externalFileDragActive) { hideTimer.Interval = TimeSpan.FromMilliseconds(settings.HideDelayMilliseconds); hideTimer.Start(); }
        }
        catch (Exception ex)
        {
            var message = Translate("Não foi possível iniciar o item:") + " " + entry.Name + "\n"
                + Translate(IsAccessDenied(ex)
                    ? "O Windows negou o acesso ao atalho ou ao aplicativo. Verifique as permissões do arquivo e tente novamente."
                    : "O Windows não conseguiu iniciar este item. Verifique se o destino ainda existe e está acessível.")
                + "\n" + Translate("Detalhes técnicos:") + " " + ex.Message;
            ShowDockMessage(message, "Nocturne Dock", image: MessageBoxImage.Error);
        }
    }

    private void QueueIconLaunch(Button button)
    {
        if (pendingIconClickTimer?.IsEnabled == true)
        {
            pendingIconClickTimer.Stop();
            if (pendingIconClickButton is { } previous && !ReferenceEquals(previous, button))
                LaunchEntry(previous, new RoutedEventArgs());
        }
        pendingIconClickButton = button;
        pendingIconClickTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(Math.Max(100, GetDoubleClickTime())) };
        pendingIconClickTimer.Tick += (_, _) =>
        {
            pendingIconClickTimer.Stop();
            var pending = pendingIconClickButton;
            pendingIconClickButton = null;
            if (pending is not null) LaunchEntry(pending, new RoutedEventArgs());
        };
        pendingIconClickTimer.Start();
    }

    private void OpenEntryLocation(DockEntry entry)
    {
        var path = File.Exists(entry.Path) || Directory.Exists(entry.Path) ? entry.Path : ResolveShortcutBackup(entry.ShortcutBackupPath) ?? entry.Path;
        if (File.Exists(path) && System.IO.Path.GetExtension(path).Equals(".lnk", StringComparison.OrdinalIgnoreCase))
            path = ResolveShortcutTarget(path) ?? path;
        if ((!File.Exists(path) && !Directory.Exists(path)) && File.Exists(entry.IconPath)) path = entry.IconPath;
        if (!File.Exists(path) && !Directory.Exists(path))
        {
            ShowDockMessage("Não foi possível localizar o arquivo deste atalho.", "Nocturne Dock", image: MessageBoxImage.Warning);
            return;
        }
        try
        {
            var args = Directory.Exists(path) ? $"\"{path}\"" : $"/select,\"{path}\"";
            Process.Start(new ProcessStartInfo("explorer.exe", args) { UseShellExecute = true });
        }
        catch (Exception ex) { ShowDockMessage("Não foi possível abrir o local do arquivo.\n" + ex.Message, "Nocturne Dock", image: MessageBoxImage.Error); }
    }

    private void AddShortcut(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = Translate("Fixar programa, atalho ou arquivo"),
            Filter = Translate("Programas, atalhos e arquivos|*.exe;*.lnk;*.url;*.pdf;*.png;*.jpg;*.txt|Todos os arquivos|*.*"),
            Multiselect = true
        };
        if (dialog.ShowDialog(this) != true) return;

        var selectedFiles = dialog.FileNames;
        if (selectedFiles.Length == 0) return;
        // FileNames preserves the order returned by the Windows picker. Insert
        // each selected path in sequence so the dock mirrors that selection.
        foreach (var path in selectedFiles)
            AddDockEntryBeforeSystemDocklets(CreateDockEntry(path, System.IO.Path.GetFileNameWithoutExtension(path)));

        SaveSettings();
        ApplyAppearance();
        RenderItems();
    }

    private void AddSeparator()
    {
        AddDockEntryBeforeSystemDocklets(new() { IsSeparator = true, Name = "Separador" }); SaveSettings(); ApplyAppearance(); RenderItems();
    }

    private void AddSeparator(string style)
    {
        AddDockEntryBeforeSystemDocklets(new() { IsSeparator = true, Name = "Separador", SeparatorStyle = style }); SaveSettings(); ApplyAppearance(); RenderItems();
    }

    private static void AddMenuEntry(MenuItem parent, string title, RoutedEventHandler action)
    {
        var item = new MenuItem { Header = title }; item.Click += action; parent.Items.Add(item);
    }

    private void CreateDock(string name, string edge)
    {
        var file = $"NocturneDock-{Guid.NewGuid():N}.json";
        var child = new MainWindow(file, false, name, edge);
        child.SaveSettings(); SaveDockManifest(file); child.Show();
    }

    private void DuplicateDock(string edge)
    {
        var file = $"NocturneDock-{Guid.NewGuid():N}.json";
        var duplicate = JsonSerializer.Deserialize<DockSettings>(JsonSerializer.Serialize(settings)) ?? new DockSettings();
        duplicate.IsPrimaryDock = false;
        duplicate.Edge = edge;
        // The chosen edge determines the new dock's initial placement.
        duplicate.Left = -1;
        duplicate.Top = -1;
        // A duplicate must have its own portable profile even if the source dock
        // had persistence disabled, otherwise its copied settings would be lost.
        duplicate.SaveConfiguration = true;

        var child = new MainWindow(file, false, duplicate.ProfileName, duplicate.Edge);
        child.settings = duplicate;
        child.SaveSettings();
        SaveDockManifest(file);
        child.Show();
    }

    private MessageBoxResult ShowDockMessage(string message, string caption, MessageBoxButton buttons = MessageBoxButton.OK, MessageBoxImage image = MessageBoxImage.None, bool modal = true, Action<MessageBoxResult>? onCompleted = null)
    {
        message = TranslateMessage(message);
        caption = Translate(caption);
        var palette = GetPalette();
        var result = MessageBoxResult.None;
        var dialog = new Window
        {
            Title = caption, Width = double.NaN, SizeToContent = SizeToContent.WidthAndHeight, MinWidth = 230, MaxWidth = 430, MinHeight = 0,
            WindowStyle = WindowStyle.None, AllowsTransparency = true, Background = Brushes.Transparent,
            ResizeMode = ResizeMode.NoResize, ShowInTaskbar = false, ShowActivated = true, Topmost = true,
            Owner = modal ? (settingsWindow is { IsVisible: true } ? settingsWindow : this) : this,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        var frame = new Border
        {
            Background = new SolidColorBrush(Color.FromRgb(13, 18, 25)),
            BorderBrush = new SolidColorBrush(Color.FromArgb(120, palette.Accent.R, palette.Accent.G, palette.Accent.B)),
            BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(0)
        };
        var layout = new Grid();
        layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var header = new Grid { Background = Brushes.Transparent, MinHeight = 36 };
        header.ColumnDefinitions.Add(new ColumnDefinition());
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var title = new TextBlock { Text = caption, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(13, 6, 8, 6), FontSize = 11.5, TextWrapping = TextWrapping.Wrap };
        header.Children.Add(title);
        var close = new Button { Content = "×", Width = 28, Height = 26, Margin = new Thickness(0, 5, 6, 5), FontSize = 16, Background = new SolidColorBrush(Color.FromArgb(28, 235, 75, 88)), Foreground = new SolidColorBrush(Color.FromRgb(244, 164, 170)), BorderBrush = new SolidColorBrush(Color.FromArgb(64, 235, 75, 88)), BorderThickness = new Thickness(1), Cursor = Cursors.Hand, FocusVisualStyle = null };
        var closeTemplate = new ControlTemplate(typeof(Button));
        var closeSurface = new FrameworkElementFactory(typeof(Border), "CloseMessageSurface");
        closeSurface.SetValue(Border.CornerRadiusProperty, new CornerRadius(7));
        closeSurface.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
        closeSurface.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
        closeSurface.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
        var closeContent = new FrameworkElementFactory(typeof(ContentPresenter));
        closeContent.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        closeContent.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
        closeSurface.AppendChild(closeContent); closeTemplate.VisualTree = closeSurface;
        var closeHover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
        closeHover.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(100, 235, 75, 88)), "CloseMessageSurface"));
        closeHover.Setters.Add(new Setter(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(155, 255, 105, 115)), "CloseMessageSurface"));
        closeTemplate.Triggers.Add(closeHover);
        var closePressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
        closePressed.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(155, 235, 75, 88)), "CloseMessageSurface"));
        closeTemplate.Triggers.Add(closePressed); close.Template = closeTemplate;
        Grid.SetColumn(close, 1); header.Children.Add(close);
        var headerSurface = new Border { Background = Brushes.Transparent, CornerRadius = new CornerRadius(11, 11, 0, 0), Child = header };
        Grid.SetRow(headerSurface, 0); layout.Children.Add(headerSurface);
        header.MouseLeftButtonDown += (_, e) =>
        {
            if (e.ButtonState != MouseButtonState.Pressed) return;
            try { dialog.DragMove(); } catch (InvalidOperationException) { }
            e.Handled = true;
        };

        var body = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(14, 12, 14, 12) };
        if (image != MessageBoxImage.None)
        {
            var glyph = image is MessageBoxImage.Error or MessageBoxImage.Warning ? "!" : "i";
            var color = image == MessageBoxImage.Error ? Color.FromRgb(255, 102, 112) : image == MessageBoxImage.Warning ? Color.FromRgb(255, 190, 80) : palette.Accent;
            body.Children.Add(new Border { Width = 26, Height = 26, CornerRadius = new CornerRadius(13), Background = new SolidColorBrush(Color.FromArgb(28, color.R, color.G, color.B)), Child = new TextBlock { Text = glyph, Foreground = new SolidColorBrush(color), FontWeight = FontWeights.Bold, FontSize = 16, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Center } });
        }
        body.Children.Add(new TextBlock { Text = message, Foreground = new SolidColorBrush(Color.FromRgb(221, 229, 237)), TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(image == MessageBoxImage.None ? 0 : 12, 0, 0, 0), MaxWidth = image == MessageBoxImage.None ? 370 : 330, LineHeight = 18, FontSize = 12 });
        Grid.SetRow(body, 1); layout.Children.Add(body);

        var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(10, 0, 14, 12) };
        var choices = buttons switch
        {
            MessageBoxButton.YesNo => new[] { ("Sim", MessageBoxResult.Yes), ("Não", MessageBoxResult.No) },
            MessageBoxButton.YesNoCancel => new[] { ("Sim", MessageBoxResult.Yes), ("Não", MessageBoxResult.No), ("Cancelar", MessageBoxResult.Cancel) },
            MessageBoxButton.OKCancel => new[] { ("OK", MessageBoxResult.OK), ("Cancelar", MessageBoxResult.Cancel) },
            _ => new[] { ("OK", MessageBoxResult.OK) }
        };
        static byte Blend(byte accent, byte background) => (byte)Math.Clamp((int)Math.Round(accent * .32 + background * .68), 0, 255);
        var buttonHover = new SolidColorBrush(Color.FromRgb(Blend(palette.Accent.R, 28), Blend(palette.Accent.G, 39), Blend(palette.Accent.B, 51)));
        var buttonHoverBorder = new SolidColorBrush(Color.FromArgb(150, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        foreach (var (label, value) in choices)
        {
            var button = new Button { Content = label, MinWidth = 62, Height = 29, Margin = new Thickness(5, 0, 0, 0), Padding = new Thickness(10, 3, 10, 3), Background = new SolidColorBrush(Color.FromRgb(23, 31, 41)), Foreground = Brushes.White, BorderBrush = new SolidColorBrush(Color.FromArgb(72, palette.Accent.R, palette.Accent.G, palette.Accent.B)), BorderThickness = new Thickness(1), Cursor = Cursors.Hand, IsDefault = value == choices[0].Item2, IsCancel = value == MessageBoxResult.Cancel };
            var buttonTemplate = new ControlTemplate(typeof(Button));
            var buttonSurface = new FrameworkElementFactory(typeof(Border), "ButtonSurface");
            buttonSurface.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
            buttonSurface.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
            buttonSurface.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
            buttonSurface.SetValue(Border.CornerRadiusProperty, new CornerRadius(5));
            var buttonContent = new FrameworkElementFactory(typeof(ContentPresenter));
            buttonContent.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            buttonContent.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            buttonContent.SetValue(ContentPresenter.RecognizesAccessKeyProperty, true);
            buttonSurface.AppendChild(buttonContent);
            buttonTemplate.VisualTree = buttonSurface;
            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, buttonHover, "ButtonSurface"));
            hover.Setters.Add(new Setter(Border.BorderBrushProperty, buttonHoverBorder, "ButtonSurface"));
            buttonTemplate.Triggers.Add(hover);
            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(105, palette.Accent.R, palette.Accent.G, palette.Accent.B)), "ButtonSurface"));
            buttonTemplate.Triggers.Add(pressed);
            button.Template = buttonTemplate;
            button.Click += (_, _) =>
            {
                result = value;
                if (modal) dialog.DialogResult = true;
                else { dialog.Close(); onCompleted?.Invoke(value); }
            };
            buttonPanel.Children.Add(button);
        }
        Grid.SetRow(buttonPanel, 2); layout.Children.Add(buttonPanel);
        frame.Child = layout; dialog.Content = frame;
        close.Click += (_, _) =>
        {
            result = buttons is MessageBoxButton.YesNo or MessageBoxButton.YesNoCancel ? MessageBoxResult.No : MessageBoxResult.Cancel;
            if (modal) dialog.DialogResult = false;
            else { dialog.Close(); onCompleted?.Invoke(result); }
        };
        if (modal) dialog.ShowDialog(); else dialog.Show();
        return result;
    }

    private void RemoveDockPermanently()
    {
        var answer = ShowDockMessage(string.Format(CultureInfo.CurrentCulture, Translate("Remover o Dock \"{0}\"?"), DockDisplayName)
            + "\n" + Translate("Ele não voltará a iniciar."), "Cancelar dock", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;
        removeDockOnClose = true;
        Close();
    }

    private void AddContent(string kind)
    {
        if (kind == "Arquivo")
        {
            var dialog = new OpenFileDialog { Title = Translate("Adicionar arquivo ou aplicativo"), Filter = Translate("Todos os arquivos|*.*") };
            if (dialog.ShowDialog(this) == true) { AddDockEntryBeforeSystemDocklets(CreateDockEntry(dialog.FileName, System.IO.Path.GetFileNameWithoutExtension(dialog.FileName))); SaveSettings(); ApplyAppearance(); RenderItems(); }
        }
        else if (kind == "Pasta")
        {
            var dialog = new OpenFolderDialog { Title = Translate("Escolha uma pasta") };
            if (dialog.ShowDialog(this) == true) { AddDockEntryBeforeSystemDocklets(new() { Path = dialog.FolderName, Name = System.IO.Path.GetFileName(dialog.FolderName.TrimEnd('\\')) }); SaveSettings(); ApplyAppearance(); RenderItems(); }
        }
        else if (kind == "Ícone em branco")
        {
            AddDockEntryBeforeSystemDocklets(new() { Name = "Novo atalho", Path = "" }); SaveSettings(); ApplyAppearance(); RenderItems();
        }
    }

    private void EntryMenu(object sender, MouseButtonEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is not DockEntry entry) return;
        var settingsAnchor = CaptureMenuAnchorScreen(sender, e);
        contextEntry = entry; var menu = new ContextMenu();
        MenuItem(menu, "Abrir", (_, _) => LaunchEntry(sender, new RoutedEventArgs()));
        MenuItem(menu, "Configurações do Dock…", (_, _) => OpenSettings(settingsAnchor));
        if (!entry.IsSeparator && entry.DockletType.Length == 0)
            MenuItem(menu, "Abrir local do arquivo", (_, _) => OpenEntryLocation(entry));
        MenuItem(menu, "Propriedades do ícone", (_, _) => EditEntry(entry));
        MenuItem(menu, "Alterar imagem do ícone…", (_, _) => EditIconImage(entry));
        if (entry.IsSeparator)
        {
            var styles = new MenuItem { Header = "Estilo do separador" }; menu.Items.Add(styles);
            foreach (var style in SeparatorStyles) AddMenuEntry(styles, style, (_, _) => { entry.SeparatorStyle = style; SaveSettings(); RenderItems(); });
        }
        MenuItem(menu, "Renomear item", (_, _) => RenameEntry(entry));
        MenuItem(menu, "Remover item", (_, _) => RemoveDockEntry(entry));
        MenuItem(menu, GetDockExitMenuLabel(), (_, _) => ExitDockFromMenu());
        if (Application.Current.Windows.OfType<MainWindow>().Count() > 1)
            MenuItem(menu, "Sair de todos os docks", (_, _) => ExitApplication());
        ApplyMenuTheme(menu); menu.IsOpen = true; e.Handled = true;
    }

    private void RenameEntry(DockEntry entry)
    {
        var palette = GetPalette();
        var dialog = new Window
        {
            Title = Translate("Renomear item"), Owner = this, Width = 380, Height = 174,
            WindowStartupLocation = WindowStartupLocation.CenterOwner, ResizeMode = ResizeMode.NoResize,
            WindowStyle = WindowStyle.None, AllowsTransparency = true, ShowInTaskbar = false,
            Background = Brushes.Transparent, Foreground = new SolidColorBrush(Color.FromRgb(228, 235, 240)),
            Topmost = true
        };
        var panel = new Grid { Margin = new Thickness(18) };
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(30) });
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var input = new TextBox
        {
            Text = entry.Name, Padding = new Thickness(2), Background = Brushes.Transparent, Foreground = Brushes.White,
            CaretBrush = new SolidColorBrush(palette.Accent), BorderThickness = new Thickness(0),
            VerticalContentAlignment = VerticalAlignment.Center, FontSize = 13
        };
        var inputFrame = new Border { Background = new SolidColorBrush(Color.FromArgb(100, 24, 32, 42)), BorderBrush = new SolidColorBrush(Color.FromArgb(75, palette.Accent.R, palette.Accent.G, palette.Accent.B)), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(10, 6, 10, 6), Child = input, Margin = new Thickness(0, 6, 0, 14) };
        Grid.SetRow(inputFrame, 1); panel.Children.Add(inputFrame);
        var header = new Grid { Margin = new Thickness(0, 0, 0, 2), Cursor = Cursors.SizeAll };
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var title = new TextBlock { Text = Translate("Renomear item"), Foreground = new SolidColorBrush(palette.Accent), FontSize = 13, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center };
        var close = new Button { Content = "×", Width = 28, Height = 26, Padding = new Thickness(0), Background = Brushes.Transparent, Foreground = new SolidColorBrush(Color.FromRgb(160, 173, 184)), BorderThickness = new Thickness(0), IsCancel = true, Cursor = Cursors.Hand };
        header.Children.Add(title); Grid.SetColumn(close, 1); header.Children.Add(close); Grid.SetRow(header, 0); panel.Children.Add(header);
        header.MouseLeftButtonDown += (_, e) => { if (e.ButtonState == MouseButtonState.Pressed) dialog.DragMove(); };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var buttonBase = new SolidColorBrush(Color.FromArgb(155, 49, 59, 70));
        var buttonHover = new SolidColorBrush(Color.FromArgb(220,
            (byte)(palette.Accent.R * .42 + 75 * .58),
            (byte)(palette.Accent.G * .42 + 83 * .58),
            (byte)(palette.Accent.B * .42 + 93 * .58)));
        var buttonPressed = new SolidColorBrush(Color.FromArgb(235, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        Button MakeRoundedButton(string text)
        {
            var result = new Button { Content = text, MinWidth = 84, Padding = new Thickness(13, 7, 13, 7), Background = buttonBase, Foreground = new SolidColorBrush(Color.FromRgb(230, 236, 241)), BorderThickness = new Thickness(0), Cursor = Cursors.Hand, IsDefault = text == Translate("Salvar"), IsCancel = text == Translate("Cancelar") };
            var border = new FrameworkElementFactory(typeof(Border));
            border.Name = "ButtonSurface";
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            border.SetValue(Border.BackgroundProperty, buttonBase);
            border.SetValue(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(50, palette.Accent.R, palette.Accent.G, palette.Accent.B)));
            border.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            content.SetValue(ContentPresenter.MarginProperty, result.Padding);
            border.AppendChild(content);
            var template = new ControlTemplate(typeof(Button)) { VisualTree = border };
            var hover = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, buttonHover, "ButtonSurface"));
            hover.Setters.Add(new Setter(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(145, palette.Accent.R, palette.Accent.G, palette.Accent.B)), "ButtonSurface"));
            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(Border.BackgroundProperty, buttonPressed, "ButtonSurface"));
            pressed.Setters.Add(new Setter(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(190, palette.Accent.R, palette.Accent.G, palette.Accent.B)), "ButtonSurface"));
            template.Triggers.Add(hover); template.Triggers.Add(pressed);
            result.Template = template;
            return result;
        }
        var cancel = MakeRoundedButton(Translate("Cancelar"));
        cancel.Margin = new Thickness(0, 0, 8, 0);
        var save = MakeRoundedButton(Translate("Salvar"));
        save.Click += (_, _) => dialog.DialogResult = true;
        buttons.Children.Add(cancel); buttons.Children.Add(save); Grid.SetRow(buttons, 2); panel.Children.Add(buttons);
        var surface = new Border { CornerRadius = new CornerRadius(15), Background = new SolidColorBrush(Color.FromArgb(238, 10, 14, 20)), BorderBrush = new SolidColorBrush(Color.FromArgb(92, palette.Accent.R, palette.Accent.G, palette.Accent.B)), BorderThickness = new Thickness(1), Child = panel, Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 24, ShadowDepth = 5, Opacity = .55 } };
        dialog.Content = surface;
        dialog.Loaded += (_, _) => { input.Focus(); input.SelectAll(); };
        if (dialog.ShowDialog() == true)
        {
            var newName = input.Text.Trim();
            if (newName.Length == 0) return;
            entry.Name = newName; SaveSettings(); RenderItems();
        }
    }

    private void EditIconImage(DockEntry entry)
    {
        EditEntry(entry, openIconPickerImmediately: true);
    }

    private void ChooseIconFileManually(DockEntry entry)
    {
        var dialog = new OpenFileDialog { Title = Translate("Selecionar imagem do ícone"), Filter = Translate("Ícones|*.ico;*.png;*.jpg;*.jpeg;*.bmp;*.exe;*.dll|Todos os arquivos|*.*"), FileName = entry.IconPath };
        if (dialog.ShowDialog(this) == true) { entry.IconPath = dialog.FileName; entry.IconIndex = 0; SaveSettings(); RenderItems(); }
    }

    private UIElement BuildIconPickerView(Window window, Action goBack, Action<string, int> selectIcon, Action? closeWindow = null)
    {
        var palette = GetPalette();
        var accent = new SolidColorBrush(palette.Accent);
        Button MakePickerButton(string text)
        {
            var button = new Button
            {
                Content = text, Height = 36, Padding = new Thickness(14, 7, 14, 7),
                Background = new SolidColorBrush(Color.FromArgb(150, 38, 49, 62)), Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromArgb(85, palette.Accent.R, palette.Accent.G, palette.Accent.B)),
                BorderThickness = new Thickness(1), Cursor = Cursors.Hand, FocusVisualStyle = null
            };
            var surface = new FrameworkElementFactory(typeof(Border), "PickerButtonSurface");
            surface.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            surface.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
            surface.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
            surface.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
            var presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            presenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            presenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            surface.AppendChild(presenter);
            var template = new ControlTemplate(typeof(Button)) { VisualTree = surface };
            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(70, palette.Accent.R, palette.Accent.G, palette.Accent.B)), "PickerButtonSurface"));
            hover.Setters.Add(new Setter(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(175, palette.Accent.R, palette.Accent.G, palette.Accent.B)), "PickerButtonSurface"));
            hover.Setters.Add(new Setter(Border.EffectProperty, new DropShadowEffect { Color = palette.Accent, BlurRadius = 12, ShadowDepth = 0, Opacity = .4 }, "PickerButtonSurface"));
            template.Triggers.Add(hover); button.Template = template;
            return button;
        }
        var root = new Grid { Margin = new Thickness(18) };
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(48) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var header = new Grid { Margin = new Thickness(0, 0, 0, 8) };
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var back = MakePickerButton("←");
        back.Width = 38; back.Height = 34; back.Margin = new Thickness(0, 0, 12, 0);
        back.ToolTip = new ToolTip
        {
            Content = Translate("Voltar para as propriedades do ícone"),
            Background = new SolidColorBrush(Color.FromRgb(13, 18, 25)), Foreground = new SolidColorBrush(Color.FromRgb(230, 236, 241)),
            BorderBrush = new SolidColorBrush(Color.FromArgb(150, palette.Accent.R, palette.Accent.G, palette.Accent.B)), BorderThickness = new Thickness(1), Padding = new Thickness(9, 6, 9, 6)
        };
        ToolTipService.SetInitialShowDelay(back, 250);
        back.Click += (_, _) => goBack();
        header.Children.Add(back);
        header.Children.Add(new TextBlock { Text = Translate("Escolher ícone"), Foreground = accent, FontSize = 14, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center });
        Grid.SetColumn(header.Children[1], 1);
        Grid.SetRow(header, 0); root.Children.Add(header);

        var description = new TextBlock
        {
            Text = Translate("Selecione um ícone do Windows ou procure um arquivo de imagem ou ícone no computador."),
            Foreground = new SolidColorBrush(Color.FromRgb(160, 177, 191)), FontSize = 12, TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(2, 0, 2, 12)
        };
        Grid.SetRow(description, 1); root.Children.Add(description);

        var systemIconLibrary = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "imageres.dll");
        var gallery = new WrapPanel { Orientation = Orientation.Horizontal };
        var iconCount = (int)Math.Min(ExtractIconEx(systemIconLibrary, -1, Array.Empty<IntPtr>(), null, 0), 384u);
        const int iconsPerPage = 48;
        var galleryPage = 0;
        Button? previousPage = null;
        Button? nextPage = null;
        TextBlock? pageLabel = null;
        void LoadGalleryPage()
        {
            gallery.Children.Clear();
            var firstIcon = galleryPage * iconsPerPage;
            var lastIcon = Math.Min(iconCount, firstIcon + iconsPerPage);
            for (var index = firstIcon; index < lastIcon; index++)
            {
                var icon = GetAppIcon(systemIconLibrary, index, 64);
                if (icon is null) continue;
                var selectedIndex = index;
                var tile = new Button
                {
                    Width = 70, Height = 70, Margin = new Thickness(4), Padding = new Thickness(7),
                    Background = new SolidColorBrush(Color.FromArgb(140, 23, 31, 41)),
                    Foreground = Brushes.White, BorderBrush = new SolidColorBrush(Color.FromArgb(42, palette.Accent.R, palette.Accent.G, palette.Accent.B)),
                    BorderThickness = new Thickness(1), Cursor = Cursors.Hand, FocusVisualStyle = null,
                    ToolTip = $"{Translate("Ícone do Windows")} {index + 1}"
                };
                var tileSurface = new FrameworkElementFactory(typeof(Border), "IconTileSurface");
                tileSurface.SetValue(Border.CornerRadiusProperty, new CornerRadius(10));
                tileSurface.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
                tileSurface.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
                tileSurface.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
                var tileContent = new FrameworkElementFactory(typeof(ContentPresenter));
                tileContent.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
                tileContent.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
                tileSurface.AppendChild(tileContent);
                var tileTemplate = new ControlTemplate(typeof(Button)) { VisualTree = tileSurface };
                var tileHover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
                tileHover.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(80, palette.Accent.R, palette.Accent.G, palette.Accent.B)), "IconTileSurface"));
                tileHover.Setters.Add(new Setter(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(180, palette.Accent.R, palette.Accent.G, palette.Accent.B)), "IconTileSurface"));
                tileHover.Setters.Add(new Setter(Border.EffectProperty, new DropShadowEffect { Color = palette.Accent, BlurRadius = 12, ShadowDepth = 0, Opacity = .4 }, "IconTileSurface"));
                tileTemplate.Triggers.Add(tileHover); tile.Template = tileTemplate;
                tile.Content = new Image { Source = icon, Width = 48, Height = 48, Stretch = Stretch.Uniform };
                tile.Click += (_, _) => selectIcon(systemIconLibrary, selectedIndex);
                gallery.Children.Add(tile);
            }
            if (pageLabel is not null) pageLabel.Text = iconCount == 0 ? "0" : $"{firstIcon + 1}–{lastIcon} / {iconCount}";
            if (previousPage is not null) previousPage.IsEnabled = galleryPage > 0;
            if (nextPage is not null) nextPage.IsEnabled = lastIcon < iconCount;
        }
        var scroll = new ScrollViewer { Content = gallery, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Margin = new Thickness(0, 0, 0, 14) };
        scroll.Resources[typeof(ScrollBar)] = CreateModernScrollBarStyle(palette.Accent);
        Grid.SetRow(scroll, 2); root.Children.Add(scroll);

        var footer = new Grid();
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var browse = MakePickerButton(Translate("Procurar neste computador…"));
        browse.Padding = new Thickness(14, 7, 14, 7); browse.Height = 36; browse.HorizontalAlignment = HorizontalAlignment.Left;
        browse.Click += (_, _) =>
        {
            var file = new OpenFileDialog
            {
                Title = Translate("Escolher ícone manualmente"),
                Filter = Translate("Arquivos de ícone e imagem|*.ico;*.png;*.jpg;*.jpeg;*.bmp;*.exe;*.dll;*.icl;*.cpl|Todos os arquivos|*.*")
            };
            if (file.ShowDialog(window) == true) selectIcon(file.FileName, 0);
        };
        footer.Children.Add(browse);
        var paging = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        previousPage = MakePickerButton("‹");
        previousPage.Width = 34; previousPage.Margin = new Thickness(0, 0, 8, 0);
        pageLabel = new TextBlock { Foreground = new SolidColorBrush(Color.FromRgb(160, 177, 191)), VerticalAlignment = VerticalAlignment.Center, MinWidth = 96, TextAlignment = TextAlignment.Center };
        nextPage = MakePickerButton("›");
        nextPage.Width = 34; nextPage.Margin = new Thickness(8, 0, 0, 0);
        previousPage.Click += (_, _) => { if (galleryPage > 0) { galleryPage--; LoadGalleryPage(); } };
        nextPage.Click += (_, _) => { if ((galleryPage + 1) * iconsPerPage < iconCount) { galleryPage++; LoadGalleryPage(); } };
        paging.Children.Add(previousPage); paging.Children.Add(pageLabel); paging.Children.Add(nextPage);
        Grid.SetColumn(paging, 1); footer.Children.Add(paging);
        var close = MakePickerButton(Translate("Cancelar"));
        close.Height = 36; close.Padding = new Thickness(14, 7, 14, 7); close.HorizontalAlignment = HorizontalAlignment.Right;
        close.Click += (_, _) => (closeWindow ?? goBack)();
        Grid.SetColumn(close, 2); footer.Children.Add(close);
        LoadGalleryPage();
        Grid.SetRow(footer, 3); root.Children.Add(footer);

        return new Border
        {
            CornerRadius = new CornerRadius(15),
            Background = new SolidColorBrush(Color.FromArgb(248, 13, 18, 25)),
            BorderBrush = new SolidColorBrush(Color.FromArgb(92, palette.Accent.R, palette.Accent.G, palette.Accent.B)),
            BorderThickness = new Thickness(1), Child = root,
            Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 24, ShadowDepth = 5, Opacity = .55 }
        };
    }

    private static void PositionWindowWithinWorkArea(Window window, Window monitorAnchor, double width, double height, double centerX, double centerY)
    {
        window.Width = width;
        window.Height = height;
        var handle = new WindowInteropHelper(monitorAnchor).Handle;
        var workArea = handle != IntPtr.Zero ? WinForms.Screen.FromHandle(handle).WorkingArea : WinForms.Screen.PrimaryScreen?.WorkingArea ?? new System.Drawing.Rectangle(0, 0, 1920, 1080);
        var dpi = VisualTreeHelper.GetDpi(monitorAnchor);
        var left = workArea.Left / dpi.DpiScaleX;
        var top = workArea.Top / dpi.DpiScaleY;
        var right = workArea.Right / dpi.DpiScaleX;
        var bottom = workArea.Bottom / dpi.DpiScaleY;
        var maxLeft = Math.Max(left, right - width);
        var maxTop = Math.Max(top, bottom - height);
        window.Left = Math.Clamp(centerX - width / 2, left, maxLeft);
        window.Top = Math.Clamp(centerY - height / 2, top, maxTop);
    }

    private static void CenterWindowOnMonitor(Window window, Window monitorAnchor, double width, double height)
    {
        var handle = new WindowInteropHelper(monitorAnchor).Handle;
        var workArea = handle != IntPtr.Zero ? WinForms.Screen.FromHandle(handle).WorkingArea : WinForms.Screen.PrimaryScreen?.WorkingArea ?? new System.Drawing.Rectangle(0, 0, 1920, 1080);
        var dpi = VisualTreeHelper.GetDpi(monitorAnchor);
        var centerX = (workArea.Left + workArea.Width / 2d) / dpi.DpiScaleX;
        var centerY = (workArea.Top + workArea.Height / 2d) / dpi.DpiScaleY;
        PositionWindowWithinWorkArea(window, monitorAnchor, width, height, centerX, centerY);
    }

    private void EditEntry(DockEntry entry, bool openIconPickerImmediately = false)
    {
        if (entryPropertiesWindows.ContainsKey(entry)) return;
        ResetHoverMagnification();
        var palette = GetPalette();
        var accent = new SolidColorBrush(palette.Accent);
        var dialog = new Window
        {
            Title = Translate("Propriedades do ícone"), Owner = this, Width = 500, Height = 320,
            WindowStartupLocation = WindowStartupLocation.Manual, ResizeMode = ResizeMode.NoResize,
            WindowStyle = WindowStyle.None, AllowsTransparency = true, ShowInTaskbar = false,
            Background = Brushes.Transparent, Foreground = new SolidColorBrush(Color.FromRgb(228, 235, 240)),
            Topmost = true
        };
        entryPropertiesWindows[entry] = dialog;
        dialog.Closed += (_, _) =>
        {
            if (entryPropertiesWindows.TryGetValue(entry, out var current) && ReferenceEquals(current, dialog))
                entryPropertiesWindows.Remove(entry);
        };
        Border propertiesSurface = new();
        var layout = new Grid { Margin = new Thickness(18) };
        layout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(44) });
        layout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var pickerPageActive = false;

        var header = new Grid { Margin = new Thickness(0, 0, 0, 8), Cursor = Cursors.SizeAll, Background = Brushes.Transparent };
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.Children.Add(new TextBlock { Text = Translate("Propriedades do ícone"), Foreground = accent, FontSize = 14, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center });
        var closeBase = new SolidColorBrush(Color.FromArgb(36, 255, 76, 76));
        var closeBorderBrush = new SolidColorBrush(Color.FromArgb(75, 255, 95, 95));
        var close = new Button { Content = "×", Width = 30, Height = 28, Padding = new Thickness(0), Background = closeBase, Foreground = new SolidColorBrush(Color.FromRgb(255, 145, 145)), BorderBrush = closeBorderBrush, BorderThickness = new Thickness(1), Cursor = Cursors.Hand, FocusVisualStyle = null };
        close.Click += (_, _) => dialog.Close();
        var closeSurface = new FrameworkElementFactory(typeof(Border), "CloseSurface");
        closeSurface.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
        closeSurface.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
        closeSurface.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
        closeSurface.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
        var closeText = new FrameworkElementFactory(typeof(ContentPresenter));
        closeText.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        closeText.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
        closeSurface.AppendChild(closeText);
        var closeTemplate = new ControlTemplate(typeof(Button)) { VisualTree = closeSurface };
        var closeHover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
        closeHover.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(95, 235, 66, 72)), "CloseSurface"));
        closeHover.Setters.Add(new Setter(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(190, 255, 118, 118)), "CloseSurface"));
        closeHover.Setters.Add(new Setter(Border.EffectProperty, new DropShadowEffect { Color = Color.FromRgb(255, 70, 78), BlurRadius = 13, ShadowDepth = 0, Opacity = .55 }, "CloseSurface"));
        closeTemplate.Triggers.Add(closeHover); close.Template = closeTemplate;
        Grid.SetColumn(close, 1); header.Children.Add(close); Grid.SetRow(header, 0); layout.Children.Add(header);
        dialog.SourceInitialized += (_, _) =>
        {
            ApplyDarkWindowChrome(dialog);
            var hwndSource = HwndSource.FromHwnd(new WindowInteropHelper(dialog).Handle);
            hwndSource?.AddHook((IntPtr hwnd, int message, IntPtr wParam, IntPtr lParam, ref bool handled) =>
            {
                const int WmNcHitTest = 0x0084;
                const int HtCaption = 2;
                if (message != WmNcHitTest || !GetWindowRect(hwnd, out var rect)) return IntPtr.Zero;
                var packed = lParam.ToInt64();
                var screenX = unchecked((short)(packed & 0xffff));
                var screenY = unchecked((short)((packed >> 16) & 0xffff));
                var dpi = VisualTreeHelper.GetDpi(dialog);
                var captionHeight = (int)Math.Round(68 * dpi.DpiScaleY);
                var closeArea = (int)Math.Round(52 * dpi.DpiScaleX);
                var backArea = pickerPageActive ? (int)Math.Round(60 * dpi.DpiScaleX) : 0;
                if (screenY < rect.Top || screenY > rect.Top + captionHeight || screenX < rect.Left + backArea || screenX >= rect.Right - closeArea) return IntPtr.Zero;
                handled = true;
                return new IntPtr(HtCaption);
            });
        };

        var content = new Grid { Margin = new Thickness(0, 4, 0, 16) };
        content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(160) });
        content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var previewPanel = new Grid { Margin = new Thickness(0, 0, 12, 0) };
        previewPanel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        previewPanel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        previewPanel.Children.Add(new TextBlock { Text = Translate("Pré-visualizar ícone"), Foreground = new SolidColorBrush(Color.FromRgb(160, 177, 191)), FontSize = 12, Margin = new Thickness(2, 0, 0, 8) });
        var preview = new Border { Width = 150, Height = 150, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, CornerRadius = new CornerRadius(9), Background = new SolidColorBrush(Color.FromArgb(105, 26, 35, 46)), BorderBrush = new SolidColorBrush(Color.FromArgb(55, palette.Accent.R, palette.Accent.G, palette.Accent.B)), BorderThickness = new Thickness(1), Padding = new Thickness(12), Child = new Grid() };
        var previewPath = !string.IsNullOrWhiteSpace(entry.IconPath) && File.Exists(entry.IconPath) ? entry.IconPath
            : File.Exists(entry.Path) || Directory.Exists(entry.Path) ? entry.Path
            : ResolveShortcutBackup(entry.ShortcutBackupPath) ?? entry.Path;
        var previewBitmap = new[] { ".png", ".jpg", ".jpeg", ".bmp", ".ico" }.Contains(System.IO.Path.GetExtension(previewPath), StringComparer.OrdinalIgnoreCase)
            ? GetImage(previewPath) : GetAppIcon(previewPath, string.Equals(previewPath, entry.IconPath, StringComparison.OrdinalIgnoreCase) ? entry.IconIndex : 0);
        var previewContent = (Grid)preview.Child;
        Image? previewImage = null;
        if (previewBitmap is not null)
        {
            previewImage = new Image { Source = previewBitmap, Width = 104, Height = 104, Stretch = Stretch.Uniform, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            previewContent.Children.Add(previewImage);
        }
        else
            previewContent.Children.Add(new TextBlock { Text = entry.DockletType == "Lixeira" ? "♲" : "✦", FontSize = 64, Foreground = accent, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center });
        preview.Cursor = Cursors.Hand;
        preview.AllowDrop = true;
        preview.ToolTip = new ToolTip
        {
            Content = new TextBlock
            {
                Text = Translate("Ícones do Windows ou arquivo manual.") + "\n" + Translate("Arraste um ícone aqui para trocar."),
                TextWrapping = TextWrapping.NoWrap,
                HorizontalAlignment = HorizontalAlignment.Left
            },
            Background = new SolidColorBrush(Color.FromRgb(13, 18, 25)), Foreground = new SolidColorBrush(Color.FromRgb(230, 236, 241)),
            BorderBrush = new SolidColorBrush(Color.FromArgb(150, palette.Accent.R, palette.Accent.G, palette.Accent.B)), BorderThickness = new Thickness(1), Padding = new Thickness(10, 7, 10, 7)
        };
        ToolTipService.SetInitialShowDelay(preview, 300);
        preview.MouseLeftButtonDown += (_, e) =>
        {
            e.Handled = true;
            SwitchToPickerPage();
        };
        bool IsSupportedIconFile(string path) => new[] { ".ico", ".png", ".jpg", ".jpeg", ".bmp", ".exe", ".dll", ".icl", ".cpl", ".lnk", ".url" }
            .Contains(System.IO.Path.GetExtension(path), StringComparer.OrdinalIgnoreCase);
        string? GetDroppedIconFile(DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop) || e.Data.GetData(DataFormats.FileDrop) is not string[] paths) return null;
            return paths.FirstOrDefault(path => File.Exists(path) && IsSupportedIconFile(path));
        }
        preview.DragEnter += (_, e) =>
        {
            e.Effects = GetDroppedIconFile(e) is not null ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        };
        preview.DragOver += (_, e) =>
        {
            e.Effects = GetDroppedIconFile(e) is not null ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        };
        preview.Drop += (_, e) =>
        {
            var droppedIcon = GetDroppedIconFile(e);
            if (droppedIcon is null) { e.Effects = DragDropEffects.None; e.Handled = true; return; }
            var extension = System.IO.Path.GetExtension(droppedIcon);
            var droppedImage = new[] { ".png", ".jpg", ".jpeg", ".bmp", ".ico" }.Contains(extension, StringComparer.OrdinalIgnoreCase)
                ? GetImage(droppedIcon) : GetAppIcon(droppedIcon, 0);
            if (droppedImage is null)
            {
                e.Effects = DragDropEffects.None;
                ShowDockMessage("O arquivo arrastado não contém um ícone que possa ser carregado.", Translate("Propriedades do ícone"), image: MessageBoxImage.Information);
                e.Handled = true;
                return;
            }
            entry.IconPath = droppedIcon;
            entry.IconIndex = 0;
            if (previewImage is null)
            {
                previewContent.Children.Clear();
                previewImage = new Image { Width = 104, Height = 104, Stretch = Stretch.Uniform, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                previewContent.Children.Add(previewImage);
            }
            previewImage.Source = droppedImage;
            SaveSettings(); RenderItems();
            e.Effects = DragDropEffects.Copy;
            e.Handled = true;
        };
        Grid.SetRow(preview, 1); previewPanel.Children.Add(preview); Grid.SetColumn(previewPanel, 0); content.Children.Add(previewPanel);

        var fields = new Grid { Margin = new Thickness(6, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
        fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(78) });
        fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        fields.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        for (var i = 0; i < 4; i++) fields.RowDefinitions.Add(new RowDefinition { Height = new GridLength(44) });
        TextBox MakeInput(string text)
        {
            var input = new TextBox
            {
                Text = text, Height = 34, Padding = new Thickness(9, 4, 9, 4),
                Background = new SolidColorBrush(Color.FromRgb(22, 29, 38)), Foreground = Brushes.White,
                CaretBrush = accent, BorderBrush = new SolidColorBrush(Color.FromRgb(55, 68, 81)),
                BorderThickness = new Thickness(1), VerticalContentAlignment = VerticalAlignment.Center,
                FontSize = 12, MinWidth = 0, FocusVisualStyle = null
            };
            var surface = new FrameworkElementFactory(typeof(Border), "InputSurface");
            surface.SetValue(Border.CornerRadiusProperty, new CornerRadius(6));
            surface.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
            surface.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
            surface.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
            var contentHost = new FrameworkElementFactory(typeof(ScrollViewer));
            contentHost.Name = "PART_ContentHost";
            contentHost.SetValue(ScrollViewer.FocusableProperty, false);
            surface.AppendChild(contentHost);
            var template = new ControlTemplate(typeof(TextBox)) { VisualTree = surface };
            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(135, palette.Accent.R, palette.Accent.G, palette.Accent.B)), "InputSurface"));
            template.Triggers.Add(hover);
            var focused = new Trigger { Property = UIElement.IsKeyboardFocusedProperty, Value = true };
            focused.Setters.Add(new Setter(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(220, palette.Accent.R, palette.Accent.G, palette.Accent.B)), "InputSurface"));
            template.Triggers.Add(focused);
            input.Template = template;
            return input;
        }
        void AddField(int row, string label, TextBox input, bool browseFile = false, bool browseFolder = false)
        {
            var caption = new TextBlock { Text = label, Foreground = new SolidColorBrush(Color.FromRgb(190, 201, 211)), FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
            fields.Children.Add(caption); Grid.SetRow(caption, row);
            fields.Children.Add(input); Grid.SetRow(input, row); Grid.SetColumn(input, 1);
            if (browseFile || browseFolder)
            {
                var browse = new Button { Content = "…", Width = 28, Height = 30, Margin = new Thickness(5, 0, 0, 0), Padding = new Thickness(0), Background = new SolidColorBrush(Color.FromArgb(145, 31, 40, 51)), Foreground = accent, BorderBrush = new SolidColorBrush(Color.FromRgb(55, 68, 81)), BorderThickness = new Thickness(1), Cursor = Cursors.Hand, FocusVisualStyle = null };
                var browseSurface = new FrameworkElementFactory(typeof(Border), "BrowseSurface");
                browseSurface.SetValue(Border.CornerRadiusProperty, new CornerRadius(6));
                browseSurface.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
                browseSurface.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
                browseSurface.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
                var browseContent = new FrameworkElementFactory(typeof(ContentPresenter));
                browseContent.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
                browseContent.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
                browseSurface.AppendChild(browseContent);
                var browseTemplate = new ControlTemplate(typeof(Button)) { VisualTree = browseSurface };
                var browseHover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
                browseHover.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(48, palette.Accent.R, palette.Accent.G, palette.Accent.B)), "BrowseSurface"));
                browseHover.Setters.Add(new Setter(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(155, palette.Accent.R, palette.Accent.G, palette.Accent.B)), "BrowseSurface"));
                browseHover.Setters.Add(new Setter(Border.EffectProperty, new DropShadowEffect { Color = palette.Accent, BlurRadius = 9, ShadowDepth = 0, Opacity = .24 }, "BrowseSurface"));
                browseTemplate.Triggers.Add(browseHover);
                var browsePressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
                browsePressed.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(82, palette.Accent.R, palette.Accent.G, palette.Accent.B)), "BrowseSurface"));
                browseTemplate.Triggers.Add(browsePressed);
                browse.Template = browseTemplate;
                browse.Click += (_, _) =>
                {
                    if (browseFolder)
                    {
                        var picker = new OpenFolderDialog { Title = Translate("Escolha uma pasta"), FolderName = input.Text };
                        if (picker.ShowDialog(dialog) == true) input.Text = picker.FolderName;
                    }
                    else
                    {
                        var picker = new OpenFileDialog { Title = Translate("Alterar destino do ícone"), Filter = Translate("Todos os arquivos|*.*"), FileName = input.Text };
                        if (picker.ShowDialog(dialog) == true) input.Text = picker.FileName;
                    }
                };
                fields.Children.Add(browse); Grid.SetRow(browse, row); Grid.SetColumn(browse, 2);
            }
        }
        var originalEntryPath = entry.Path;
        var originalShortcutPath = File.Exists(originalEntryPath) || Directory.Exists(originalEntryPath)
            ? originalEntryPath
            : ResolveShortcutBackup(entry.ShortcutBackupPath) ?? originalEntryPath;
        var originalIsShortcut = string.Equals(System.IO.Path.GetExtension(originalShortcutPath), ".lnk", StringComparison.OrdinalIgnoreCase);
        var resolvedShortcutTarget = originalIsShortcut
            ? ResolveShortcutTarget(originalShortcutPath) ?? GetRunningExecutablePath(entry.Name)
            : null;
        var displayedTarget = resolvedShortcutTarget ?? originalShortcutPath;
        var initialWorkingDirectory = entry.WorkingDirectory;
        if (originalIsShortcut && !string.IsNullOrWhiteSpace(resolvedShortcutTarget))
            initialWorkingDirectory = ResolveShortcutWorkingDirectory(originalShortcutPath)
                ?? System.IO.Path.GetDirectoryName(resolvedShortcutTarget)
                ?? initialWorkingDirectory;
        var nameInput = MakeInput(entry.Name);
        var pathInput = MakeInput(displayedTarget);
        var workingInput = MakeInput(initialWorkingDirectory);
        AddField(0, Translate("Nome"), nameInput);
        AddField(1, Translate("Destino"), pathInput, browseFile: true);
        AddField(2, Translate("Iniciar em"), workingInput, browseFolder: true);
        var modePanel = new StackPanel();
        var launchModeCombo = Combo(modePanel, "Executar", new[] { "Normal", "Minimizado", "Maximizado" }, entry.LaunchMode);
        modePanel.Children.Remove(launchModeCombo);
        launchModeCombo.Margin = new Thickness(0);
        launchModeCombo.Height = 34;
        launchModeCombo.MinHeight = 34;
        var modeLabel = new TextBlock { Text = Translate("Executar"), Foreground = new SolidColorBrush(Color.FromRgb(190, 201, 211)), FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
        fields.Children.Add(modeLabel); Grid.SetRow(modeLabel, 3);
        fields.Children.Add(launchModeCombo); Grid.SetRow(launchModeCombo, 3); Grid.SetColumn(launchModeCombo, 1);
        Grid.SetColumn(fields, 1); content.Children.Add(fields); Grid.SetRow(content, 1); layout.Children.Add(content);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        Button MakeAction(string text, bool primary)
        {
            var background = new SolidColorBrush(Color.FromArgb(165, 38, 49, 62));
            var idleBorder = new SolidColorBrush(Color.FromArgb(78, palette.Accent.R, palette.Accent.G, palette.Accent.B));
            var button = new Button { Content = text, MinWidth = 86, Height = 34, Margin = new Thickness(8, 0, 0, 0), Padding = new Thickness(14, 5, 14, 5), Background = background, Foreground = Brushes.White, BorderBrush = idleBorder, BorderThickness = new Thickness(1), Cursor = Cursors.Hand, IsDefault = primary, FocusVisualStyle = null };
            var border = new FrameworkElementFactory(typeof(Border), "ActionSurface");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
            border.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
            border.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
            var presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            presenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            presenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(presenter);
            var template = new ControlTemplate(typeof(Button)) { VisualTree = border };
            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(75, palette.Accent.R, palette.Accent.G, palette.Accent.B)), "ActionSurface"));
            hover.Setters.Add(new Setter(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(175, palette.Accent.R, palette.Accent.G, palette.Accent.B)), "ActionSurface"));
            hover.Setters.Add(new Setter(Border.EffectProperty, new DropShadowEffect { Color = palette.Accent, BlurRadius = 13, ShadowDepth = 0, Opacity = .42 }, "ActionSurface"));
            template.Triggers.Add(hover);
            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(120, palette.Accent.R, palette.Accent.G, palette.Accent.B)), "ActionSurface"));
            template.Triggers.Add(pressed);
            button.Template = template;
            return button;
        }
        var cancel = MakeAction(Translate("Cancelar"), false);
        var save = MakeAction(Translate("Salvar"), true);
        cancel.Click += (_, _) => dialog.Close();
        save.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(nameInput.Text) || string.IsNullOrWhiteSpace(pathInput.Text))
            {
                ShowDockMessage("Preencha o nome e o destino do atalho.", Translate("Propriedades do ícone"), image: MessageBoxImage.Information);
                return;
            }
            var newPath = Environment.ExpandEnvironmentVariables(pathInput.Text.Trim());
            entry.Name = nameInput.Text.Trim();
            var keepOriginalShortcut = originalIsShortcut && !string.IsNullOrWhiteSpace(resolvedShortcutTarget)
                && string.Equals(newPath, Environment.ExpandEnvironmentVariables(resolvedShortcutTarget), StringComparison.OrdinalIgnoreCase);
            entry.Path = keepOriginalShortcut ? originalShortcutPath : newPath;
            entry.WorkingDirectory = Environment.ExpandEnvironmentVariables(workingInput.Text.Trim());
            entry.LaunchMode = ComboValue(launchModeCombo);
            if (keepOriginalShortcut)
                entry.ShortcutBackupPath = CacheShortcutFile(originalShortcutPath);
            else if (File.Exists(newPath) && new[] { ".lnk", ".url" }.Contains(System.IO.Path.GetExtension(newPath), StringComparer.OrdinalIgnoreCase))
                entry.ShortcutBackupPath = CacheShortcutFile(newPath);
            else
                entry.ShortcutBackupPath = "";
            SaveSettings(); ApplyAppearance(); RenderItems();
            dialog.Close();
        };
        buttons.Children.Add(cancel); buttons.Children.Add(save); Grid.SetRow(buttons, 2); layout.Children.Add(buttons);
        propertiesSurface = new Border { CornerRadius = new CornerRadius(15), Background = new SolidColorBrush(Color.FromArgb(248, 13, 18, 25)), BorderBrush = new SolidColorBrush(Color.FromArgb(92, palette.Accent.R, palette.Accent.G, palette.Accent.B)), BorderThickness = new Thickness(1), Child = layout, Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 24, ShadowDepth = 5, Opacity = .55 } };
        dialog.Content = propertiesSurface;
        void ReturnToProperties()
        {
            pickerPageActive = false;
            dialog.Title = Translate("Propriedades do ícone");
            dialog.Content = propertiesSurface;
            CenterWindowOnMonitor(dialog, this, 500, 320);
        }
        void SwitchToPickerPage()
        {
            pickerPageActive = true;
            dialog.Title = Translate("Escolher ícone");
            UIElement pickerView;
            try
            {
                pickerView = BuildIconPickerView(dialog, ReturnToProperties, (path, index) =>
                {
                    try
                    {
                        var extension = System.IO.Path.GetExtension(path);
                        var bitmap = new[] { ".png", ".jpg", ".jpeg", ".bmp", ".ico" }.Contains(extension, StringComparer.OrdinalIgnoreCase)
                            ? GetImage(path) : GetAppIcon(path, index);
                        if (bitmap is null) throw new InvalidDataException("Não foi possível extrair o ícone selecionado.");
                        entry.IconPath = path; entry.IconIndex = index;
                        if (previewImage is null)
                        {
                            previewContent.Children.Clear();
                            previewImage = new Image { Width = 104, Height = 104, Stretch = Stretch.Uniform, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                            previewContent.Children.Add(previewImage);
                        }
                        previewImage.Source = bitmap;
                        SaveSettings(); RenderItems();
                        ReturnToProperties();
                    }
                    catch (Exception ex)
                    {
                        ReturnToProperties();
                        ShowDockMessage("Não foi possível aplicar este ícone.\n" + ex.Message, Translate("Propriedades do ícone"), image: MessageBoxImage.Error);
                    }
                }, dialog.Close);
            }
            catch (Exception ex)
            {
                pickerPageActive = false;
                dialog.Title = Translate("Propriedades do ícone");
                ShowDockMessage("Não foi possível carregar os ícones do Windows.\n" + ex.Message, Translate("Propriedades do ícone"), image: MessageBoxImage.Error);
                return;
            }
            dialog.Content = pickerView;
            CenterWindowOnMonitor(dialog, this, 680, 500);
        }
        dialog.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape) { dialog.Close(); e.Handled = true; }
        };
        dialog.Loaded += (_, _) => { if (!pickerPageActive) { nameInput.Focus(); nameInput.SelectAll(); } };
        if (openIconPickerImmediately) SwitchToPickerPage();
        else CenterWindowOnMonitor(dialog, this, dialog.Width, dialog.Height);
        dialog.Show();
    }

    private void DockRightClickPreview(object sender, MouseButtonEventArgs e)
    {
        DependencyObject? current = e.OriginalSource as DependencyObject;
        while (current is not null && !ReferenceEquals(current, this))
        {
            if (current is FrameworkElement element && element.Tag is DockEntry)
                return; // Keep the item-specific menu, which also includes Dock settings.
            try { current = VisualTreeHelper.GetParent(current); }
            catch { current = null; }
        }
        DockMenu(sender, e);
    }

    private Point CaptureMenuAnchorScreen(object? sender, MouseEventArgs e)
    {
        try
        {
            if (sender is FrameworkElement element)
                return element.PointToScreen(e.GetPosition(element));
        }
        catch { }
        try { return Shell.PointToScreen(e.GetPosition(Shell)); }
        catch { return PointToScreen(new Point(ActualWidth / 2, ActualHeight / 2)); }
    }

    private void DockMenu(object sender, MouseButtonEventArgs e)
    {
        var settingsAnchor = CaptureMenuAnchorScreen(sender, e);
        var menu = new ContextMenu();
        MenuItem(menu, "Configurações do Dock…", (_, _) => OpenSettings(settingsAnchor));
        var add = new MenuItem { Header = "Adicionar item" }; menu.Items.Add(add);
        var separators = new MenuItem { Header = "Separador" }; add.Items.Add(separators);
        foreach (var style in SeparatorStyles) AddMenuEntry(separators, style, (_, _) => AddSeparator(style));
        AddMenuEntry(add, "Arquivo ou aplicativo…", (_, _) => AddContent("Arquivo"));
        AddMenuEntry(add, "Pasta…", (_, _) => AddContent("Pasta"));
        AddMenuEntry(add, "Ícone em branco", (_, _) => AddContent("Ícone em branco"));
        var position = new MenuItem { Header = "Posição na tela" }; menu.Items.Add(position);
        foreach (var edge in new[] { "Superior", "Inferior", "Esquerda", "Direita" })
            AddMenuEntry(position, edge, (_, _) => { settings.Edge = edge; settings.FreeDockEdge = edge; UpdateAutoHideMode(); ApplyAppearance(); RenderItems(); SaveSettings(); });
        var addDock = new MenuItem { Header = "Criar outro dock" }; menu.Items.Add(addDock);
        AddMenuEntry(addDock, "Dock à esquerda", (_, _) => CreateDock("Dock à esquerda", "Esquerda"));
        AddMenuEntry(addDock, "Dock à direita", (_, _) => CreateDock("Dock à direita", "Direita"));
        AddMenuEntry(addDock, "Dock superior", (_, _) => CreateDock("Dock superior", "Superior"));
        AddMenuEntry(addDock, "Dock inferior", (_, _) => CreateDock("Dock inferior", "Inferior"));
        var duplicateDock = new MenuItem { Header = "Duplicar dock" }; menu.Items.Add(duplicateDock);
        AddMenuEntry(duplicateDock, "Dock à esquerda", (_, _) => DuplicateDock("Esquerda"));
        AddMenuEntry(duplicateDock, "Dock à direita", (_, _) => DuplicateDock("Direita"));
        AddMenuEntry(duplicateDock, "Dock superior", (_, _) => DuplicateDock("Superior"));
        AddMenuEntry(duplicateDock, "Dock inferior", (_, _) => DuplicateDock("Inferior"));
        var visibilityToggle = new MenuItem { Header = settings.AutoHide ? "Travar dock" : "Ocultar automaticamente" };
        visibilityToggle.Click += (_, _) =>
        {
            var enableAutoHide = !settings.AutoHide;
            if (autoHideSettingsControl is { IsLoaded: true } control)
                control.IsChecked = enableAutoHide;
            else
            {
                settings.AutoHide = enableAutoHide;
                UpdateAutoHideMode();
                SaveSettings();
            }
        };
        menu.Items.Add(visibilityToggle);
        var lockItem = new MenuItem { Header = settings.Locked ? "Destravar ícones" : "Travar ícones" }; lockItem.Click += (_, _) => { settings.Locked = !settings.Locked; SaveSettings(); }; menu.Items.Add(lockItem);
        if (Application.Current.Windows.OfType<MainWindow>().Count() > 1) MenuItem(menu, "Cancelar este dock", (_, _) => RemoveDockPermanently());
        MenuItem(menu, GetDockExitMenuLabel(), (_, _) => ExitDockFromMenu());
        if (Application.Current.Windows.OfType<MainWindow>().Count() > 1)
            MenuItem(menu, "Sair de todos os docks", (_, _) => ExitApplication());
        ApplyMenuTheme(menu); menu.IsOpen = true; e.Handled = true;
    }

    private static void MenuItem(ContextMenu menu, string title, RoutedEventHandler action) { var item = new MenuItem { Header = title }; item.Click += action; menu.Items.Add(item); }
    private void ApplyMenuTheme(ContextMenu menu)
    {
        TranslateMenuItems(menu.Items.OfType<MenuItem>());
        menu.Opened += (_, _) =>
        {
            contextMenuOpen = true;
            rightClickMenuPending = false;
            hideTimer.Stop();
            if (!shiftDockDragging && !isReordering) hoverAnimationTimer.Stop();
        };
        menu.Closed += (_, _) =>
        {
            contextMenuOpen = false;
            rightClickMenuPending = false;
            if (!shiftDockDragPending && dragEntry is null) ResetHoverMagnification();
            if (shiftDragCaptureReleasedForMenu || entryDragCaptureReleasedForMenu)
                Dispatcher.BeginInvoke(new Action(ResumeOrFinishDragAfterContextMenu), DispatcherPriority.Input);
            if (IsAutoHideActive && !settingsDialogOpen && dragEntry is null && !externalFileDragActive && !Shell.IsMouseOver)
            {
                hideTimer.Interval = TimeSpan.FromMilliseconds(settings.HideDelayMilliseconds);
                hideTimer.Start();
            }
        };
        var palette = GetPalette();
        var background = new SolidColorBrush(Color.FromArgb(252, palette.Background.R, palette.Background.G, palette.Background.B));
        var foreground = new SolidColorBrush(Color.FromRgb(219, 226, 229));
        // Match the dark blue hover from the main menu. An opaque blended
        // color also prevents desktop wallpaper from washing out submenu text.
        static byte Mix(byte foreground, byte background, double amount) => (byte)Math.Clamp((int)Math.Round(foreground * amount + background * (1 - amount)), 0, 255);
        var hover = new SolidColorBrush(Color.FromRgb(
            Mix(palette.Accent.R, palette.Background.R, .32),
            Mix(palette.Accent.G, palette.Background.G, .32),
            Mix(palette.Accent.B, palette.Background.B, .32)));
        menu.Background = background; menu.Foreground = foreground; menu.BorderBrush = new SolidColorBrush(Color.FromArgb(70, palette.Accent.R, palette.Accent.G, palette.Accent.B)); menu.BorderThickness = new Thickness(1); menu.Padding = new Thickness(5);
        menu.Resources[SystemColors.MenuBrushKey] = background; menu.Resources[SystemColors.MenuTextBrushKey] = foreground;
        menu.Resources[SystemColors.MenuHighlightBrushKey] = hover; menu.Resources[SystemColors.HighlightTextBrushKey] = foreground;
        var menuOutline = new SolidColorBrush(Color.FromArgb(92, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        menu.Resources[SystemColors.ControlBrushKey] = background;
        menu.Resources[SystemColors.ControlTextBrushKey] = foreground;
        menu.Resources[SystemColors.ControlLightBrushKey] = menuOutline;
        menu.Resources[SystemColors.ControlDarkBrushKey] = background;
        menu.Resources[SystemColors.HighlightBrushKey] = hover;
        menu.Resources[SystemColors.ActiveBorderBrushKey] = menuOutline;
        menu.Resources[SystemColors.WindowFrameBrushKey] = menuOutline;
        var divider = new SolidColorBrush(Color.FromArgb(64, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        var dividerStyle = new Style(typeof(Separator));
        dividerStyle.Setters.Add(new Setter(FrameworkElement.HeightProperty, 1d));
        dividerStyle.Setters.Add(new Setter(FrameworkElement.MarginProperty, new Thickness(9, 4, 9, 4)));
        var dividerTemplate = new ControlTemplate(typeof(Separator));
        var dividerLine = new FrameworkElementFactory(typeof(Border));
        dividerLine.SetValue(Border.HeightProperty, 1d);
        dividerLine.SetValue(Border.BackgroundProperty, divider);
        dividerTemplate.VisualTree = dividerLine;
        dividerStyle.Setters.Add(new Setter(Control.TemplateProperty, dividerTemplate));
        menu.Resources[typeof(Separator)] = dividerStyle;
        Application.Current.Resources[SystemColors.MenuBrushKey] = background;
        Application.Current.Resources[SystemColors.MenuTextBrushKey] = foreground;
        Application.Current.Resources[SystemColors.MenuHighlightBrushKey] = hover;
        Application.Current.Resources[SystemColors.HighlightTextBrushKey] = foreground;
        Application.Current.Resources[SystemColors.ActiveBorderBrushKey] = menuOutline;
        Application.Current.Resources[SystemColors.WindowFrameBrushKey] = menuOutline;
        Application.Current.Resources[SystemColors.ControlBrushKey] = background;
        Application.Current.Resources[SystemColors.ControlTextBrushKey] = foreground;
        Application.Current.Resources[SystemColors.WindowBrushKey] = background;
        Application.Current.Resources[SystemColors.WindowTextBrushKey] = foreground;
        Application.Current.Resources[SystemColors.ControlLightBrushKey] = menuOutline;
        Application.Current.Resources[SystemColors.ControlDarkBrushKey] = background;
        Application.Current.Resources[SystemColors.HighlightBrushKey] = hover;
        Application.Current.Resources[typeof(Separator)] = dividerStyle;
        var menuTemplate = new ControlTemplate(typeof(ContextMenu));
        var outer = new FrameworkElementFactory(typeof(Border)); outer.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty)); outer.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty)); outer.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty)); outer.SetValue(Border.CornerRadiusProperty, new CornerRadius(10)); outer.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
        var presenter = new FrameworkElementFactory(typeof(ItemsPresenter)); outer.AppendChild(presenter); menuTemplate.VisualTree = outer; menu.Template = menuTemplate;
        var itemStyle = new Style(typeof(MenuItem));
        itemStyle.Setters.Add(new Setter(Control.BackgroundProperty, background));
        itemStyle.Setters.Add(new Setter(Control.ForegroundProperty, foreground));
        itemStyle.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(12, 7, 14, 7)));
        itemStyle.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(0)));
        itemStyle.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Stretch));
        itemStyle.Setters.Add(new Setter(Control.TemplateProperty, CreateMenuItemTemplate(background, foreground, hover, !settings.DisableMinimizeAnimations)));
        var selected = new Trigger { Property = System.Windows.Controls.MenuItem.IsHighlightedProperty, Value = true };
        selected.Setters.Add(new Setter(Control.BackgroundProperty, hover));
        selected.Setters.Add(new Setter(Control.ForegroundProperty, foreground));
        itemStyle.Triggers.Add(selected); menu.Resources[typeof(MenuItem)] = itemStyle;
        foreach (var item in menu.Items.OfType<MenuItem>()) ApplyMenuItemTheme(item, itemStyle, background, foreground, hover, palette);
    }

    private static ControlTemplate CreateMenuItemTemplate(Brush background, Brush foreground, Brush hover, bool animate)
    {
        var template = new ControlTemplate(typeof(MenuItem));
        var root = new FrameworkElementFactory(typeof(Grid));
        var frame = new FrameworkElementFactory(typeof(Border), "ItemFrame");
        frame.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
        frame.SetValue(Border.CornerRadiusProperty, new CornerRadius(4));
        frame.SetValue(Border.MarginProperty, new Thickness(2, 1, 2, 1));
        root.AppendChild(frame);

        var content = new FrameworkElementFactory(typeof(DockPanel));
        content.SetValue(FrameworkElement.MarginProperty, new Thickness(11, 7, 10, 7));
        var checkMark = new FrameworkElementFactory(typeof(TextBlock), "CheckMark");
        checkMark.SetValue(TextBlock.TextProperty, "✓");
        checkMark.SetValue(TextBlock.WidthProperty, 14d);
        checkMark.SetValue(TextBlock.MarginProperty, new Thickness(0, 0, 8, 0));
        checkMark.SetValue(TextBlock.ForegroundProperty, foreground);
        checkMark.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
        checkMark.SetValue(FrameworkElement.VisibilityProperty, Visibility.Collapsed);
        checkMark.SetValue(DockPanel.DockProperty, Dock.Left);
        content.AppendChild(checkMark);
        var header = new FrameworkElementFactory(typeof(ContentPresenter), "HeaderPresenter");
        header.SetValue(ContentPresenter.ContentSourceProperty, "Header");
        header.SetValue(ContentPresenter.RecognizesAccessKeyProperty, true);
        header.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
        var arrow = new FrameworkElementFactory(typeof(TextBlock), "SubmenuArrow");
        arrow.SetValue(TextBlock.TextProperty, "›");
        arrow.SetValue(TextBlock.FontSizeProperty, 18d);
        arrow.SetValue(TextBlock.MarginProperty, new Thickness(14, -2, 0, 0));
        arrow.SetValue(TextBlock.ForegroundProperty, foreground);
        arrow.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
        arrow.SetValue(DockPanel.DockProperty, Dock.Right);
        content.AppendChild(arrow);
        content.AppendChild(header);
        frame.AppendChild(content);

        var popup = new FrameworkElementFactory(typeof(Popup), "PART_Popup");
        popup.SetValue(Popup.AllowsTransparencyProperty, true);
        popup.SetValue(Popup.FocusableProperty, false);
        popup.SetValue(Popup.PlacementProperty, PlacementMode.Right);
        popup.SetValue(Popup.PopupAnimationProperty, animate ? PopupAnimation.Fade : PopupAnimation.None);
        popup.SetBinding(Popup.IsOpenProperty, new Binding(nameof(System.Windows.Controls.MenuItem.IsSubmenuOpen)) { RelativeSource = new RelativeSource(RelativeSourceMode.TemplatedParent) });
        popup.SetBinding(Popup.PlacementTargetProperty, new Binding { RelativeSource = new RelativeSource(RelativeSourceMode.TemplatedParent) });
        var popupFrame = new FrameworkElementFactory(typeof(Border));
        popupFrame.SetValue(Border.BackgroundProperty, background);
        popupFrame.SetValue(Border.BorderBrushProperty, Brushes.Transparent);
        popupFrame.SetValue(Border.BorderThicknessProperty, new Thickness(0));
        popupFrame.SetValue(Border.CornerRadiusProperty, new CornerRadius(9));
        popupFrame.SetValue(Border.PaddingProperty, new Thickness(4));
        popupFrame.SetValue(Border.SnapsToDevicePixelsProperty, true);
        var items = new FrameworkElementFactory(typeof(ItemsPresenter));
        items.SetValue(KeyboardNavigation.DirectionalNavigationProperty, KeyboardNavigationMode.Cycle);
        popupFrame.AppendChild(items);
        popup.AppendChild(popupFrame);
        root.AppendChild(popup);
        template.VisualTree = root;

        var highlighted = new Trigger { Property = System.Windows.Controls.MenuItem.IsHighlightedProperty, Value = true };
        highlighted.Setters.Add(new Setter(Border.BackgroundProperty, hover, "ItemFrame"));
        template.Triggers.Add(highlighted);
        var checkable = new Trigger { Property = System.Windows.Controls.MenuItem.IsCheckableProperty, Value = true };
        checkable.Setters.Add(new Setter(UIElement.VisibilityProperty, Visibility.Visible, "CheckMark"));
        template.Triggers.Add(checkable);
        var checkedItem = new Trigger { Property = System.Windows.Controls.MenuItem.IsCheckedProperty, Value = true };
        checkedItem.Setters.Add(new Setter(TextBlock.TextProperty, "✓", "CheckMark"));
        template.Triggers.Add(checkedItem);        var hasItems = new Trigger { Property = System.Windows.Controls.MenuItem.HasItemsProperty, Value = false };
        hasItems.Setters.Add(new Setter(UIElement.VisibilityProperty, Visibility.Collapsed, "SubmenuArrow"));
        template.Triggers.Add(hasItems);
        var disabled = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
        disabled.Setters.Add(new Setter(UIElement.OpacityProperty, .48));
        template.Triggers.Add(disabled);
        return template;
    }

    private static void ApplyMenuItemTheme(MenuItem item, Style style, Brush background, Brush foreground, Brush hover, (Color Background, Color Accent) palette)
    {
        item.Style = style; item.Background = background; item.Foreground = foreground;
        item.Resources[typeof(MenuItem)] = style;
        item.Resources[SystemColors.MenuBrushKey] = background; item.Resources[SystemColors.MenuTextBrushKey] = foreground;
        item.Resources[SystemColors.MenuHighlightBrushKey] = hover; item.Resources[SystemColors.HighlightTextBrushKey] = foreground;
        item.Resources[SystemColors.ControlBrushKey] = background;
        item.Resources[SystemColors.ControlTextBrushKey] = foreground;
        item.Resources[SystemColors.ControlLightBrushKey] = hover;
        item.Resources[SystemColors.ControlDarkBrushKey] = background;
        item.Resources[typeof(Separator)] = Application.Current.Resources[typeof(Separator)];
        foreach (var child in item.Items.OfType<MenuItem>()) ApplyMenuItemTheme(child, style, background, foreground, hover, palette);
    }

    private void HideDock()
    {
        if (!IsAutoHideActive || (isHidden && (!visibilityTransitionActive || visibilityTransitionHiding))) return;
        CloseFloatingDockLabels();
        RestoreConfiguredZOrder();
        if (!visibilityTransitionActive)
        {
            restoreLeft = Left; restoreTop = Top;
            hiddenEdge = settings.Edge;
            var area = GetWorkArea();
            if (hiddenEdge == "Livre")
            {
                var distances = new[] { ("Esquerda", Math.Abs(Left - area.Left)), ("Direita", Math.Abs(area.Right - (Left + Width))), ("Superior", Math.Abs(Top - area.Top)), ("Inferior", Math.Abs(area.Bottom - (Top + Height))) };
                hiddenEdge = distances.OrderBy(item => item.Item2).First().Item1;
            }
        }
        var workArea = GetWorkArea();
        var targetLeft = restoreLeft;
        var targetTop = restoreTop;
        var screen = WinForms.Screen.AllScreens.FirstOrDefault(item => item.DeviceName == settings.MonitorDeviceName)
            ?? WinForms.Screen.PrimaryScreen ?? WinForms.Screen.AllScreens[0];
        var dpi = VisualTreeHelper.GetDpi(this);
        switch (hiddenEdge)
        {
            // Move completely beyond the monitor bounds while hidden. The
            // WorkingArea ends at the taskbar, so using it here leaves a
            // topmost dock sitting over the taskbar itself.
            case "Esquerda": targetLeft = screen.Bounds.Left / dpi.DpiScaleX - Width; break;
            case "Direita": targetLeft = screen.Bounds.Right / dpi.DpiScaleX; break;
            case "Superior": targetTop = screen.Bounds.Top / dpi.DpiScaleY - Height; break;
            default: targetTop = screen.Bounds.Bottom / dpi.DpiScaleY; break;
        }
        isHidden = true;
        StartVisibilityTransition(targetLeft, targetTop, true);
    }

    private bool IsPointerNearRevealEdge()
    {
        try
        {
            var edge = isHidden ? hiddenEdge : settings.Edge;
            if (!IsDockEdge(edge)) return false;
            var monitor = WinForms.Screen.AllScreens.FirstOrDefault(s => s.DeviceName == settings.MonitorDeviceName)
                ?? WinForms.Screen.FromPoint(WinForms.Cursor.Position);
            var work = monitor.WorkingArea;
            var anchorLeft = isHidden ? restoreLeft : Left;
            var anchorTop = isHidden ? restoreTop : Top;
            var topLeft = PointToScreen(new Point(anchorLeft - Left, anchorTop - Top));
            var bottomRight = PointToScreen(new Point(anchorLeft - Left + ActualWidth, anchorTop - Top + ActualHeight));
            var cursor = WinForms.Cursor.Position;
            const int revealPixels = 10;
            return edge switch
            {
                "Esquerda" => cursor.X >= work.Left && cursor.X <= work.Left + revealPixels && cursor.Y >= topLeft.Y && cursor.Y <= bottomRight.Y,
                "Direita" => cursor.X <= work.Right && cursor.X >= work.Right - revealPixels && cursor.Y >= topLeft.Y && cursor.Y <= bottomRight.Y,
                "Superior" => cursor.Y >= work.Top && cursor.Y <= work.Top + revealPixels && cursor.X >= topLeft.X && cursor.X <= bottomRight.X,
                "Inferior" => cursor.Y <= work.Bottom && cursor.Y >= work.Bottom - revealPixels && cursor.X >= topLeft.X && cursor.X <= bottomRight.X,
                _ => false
            };
        }
        catch { return false; }
    }

    private void CheckRevealPointer()
    {
        if (!IsLoaded) return;
        if (!IsAutoHideActive)
        {
            revealTimer.Stop();
            hideTimer.Stop();
            showTimer.Stop();
            if (isHidden) ShowDock();
            return;
        }
        if (!isHidden)
        {
            if (!contextMenuOpen && !settingsDialogOpen && dragEntry is null && !shiftDockDragPending
                && !externalFileDragActive && !Shell.IsMouseOver && !IsPointerNearRevealEdge() && !hideTimer.IsEnabled)
            {
                hideTimer.Interval = TimeSpan.FromMilliseconds(settings.HideDelayMilliseconds);
                hideTimer.Start();
            }
            return;
        }
        if (!IsPointerNearRevealEdge()) return;
        if (WinForms.Control.MouseButtons != WinForms.MouseButtons.None)
        {
            externalFileDragActive = true;
            externalDragMonitorTimer.Start();
            hideTimer.Stop();
        }
        ShowDock();
    }

    private void ShowDock()
    {
        if (!isHidden && (!visibilityTransitionActive || !visibilityTransitionHiding)) return;
        hideTimer.Stop();
        isHidden = false;
        Opacity = 1;
        RestoreConfiguredZOrder();
        StartVisibilityTransition(restoreLeft, restoreTop, false);
        if (!visibilityTransitionActive) OpenFixedDockLabels();
    }

    private void CloseFloatingDockLabels()
    {
        foreach (var popup in fixedLabelPopups)
            popup.IsOpen = false;
        foreach (var visual in hoverVisuals)
            if (visual.NameTip is { IsOpen: true } tip) tip.IsOpen = false;
    }

    private void OpenFixedDockLabels()
    {
        if (isHidden || !IsVisible || !settings.ShowLabels) return;
        foreach (var popup in fixedLabelPopups)
            popup.IsOpen = true;
    }

    private void UpdateAutoHideMode()
    {
        if (IsAutoHideActive)
        {
            revealTimer.Start();
            return;
        }

        revealTimer.Stop();
        hideTimer.Stop();
        showTimer.Stop();
        if (isHidden) ShowDock();
    }

    private void RestoreConfiguredZOrder()
    {
        Topmost = settings.Layer == "Sempre acima";
        if (settings.Layer == "Sempre abaixo" && IsLoaded)
            SetWindowPos(new WindowInteropHelper(this).Handle, new IntPtr(1), 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0010);
        SynchronizeOpenCaptionZOrder();
    }

    private void MonitorExternalFileDrag()
    {
        if (!externalFileDragActive)
        {
            externalDragMonitorTimer.Stop();
            return;
        }

        // Keep the dock revealed through the whole OLE drag, including the brief
        // DragLeave events caused when the dock window moves during its reveal.
        if (WinForms.Control.MouseButtons != WinForms.MouseButtons.None)
        {
            hideTimer.Stop();
            if (isHidden && IsAutoHideActive) ShowDock();
            return;
        }

        externalFileDragActive = false;
        externalDragMonitorTimer.Stop();
        ClearExternalDropMarker();
        if (IsAutoHideActive && !Shell.IsMouseOver && !isHidden)
        {
            hideTimer.Interval = TimeSpan.FromMilliseconds(settings.HideDelayMilliseconds);
            hideTimer.Start();
        }
    }

    private void StartVisibilityTransition(double targetLeft, double targetTop, bool hiding)
    {
        visibilityTransitionTimer.Stop();
        visibilityTransitionClock.Reset();
        visibilityTransitionHiding = hiding;
        visibilityTransitionDuration = settings.DisableMinimizeAnimations ? 0 : Math.Clamp(hiding ? settings.HideTransitionMilliseconds : settings.ShowTransitionMilliseconds, 0, 2000);
        if (visibilityTransitionDuration == 0)
        {
            Left = targetLeft; Top = targetTop;
            visibilityTransitionActive = false;
            return;
        }
        visibilityTransitionFromLeft = Left; visibilityTransitionFromTop = Top;
        visibilityTransitionToLeft = targetLeft; visibilityTransitionToTop = targetTop;
        visibilityTransitionActive = true;
        visibilityTransitionClock.Start();
        visibilityTransitionTimer.Start();
    }

    private void AdvanceVisibilityTransition()
    {
        if (!visibilityTransitionActive)
        {
            visibilityTransitionTimer.Stop();
            return;
        }
        var duration = Math.Max(1, visibilityTransitionDuration);
        var progress = Math.Clamp(visibilityTransitionClock.Elapsed.TotalMilliseconds / duration, 0, 1);
        Left = visibilityTransitionFromLeft + (visibilityTransitionToLeft - visibilityTransitionFromLeft) * progress;
        Top = visibilityTransitionFromTop + (visibilityTransitionToTop - visibilityTransitionFromTop) * progress;
        if (progress < 1) return;
        Left = visibilityTransitionToLeft; Top = visibilityTransitionToTop;
        visibilityTransitionActive = false;
        visibilityTransitionClock.Stop();
        visibilityTransitionTimer.Stop();
        if (!visibilityTransitionHiding) OpenFixedDockLabels();
    }

    private void BeginShiftDockDrag(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left) return;
        dockLeftMouseDown = true;
        dockLeftMouseDownScreen = GetCurrentCursorScreenPosition(PointToScreen(e.GetPosition(this)));
        dockLeftMouseDownWindow = new Point(Left, Top);
        var ctrl = Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl);
        var shift = Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift);
        if (!ctrl || !shift) return;
        shiftDockDragPending = true;
        shiftDockDragging = false;
        CapturePositionSettingsBeforeDrag();
        shiftDockDragOrigin = dockLeftMouseDownScreen;
        shiftDockWindowOrigin = dockLeftMouseDownWindow;
        CaptureShiftDockAnchor(dockLeftMouseDownScreen);
        Topmost = true;
        Mouse.Capture(Shell, CaptureMode.SubTree);
        e.Handled = true;
    }

    private void FinishShiftDockDrag()
    {
        StopDragCaptionTracking();
        shiftDragCaptureReleasedForMenu = false;
        shiftDockDragPending = false;
        dockLeftMouseDown = false;
        var didDrag = shiftDockDragging;
        shiftDockDragging = false;
        var snappedEdge = dockSnapPreviewEdge;
        var snappedMonitorDeviceName = dockSnapPreviewMonitorDeviceName;
        var snappedSpacing = dockSnapPreviewSpacing;
        var snappedCenter = dockSnapPreviewCenter;
        Mouse.Capture(null);
        hasShiftDockWindowRectAtDragStart = false;
        shiftDockCaptionOffsets.Clear();
        CloseDockSnapPreview();
        CloseDragPreview();
        if (dragSource is not null) dragSource.Opacity = 1;
        dragSource = null;
        dragEntry = null;
        isReordering = false;
        dragCtrlPressed = false;
        if (!didDrag)
        {
            RestorePositionSettingsAfterDrag();
            hasPositionSettingsBeforeDrag = false;
            RestoreConfiguredZOrder();
            return;
        }

        var dropCenterX = snappedCenter?.X ?? Left + Width / 2;
        var dropCenterY = snappedCenter?.Y ?? Top + Height / 2;
        if (snappedEdge is null)
        {
            var verticalCurrent = DockItems.Orientation == Orientation.Vertical;
            settings.FreeDockEdge = DockLayoutEdge;
            settings.Edge = "Livre";
            var freeLeft = Left;
            var freeTop = Top;
            if (GetWindowRect(new WindowInteropHelper(this).Handle, out var freeDockRect))
            {
                var dpi = VisualTreeHelper.GetDpi(this);
                freeLeft = freeDockRect.Left / dpi.DpiScaleX;
                freeTop = freeDockRect.Top / dpi.DpiScaleY;
            }
            settings.Left = freeLeft + (verticalCurrent ? hoverCrossBleed : hoverMainBleed);
            settings.Top = freeTop + (verticalCurrent ? hoverMainBleed : hoverCrossBleed);
            UpdateAutoHideMode();
            RestorePositionSettingsAfterDrag();
            hasPositionSettingsBeforeDrag = false;
            ResetPositionSettingsEditFlags();
            ApplyAppearance();
            RenderItems();
            SaveSettings();
            return;
        }
        settings.MonitorDeviceName = snappedMonitorDeviceName ?? settings.MonitorDeviceName;
        settings.Edge = snappedEdge;
        settings.FreeDockEdge = snappedEdge;
        UpdateAutoHideMode();
        if (snappedSpacing.HasValue) settings.VerticalCompensation = snappedSpacing.Value - 5;
        settings.Offset = 0;
        settings.Left = settings.Top = -1;
        ApplyAppearance();
        var area = GetWorkArea();
        var vertical = DockItems.Orientation == Orientation.Vertical;
        var usable = vertical ? area.Height - Height : area.Width - Width;
        var centerDisplacement = vertical
            ? dropCenterY - (area.Top + area.Height / 2)
            : dropCenterX - (area.Left + area.Width / 2);
        settings.Offset = usable <= 0 ? 0 : (int)Math.Round(Math.Clamp(centerDisplacement * 200 / usable, -100, 100));
        ApplyAppearance();
        RenderItems();
        SyncPositionSettingsControls();
        hasPositionSettingsBeforeDrag = false;
        SaveSettings();

        var accent = GetPalette().Accent;
        DockSurface.Effect = new DropShadowEffect { Color = accent, BlurRadius = 20, ShadowDepth = 0, Opacity = .85 };
        var glowTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(420) };
        glowTimer.Tick += (_, _) => { glowTimer.Stop(); DockSurface.Effect = null; };
        glowTimer.Start();
    }

    private void UpdateDockSnapPreview(Point pointerOnScreen)
    {
        var dockHandle = new WindowInteropHelper(this).Handle;
        var dockRect = default(NativeRect);
        var hasDockRect = dockHandle != IntPtr.Zero && GetWindowRect(dockHandle, out dockRect);
        var screenPoint = new System.Drawing.Point((int)pointerOnScreen.X, (int)pointerOnScreen.Y);
        var targetScreen = WinForms.Screen.FromPoint(screenPoint);
        var dpi = VisualTreeHelper.GetDpi(this);
        var bounds = targetScreen.WorkingArea;
        var area = new Rect(bounds.X / dpi.DpiScaleX, bounds.Y / dpi.DpiScaleY, bounds.Width / dpi.DpiScaleX, bounds.Height / dpi.DpiScaleY);
        // The target preview follows the dock frame, not the cursor. This keeps
        // it hidden while the pointer approaches an edge and reveals it only
        // when the actual dock surface is within a few physical pixels of it.
        var currentWindowRect = dockRect;
        var hasCurrentWindowRect = hasDockRect;
        const double snapContactThresholdPixels = 40;
        if (!hasCurrentWindowRect)
        {
            CloseDockSnapPreview();
            RestorePositionSettingsAfterDrag();
            return;
        }
        var currentLeft = hasCurrentWindowRect ? currentWindowRect.Left / dpi.DpiScaleX : Left;
        var currentTop = hasCurrentWindowRect ? currentWindowRect.Top / dpi.DpiScaleY : Top;
        var currentWidth = hasCurrentWindowRect ? (currentWindowRect.Right - currentWindowRect.Left) / dpi.DpiScaleX : Width;
        var currentHeight = hasCurrentWindowRect ? (currentWindowRect.Bottom - currentWindowRect.Top) / dpi.DpiScaleY : Height;
        var edgeDistances = new[]
        {
            (Edge: "Esquerda", Distance: Math.Abs(currentWindowRect.Left - bounds.Left)),
            (Edge: "Direita", Distance: Math.Abs(bounds.Right - currentWindowRect.Right)),
            (Edge: "Superior", Distance: Math.Abs(currentWindowRect.Top - bounds.Top)),
            (Edge: "Inferior", Distance: Math.Abs(bounds.Bottom - currentWindowRect.Bottom))
        };
        var cursorEdgeDistances = new[]
        {
            (Edge: "Esquerda", Distance: Math.Abs(pointerOnScreen.X - bounds.Left)),
            (Edge: "Direita", Distance: Math.Abs(bounds.Right - pointerOnScreen.X)),
            (Edge: "Superior", Distance: Math.Abs(pointerOnScreen.Y - bounds.Top)),
            (Edge: "Inferior", Distance: Math.Abs(bounds.Bottom - pointerOnScreen.Y))
        };
        var cursorNearest = cursorEdgeDistances.MinBy(item => item.Distance);
        var currentPreviewEdgeDistance = dockSnapPreviewEdge is null
            ? double.PositiveInfinity
            : cursorEdgeDistances.First(item => item.Edge == dockSnapPreviewEdge).Distance;
        var cursorTargetsAnotherEdge = cursorNearest.Edge != dockSnapPreviewEdge
            && cursorNearest.Distance <= snapContactThresholdPixels;
        var keepCurrentPreview = shiftDockDragging && dockSnapPreviewWindow is not null
            && dockSnapPreviewEdge is not null && currentPreviewEdgeDistance <= 120
            && !cursorTargetsAnotherEdge;
        var nearest = keepCurrentPreview
            ? edgeDistances.First(item => item.Edge == dockSnapPreviewEdge)
            : cursorTargetsAnotherEdge
                ? edgeDistances.First(item => item.Edge == cursorNearest.Edge)
            : edgeDistances.MinBy(item => item.Distance);
        if (!keepCurrentPreview && nearest.Distance > snapContactThresholdPixels)
        {
            CloseDockSnapPreview();
            RestorePositionSettingsAfterDrag();
            return;
        }
        dockSnapPreviewEdge = nearest.Edge;
        dockSnapPreviewMonitorDeviceName = targetScreen.DeviceName;

        var accent = GetPalette().Accent;
        var vertical = nearest.Edge is "Esquerda" or "Direita";
        var currentVertical = DockItems.Orientation == Orientation.Vertical;
        var surfaceWidth = Math.Max(1, DockSurface.ActualWidth);
        var surfaceHeight = Math.Max(1, DockSurface.ActualHeight);
        // Reorient the live surface dimensions for the target edge. Use the
        // actual rendered surface, without adding hover bleed a second time.
        var previewWidth = Math.Min(area.Width, currentVertical == vertical ? surfaceWidth : surfaceHeight);
        var previewHeight = Math.Min(area.Height, currentVertical == vertical ? surfaceHeight : surfaceWidth);
        // Snapping means touching the usable edge. Keep the full dock surface
        // inside the work area and persist zero edge spacing on all sides.
        const int edgeSpacing = 0;
        var previewLeft = nearest.Edge switch
        {
            "Esquerda" => area.Left + edgeSpacing,
            "Direita" => area.Right - edgeSpacing - previewWidth,
            _ => Math.Clamp(currentLeft + currentWidth / 2 - previewWidth / 2, area.Left, Math.Max(area.Left, area.Right - previewWidth))
        };
        var previewTop = nearest.Edge switch
        {
            "Superior" => area.Top + edgeSpacing,
            "Inferior" => area.Bottom - edgeSpacing - previewHeight,
            _ => Math.Clamp(currentTop + currentHeight / 2 - previewHeight / 2, area.Top, Math.Max(area.Top, area.Bottom - previewHeight))
        };
        dockSnapPreviewCenter = new Point(previewLeft + previewWidth / 2, previewTop + previewHeight / 2);

        var previewWindowMainLength = vertical
            ? previewHeight + hoverMainBleed * 2
            : previewWidth + hoverMainBleed * 2;
        var usableMainLength = vertical ? area.Height - previewWindowMainLength : area.Width - previewWindowMainLength;
        var centerDisplacement = vertical
            ? currentTop + currentHeight / 2 - (area.Top + area.Height / 2)
            : currentLeft + currentWidth / 2 - (area.Left + area.Width / 2);
        var previewOffset = usableMainLength <= 0
            ? 0
            : (int)Math.Round(Math.Clamp(centerDisplacement * 200 / usableMainLength, -100, 100));
        dockSnapPreviewSpacing = edgeSpacing;
        UpdatePositionSettingsPreview(nearest.Edge, targetScreen.DeviceName, previewOffset, edgeSpacing);

        if (dockSnapPreviewWindow is null)
        {
            var outline = new Border
            {
                CornerRadius = DockSurface.CornerRadius,
                Background = new SolidColorBrush(Color.FromArgb(100, accent.R, accent.G, accent.B)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(135, accent.R, accent.G, accent.B)),
                BorderThickness = new Thickness(1),
                Effect = new DropShadowEffect { Color = accent, BlurRadius = 14, ShadowDepth = 0, Opacity = .48 }
            };
            dockSnapPreviewWindow = new Window
            {
                Width = previewWidth, Height = previewHeight, Left = previewLeft, Top = previewTop,
                WindowStyle = WindowStyle.None, ResizeMode = ResizeMode.NoResize,
                AllowsTransparency = true, Background = Brushes.Transparent,
                ShowInTaskbar = false, ShowActivated = false, Topmost = true,
                IsHitTestVisible = false, Content = outline
            };
            dockSnapPreviewWindow.Show();
            MakeWindowClickThrough(dockSnapPreviewWindow);
        }
        else
        {
            dockSnapPreviewWindow.Width = previewWidth;
            dockSnapPreviewWindow.Height = previewHeight;
            dockSnapPreviewWindow.Left = previewLeft;
            dockSnapPreviewWindow.Top = previewTop;
        }
    }

    private void HandleLostMouseCapture(object sender, MouseEventArgs e)
    {
        if (completingEntryDrag) return;
        // Ctrl+Shift drag deliberately replaces the icon's mouse capture with
        // capture on the dock shell. Ignore the routed loss from that transfer.
        if (Shell.IsMouseCaptureWithin) return;
        if ((shiftDockDragPending || dragEntry is not null) && (rightClickMenuPending || contextMenuOpen))
        {
            // A context menu temporarily owns the pointer. Keep either drag
            // and its caption tracker alive; the dock must not snap back or
            // leave its captions frozen at the previous location.
            shiftDragCaptureReleasedForMenu = shiftDockDragPending;
            entryDragCaptureReleasedForMenu = dragEntry is not null;
            StartDragCaptionTracking();
            return;
        }
        var physicalLeftButtonDown = IsPhysicalLeftMouseButtonDown();
        if (dragEntry is not null) TraceEntryDrag("lost-capture", $"left-down={physicalLeftButtonDown}");
        if (shiftDockDragPending && physicalLeftButtonDown)
        {
            // Popups, the taskbar, and monitor-edge transitions can briefly
            // steal WPF's capture even though the user is still holding the
            // mouse button. Keep the gesture alive and take capture back at
            // input priority instead of snapping the Dock back to its origin.
            e.Handled = true;
            Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
            {
                if (!shiftDockDragPending) return;
                var cursor = GetCurrentCursorScreenPosition(PointToScreen(Mouse.GetPosition(this)));
                if (!IsPhysicalLeftMouseButtonDown())
                {
                    if (shiftDockDragging)
                    {
                        MoveShiftDockWindowWithCursor(cursor);
                        UpdateDockSnapPreview(cursor);
                    }
                    FinishShiftDockDrag();
                    return;
                }
                if (!Shell.IsMouseCaptureWithin) Mouse.Capture(Shell, CaptureMode.SubTree);
                if (!shiftDockDragging) return;

                MoveShiftDockWindowWithCursor(cursor);
                UpdateDockSnapPreview(cursor);
                RepositionFixedDockCaptions(null, EventArgs.Empty);
            }));
            return;
        }
        if (shiftDockDragPending)
        {
            StopDragCaptionTracking();
            shiftDockDragPending = false;
            shiftDockDragging = false;
            dockLeftMouseDown = false;
            CloseDockSnapPreview();
            RestorePositionSettingsAfterDrag();
            hasPositionSettingsBeforeDrag = false;
            CloseDragPreview();
            RestoreShiftDockWindowOrigin();
            RestoreConfiguredZOrder();
            return;
        }

        if (dragEntry is null) return;
        if (physicalLeftButtonDown)
        {
            Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
            {
                if (dragEntry is null) return;
                if (IsPhysicalLeftMouseButtonDown())
                {
                    if (!DockItems.IsMouseCaptureWithin) Mouse.Capture(DockItems, CaptureMode.SubTree);
                    return;
                }

                // The button may be released between capture loss and this
                // dispatcher callback. In that race, WPF never routes the
                // normal MouseUp back to the dock, leaving capture and the
                // drag preview stuck above every other application.
                var cursor = GetCurrentCursorScreenPosition(PointToScreen(Mouse.GetPosition(this)));
                CompleteEntryDrag(Shell.PointFromScreen(cursor), DockItems.PointFromScreen(cursor));
            }));
            return;
        }

        var cursorPoint = GetCurrentCursorScreenPosition(PointToScreen(Mouse.GetPosition(this)));
        CompleteEntryDrag(Shell.PointFromScreen(cursorPoint), DockItems.PointFromScreen(cursorPoint));
    }

    private void DockItems_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        dockLeftMouseDown = false;
        if (shiftDockDragPending)
        {
            var wasDragging = shiftDockDragging;
            FinishShiftDockDrag();
            e.Handled = wasDragging;
            return;
        }
        if (dragEntry is null) return;
        TraceEntryDrag("routed-mouse-up");
        e.Handled = CompleteEntryDrag(e.GetPosition(Shell), e.GetPosition(DockItems));
    }

    private void CheckEntryDragWatchdog()
    {
        if (dragEntry is null)
        {
            entryDragWatchdogTimer.Stop();
            return;
        }
        if (IsPhysicalLeftMouseButtonDown()) return;

        // On secondary/right-side Docks Windows can deliver MouseUp to another
        // HWND after capture is stolen. Poll the physical button state so the
        // drag preview and capture cannot stay stuck over the desktop.
        TraceEntryDrag("watchdog-release-detected");
        var cursor = GetCurrentCursorScreenPosition(PointToScreen(Mouse.GetPosition(this)));
        CompleteEntryDrag(Shell.PointFromScreen(cursor), DockItems.PointFromScreen(cursor), true);
    }

    private void StartEntryDragMouseHook()
    {
        if (entryDragMouseHook != IntPtr.Zero || completingEntryDrag || dragEntry is null || !isReordering) return;
        entryDragMouseHookProc ??= EntryDragMouseHookCallback;
        entryDragMouseHook = SetWindowsHookEx(14, entryDragMouseHookProc, GetModuleHandle(null), 0); // WH_MOUSE_LL
        TraceEntryDrag("hook-installed", $"success={entryDragMouseHook != IntPtr.Zero}; win32-error={Marshal.GetLastWin32Error()}");
    }

    private void StopEntryDragMouseHook()
    {
        var hook = entryDragMouseHook;
        entryDragMouseHook = IntPtr.Zero;
        if (hook != IntPtr.Zero)
        {
            try { UnhookWindowsHookEx(hook); } catch { }
        }
    }

    private IntPtr EntryDragMouseHookCallback(int code, IntPtr message, IntPtr data)
    {
        const int mouseUp = 0x0202; // WM_LBUTTONUP
        try
        {
            if (code >= 0 && message == (IntPtr)mouseUp && dragEntry is not null)
            {
                var releasedAt = Marshal.PtrToStructure<LowLevelMouseData>(data).Point;
                var screenPoint = new Point(releasedAt.X, releasedAt.Y);
                TraceEntryDrag("low-level-mouse-up", $"screen={releasedAt.X},{releasedAt.Y}");
                // Side docks can lose WPF capture while crossing onto the desktop.
                // Finish after the normal routed MouseUp has had a chance to run.
                Dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(() =>
                {
                    TraceEntryDrag("hook-dispatch");
                    if (dragEntry is null) return;
                    CompleteEntryDrag(Shell.PointFromScreen(screenPoint), DockItems.PointFromScreen(screenPoint), true);
                }));
            }
        }
        catch { }
        try { return CallNextHookEx(entryDragMouseHook, code, message, data); }
        catch { return IntPtr.Zero; }
    }

    private static bool IsPhysicalLeftMouseButtonDown() => GetAsyncKeyState(0x01) < 0;

    private void TraceEntryDrag(string phase, string details = "")
    {
        try
        {
            var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} {phase}; active={dragEntry is not null}; reorder={isReordering}; ctrl={dragCtrlPressed}; left-down={IsPhysicalLeftMouseButtonDown()}; capture={Mouse.Captured?.GetType().Name ?? "none"}; preview={dragPreviewWindow is { IsVisible: true }}; hook={entryDragMouseHook != IntPtr.Zero}; {details}{Environment.NewLine}";
            lock (entryDragTraceLock) File.AppendAllText(entryDragTracePath, line);
        }
        catch { }
    }

    private bool CompleteEntryDrag(Point dockPoint, Point itemPoint, bool forceReleaseCapture = false)
    {
        if (dragEntry is null || completingEntryDrag) return false;
        TraceEntryDrag("complete-start", $"force-release={forceReleaseCapture}");
        entryDragWatchdogTimer.Stop();
        StopEntryDragMouseHook();
        dockLeftMouseDown = false;
        completingEntryDrag = true;
        if (isReordering || forceReleaseCapture)
        {
            Mouse.Capture(null);
            ReleaseCapture();
        }
        StopDragCaptionTracking();
        CloseDragPreview();
        var handled = false;
        var item = dragEntry;
        var dragButtonToRestoreTip = dragSource;
        var dragTipToRestore = dragPreviewSourceTipWasOpen ? dragPreviewSourceTip : null;
        DockEntry? removeAfterDrag = null;
        try
        {
            if (isReordering)
            {
                if (!dragCtrlPressed && (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl)))
                {
                    dragCtrlPressed = true;
                    RestoreEntryOrderForCopyDrag();
                }
                if (IsCursorOutsideDock(dockPoint))
                {
                    var dropPoint = dragSource is null
                        ? Shell.PointToScreen(dockPoint)
                        : Shell.PointToScreen(new Point(
                            dockPoint.X - dragPointerOffset.X + dragSource.ActualWidth / 2,
                            dockPoint.Y - dragPointerOffset.Y + dragSource.ActualHeight / 2));
                    var sendToDesktop = dragCtrlPressed || Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl);
                    if (item.IsSeparator)
                    {
                        ShowRemovalPuffAt(dropPoint);
                        removeAfterDrag = item;
                        handled = true;
                    }
                    else if (sendToDesktop)
                    {
                        if (CreateDesktopShortcut(item, out var reason))
                        {
                            TraceEntryDrag("desktop-shortcut-created");
                            ShowDesktopShortcutEffectAt(dropPoint);
                        }
                        else
                        {
                            TraceEntryDrag("desktop-shortcut-failed", reason);
                            ShowDockMessage($"{Translate("Não foi possível criar o atalho.")}\n{Translate(reason)}", Translate("Nocturne Dock"), image: MessageBoxImage.Warning);
                        }
                        handled = true;
                    }
                    else
                    {
                        ShowRemovalPuffAt(dropPoint);
                        removeAfterDrag = item;
                        handled = true;
                    }
                }
                else
                {
                    ReorderEntryDuringDrag(itemPoint);
                    QueueSave();
                    handled = true;
                }
            }
        }
        finally
        {
            StopDragCaptionTracking();
            CloseDragPreview();
            if (dragSource is not null)
            {
                foreach (var caption in fixedLabelPopups.Where(popup => ReferenceEquals(popup.PlacementTarget, dragSource)))
                    caption.IsOpen = settings.ShowLabels && !isHidden;
            }
            if (dragSource is not null) dragSource.Opacity = 1;
            // Preserve ButtonBase's normal capture on a click; release the drag
            // capture only after an actual movement gesture.
            if (isReordering || forceReleaseCapture)
            {
                Mouse.Capture(null);
                // WPF may have lost ownership after a side-dock drag crosses
                // another HWND. Release the native capture as well.
                ReleaseCapture();
            }
            TraceEntryDrag("complete-cleanup", $"force-release={forceReleaseCapture}");
            dragSource = null; dragEntry = null; isReordering = false;
            dragOriginalEntryOrder = null;
            dragOriginalVisualOrder = null;
            dragCtrlPressed = false;
            dragPreviewSourceTip = null;
            dragPreviewSourceTipWasOpen = false;
            StopEntryDragMouseHook();
            completingEntryDrag = false;
            if (dragTipToRestore is not null && dragButtonToRestoreTip is not null
                && DockItems.Children.Contains(dragButtonToRestoreTip))
            {
                Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
                {
                    if (settings.ShowShortcutNamePopups && dragButtonToRestoreTip.IsMouseOver)
                        OpenShortcutNameTip(dragTipToRestore);
                }));
            }
        }
        if (removeAfterDrag is { } removedEntry)
            Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() => RemoveDockEntry(removedEntry)));
        if (IsAutoHideActive && !Shell.IsMouseOver)
        {
            hideTimer.Interval = TimeSpan.FromMilliseconds(settings.HideDelayMilliseconds);
            hideTimer.Start();
        }
        return handled;
    }

    private void CloseDockSnapPreview()
    {
        if (dockSnapPreviewWindow is not null)
        {
            try { dockSnapPreviewWindow.Close(); } catch { }
        }
        dockSnapPreviewWindow = null;
        dockSnapPreviewCenter = null;
        dockSnapPreviewEdge = null;
        dockSnapPreviewMonitorDeviceName = null;
        dockSnapPreviewSpacing = null;
    }

    private void CapturePositionSettingsBeforeDrag()
    {
        hasPositionSettingsBeforeDrag = settingsWindow is { IsVisible: true }
            && positionEdgeSettingsCombo is not null
            && positionOffsetSettingsSlider is not null
            && positionSpacingSettingsSlider is not null;
        if (!hasPositionSettingsBeforeDrag) return;

        positionSettingsBeforeDragEdge = ComboValue(positionEdgeSettingsCombo!);
        positionSettingsBeforeDragOffset = (int)positionOffsetSettingsSlider!.Value;
        positionSettingsBeforeDragSpacing = (int)positionSpacingSettingsSlider!.Value;
        positionSettingsBeforeDragMonitor = positionSettingsScreens is { Length: > 0 } screens
            && positionMonitorSettingsCombo is not null
            && positionMonitorSettingsCombo.SelectedIndex >= 0
                ? screens[Math.Clamp(positionMonitorSettingsCombo.SelectedIndex, 0, screens.Length - 1)].DeviceName
                : settings.MonitorDeviceName;
    }

    private void UpdatePositionSettingsPreview(string edgeValue, string monitorDeviceName, int offsetValue, int spacingValue)
    {
        if (!hasPositionSettingsBeforeDrag || settingsWindow is not { IsVisible: true }) return;
        var monitorIndex = positionSettingsScreens is { Length: > 0 } screens
            ? Array.FindIndex(screens, screen => screen.DeviceName == monitorDeviceName)
            : -1;
        if (positionEdgeSettingsCombo is not null
            && ComboValue(positionEdgeSettingsCombo) == edgeValue
            && positionOffsetSettingsSlider?.Value == offsetValue
            && positionSpacingSettingsSlider?.Value == spacingValue
            && (monitorIndex < 0 || positionMonitorSettingsCombo?.SelectedIndex == monitorIndex)) return;
        UpdatePositionSettingsControls(edgeValue, monitorDeviceName, offsetValue, spacingValue);
    }

    private void RestorePositionSettingsAfterDrag()
    {
        if (!hasPositionSettingsBeforeDrag || settingsWindow is not { IsVisible: true }) return;
        UpdatePositionSettingsControls(
            positionSettingsBeforeDragEdge ?? "Inferior",
            positionSettingsBeforeDragMonitor ?? settings.MonitorDeviceName,
            positionSettingsBeforeDragOffset,
            positionSettingsBeforeDragSpacing);
    }

    private void UpdatePositionSettingsControls(string edgeValue, string monitorDeviceName, int offsetValue, int spacingValue)
    {
        if (settingsWindow is not { IsVisible: true }) return;
        syncingPositionSettings = true;
        try
        {
            if (positionSettingsScreens is { Length: > 0 } screens && positionMonitorSettingsCombo is not null)
            {
                var monitorIndex = Array.FindIndex(screens, screen => screen.DeviceName == monitorDeviceName);
                if (monitorIndex < 0) monitorIndex = Array.FindIndex(screens, screen => screen.Primary);
                if (monitorIndex >= 0) positionMonitorSettingsCombo.SelectedIndex = monitorIndex;
            }
            if (positionEdgeSettingsCombo is not null)
                positionEdgeSettingsCombo.SelectedItem = Translate(edgeValue);
            if (positionOffsetSettingsSlider is not null)
                positionOffsetSettingsSlider.Value = Math.Clamp(offsetValue, (int)positionOffsetSettingsSlider.Minimum, (int)positionOffsetSettingsSlider.Maximum);
            if (positionSpacingSettingsSlider is not null)
                positionSpacingSettingsSlider.Value = Math.Clamp(spacingValue, (int)positionSpacingSettingsSlider.Minimum, (int)positionSpacingSettingsSlider.Maximum);
        }
        finally
        {
            syncingPositionSettings = false;
            ResetPositionSettingsEditFlags();
        }
    }

    private UIElement GetEntryDragVisual(FrameworkElement element)
    {
        if (element.Tag is DockEntry docklet)
        {
            // Build detached drag visuals for system items. Reusing controls
            // still inside the live dock lets ancestor opacity/layout affect
            // the preview; the detached copies preserve the exact glyph size.
            if (docklet.DockletType is "__SettingsButton" or "__AddButton" && element is Button actionButton)
                return CreateActionButtonDragVisual(actionButton);
            if (dockletDragVisuals.TryGetValue(docklet, out var dockletVisual))
                return CreateDockletDragVisual(dockletVisual);
        }
        var icon = hoverVisuals.FirstOrDefault(visual => ReferenceEquals(visual.Slot, element)).IconVisual;
        if (icon is not null) return icon;
        // Separator shapes can extend beyond their narrow hit-test slot.
        // Capture and anchor to the complete shape rather than that slot.
        if (element.Tag is DockEntry { IsSeparator: true } && element is Border { Child: UIElement shape })
            return shape;
        return element;
    }

    private static FrameworkElement CreateActionButtonDragVisual(Button source)
    {
        var text = new TextBlock
        {
            Text = source.Content?.ToString() ?? "",
            FontFamily = source.FontFamily,
            FontSize = source.FontSize,
            FontWeight = source.FontWeight,
            FontStyle = source.FontStyle,
            Foreground = source.Foreground,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            TextAlignment = TextAlignment.Center
        };
        var width = Math.Max(1, source.ActualWidth);
        var height = Math.Max(1, source.ActualHeight);
        var preview = new Border
        {
            Width = width, Height = height,
            CornerRadius = new CornerRadius(8),
            Background = Brushes.Transparent,
            BorderBrush = Brushes.Transparent,
            BorderThickness = new Thickness(1),
            Child = text,
            IsHitTestVisible = false
        };
        preview.Measure(new Size(width, height));
        preview.Arrange(new Rect(0, 0, width, height));
        preview.UpdateLayout();
        return preview;
    }

    private static FrameworkElement CreateDockletDragVisual(FrameworkElement source)
    {
        if (source is not Border sourceBorder || sourceBorder.Child is not TextBlock sourceText)
            return source;

        var width = Math.Max(1, source.ActualWidth);
        var height = Math.Max(1, source.ActualHeight);
        var text = new TextBlock
        {
            Text = sourceText.Text,
            FontFamily = sourceText.FontFamily,
            FontSize = sourceText.FontSize,
            FontWeight = sourceText.FontWeight,
            FontStyle = sourceText.FontStyle,
            Foreground = sourceText.Foreground,
            TextAlignment = sourceText.TextAlignment,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        System.Windows.Media.TextOptions.SetTextFormattingMode(text, TextFormattingMode.Display);
        var preview = new Border
        {
            Width = width, Height = height,
            Padding = sourceBorder.Padding,
            CornerRadius = sourceBorder.CornerRadius,
            Background = Brushes.Transparent,
            BorderBrush = Brushes.Transparent,
            BorderThickness = sourceBorder.BorderThickness,
            Child = text,
            IsHitTestVisible = false
        };
        preview.Measure(new Size(width, height));
        preview.Arrange(new Rect(0, 0, width, height));
        preview.UpdateLayout();
        return preview;
    }

    private void BeginEntryDrag(object sender, MouseButtonEventArgs e)
    {
        if (settings.Locked || sender is not FrameworkElement element || element.Tag is not DockEntry entry) return;
        dragEntry = entry;
        dragSource = element;
        dragOriginalEntryOrder = settings.Entries.ToList();
        dragOriginalVisualOrder = DockItems.Children.Cast<UIElement>().ToList();
        dragPointerOffset = e.GetPosition(element);
        var iconVisual = GetEntryDragVisual(element);
        if (iconVisual is not null)
        {
            try
            {
                var iconOrigin = iconVisual.TransformToAncestor(element).Transform(new Point());
                dragPointerOffset = new Point(dragPointerOffset.X - iconOrigin.X, dragPointerOffset.Y - iconOrigin.Y);
            }
            catch (InvalidOperationException) { }
        }
        dragStart = e.GetPosition(DockItems);
        isReordering = false;
        dragCtrlPressed = Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl);
        entryDragWatchdogTimer.Start();
        Mouse.Capture(element, CaptureMode.SubTree);
        TraceEntryDrag("begin", $"orientation={(DockItems.Orientation == Orientation.Vertical ? "vertical" : "horizontal")}");
    }

    private void MoveEntryDrag(object sender, MouseEventArgs e)
    {
        if (completingEntryDrag) return;
        var cursorScreenPoint = GetCurrentCursorScreenPosition(PointToScreen(e.GetPosition(this)));
        var ctrl = Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl);
        var shift = Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift);
        if (!shiftDockDragPending && dockLeftMouseDown && e.LeftButton == MouseButtonState.Pressed && ctrl && shift)
        {
            // Allow Ctrl+Shift to be pressed just after the mouse button; take
            // over the gesture before the item drag/reorder can capture it.
            shiftDockDragPending = true;
            shiftDockDragging = false;
            // If the modifiers are pressed after the mouse button, start the
            // dock drag at the cursor's current point so takeover is seamless.
            shiftDockDragOrigin = cursorScreenPoint;
            shiftDockWindowOrigin = new Point(Left, Top);
            CaptureShiftDockAnchor(cursorScreenPoint);
            CapturePositionSettingsBeforeDrag();
            StopDragCaptionTracking();
            if (dragSource is not null) dragSource.Opacity = 1;
            dragSource = null;
            dragEntry = null;
            isReordering = false;
            dragCtrlPressed = false;
            entryDragWatchdogTimer.Stop();
            StopEntryDragMouseHook();
            CloseDragPreview();
            Topmost = true;
            Mouse.Capture(Shell, CaptureMode.SubTree);
        }
        if (shiftDockDragPending && e.LeftButton == MouseButtonState.Pressed)
        {
            var screenPoint = cursorScreenPoint;
            if (!shiftDockDragging && (Math.Abs(screenPoint.X - shiftDockDragOrigin.X) + Math.Abs(screenPoint.Y - shiftDockDragOrigin.Y) >= 5))
            {
                shiftDockDragging = true;
                hideTimer.Stop();
                StartDragCaptionTracking();
            }
            if (shiftDockDragging)
            {
                MoveShiftDockWindowWithCursor(screenPoint);
                UpdateDockSnapPreview(screenPoint);
                return;
            }
        }
        if (dragEntry is null || dragSource is null || e.LeftButton != MouseButtonState.Pressed) return;
        if (!dragCtrlPressed && (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl)))
        {
            dragCtrlPressed = true;
            RestoreEntryOrderForCopyDrag();
        }
        var element = dragSource;
        var now = e.GetPosition(DockItems);
        // Reordering follows the dock's main axis, but starting a drag must
        // respond in every direction so outward drags can remove an item.
        var deltaX = now.X - dragStart.X;
        var deltaY = now.Y - dragStart.Y;
        var delta = Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
        if (delta < 5) return;
        if (!isReordering)
        {
            // Keep capture on the stable container while the dragged child is reparented.
            Mouse.Capture(DockItems, CaptureMode.SubTree);
            ResetHoverMagnification();
            var iconVisual = GetEntryDragVisual(element);
            if (iconVisual is not null)
            {
                try
                {
                    var iconOrigin = iconVisual.TransformToAncestor(element).Transform(new Point());
                    var pointerInButton = e.GetPosition(element);
                    dragPointerOffset = new Point(pointerInButton.X - iconOrigin.X, pointerInButton.Y - iconOrigin.Y);
                }
                catch (InvalidOperationException) { }
            }
            var pointer = e.GetPosition(Shell);
            StartDragPreview(element, pointer);
            TraceEntryDrag("drag-threshold-crossed");
        }
        isReordering = true;
        StartEntryDragMouseHook();
        element.Opacity = dragCtrlPressed || dragPreviewWindow is null ? 1 : 0;
        // Ctrl + drag creates a copy and leaves every Dock item in place.
        // Updating the same floating preview from both MouseMove and every
        // composition frame makes it shimmer by a pixel on vertical Docks.
        // Only internal reordering needs per-frame caption tracking.
        if (!dragCtrlPressed) StartDragCaptionTracking();
        UpdateDragPreviewPosition(e.GetPosition(Shell));
        ReorderEntryDuringDrag(now);
    }

    private void MoveShiftDockWindowWithCursor(Point screenPoint)
    {
        var handle = new WindowInteropHelper(this).Handle;
        if (!hasShiftDockWindowRectAtDragStart || handle == IntPtr.Zero)
        {
            var dpiFallback = VisualTreeHelper.GetDpi(this);
            Left = shiftDockWindowOrigin.X + (screenPoint.X - shiftDockDragOrigin.X) / dpiFallback.DpiScaleX;
            Top = shiftDockWindowOrigin.Y + (screenPoint.Y - shiftDockDragOrigin.Y) / dpiFallback.DpiScaleY;
            return;
        }

        // Keep the exact physical-pixel offset between the grabbed point and
        // the Dock HWND. Do not clamp to the work area or monitor rectangle:
        // either clamp causes the cursor to slide away from the grabbed point
        // at the taskbar and at all four screen edges.
        var left = (int)Math.Round(screenPoint.X) - shiftDockPointerOffsetX;
        var top = (int)Math.Round(screenPoint.Y) - shiftDockPointerOffsetY;
        if (GetWindowRect(handle, out var currentRect)
            && currentRect.Left == left && currentRect.Top == top) return;

        const uint flags = 0x0001 | 0x0004 | 0x0010 | 0x0200; // keep size, z-order, activation, and owner z-order
        SetWindowPos(handle, IntPtr.Zero, left, top, 0, 0, flags);
    }

    private void CaptureShiftDockAnchor(Point cursorScreen)
    {
        var handle = new WindowInteropHelper(this).Handle;
        hasShiftDockWindowRectAtDragStart = handle != IntPtr.Zero
            && GetWindowRect(handle, out shiftDockWindowRectAtDragStart);
        if (!hasShiftDockWindowRectAtDragStart) return;
        shiftDockPointerOffsetX = (int)Math.Round(cursorScreen.X) - shiftDockWindowRectAtDragStart.Left;
        shiftDockPointerOffsetY = (int)Math.Round(cursorScreen.Y) - shiftDockWindowRectAtDragStart.Top;
    }

    private void RestoreShiftDockWindowOrigin()
    {
        var handle = new WindowInteropHelper(this).Handle;
        if (hasShiftDockWindowRectAtDragStart && handle != IntPtr.Zero)
        {
            const uint flags = 0x0001 | 0x0004 | 0x0010 | 0x0200;
            SetWindowPos(handle, IntPtr.Zero,
                shiftDockWindowRectAtDragStart.Left, shiftDockWindowRectAtDragStart.Top,
                0, 0, flags);
        }
        else
        {
            Left = shiftDockWindowOrigin.X;
            Top = shiftDockWindowOrigin.Y;
        }
        hasShiftDockWindowRectAtDragStart = false;
        shiftDockCaptionOffsets.Clear();
    }

    private void ReorderEntryDuringDrag(Point pointer)
    {
        if (dragEntry is null || dragSource is null || dragCtrlPressed) return;
        var vertical = DockItems.Orientation == Orientation.Vertical;
        var coordinate = vertical
            ? pointer.Y - dragPointerOffset.Y + dragPreviewIconSize.Height / 2
            : pointer.X - dragPointerOffset.X + dragPreviewIconSize.Width / 2;
        var visible = DockItems.Children.OfType<FrameworkElement>()
            .Where(child => child.Tag is DockEntry && child.Visibility == Visibility.Visible)
            .ToList();
        var remaining = visible.Where(child => !ReferenceEquals(child, dragSource)).ToList();
        var targetIndex = remaining.Count(child =>
        {
            var origin = child.TransformToAncestor(DockItems).Transform(new Point());
            // The animation changes the painted position, not the insertion
            // boundary. Using its moving center can repeatedly swap two slots
            // while the pointer is held still between them.
            if (reorderTranslations.TryGetValue(child, out var reorderOffset))
                origin.Offset(-reorderOffset.X, -reorderOffset.Y);
            var center = vertical ? origin.Y + child.ActualHeight / 2 : origin.X + child.ActualWidth / 2;
            return coordinate >= center;
        });
        var currentIndex = visible.IndexOf(dragSource);
        if (currentIndex < 0 || targetIndex == currentIndex) return;

        // Remember the currently painted locations, then move the visual and
        // model collections together. The offset animation bridges the layout
        // change so neighboring icons glide into their new slots.
        var oldLocations = visible.ToDictionary(
            child => child,
            child => child.TransformToAncestor(DockItems).Transform(new Point()));
        foreach (var pair in reorderTranslations)
        {
            pair.Value.BeginAnimation(TranslateTransform.XProperty, null);
            pair.Value.BeginAnimation(TranslateTransform.YProperty, null);
            pair.Value.X = pair.Value.Y = 0;
        }

        var entry = dragEntry;
        var remainingEntries = remaining.Select(child => (DockEntry)child.Tag).ToList();
        var nextEntry = targetIndex < remainingEntries.Count ? remainingEntries[targetIndex] : null;
        var previousEntry = targetIndex > 0 ? remainingEntries[targetIndex - 1] : null;
        DockItems.Children.Remove(dragSource);
        var visualIndex = targetIndex < remaining.Count
            ? DockItems.Children.IndexOf(remaining[targetIndex])
            : remaining.Count > 0 ? DockItems.Children.IndexOf(remaining[^1]) + 1 : DockItems.Children.Count;
        DockItems.Children.Insert(Math.Clamp(visualIndex, 0, DockItems.Children.Count), dragSource);
        settings.Entries.Remove(entry);
        var modelIndex = nextEntry is not null
            ? settings.Entries.IndexOf(nextEntry)
            : previousEntry is not null ? settings.Entries.IndexOf(previousEntry) + 1 : settings.Entries.Count;
        settings.Entries.Insert(Math.Clamp(modelIndex, 0, settings.Entries.Count), entry);
        DockItems.UpdateLayout();

        var duration = TimeSpan.FromMilliseconds(120);
        foreach (var child in visible)
        {
            var old = oldLocations[child];
            var current = child.TransformToAncestor(DockItems).Transform(new Point());
            var dx = old.X - current.X;
            var dy = old.Y - current.Y;
            if (Math.Abs(dx) < .5 && Math.Abs(dy) < .5) continue;
            var transform = GetReorderTranslation(child);
            transform.X = transform.Y = 0;
            var easing = new CubicEase { EasingMode = EasingMode.EaseOut };
            transform.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(dx, 0, duration) { EasingFunction = easing });
            transform.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(dy, 0, duration) { EasingFunction = easing });
        }
    }

    private void RestoreEntryOrderForCopyDrag()
    {
        if (dragOriginalEntryOrder is null || dragOriginalVisualOrder is null) return;
        foreach (var translation in reorderTranslations.Values)
        {
            translation.BeginAnimation(TranslateTransform.XProperty, null);
            translation.BeginAnimation(TranslateTransform.YProperty, null);
            translation.X = translation.Y = 0;
        }
        if (!settings.Entries.SequenceEqual(dragOriginalEntryOrder))
        {
            settings.Entries.Clear();
            settings.Entries.AddRange(dragOriginalEntryOrder);
        }
        for (var index = 0; index < dragOriginalVisualOrder.Count; index++)
        {
            var child = dragOriginalVisualOrder[index];
            if (!DockItems.Children.Contains(child) || DockItems.Children.IndexOf(child) == index) continue;
            DockItems.Children.Remove(child);
            DockItems.Children.Insert(Math.Min(index, DockItems.Children.Count), child);
        }
        if (dragSource is not null) dragSource.Opacity = 1;
        DockItems.UpdateLayout();
        foreach (var popup in fixedLabelPopups.Where(popup => ReferenceEquals(popup.PlacementTarget, dragSource)))
            popup.IsOpen = settings.ShowLabels && !isHidden;
        RefreshOpenCaptionPlacements();
    }

    private TranslateTransform GetReorderTranslation(FrameworkElement element)
    {
        if (reorderTranslations.TryGetValue(element, out var existing)) return existing;
        var translation = new TranslateTransform();
        var current = element.RenderTransform;
        if (current is null || current == Transform.Identity)
        {
            element.RenderTransform = translation;
        }
        else
        {
            var group = new TransformGroup();
            group.Children.Add(current);
            group.Children.Add(translation);
            element.RenderTransform = group;
        }
        reorderTranslations[element] = translation;
        return translation;
    }

    private void Dock_DragEnter(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            externalFileDragActive = true;
            externalDragMonitorTimer.Start();
            hideTimer.Stop();
            showTimer.Stop();
            if (isHidden) ShowDock();
        }
        UpdateExternalDrop(e);
    }

    private void Dock_DragOver(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            externalFileDragActive = true;
            externalDragMonitorTimer.Start();
            hideTimer.Stop();
        }
        UpdateExternalDrop(e);
    }

    private void UpdateExternalDrop(DragEventArgs e)
    {
        var acceptsFiles = e.Data.GetDataPresent(DataFormats.FileDrop);
        e.Effects = acceptsFiles ? DragDropEffects.Copy : DragDropEffects.None;
        if (acceptsFiles) UpdateExternalDropMarker(e.GetPosition(DockItems));
        e.Handled = true;
    }

    private void Dock_DragLeave(object sender, DragEventArgs e)
    {
        if (externalFileDragActive && WinForms.Control.MouseButtons != WinForms.MouseButtons.None)
        {
            // Do not reset the target while the HWND is sliding into place. The
            // next DragEnter/DragOver will refresh the insertion marker.
            return;
        }
        ClearExternalDropMarker();
    }

    private void UpdateExternalDropMarker(Point point)
    {
        var vertical = DockItems.Orientation == Orientation.Vertical;
        var coordinate = vertical ? point.Y : point.X;
        var index = 0;
        foreach (UIElement child in DockItems.Children)
        {
            if (ReferenceEquals(child, externalDropMarker) || child is not FrameworkElement element || element.Tag is not DockEntry) continue;
            var origin = element.TransformToAncestor(DockItems).Transform(new Point(0, 0));
            var center = vertical ? origin.Y + element.ActualHeight / 2 : origin.X + element.ActualWidth / 2;
            if (coordinate < center) break;
            index++;
        }
        if (externalDropMarker is not null && externalDropIndex == index) return;

        if (externalDropMarker is not null) DockItems.Children.Remove(externalDropMarker);
        var accent = GetPalette().Accent;
        externalDropMarker = new Border
        {
            Tag = "ExternalDropMarker",
            Width = vertical ? Math.Max(24, settings.IconSize * .72) : 3,
            Height = vertical ? 3 : Math.Max(24, settings.IconSize * .72),
            CornerRadius = new CornerRadius(2),
            Background = new SolidColorBrush(Color.FromArgb(210, accent.R, accent.G, accent.B)),
            Margin = vertical ? new Thickness(0, 4, 0, 4) : new Thickness(4, 0, 4, 0),
            IsHitTestVisible = false,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        externalDropIndex = index;
        DockItems.Children.Insert(Math.Clamp(index, 0, DockItems.Children.Count), externalDropMarker);
        eScrollIntoView(vertical);

        void eScrollIntoView(bool isVertical)
        {
            if (externalDropMarker is null) return;
            if (isVertical) DockScroll.ScrollToVerticalOffset(externalDropMarker.TranslatePoint(new Point(), DockItems).Y);
            else DockScroll.ScrollToHorizontalOffset(externalDropMarker.TranslatePoint(new Point(), DockItems).X);
        }
    }

    private void ClearExternalDropMarker()
    {
        if (externalDropMarker is not null) DockItems.Children.Remove(externalDropMarker);
        externalDropMarker = null;
        externalDropIndex = null;
    }

    private void Dock_Drop(object sender, DragEventArgs e)
    {
        externalFileDragActive = false;
        externalDragMonitorTimer.Stop();
        if (!e.Data.GetDataPresent(DataFormats.FileDrop) || e.Data.GetData(DataFormats.FileDrop) is not string[] paths)
        {
            ClearExternalDropMarker();
            e.Effects = DragDropEffects.None;
            e.Handled = true;
            return;
        }

        var insertionIndex = Math.Clamp(externalDropIndex ?? GetInsertionIndex(e.GetPosition(DockItems)), 0, settings.Entries.Count);
        ClearExternalDropMarker();
        var added = false;
        foreach (var path in paths)
        {
            if (string.IsNullOrWhiteSpace(path) || (!File.Exists(path) && !Directory.Exists(path))) continue;
            var isDirectory = Directory.Exists(path);
            var name = isDirectory
                ? new DirectoryInfo(path).Name
                : System.IO.Path.GetFileNameWithoutExtension(path);
            settings.Entries.Insert(Math.Clamp(insertionIndex, 0, settings.Entries.Count), CreateDockEntry(path, string.IsNullOrWhiteSpace(name) ? path : name));
            insertionIndex++;
            added = true;
        }

        if (added)
        {
            QueueSave();
            ApplyAppearance();
            RenderItems();
        }
        e.Effects = added ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private int GetInsertionIndex(Point point)
    {
        var vertical = DockItems.Orientation == Orientation.Vertical;
        var coordinate = vertical ? point.Y : point.X;
        var index = 0;
        foreach (UIElement child in DockItems.Children)
        {
            if (ReferenceEquals(child, externalDropMarker) || child is not FrameworkElement element || element.Tag is not DockEntry) continue;
            var origin = element.TransformToAncestor(DockItems).Transform(new Point(0, 0));
            var center = vertical ? origin.Y + element.ActualHeight / 2 : origin.X + element.ActualWidth / 2;
            if (coordinate < center) return index;
            index++;
        }
        return index;
    }

    private static Image CreateDragIconPreview(UIElement iconVisual, Size iconSize)
    {
        if (iconVisual is Image { Source: { } originalSource } originalImage)
        {
            // Reuse the full-resolution asset. Rendering an attached child
            // directly into a small bitmap includes its parent layout offset
            // and can crop the right/bottom portion of the icon.
            var image = new Image
            {
                Source = originalSource, Width = iconSize.Width, Height = iconSize.Height,
                Stretch = originalImage.Stretch, StretchDirection = originalImage.StretchDirection,
                Opacity = originalImage.Opacity, SnapsToDevicePixels = true, IsHitTestVisible = false
            };
            RenderOptions.SetBitmapScalingMode(image, RenderOptions.GetBitmapScalingMode(originalImage));
            return image;
        }

        // Normalize generated folder/glyph/separator visuals into local
        // coordinates before taking the snapshot, regardless of parent offset.
        var dpi = VisualTreeHelper.GetDpi(iconVisual);
        var bounds = new Rect(new Point(), iconSize);
        var drawing = new DrawingVisual();
        using (var context = drawing.RenderOpen())
        {
            var brush = new VisualBrush(iconVisual)
            {
                AutoLayoutContent = false, ViewboxUnits = BrushMappingMode.RelativeToBoundingBox,
                Viewbox = new Rect(0, 0, 1, 1), Stretch = Stretch.Fill,
                AlignmentX = AlignmentX.Left, AlignmentY = AlignmentY.Top
            };
            context.DrawRectangle(brush, null, bounds);
        }
        var bitmap = new RenderTargetBitmap(
            Math.Max(1, (int)Math.Ceiling(iconSize.Width * dpi.DpiScaleX)),
            Math.Max(1, (int)Math.Ceiling(iconSize.Height * dpi.DpiScaleY)),
            96 * dpi.DpiScaleX, 96 * dpi.DpiScaleY, PixelFormats.Pbgra32);
        bitmap.Render(drawing);
        bitmap.Freeze();
        return new Image
        {
            Source = bitmap, Width = iconSize.Width, Height = iconSize.Height,
            Stretch = Stretch.Uniform, SnapsToDevicePixels = true, IsHitTestVisible = false
        };
    }

    private void StartDragPreview(FrameworkElement element, Point pointerOnShell)
    {
        try
        {
            CloseDragPreview();
            var visualData = hoverVisuals.FirstOrDefault(visual => ReferenceEquals(visual.Slot, element));
            var iconVisual = GetEntryDragVisual(element);
            if (element.Tag is DockEntry { IsSeparator: true } separatorEntry)
            {
                // Build a detached copy of the separator drawing. Its 12x26
                // hit-test slot can be smaller than the line, and must never
                // become the bitmap bounds or include neighboring items.
                var separator = CreateSeparator(separatorEntry, IsDockVerticallyArranged);
                separator.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                separator.Arrange(new Rect(new Point(), separator.DesiredSize));
                separator.UpdateLayout();
                iconVisual = separator;
            }
            dragPreviewSourceTip = visualData.NameTip is { IsOpen: true } activeTip ? activeTip : null;
            dragPreviewSourceTipWasOpen = dragPreviewSourceTip is not null;
            var iconSize = iconVisual.RenderSize;
            if (iconSize.Width <= 0 || iconSize.Height <= 0)
                iconSize = new Size(Math.Max(1, settings.IconSize), Math.Max(1, settings.IconSize));
            dragPreviewIconSize = iconSize;

            var iconImage = CreateDragIconPreview(iconVisual, iconSize);

            var sourceCaption = fixedLabelPopups.FirstOrDefault(popup => ReferenceEquals(popup.PlacementTarget, element) && popup.IsOpen);
            var sourceTip = visualData.NameTip is { IsOpen: true } openTip ? openTip : null;
            Border? caption = null;
            var captionSize = new Size();
            if (element.Tag is DockEntry entry && !entry.IsSeparator
                && ((settings.ShowLabels && entry.DockletType != "Relógio") || sourceTip is not null))
            {
                var labelText = new TextBlock
                {
                    Text = FormatDockLabel(entry.Name), Foreground = ParseLabelBrush(),
                    FontFamily = new System.Windows.Media.FontFamily(settings.LabelFont),
                    FontSize = Math.Clamp(settings.LabelFontSize, 8, 12),
                    FontWeight = GetLabelFontWeight(), FontStyle = GetLabelFontStyle(),
                    TextWrapping = TextWrapping.WrapWithOverflow, TextTrimming = TextTrimming.None,
                    TextAlignment = TextAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center,
                    MaxWidth = GetDockLabelMaxWidth(), ClipToBounds = false, MaxHeight = double.PositiveInfinity
                };
                var outlineColor = GetLabelOutlineColor();
                var underlineColor = GetPalette().Accent;
                var outlineAlpha = (byte)Math.Clamp((int)Math.Round(Math.Clamp(settings.LabelBorderOpacity, 0, 100) * 255 / 100d), 0, 255);
                var underlineAlpha = (byte)Math.Clamp((int)Math.Round(Math.Clamp(settings.LabelUnderlineOpacity, 0, 100) * 255 / 100d), 0, 255);
                if (settings.LabelBorder)
                {
                    var underline = new TextDecoration(TextDecorationLocation.Underline,
                        new Pen(new SolidColorBrush(Color.FromArgb(underlineAlpha, underlineColor.R, underlineColor.G, underlineColor.B)), 1.2), 1, 0, 0);
                    labelText.TextDecorations = new TextDecorationCollection { underline };
                }
                if (settings.LabelShadow) labelText.Effect = new DropShadowEffect
                {
                    Color = GetLabelShadowColor(), BlurRadius = 5, ShadowDepth = 2,
                    Opacity = Math.Clamp(settings.LabelShadowOpacity, 0, 100) / 100d, RenderingBias = RenderingBias.Quality
                };
                var labelContainer = new Border
                {
                    Background = GetLabelBackgroundBrush(),
                    Opacity = Math.Clamp(settings.LabelOpacity, 0, 100) / 100d,
                    BorderBrush = new SolidColorBrush(Color.FromArgb(outlineAlpha, outlineColor.R, outlineColor.G, outlineColor.B)),
                    BorderThickness = settings.LabelOutline ? new Thickness(1) : new Thickness(0),
                    CornerRadius = new CornerRadius(6), Padding = new Thickness(6, 2, 6, 2),
                    HorizontalAlignment = HorizontalAlignment.Center, Child = labelText, ClipToBounds = false,
                    IsHitTestVisible = false
                };
                labelText.Measure(new Size(GetDockLabelMaxWidth(), 10000));
                labelContainer.Measure(new Size(GetDockLabelMaxWidth() + 16, 10000));
                caption = labelContainer;
                captionSize = labelContainer.DesiredSize;
            }

            var sideDock = DockLayoutEdge is "Esquerda" or "Direita";
            const double labelGap = 6;
            var previewWidth = sideDock && caption is not null
                ? iconSize.Width + labelGap + captionSize.Width
                : Math.Max(iconSize.Width, captionSize.Width);
            var previewHeight = sideDock && caption is not null
                ? Math.Max(iconSize.Height, captionSize.Height)
                : iconSize.Height + (caption is null ? 0 : labelGap + captionSize.Height);
            var iconX = sideDock
                ? DockLayoutEdge == "Direita" && caption is not null ? captionSize.Width + labelGap : 0
                : (previewWidth - iconSize.Width) / 2;
            var iconY = sideDock
                ? (previewHeight - iconSize.Height) / 2
                : DockLayoutEdge == "Inferior" && caption is not null ? captionSize.Height + labelGap : 0;
            var captionX = sideDock
                ? DockLayoutEdge == "Direita" ? 0 : iconSize.Width + labelGap
                : (previewWidth - captionSize.Width) / 2;
            var captionY = sideDock
                ? (previewHeight - captionSize.Height) / 2
                : DockLayoutEdge == "Inferior" ? 0 : iconSize.Height + labelGap;
            // Invisible rendering space protects the final antialiased pixels
            // from the layered-window boundary, without shrinking the icon.
            const double previewPadding = 3;
            previewWidth += previewPadding * 2;
            previewHeight += previewPadding * 2;
            iconX += previewPadding;
            iconY += previewPadding;
            captionX += previewPadding;
            captionY += previewPadding;
            var previewContent = new Canvas
            {
                Width = Math.Max(1, previewWidth), Height = Math.Max(1, previewHeight),
                ClipToBounds = false, IsHitTestVisible = false
            };
            Canvas.SetLeft(iconImage, iconX);
            Canvas.SetTop(iconImage, iconY);
            previewContent.Children.Add(iconImage);
            if (caption is not null)
            {
                caption.Width = captionSize.Width;
                caption.Height = captionSize.Height;
                Canvas.SetLeft(caption, captionX);
                Canvas.SetTop(caption, captionY);
                previewContent.Children.Add(caption);
            }
            dragPreviewIconOffset = new Point(iconX, iconY);
            dragPreviewWindow = new Window
            {
                Width = Math.Max(1, previewWidth), Height = Math.Max(1, previewHeight),
                WindowStyle = WindowStyle.None, ResizeMode = ResizeMode.NoResize,
                AllowsTransparency = true, Background = Brushes.Transparent,
                ShowInTaskbar = false, ShowActivated = false, Topmost = true, Tag = "NocturneDock.DragPreview",
                IsHitTestVisible = false, Content = previewContent, Owner = this
            };
            var createdPreview = dragPreviewWindow;
            createdPreview.Closed += (_, _) =>
            {
                if (ReferenceEquals(dragPreviewWindow, createdPreview)) dragPreviewWindow = null;
            };
            createdPreview.Show();
            MakeWindowClickThrough(createdPreview);
            if (!dragCtrlPressed)
            {
                if (sourceCaption is not null) sourceCaption.IsOpen = false;
                if (sourceTip is not null) sourceTip.IsOpen = false;
            }
            UpdateDragPreviewPosition(pointerOnShell);
        }
        catch { CloseDragPreview(); }
    }

    private void UpdateDragPreviewPosition(Point pointerOnShell)
    {
        if (dragPreviewWindow is null) return;
        try
        {
            var screenPoint = GetCurrentCursorScreenPosition(Shell.PointToScreen(pointerOnShell));
            var dpi = VisualTreeHelper.GetDpi(this);
            var left = (int)Math.Round(screenPoint.X - (dragPointerOffset.X + dragPreviewIconOffset.X) * dpi.DpiScaleX);
            var top = (int)Math.Round(screenPoint.Y - (dragPointerOffset.Y + dragPreviewIconOffset.Y) * dpi.DpiScaleY);
            var handle = new WindowInteropHelper(dragPreviewWindow).Handle;
            if (handle != IntPtr.Zero)
            {
                if (GetWindowRect(handle, out var currentRect)
                    && currentRect.Left == left && currentRect.Top == top) return;
                const uint flags = 0x0001 | 0x0004 | 0x0010 | 0x0200;
                SetWindowPos(handle, IntPtr.Zero, left, top, 0, 0, flags);
            }
            else
            {
                dragPreviewWindow.Left = left / dpi.DpiScaleX;
                dragPreviewWindow.Top = top / dpi.DpiScaleY;
            }
        }
        catch { }
    }

    private void StartDragCaptionTracking()
    {
        if (dragCaptionTrackingActive) return;
        dragCaptionTrackingActive = true;
        if (shiftDockDragging) CaptureShiftDockCaptionOffsets();
        CompositionTarget.Rendering += RepositionFixedDockCaptions;
    }

    private void StopDragCaptionTracking()
    {
        if (!dragCaptionTrackingActive) return;
        dragCaptionTrackingActive = false;
        CompositionTarget.Rendering -= RepositionFixedDockCaptions;
        shiftDockCaptionOffsets.Clear();
    }

    private void RepositionFixedDockCaptions(object? sender, EventArgs e)
    {
        if (shiftDockDragging)
        {
            RepositionShiftDockCaptionWindows();
            return;
        }

        if (isReordering && dragPreviewWindow is not null)
            UpdateDragPreviewPosition(Mouse.GetPosition(Shell));

        foreach (var popup in fixedLabelPopups)
        {
            if (!popup.IsOpen || popup.PlacementTarget is not FrameworkElement target) continue;
            RefreshFixedCaptionPlacement(popup);
            MoveCaptionWindowToPlacement(target, popup.Child as Visual, popup.HorizontalOffset, popup.VerticalOffset);
        }
        foreach (var visual in hoverVisuals)
            if (visual.NameTip is { IsOpen: true } tip && visual.PopupAnchor is { } anchor)
            {
                UpdateShortcutNamePopupPlacement(visual.Slot, anchor, tip, visual.FixedLabelPopup);
                if (tip.PlacementTarget is FrameworkElement target)
                    MoveCaptionWindowToPlacement(target, tip, tip.HorizontalOffset, tip.VerticalOffset);
            }
    }

    private void CaptureShiftDockCaptionOffsets()
    {
        shiftDockCaptionOffsets.Clear();
        var dockHandle = new WindowInteropHelper(this).Handle;
        if (dockHandle == IntPtr.Zero || !GetWindowRect(dockHandle, out var dockRect)) return;

        void Capture(IntPtr captionHandle)
        {
            if (captionHandle == IntPtr.Zero || captionHandle == dockHandle
                || shiftDockCaptionOffsets.ContainsKey(captionHandle)
                || !GetWindowRect(captionHandle, out var captionRect)) return;
            shiftDockCaptionOffsets[captionHandle] =
                (captionRect.Left - dockRect.Left, captionRect.Top - dockRect.Top);
        }

        foreach (var popup in fixedLabelPopups.Where(popup => popup.IsOpen))
            if (popup.Child is Visual child && PresentationSource.FromVisual(child) is HwndSource source)
                Capture(source.Handle);
        foreach (var tip in hoverVisuals.Select(visual => visual.NameTip).OfType<ToolTip>().Where(tip => tip.IsOpen))
            if (PresentationSource.FromVisual(tip) is HwndSource source)
                Capture(source.Handle);
    }

    private void RepositionShiftDockCaptionWindows()
    {
        if (shiftDockCaptionOffsets.Count == 0) return;
        var dockHandle = new WindowInteropHelper(this).Handle;
        if (dockHandle == IntPtr.Zero || !GetWindowRect(dockHandle, out var dockRect)) return;
        const uint flags = 0x0001 | 0x0004 | 0x0010 | 0x0200;
        foreach (var (handle, offset) in shiftDockCaptionOffsets)
        {
            var targetLeft = dockRect.Left + offset.X;
            var targetTop = dockRect.Top + offset.Y;
            if (GetWindowRect(handle, out var captionRect)
                && captionRect.Left == targetLeft && captionRect.Top == targetTop) continue;
            SetWindowPos(handle, IntPtr.Zero, targetLeft, targetTop, 0, 0, flags);
        }
    }

    private void CloseDragPreview()
    {
        var preview = dragPreviewWindow;
        if (preview is not null) TraceEntryDrag("close-preview", $"visible={preview.IsVisible}");
        dragPreviewWindow = null;
        var stalePreviews = Application.Current?.Windows.OfType<Window>()
            .Where(window => ReferenceEquals(window, preview)
                || (Equals(window.Tag, "NocturneDock.DragPreview") && ReferenceEquals(window.Owner, this)))
            .ToArray() ?? Array.Empty<Window>();
        foreach (var stalePreview in stalePreviews)
        {
            try
            {
                stalePreview.Hide();
                stalePreview.Close();
            }
            catch { }
        }
        dragPreviewIconOffset = new Point();
    }

    private void ResumeOrFinishDragAfterContextMenu()
    {
        if (shiftDragCaptureReleasedForMenu && shiftDockDragPending)
        {
            shiftDragCaptureReleasedForMenu = false;
            if (Mouse.LeftButton == MouseButtonState.Pressed)
                Mouse.Capture(Shell, CaptureMode.SubTree);
            else
            {
                FinishShiftDockDrag();
                ResetHoverMagnification();
            }
            return;
        }

        if (!entryDragCaptureReleasedForMenu) return;
        entryDragCaptureReleasedForMenu = false;
        if (dragEntry is null) return;
        if (Mouse.LeftButton == MouseButtonState.Pressed)
        {
            Mouse.Capture(DockItems, CaptureMode.SubTree);
            return;
        }

        var orderChanged = isReordering;
        StopDragCaptionTracking();
        entryDragWatchdogTimer.Stop();
        StopEntryDragMouseHook();
        CloseDragPreview();
        if (dragSource is not null) dragSource.Opacity = 1;
        Mouse.Capture(null);
        ReleaseCapture();
        dragSource = null;
        dragEntry = null;
        isReordering = false;
        dragCtrlPressed = false;
        if (orderChanged)
        {
            ApplyAppearance();
            RenderItems();
            SaveSettings();
        }
        ResetHoverMagnification();
    }

    private static void MakeWindowClickThrough(Window window)
    {
        try
        {
            const int extendedStyleIndex = -20;
            const long transparent = 0x00000020;
            const long noActivate = 0x08000000;
            var handle = new WindowInteropHelper(window).Handle;
            var style = GetWindowLongPtr(handle, extendedStyleIndex).ToInt64();
            SetWindowLongPtr(handle, extendedStyleIndex, new IntPtr(style | transparent | noActivate));
        }
        catch { }
    }

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern IntPtr GetWindowLongPtr(IntPtr handle, int index);
    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static extern IntPtr SetWindowLongPtr(IntPtr handle, int index, IntPtr value);

    private static void NotifyDesktopShortcutCreated(string path)
    {
        try
        {
            var attributes = File.GetAttributes(path);
            var visibleAttributes = attributes & ~(FileAttributes.Hidden | FileAttributes.System);
            if (visibleAttributes != attributes) File.SetAttributes(path, visibleAttributes);
        }
        catch { }
        try { SHChangeNotify(0x00000002, 0x0005, path, IntPtr.Zero); } catch { } // SHCNE_CREATE, SHCNF_PATHW
        try
        {
            var directory = System.IO.Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(directory)) SHChangeNotify(0x00001000, 0x0005, directory, IntPtr.Zero); // SHCNE_UPDATEDIR
        }
        catch { }
    }

    private bool CreateDesktopShortcut(DockEntry entry, out string error)
    {
        error = string.Empty;
        object? shell = null;
        object? shortcut = null;
        try
        {
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            if (string.IsNullOrWhiteSpace(desktop) || !Directory.Exists(desktop)) { error = "A pasta da área de trabalho não foi encontrada."; return false; }
            var source = File.Exists(entry.Path) || Directory.Exists(entry.Path)
                ? entry.Path
                : ResolveShortcutBackup(entry.ShortcutBackupPath) ?? entry.Path;
            var shortcutExtension = System.IO.Path.GetExtension(entry.Path);
            if (!File.Exists(source) && !Directory.Exists(source) &&
                (shortcutExtension.Equals(".lnk", StringComparison.OrdinalIgnoreCase) || shortcutExtension.Equals(".url", StringComparison.OrdinalIgnoreCase)))
            {
                var recoveredShortcut = FindMatchingShortcut(entry.Name, shortcutExtension);
                if (!string.IsNullOrWhiteSpace(recoveredShortcut))
                {
                    var recoveredBackup = CacheShortcutFile(recoveredShortcut);
                    source = string.IsNullOrWhiteSpace(recoveredBackup) ? recoveredShortcut : ResolveShortcutBackup(recoveredBackup) ?? recoveredShortcut;
                    entry.ShortcutBackupPath = recoveredBackup;
                    SaveSettings();
                }
            }
            if (entry.DockletType == "Relógio")
            {
                var clockPath = GetUniqueDesktopPath(desktop, entry.Name, ".url");
                File.WriteAllText(clockPath, "[InternetShortcut]\r\nURL=ms-settings:dateandtime\r\n", System.Text.Encoding.Unicode);
                var clockCreated = File.Exists(clockPath);
                if (clockCreated) NotifyDesktopShortcutCreated(clockPath);
                return clockCreated;
            }
            if (entry.DockletType == "Lixeira") source = "shell:RecycleBinFolder";
            if (string.IsNullOrWhiteSpace(source) || (entry.DockletType.Length == 0 && !File.Exists(source) && !Directory.Exists(source)))
            { error = "Este item não tem um arquivo ou aplicativo associado."; return false; }

            // Copy existing shortcuts as-is to retain special app targets and their custom icons.
            var sourceExtension = System.IO.Path.GetExtension(source);
            if (sourceExtension.Equals(".lnk", StringComparison.OrdinalIgnoreCase) || sourceExtension.Equals(".url", StringComparison.OrdinalIgnoreCase))
            {
                var copyPath = GetUniqueDesktopPath(desktop, entry.Name, sourceExtension);
                File.Copy(source, copyPath, false);
                var copyCreated = File.Exists(copyPath);
                if (copyCreated) NotifyDesktopShortcutCreated(copyPath);
                return copyCreated;
            }

            var shortcutPath = GetUniqueDesktopPath(desktop, entry.Name, ".lnk");
            var shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType is null) { error = "O componente do Windows para criar atalhos não está disponível."; return false; }
            shell = Activator.CreateInstance(shellType);
            if (shell is null) { error = "O Windows não conseguiu iniciar o componente de atalhos."; return false; }
            shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { shortcutPath });
            if (shortcut is null) { error = "O Windows não conseguiu preparar o novo atalho."; return false; }
            var target = shortcut.GetType();
            var targetPath = entry.DockletType == "Lixeira" ? Environment.ExpandEnvironmentVariables("%WINDIR%\\explorer.exe") : source;
            target.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { targetPath });
            if (entry.DockletType == "Lixeira") target.InvokeMember("Arguments", BindingFlags.SetProperty, null, shortcut, new object[] { "shell:RecycleBinFolder" });
            var workingDirectory = Directory.Exists(source) ? source : System.IO.Path.GetDirectoryName(targetPath);
            if (!string.IsNullOrWhiteSpace(workingDirectory)) target.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { workingDirectory });
            var iconExtension = System.IO.Path.GetExtension(entry.IconPath);
            if (!string.IsNullOrWhiteSpace(entry.IconPath) && File.Exists(entry.IconPath) &&
                new[] { ".ico", ".exe", ".dll", ".icl" }.Contains(iconExtension, StringComparer.OrdinalIgnoreCase))
                target.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { entry.IconPath + "," + entry.IconIndex.ToString(CultureInfo.InvariantCulture) });
            target.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
            if (File.Exists(shortcutPath))
            {
                NotifyDesktopShortcutCreated(shortcutPath);
                return true;
            }
            error = "O Windows não salvou o arquivo de atalho.";
            return false;
        }
        catch (Exception ex) { error = ex.GetBaseException().Message; return false; }
        finally
        {
            try { if (shortcut is not null && Marshal.IsComObject(shortcut)) Marshal.ReleaseComObject(shortcut); } catch { }
            try { if (shell is not null && Marshal.IsComObject(shell)) Marshal.ReleaseComObject(shell); } catch { }
        }
    }

    private static string GetUniqueDesktopPath(string desktop, string name, string extension)
    {
        var safeName = string.Join("_", name.Split(System.IO.Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries)).Trim();
        if (string.IsNullOrWhiteSpace(safeName)) safeName = "Atalho";
        var candidate = System.IO.Path.Combine(desktop, safeName + extension);
        for (var suffix = 2; File.Exists(candidate) || Directory.Exists(candidate); suffix++)
            candidate = System.IO.Path.Combine(desktop, $"{safeName} ({suffix}){extension}");
        return candidate;
    }

    private void ShowRemovalPuffAt(Point point)
    {
        if (settings.DisableMinimizeAnimations) return;
        try
        {
            const double size = 72;
            var dpi = VisualTreeHelper.GetDpi(this);
            var canvas = new Canvas { Width = size, Height = size, IsHitTestVisible = false };
            var window = new Window
            {
                Width = size, Height = size, Left = point.X / dpi.DpiScaleX - size / 2, Top = point.Y / dpi.DpiScaleY - size / 2,
                WindowStyle = WindowStyle.None, ResizeMode = ResizeMode.NoResize, AllowsTransparency = true,
                Background = Brushes.Transparent, ShowInTaskbar = false, ShowActivated = false, Topmost = true,
                IsHitTestVisible = false, Content = canvas
            };
            window.Show();
            MakeWindowClickThrough(window);
            var random = new Random();
            for (var i = 0; i < 11; i++)
            {
                var radius = 3.5 + random.NextDouble() * 4.5;
                var alpha = (byte)(105 + random.Next(55));
                var puff = new Ellipse
                {
                    Width = radius * 2, Height = radius * 2, Opacity = .9,
                    Fill = new SolidColorBrush(Color.FromArgb(alpha, 215, 226, 235)),
                    RenderTransformOrigin = new Point(.5, .5)
                };
                var angle = Math.PI * 2 * i / 11 + random.NextDouble() * .35;
                var distance = 13 + random.NextDouble() * 15;
                var transforms = new TransformGroup();
                transforms.Children.Add(new ScaleTransform(1, 1));
                transforms.Children.Add(new TranslateTransform());
                puff.RenderTransform = transforms;
                Canvas.SetLeft(puff, size / 2 - radius);
                Canvas.SetTop(puff, size / 2 - radius);
                canvas.Children.Add(puff);
                var duration = TimeSpan.FromMilliseconds(360 + random.Next(100));
                ((ScaleTransform)transforms.Children[0]).BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(1, 2.2, duration) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
                ((ScaleTransform)transforms.Children[0]).BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(1, 1.7, duration) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
                ((TranslateTransform)transforms.Children[1]).BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(0, Math.Cos(angle) * distance, duration) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
                ((TranslateTransform)transforms.Children[1]).BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, Math.Sin(angle) * distance - 8, duration) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
                puff.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(.9, 0, duration));
            }
            var closeTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(520) };
            closeTimer.Tick += (_, _) => { closeTimer.Stop(); window.Close(); };
            closeTimer.Start();
        }
        catch { }
    }

    private bool IsCursorOutsideDock(Point fallbackPoint)
    {
        try
        {
            if (GetCursorPos(out var cursor))
            {
                // Shell includes transparent hover bleed on every side. Use the
                // actual dock surface so releasing one pixel beyond the visible
                // Dock removes the item regardless of icon count or orientation.
                var topLeft = DockSurface.PointToScreen(new Point(0, 0));
                var bottomRight = DockSurface.PointToScreen(new Point(DockSurface.ActualWidth, DockSurface.ActualHeight));
                return cursor.X < Math.Floor(topLeft.X) || cursor.Y < Math.Floor(topLeft.Y)
                    || cursor.X >= Math.Ceiling(bottomRight.X) || cursor.Y >= Math.Ceiling(bottomRight.Y);
            }
        }
        catch { }
        try
        {
            var surfaceOrigin = DockSurface.TranslatePoint(new Point(0, 0), Shell);
            return fallbackPoint.X < surfaceOrigin.X || fallbackPoint.Y < surfaceOrigin.Y
                || fallbackPoint.X >= surfaceOrigin.X + DockSurface.ActualWidth
                || fallbackPoint.Y >= surfaceOrigin.Y + DockSurface.ActualHeight;
        }
        catch
        {
            return fallbackPoint.X < 0 || fallbackPoint.Y < 0
                || fallbackPoint.X >= Shell.ActualWidth || fallbackPoint.Y >= Shell.ActualHeight;
        }
    }

    private static Point GetCurrentCursorScreenPosition(Point fallback)
    {
        return GetCursorPos(out var cursor)
            ? new Point(cursor.X, cursor.Y)
            : fallback;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativePoint { public int X; public int Y; }
    [DllImport("user32.dll")] private static extern bool GetCursorPos(out NativePoint point);

    private void ResetPositionSettingsEditFlags()
    {
        positionEdgeEdited = false;
        positionMonitorEdited = false;
        positionOffsetEdited = false;
        positionSpacingEdited = false;
    }

    private void SyncPositionSettingsControls()
    {
        if (settings.Edge is not ("Superior" or "Inferior" or "Esquerda" or "Direita"))
        {
            ResetPositionSettingsEditFlags();
            return;
        }

        if (settingsWindow is { IsVisible: true } && positionSettingsScreens is { Length: > 0 })
        {
            syncingPositionSettings = true;
            try
            {
                var monitorIndex = Array.FindIndex(positionSettingsScreens, screen => screen.DeviceName == settings.MonitorDeviceName);
                if (monitorIndex < 0) monitorIndex = Array.FindIndex(positionSettingsScreens, screen => screen.Primary);
                if (monitorIndex >= 0 && positionMonitorSettingsCombo is not null)
                    positionMonitorSettingsCombo.SelectedIndex = monitorIndex;
                if (positionEdgeSettingsCombo is not null)
                    positionEdgeSettingsCombo.SelectedItem = Translate(settings.Edge);
                if (positionOffsetSettingsSlider is not null)
                    positionOffsetSettingsSlider.Value = settings.Offset;
                if (positionSpacingSettingsSlider is not null)
                    positionSpacingSettingsSlider.Value = Math.Clamp(5 + settings.VerticalCompensation, 0, 100);
            }
            finally
            {
                syncingPositionSettings = false;
                ResetPositionSettingsEditFlags();
            }
        }
        else ResetPositionSettingsEditFlags();
    }

    private void CenterSettingsWindowOnDockMonitor(Window dialog)
    {
        try
        {
            var dpi = VisualTreeHelper.GetDpi(this);
            var dockCenterPixels = DockSurface.PointToScreen(new Point(
                Math.Max(0, DockSurface.ActualWidth) / 2,
                Math.Max(0, DockSurface.ActualHeight) / 2));
            var screen = WinForms.Screen.FromPoint(new System.Drawing.Point(
                (int)Math.Round(dockCenterPixels.X), (int)Math.Round(dockCenterPixels.Y)));
            var bounds = screen.WorkingArea;
            var workArea = new Rect(bounds.X / dpi.DpiScaleX, bounds.Y / dpi.DpiScaleY,
                bounds.Width / dpi.DpiScaleX, bounds.Height / dpi.DpiScaleY);
            var width = dialog.ActualWidth > 0 ? dialog.ActualWidth : dialog.Width;
            var height = dialog.ActualHeight > 0 ? dialog.ActualHeight : dialog.Height;
            dialog.Left = workArea.Left + (workArea.Width - width) / 2;
            dialog.Top = workArea.Top + (workArea.Height - height) / 2;
        }
        catch
        {
            var workArea = GetWorkArea();
            var width = dialog.ActualWidth > 0 ? dialog.ActualWidth : dialog.Width;
            var height = dialog.ActualHeight > 0 ? dialog.ActualHeight : dialog.Height;
            dialog.Left = workArea.Left + (workArea.Width - width) / 2;
            dialog.Top = workArea.Top + (workArea.Height - height) / 2;
        }
    }

    private void OpenSettings(Point? screenAnchorPoint = null)
    {
        ResetHoverMagnification();
        if (settingsWindow is { IsLoaded: true } existingSettings)
        {
            hideTimer.Stop();
            if (!existingSettings.IsVisible) existingSettings.Show();
            if (existingSettings.WindowState == WindowState.Minimized)
                existingSettings.WindowState = WindowState.Normal;
            if (existingSettings.WindowState == WindowState.Normal)
                CenterSettingsWindowOnDockMonitor(existingSettings);
            existingSettings.Topmost = true;
            existingSettings.ShowInTaskbar = true;
            existingSettings.Activate();
            existingSettings.Focus();
            return;
        }
        var palette = GetPalette(); var accent = settingsAccentBrush = new SolidColorBrush(palette.Accent);
        settingsAccentHighlightBrush = new SolidColorBrush(Color.FromArgb(30, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        settingsAccentSelectedBrush = new SolidColorBrush(Color.FromArgb(58, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        var dialog = new Window { Title = $"{Translate("Configurações do")} {DockDisplayName}", Tag = "Configurações do", Width = 720, Height = 720, Owner = this, Topmost = true, WindowStartupLocation = WindowStartupLocation.Manual, WindowStyle = WindowStyle.None, ResizeMode = ResizeMode.CanResize, MinWidth = 600, MinHeight = 560, Background = new SolidColorBrush(Color.FromRgb(12, 15, 20)), Foreground = new SolidColorBrush(Color.FromRgb(218, 225, 230)) };
        WindowChrome.SetWindowChrome(dialog, new WindowChrome
        {
            CaptionHeight = 38,
            ResizeBorderThickness = new Thickness(6),
            CornerRadius = new CornerRadius(10),
            GlassFrameThickness = new Thickness(0),
            UseAeroCaptionButtons = false
        });
        CenterSettingsWindowOnDockMonitor(dialog);
        settingsDialogOpen = true;
        settingsWindow = dialog;
        dialog.Closed += (_, _) =>
        {
            autoHideSettingsControl = null;
            showClockSettingsControl = null;
            showRecycleBinSettingsControl = null;
            showSettingsButtonSettingsControl = null;
            showAddButtonSettingsControl = null;
            iconSizeSettingsSlider = null;
            positionMonitorSettingsCombo = null;
            positionEdgeSettingsCombo = null;
            positionOffsetSettingsSlider = null;
            positionSpacingSettingsSlider = null;
            positionSettingsScreens = null;
            ResetPositionSettingsEditFlags();
            settingsWindow = null;
            settingsTitleText = null;
            settingsDialogOpen = false;
            if (IsAutoHideActive && !contextMenuOpen && dragEntry is null && !externalFileDragActive && !Shell.IsMouseOver)
            {
                hideTimer.Interval = TimeSpan.FromMilliseconds(settings.HideDelayMilliseconds);
                hideTimer.Start();
            }
        };
        dialog.SourceInitialized += (_, _) => ApplyDarkWindowChrome(dialog);
        var controlBrush = new SolidColorBrush(Color.FromRgb(20, 25, 32));
        var textBrush = new SolidColorBrush(Color.FromRgb(218, 225, 230));
        var mutedBrush = new SolidColorBrush(Color.FromRgb(45, 54, 63));
        dialog.Resources[SystemColors.WindowBrushKey] = controlBrush;
        dialog.Resources[SystemColors.WindowTextBrushKey] = textBrush;
        dialog.Resources[SystemColors.ControlBrushKey] = controlBrush;
        dialog.Resources[SystemColors.ControlTextBrushKey] = textBrush;
        dialog.Resources[SystemColors.HighlightBrushKey] = new SolidColorBrush(Color.FromArgb(75, palette.Accent.R, palette.Accent.G, palette.Accent.B));
        dialog.Resources[SystemColors.HighlightTextBrushKey] = textBrush;
        dialog.Resources[SystemColors.ControlLightBrushKey] = accent;
        dialog.Resources[SystemColors.ControlDarkBrushKey] = mutedBrush;
        dialog.Resources[SystemColors.GrayTextBrushKey] = new SolidColorBrush(Color.FromRgb(126, 139, 148));
        dialog.Resources["SettingsAccent"] = accent;
        dialog.Resources["SettingsAccentHighlight"] = settingsAccentHighlightBrush!;
        dialog.Resources["SettingsAccentSelected"] = settingsAccentSelectedBrush!;
        dialog.Resources["SettingsTabHoverGlow"] = new DropShadowEffect
        {
            Color = palette.Accent,
            BlurRadius = 9,
            ShadowDepth = 0,
            Opacity = .18,
            RenderingBias = RenderingBias.Quality
        };
        dialog.Resources[typeof(ScrollBar)] = CreateModernScrollBarStyle(palette.Accent);
        var buttonStyle = new Style(typeof(Button));
        var buttonBorder = new FrameworkElementFactory(typeof(Border)); buttonBorder.Name = "ButtonFrame"; buttonBorder.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty)); buttonBorder.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty)); buttonBorder.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty)); buttonBorder.SetValue(Border.CornerRadiusProperty, new CornerRadius(10));
        var buttonContent = new FrameworkElementFactory(typeof(ContentPresenter)); buttonContent.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center); buttonContent.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center); buttonContent.SetValue(FrameworkElement.MarginProperty, new TemplateBindingExtension(Control.PaddingProperty)); buttonBorder.AppendChild(buttonContent);
        var roundedButton = new ControlTemplate(typeof(Button)) { VisualTree = buttonBorder };
        var buttonHover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true }; buttonHover.Setters.Add(new Setter(Border.BorderBrushProperty, new DynamicResourceExtension("SettingsAccent"), "ButtonFrame")); roundedButton.Triggers.Add(buttonHover);
        buttonStyle.Setters.Add(new Setter(Control.TemplateProperty, roundedButton)); dialog.Resources[typeof(Button)] = buttonStyle;
        var checkStyle = new Style(typeof(CheckBox));
        var checkGrid = new FrameworkElementFactory(typeof(Grid));
        var checkBorder = new FrameworkElementFactory(typeof(Border)); checkBorder.Name = "CheckBoxBorder"; checkBorder.SetValue(FrameworkElement.WidthProperty, 16d); checkBorder.SetValue(FrameworkElement.HeightProperty, 16d); checkBorder.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left); checkBorder.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center); checkBorder.SetValue(Border.CornerRadiusProperty, new CornerRadius(5)); checkBorder.SetValue(Border.BackgroundProperty, new SolidColorBrush(Color.FromRgb(17, 22, 28))); checkBorder.SetValue(Border.BorderBrushProperty, new SolidColorBrush(Color.FromRgb(61, 73, 82))); checkBorder.SetValue(Border.BorderThicknessProperty, new Thickness(1));
        var checkMark = new FrameworkElementFactory(typeof(TextBlock)); checkMark.Name = "CheckMark"; checkMark.SetValue(TextBlock.TextProperty, "✓"); checkMark.SetValue(TextBlock.ForegroundProperty, new SolidColorBrush(Color.FromRgb(8, 15, 18))); checkMark.SetValue(TextBlock.FontSizeProperty, 12d); checkMark.SetValue(TextBlock.FontWeightProperty, FontWeights.Bold); checkMark.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center); checkMark.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center); checkMark.SetValue(UIElement.VisibilityProperty, Visibility.Collapsed); checkBorder.AppendChild(checkMark); checkGrid.AppendChild(checkBorder);
        var checkContent = new FrameworkElementFactory(typeof(ContentPresenter)); checkContent.SetValue(ContentPresenter.ContentSourceProperty, "Content"); checkContent.SetValue(FrameworkElement.MarginProperty, new Thickness(25, 0, 0, 0)); checkContent.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center); checkGrid.AppendChild(checkContent);
        var checkTemplate = new ControlTemplate(typeof(CheckBox)) { VisualTree = checkGrid };
        var checkedTrigger = new Trigger { Property = CheckBox.IsCheckedProperty, Value = true }; checkedTrigger.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("SettingsAccent"), "CheckBoxBorder")); checkedTrigger.Setters.Add(new Setter(Border.BorderBrushProperty, new DynamicResourceExtension("SettingsAccent"), "CheckBoxBorder")); checkedTrigger.Setters.Add(new Setter(UIElement.VisibilityProperty, Visibility.Visible, "CheckMark")); checkTemplate.Triggers.Add(checkedTrigger);
        var hoverCheck = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true }; hoverCheck.Setters.Add(new Setter(Border.BorderBrushProperty, new DynamicResourceExtension("SettingsAccent"), "CheckBoxBorder")); checkTemplate.Triggers.Add(hoverCheck);
        checkStyle.Setters.Add(new Setter(Control.TemplateProperty, checkTemplate)); dialog.Resources[typeof(CheckBox)] = checkStyle;
        var radioStyle = new Style(typeof(RadioButton));
        var radioGrid = new FrameworkElementFactory(typeof(Grid));
        var radioBorder = new FrameworkElementFactory(typeof(Border));
        radioBorder.Name = "RadioSquare";
        radioBorder.SetValue(FrameworkElement.WidthProperty, 16d);
        radioBorder.SetValue(FrameworkElement.HeightProperty, 16d);
        radioBorder.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left);
        radioBorder.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
        radioBorder.SetValue(Border.CornerRadiusProperty, new CornerRadius(5));
        radioBorder.SetValue(Border.BackgroundProperty, new SolidColorBrush(Color.FromRgb(17, 22, 28)));
        radioBorder.SetValue(Border.BorderBrushProperty, new SolidColorBrush(Color.FromRgb(61, 73, 82)));
        radioBorder.SetValue(Border.BorderThicknessProperty, new Thickness(1));
        var radioMark = new FrameworkElementFactory(typeof(TextBlock));
        radioMark.Name = "RadioMark";
        radioMark.SetValue(TextBlock.TextProperty, "✓");
        radioMark.SetValue(TextBlock.ForegroundProperty, new SolidColorBrush(Color.FromRgb(8, 15, 18)));
        radioMark.SetValue(TextBlock.FontSizeProperty, 12d);
        radioMark.SetValue(TextBlock.FontWeightProperty, FontWeights.Bold);
        radioMark.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        radioMark.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
        radioMark.SetValue(UIElement.VisibilityProperty, Visibility.Collapsed);
        radioBorder.AppendChild(radioMark);
        radioGrid.AppendChild(radioBorder);
        var radioContent = new FrameworkElementFactory(typeof(ContentPresenter));
        radioContent.SetValue(ContentPresenter.ContentSourceProperty, "Content");
        radioContent.SetValue(FrameworkElement.MarginProperty, new Thickness(25, 0, 0, 0));
        radioContent.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
        radioGrid.AppendChild(radioContent);
        var radioTemplate = new ControlTemplate(typeof(RadioButton)) { VisualTree = radioGrid };
        var radioChecked = new Trigger { Property = RadioButton.IsCheckedProperty, Value = true };
        radioChecked.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("SettingsAccent"), "RadioSquare"));
        radioChecked.Setters.Add(new Setter(Border.BorderBrushProperty, new DynamicResourceExtension("SettingsAccent"), "RadioSquare"));
        radioChecked.Setters.Add(new Setter(UIElement.VisibilityProperty, Visibility.Visible, "RadioMark"));
        radioTemplate.Triggers.Add(radioChecked);
        var radioHover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
        radioHover.Setters.Add(new Setter(Border.BorderBrushProperty, new DynamicResourceExtension("SettingsAccent"), "RadioSquare"));
        radioTemplate.Triggers.Add(radioHover);
        radioStyle.Setters.Add(new Setter(Control.TemplateProperty, radioTemplate));
        dialog.Resources[typeof(RadioButton)] = radioStyle;
        var frame = new Border { Background = controlBrush, BorderBrush = new SolidColorBrush(Color.FromRgb(39, 49, 59)), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(1) };
        var root = new DockPanel { Margin = new Thickness(13, 0, 13, 13) }; frame.Child = root; dialog.Content = frame;
        var titleBar = new DockPanel { Height = 38, LastChildFill = true, Margin = new Thickness(2, 0, 2, 4), Background = Brushes.Transparent };
        var windowControls = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        Button WindowControl(string glyph, Color color, string tooltip, Action action)
        {
            static byte Lift(byte channel) => (byte)Math.Min(255, channel + (255 - channel) / 3);
            var hoverColor = Color.FromRgb(Lift(color.R), Lift(color.G), Lift(color.B));
            Brush symbol = glyph switch
            {
                "−" => new SolidColorBrush(Color.FromRgb(27, 32, 38)),
                "□" => new SolidColorBrush(Color.FromRgb(27, 32, 38)),
                _ => new SolidColorBrush(Color.FromRgb(27, 32, 38))
            };
            UIElement icon = glyph switch
            {
                "−" => new Border { Width = 8, Height = 1.5, Background = symbol, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center },
                "□" => new Border { Width = 7, Height = 7, BorderBrush = symbol, BorderThickness = new Thickness(1.2), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center },
                _ => new System.Windows.Shapes.Path { Data = Geometry.Parse("M 1,1 L 9,9 M 9,1 L 1,9"), Stroke = symbol, StrokeThickness = 1.6, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, Width = 10, Height = 10, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
            };
            var idleFace = new SolidColorBrush(Color.FromArgb(82, color.R, color.G, color.B));
            var face = new Border
            {
                Width = 20, Height = 20, CornerRadius = new CornerRadius(10),
                Background = idleFace, Child = icon,
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
            };
            var control = new Button
            {
                Content = face,
                // Keep a generous transparent hit target around the compact circle.
                Width = 30, Height = 30, Padding = new Thickness(0), Margin = new Thickness(0, 0, 2, 0),
                Background = Brushes.Transparent, Foreground = Brushes.Transparent,
                BorderThickness = new Thickness(0), ToolTip = tooltip, Focusable = false,
                Cursor = Cursors.Hand
            };
            // WindowChrome treats the caption strip as non-client area unless the
            // controls opt back into WPF hit testing. Without this, hover and click
            // events are swallowed by the draggable title bar.
            WindowChrome.SetIsHitTestVisibleInChrome(control, true);
            control.MouseEnter += (_, _) => face.Background = new SolidColorBrush(Color.FromArgb(205, hoverColor.R, hoverColor.G, hoverColor.B));
            control.MouseLeave += (_, _) => face.Background = idleFace;
            control.Click += (_, _) => action();
            return control;
        }
        var minimizeWindow = WindowControl("−", Color.FromRgb(246, 196, 72), Translate("Minimizar"), () => dialog.WindowState = WindowState.Minimized);
        var maximizeWindow = WindowControl("□", Color.FromRgb(87, 204, 132), Translate("Maximizar"), () => dialog.WindowState = dialog.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized);
        var closeWindow = WindowControl("×", Color.FromRgb(235, 89, 86), Translate("Fechar"), () =>
        {
            if (!isPrimary || !settings.ExitOnClose) { dialog.Close(); return; }
            dialog.Hide();
            ExitApplication();
        });
        dialog.StateChanged += (_, _) => maximizeWindow.ToolTip = Translate(dialog.WindowState == WindowState.Maximized ? "Restaurar" : "Maximizar");
        windowControls.Children.Add(minimizeWindow); windowControls.Children.Add(maximizeWindow); windowControls.Children.Add(closeWindow);
        DockPanel.SetDock(windowControls, Dock.Right); titleBar.Children.Add(windowControls);
        var windowTitle = new TextBlock { Text = dialog.Title, Foreground = textBrush, FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(7, 0, 12, 0), TextTrimming = TextTrimming.CharacterEllipsis };
        settingsTitleText = windowTitle;
        titleBar.Children.Add(windowTitle);
        titleBar.MouseLeftButtonDown += (_, e) =>
        {
            if (e.ClickCount == 2)
            {
                dialog.WindowState = dialog.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
                e.Handled = true;
                return;
            }
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                if (dialog.WindowState == WindowState.Maximized) return;
                try { dialog.DragMove(); } catch { }
            }
        };
        DockPanel.SetDock(titleBar, Dock.Top); root.Children.Add(titleBar);
        var footer = new DockPanel { Margin = new Thickness(0, 10, 2, 0) }; DockPanel.SetDock(footer, Dock.Bottom); root.Children.Add(footer);
        footer.Children.Add(new TextBlock { Text = Translate("As alterações são aplicadas automaticamente"), Tag = "As alterações são aplicadas automaticamente", Foreground = new SolidColorBrush(Color.FromRgb(135, 149, 159)), VerticalAlignment = VerticalAlignment.Center, FontSize = 11 });
        var tabs = new TabControl { Background = new SolidColorBrush(Color.FromRgb(18, 23, 30)), BorderBrush = Brushes.Transparent, BorderThickness = new Thickness(0), Foreground = new SolidColorBrush(Color.FromRgb(218, 225, 230)) };
        var tabItemStyle = new Style(typeof(TabItem)); tabItemStyle.Setters.Add(new Setter(Control.BackgroundProperty, new SolidColorBrush(Color.FromRgb(20, 25, 32)))); tabItemStyle.Setters.Add(new Setter(Control.ForegroundProperty, new SolidColorBrush(Color.FromRgb(176, 189, 197)))); tabItemStyle.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(0))); tabItemStyle.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(13, 8, 13, 8)));
        var tabBorder = new FrameworkElementFactory(typeof(Border)); tabBorder.Name = "TabSurface"; tabBorder.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty)); tabBorder.SetValue(Border.CornerRadiusProperty, new CornerRadius(8, 8, 4, 4)); tabBorder.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
        var tabHeader = new FrameworkElementFactory(typeof(ContentPresenter)); tabHeader.SetValue(ContentPresenter.ContentSourceProperty, "Header"); tabHeader.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center); tabHeader.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center); tabBorder.AppendChild(tabHeader);
        var tabTemplate = new ControlTemplate(typeof(TabItem)) { VisualTree = tabBorder };
        var tabTemplateHover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
        tabTemplateHover.Setters.Add(new Setter(Border.EffectProperty, new DynamicResourceExtension("SettingsTabHoverGlow"), "TabSurface"));
        tabTemplate.Triggers.Add(tabTemplateHover);
        var tabTemplateHoverUnselected = new MultiTrigger();
        tabTemplateHoverUnselected.Conditions.Add(new Condition(UIElement.IsMouseOverProperty, true));
        tabTemplateHoverUnselected.Conditions.Add(new Condition(TabItem.IsSelectedProperty, false));
        tabTemplateHoverUnselected.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("SettingsAccentHighlight"), "TabSurface"));
        tabTemplateHoverUnselected.Setters.Add(new Setter(Control.ForegroundProperty, new DynamicResourceExtension("SettingsAccent")));
        tabTemplate.Triggers.Add(tabTemplateHoverUnselected);
        var tabTemplateSelected = new Trigger { Property = TabItem.IsSelectedProperty, Value = true };
        tabTemplateSelected.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("SettingsAccentSelected"), "TabSurface"));
        tabTemplate.Triggers.Add(tabTemplateSelected);
        tabItemStyle.Setters.Add(new Setter(Control.TemplateProperty, tabTemplate));
        var tabSelected = new Trigger { Property = TabItem.IsSelectedProperty, Value = true };
        tabSelected.Setters.Add(new Setter(Control.ForegroundProperty, new DynamicResourceExtension("SettingsAccent")));
        tabItemStyle.Triggers.Add(tabSelected);
        tabs.ItemContainerStyle = tabItemStyle;
        root.Children.Add(tabs);

        void Section(StackPanel panel, string title, string description = "")
        {
            panel.Children.Add(new TextBlock { Text = Translate(title).ToUpperInvariant(), Tag = title, Uid = "UPPER", FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = accent, Margin = new Thickness(0, 12, 0, 3) });
            if (!string.IsNullOrWhiteSpace(description)) panel.Children.Add(new TextBlock { Text = Translate(description), Tag = description, FontSize = 11, Foreground = new SolidColorBrush(Color.FromRgb(137, 153, 164)), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 6) });
        }

        var general = Tab(tabs, "Geral"); general.Children.Add(new TextBlock { Text = $"{DockDisplayName.ToUpperInvariant()}  ·  1.1.0", Tag = "NOCTURNE_PROFILE_VERSION", FontSize = 16, Foreground = accent, Margin = new Thickness(0, 0, 0, 15) });
        Section(general, "Inicialização e dados");
        var language = Combo(general, "Idioma", SupportedLanguages, settings.Language, translateChoices: false);
        var startup = Check("Carregar na inicialização do Windows", settings.StartWithWindows); general.Children.Add(startup);
        var showTrayIcon = Check("Mostrar ícone na área de notificação", settings.ShowTrayIcon);
        if (isPrimary) general.Children.Add(showTrayIcon);
        var startHidden = Check("Iniciar com os docks ocultos (restaurar pela bandeja)", settings.StartHidden);
        if (isPrimary) general.Children.Add(startHidden);
        Section(general, "Comportamento ao fechar", "Ao clicar no X, escolha entre sair do Dock ou fechar só as configurações e manter o Dock aberto.");
        var exitOnClose = new RadioButton { Content = Translate("Sair do Nocturne Dock"), Tag = "Sair do Nocturne Dock", GroupName = "CloseDockBehavior", IsChecked = settings.ExitOnClose, Foreground = new SolidColorBrush(Color.FromRgb(210, 220, 225)), Margin = new Thickness(0, 6, 0, 6) };
        var closeSettingsOnly = new RadioButton { Content = Translate("Fechar somente as configurações (manter o Dock aberto)"), Tag = "Fechar somente as configurações (manter o Dock aberto)", GroupName = "CloseDockBehavior", IsChecked = !settings.ExitOnClose, Foreground = new SolidColorBrush(Color.FromRgb(210, 220, 225)), Margin = new Thickness(0, 6, 0, 6) };
        if (isPrimary) { general.Children.Add(exitOnClose); general.Children.Add(closeSettingsOnly); }
        Section(general, "Dock e atalhos");
        var indicators = Check("Indicadores de aplicativos em execução", settings.RunningIndicators); indicators.ToolTip = Translate("Mostra o estado do aplicativo: aberto, minimizado ou em segundo plano."); general.Children.Add(indicators);
        var showSettingsButton = Check("Mostrar o botão de configurações no dock", settings.ShowSettingsButton); showSettingsButtonSettingsControl = showSettingsButton; general.Children.Add(showSettingsButton);
        var showAddButton = Check("Mostrar o botão + para adicionar itens", settings.ShowAddButton); showAddButtonSettingsControl = showAddButton; general.Children.Add(showAddButton);
        var showClock = Check("Mostrar relógio no dock", settings.ShowClock); showClockSettingsControl = showClock; general.Children.Add(showClock);
        var clockSeconds = Check("Mostrar segundos no relógio", settings.ClockShowSeconds); general.Children.Add(clockSeconds);
        var showRecycleBin = Check("Mostrar lixeira no Dock", settings.ShowRecycleBin); showRecycleBinSettingsControl = showRecycleBin; general.Children.Add(showRecycleBin);
        Button AddDockItemButton(string caption, Action action)
        {
            var button = new Button
            {
                Content = Translate(caption), Tag = caption, Padding = new Thickness(12, 7, 12, 7),
                Margin = new Thickness(0, 0, 8, 8), Background = new SolidColorBrush(Color.FromRgb(26, 35, 42)),
                Foreground = accent, BorderBrush = new SolidColorBrush(Color.FromRgb(54, 67, 75)),
                BorderThickness = new Thickness(1), Cursor = Cursors.Hand,
                HorizontalAlignment = HorizontalAlignment.Left
            };
            button.Click += (_, _) => action();
            return button;
        }
        Section(general, "Adicionar item");
        var separatorStyle = Combo(general, "Separador", SeparatorStyles, SeparatorStyles[0]);
        general.Children.Add(AddDockItemButton("Adicionar separador", () => AddSeparator(ComboValue(separatorStyle))));
        var addItems = new WrapPanel { Margin = new Thickness(0, 4, 0, 2) };
        addItems.Children.Add(AddDockItemButton("Arquivo ou aplicativo…", () => AddContent("Arquivo")));
        addItems.Children.Add(AddDockItemButton("Pasta…", () => AddContent("Pasta")));
        addItems.Children.Add(AddDockItemButton("Ícone em branco", () => AddContent("Ícone em branco")));
        general.Children.Add(addItems);
        var locked = Check("Travar ícones e posição", settings.Locked); general.Children.Add(locked);
        var layer = Combo(general, "Sobreposição", new[] { "Normal", "Sempre acima", "Sempre abaixo" }, settings.Layer);
        var backups = Tab(tabs, "Backups");
        Section(backups, "Armazenamento das configurações", "Salva o perfil atual ao lado do executável para manter a instalação portátil.");
        var save = Check("Salvar configurações junto ao dock (portátil)", settings.SaveConfiguration); backups.Children.Add(save);
        Section(backups, "Backups automáticos", "Os arquivos ficam na pasta Backups, ao lado do programa.");
        var automaticBackups = Check("Fazer backup automático", settings.AutomaticBackupsEnabled); if (isPrimary) backups.Children.Add(automaticBackups);
        ComboBox? backupFrequency = null;
        ComboBox? backupScope = null;
        TextBox? backupTime = null;
        Slider? retention = null;
        if (isPrimary)
        {
            backupFrequency = Combo(backups, "Frequência", new[] { "Diariamente", "Mensalmente" }, settings.AutomaticBackupFrequency);
            backupScope = Combo(backups, "Escopo do backup automático", new[] { "Dock atual", "Todos os docks" }, settings.AutomaticBackupScope);
            Label(backups, "Horário do backup");
            backupTime = CreateBackupTimeInput(settings.AutomaticBackupTime);
            backups.Children.Add(backupTime);
            retention = Slider(backups, "Quantidade de backups para manter", 1, 50, settings.BackupRetentionCount, "", 1);
            automaticBackups.Checked += (_, _) => { backupFrequency.IsEnabled = backupScope.IsEnabled = backupTime.IsEnabled = retention.IsEnabled = true; };
            automaticBackups.Unchecked += (_, _) => { backupFrequency.IsEnabled = backupScope.IsEnabled = backupTime.IsEnabled = retention.IsEnabled = false; };
            backupFrequency.IsEnabled = backupScope.IsEnabled = backupTime.IsEnabled = retention.IsEnabled = settings.AutomaticBackupsEnabled;
            backupTime.LostFocus += (_, _) =>
            {
                var previous = settings.AutomaticBackupTime;
                if (TimeSpan.TryParseExact(backupTime.Text.Trim(), @"hh\:mm", System.Globalization.CultureInfo.InvariantCulture, out var time))
                    settings.AutomaticBackupTime = time.ToString(@"hh\:mm");
                else backupTime.Text = settings.AutomaticBackupTime;
                if (settings.AutomaticBackupTime != previous) settings.LastAutomaticBackupPeriod = "";
                SaveSettings();
            };
        }
        else backups.Children.Add(new TextBlock { Text = Translate("O agendamento automático é configurado no dock principal."), Foreground = new SolidColorBrush(Color.FromRgb(137, 153, 164)), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8) });
        Section(backups, "Criar backup manual", "Inclui todas as preferências, perfis, atalhos em cache e ícones personalizados.");
        var manualBackupRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 3, 0, 8) };
        var currentBackup = CreateBackupActionButton("Criar backup do dock atual…"); currentBackup.Margin = new Thickness(0, 0, 8, 0); currentBackup.Click += (_, _) => ExportBackup(false);
        var allBackup = CreateBackupActionButton("Criar backup de todos os docks…"); allBackup.Click += (_, _) => ExportBackup(true);
        manualBackupRow.Children.Add(currentBackup); manualBackupRow.Children.Add(allBackup); backups.Children.Add(manualBackupRow);
        Section(backups, "Restaurar", "Selecione um arquivo ZIP da pasta Backups do programa para restaurar as configurações salvas.");
        var restoreRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 3, 0, 8) };
        var restoreButton = CreateBackupActionButton("Selecionar arquivo de backup…"); restoreButton.HorizontalAlignment = HorizontalAlignment.Left; restoreButton.Click += (_, _) => RestoreBackup();
        var defaultsButton = CreateBackupActionButton("Restaurar configurações originais"); defaultsButton.Margin = new Thickness(8, 0, 0, 0); defaultsButton.HorizontalAlignment = HorizontalAlignment.Left; defaultsButton.Click += (_, _) => RestoreDefaultSettings();
        restoreRow.Children.Add(restoreButton); restoreRow.Children.Add(defaultsButton); backups.Children.Add(restoreRow);

        var icons = Tab(tabs, "Ícones");
        Section(icons, "Tamanho e transparência", "A opacidade dos ícones é independente da transparência do fundo do dock.");
        var quality = Combo(icons, "Qualidade", new[] { "Baixa (rápido)", "Média", "Alta (lento)" }, settings.Quality);
        var size = Slider(icons, "Tamanho dos ícones", 16, GetMaximumFittingIconSize(GetWorkArea()), settings.IconSize, " px");
        iconSizeSettingsSlider = size;
        var spacing = Slider(icons, "Espaçamento entre ícones e separadores", 0, 16, settings.ItemSpacing, " px");
        var iconOpacity = Slider(icons, "Opacidade dos ícones", 0, 100, settings.IconOpacity * 100, "%");
        var hoverAura = Check("Aura translúcida ao passar o mouse", settings.HoverIconAura); icons.Children.Add(hoverAura);
        Section(icons, "Ampliação e transição");
        var opaque = Check("Destacar ícone sob o cursor", settings.OpaqueMagnification); icons.Children.Add(opaque);
        var effect = Combo(icons, "Efeito ao passar o mouse", new[] { "Nenhum", "Ampliação plana", "Ampliação bolha", "Brilho", "Brilho + ampliação plana", "Brilho + ampliação bolha" }, settings.HoverEffect);
        var magnification = Slider(icons, "Intensidade da ampliação", 1, 100, MagnificationToSlider(settings.Magnification), "%");
        var scale = Slider(icons, "Escala da ampliação", 2, 10, settings.MagnificationScale, "x");
        var magnificationTime = Slider(icons, "Suavidade da transição", 100, 1000, settings.MagnificationTime, " ms", 10);
        var magnificationSpeed = Slider(icons, "Velocidade da transição", 1, 100, settings.MagnificationSpeed, "%");

        var position = Tab(tabs, "Posição");
        Section(position, "Tela e alinhamento", "Escolha em qual monitor e em qual borda o dock ficará.");
        var screens = WinForms.Screen.AllScreens;
        var monitorNames = screens.Select((screen, index) => $"Monitor {index + 1}{(screen.Primary ? " · principal" : "")}").ToArray();
        var selectedMonitor = Array.FindIndex(screens, screen => screen.DeviceName == settings.MonitorDeviceName);
        if (selectedMonitor < 0) selectedMonitor = Array.FindIndex(screens, screen => screen.Primary);
        var monitor = Combo(position, "Monitor", monitorNames, monitorNames[Math.Max(0, selectedMonitor)]);
        var edge = Combo(position, "Posição na tela", new[] { "Superior", "Inferior", "Esquerda", "Direita" }, settings.Edge == "Livre" ? "Inferior" : settings.Edge);
        var offset = Slider(position, "Deslocamento", -100, 100, settings.Offset, "%");
        var compensation = Slider(position, "Compensação vertical", 0, 100, Math.Clamp(5 + settings.VerticalCompensation, 0, 100), " px");
        positionMonitorSettingsCombo = monitor;
        positionEdgeSettingsCombo = edge;
        positionOffsetSettingsSlider = offset;
        positionSpacingSettingsSlider = compensation;
        positionSettingsScreens = screens;
        ResetPositionSettingsEditFlags();

        var style = Tab(tabs, "Estilo");
        Section(style, "Superfície do dock", "A transparência do fundo e a dos ícones são controladas separadamente.");
        var theme = Combo(style, "Tema", new[] { "Safira", "Floresta", "Ametista", "Âmbar", "Rubi", "Quartzo Rosa", "Citrino" }, settings.Theme);
        var dockShape = Combo(style, "Formato da barra", new[] { "Pílula", "Retângulo suave", "Retângulo compacto" }, settings.DockShape);
        var dockOpacity = Slider(style, "Opacidade do dock", 0, 100, settings.Opacity * 100, "%");
        Section(style, "Espessura e bordas");
        var dockThickness = Slider(style, "Espessura da barra (sem alterar o tamanho dos ícones)", 0, 10, DockThicknessToSliderValue(settings.DockThickness), "", .1, value => value.ToString("0.0", CultureInfo.CurrentCulture));
        var softBorder = Check("Borda suave e discreta", settings.SoftBorder); style.Children.Add(softBorder);
        var borderOpacity = Slider(style, "Visibilidade da borda", 1, 100, Math.Clamp(settings.BorderOpacity, 1, 100), "%");
        borderOpacity.IsEnabled = settings.SoftBorder;
        softBorder.Checked += (_, _) => borderOpacity.IsEnabled = true;
        softBorder.Unchecked += (_, _) => borderOpacity.IsEnabled = false;
        Section(style, "Legendas", "As legendas aparecem fora da barra e não alteram o tamanho do Dock.");
        var fixedLabels = Check("Mostrar legendas fixas nos ícones", settings.ShowLabels); style.Children.Add(fixedLabels);
        var shortcutNamePopups = Check("Mostrar legenda ao passar o mouse", settings.ShowShortcutNamePopups); style.Children.Add(shortcutNamePopups);
        var shadow = Check("Sombra nas legendas", settings.LabelShadow); style.Children.Add(shadow);
        var underline = Check("Sublinhar legendas", settings.LabelBorder); style.Children.Add(underline);
        var labelBackground = Check("Fundo nas legendas", settings.LabelBackground); style.Children.Add(labelBackground);
        var outline = Check("Contorno do fundo nas legendas", settings.LabelOutline); style.Children.Add(outline);
        var labelStyleActions = new WrapPanel { Margin = new Thickness(0, 4, 0, 2) };
        var fontPickerButton = CreateLabelPickerButton("Selecionar fonte e cor");
        var shadowColorButton = CreateLabelPickerButton("Cor da sombra");
        var borderColorButton = CreateLabelPickerButton("Cor do contorno");
        labelStyleActions.Children.Add(fontPickerButton);
        labelStyleActions.Children.Add(shadowColorButton);
        labelStyleActions.Children.Add(borderColorButton);
        style.Children.Add(labelStyleActions);
        var labelOpacity = Slider(style, "Opacidade das legendas", 0, 100, settings.LabelOpacity, "%");
        var labelShadowOpacity = Slider(style, "Opacidade da sombra das legendas", 0, 100, settings.LabelShadowOpacity, "%");
        var labelUnderlineOpacity = Slider(style, "Opacidade do sublinhado das legendas", 0, 100, settings.LabelUnderlineOpacity, "%");
        var labelBackgroundOpacity = Slider(style, "Opacidade do fundo das legendas", 0, 100, settings.LabelBackgroundOpacity, "%");
        var labelBorderOpacity = Slider(style, "Opacidade do contorno do fundo das legendas", 0, 100, settings.LabelBorderOpacity, "%");
        var labelPreview = new TextBlock { Text = "Nocturne Dock", TextAlignment = TextAlignment.Center, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
        var labelPreviewBorder = new Border
        {
            Background = new SolidColorBrush(Color.FromRgb(16, 20, 27)),
            Opacity = Math.Clamp(settings.LabelOpacity, 0, 100) / 100d,
            CornerRadius = new CornerRadius(8), Padding = new Thickness(10, 4, 10, 4),
            Child = labelPreview, Margin = new Thickness(0, 2, 0, 4),
            HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top,
            ClipToBounds = false, SnapsToDevicePixels = true
        };
        Section(style, "Pré-visualização da legenda");
        style.Children.Add(labelPreviewBorder);
        void RefreshLabelPreview()
        {
            labelPreview.FontFamily = new System.Windows.Media.FontFamily(settings.LabelFont);
            labelPreview.FontSize = Math.Clamp(settings.LabelFontSize, 8, 12);
            labelPreview.FontWeight = GetLabelFontWeight();
            labelPreview.FontStyle = GetLabelFontStyle();
            labelPreview.Foreground = ParseLabelBrush();
            labelPreviewBorder.Opacity = Math.Clamp(settings.LabelOpacity, 0, 100) / 100d;
            var outlineColor = GetLabelOutlineColor();
            var outlineAlpha = (byte)Math.Clamp((int)Math.Round(Math.Clamp(settings.LabelBorderOpacity, 0, 100) * 255 / 100d), 0, 255);
            var underlineAlpha = (byte)Math.Clamp((int)Math.Round(Math.Clamp(settings.LabelUnderlineOpacity, 0, 100) * 255 / 100d), 0, 255);
            var underlineColor = GetPalette().Accent;
            labelPreview.TextDecorations = settings.LabelBorder
                ? new TextDecorationCollection { new TextDecoration(TextDecorationLocation.Underline, new Pen(new SolidColorBrush(Color.FromArgb(underlineAlpha, underlineColor.R, underlineColor.G, underlineColor.B)), 1.2), 1, 0, 0) }
                : null;
            labelPreview.Effect = settings.LabelShadow
                ? new DropShadowEffect { Color = GetLabelShadowColor(), BlurRadius = 5, ShadowDepth = 2, Opacity = Math.Clamp(settings.LabelShadowOpacity, 0, 100) / 100d, RenderingBias = RenderingBias.Quality }
                : null;
            labelPreviewBorder.BorderBrush = new SolidColorBrush(Color.FromArgb(outlineAlpha, outlineColor.R, outlineColor.G, outlineColor.B));
            labelPreviewBorder.BorderThickness = settings.LabelOutline ? new Thickness(1) : new Thickness(0);
            labelPreviewBorder.Background = GetLabelBackgroundBrush();
            labelPreview.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            var previewBorder = labelPreviewBorder.BorderThickness;
            labelPreviewBorder.Width = Math.Ceiling(labelPreview.DesiredSize.Width
                + labelPreview.Margin.Left + labelPreview.Margin.Right
                + labelPreviewBorder.Padding.Left + labelPreviewBorder.Padding.Right
                + previewBorder.Left + previewBorder.Right);
            labelPreviewBorder.Height = Math.Ceiling(labelPreview.DesiredSize.Height
                + labelPreview.Margin.Top + labelPreview.Margin.Bottom
                + labelPreviewBorder.Padding.Top + labelPreviewBorder.Padding.Bottom
                + previewBorder.Top + previewBorder.Bottom);
        }
        RefreshLabelPreview();
        void ApplyLabelOverallOpacityLive()
        {
            settings.LabelOpacity = (int)labelOpacity.Value;
            var opacity = Math.Clamp(settings.LabelOpacity, 0, 100) / 100d;
            labelPreviewBorder.Opacity = opacity;
            foreach (var popup in fixedLabelPopups)
                if (popup.Child is Border container) container.Opacity = opacity;
            foreach (var visual in hoverVisuals)
                if (visual.NameTip is { } tip)
                {
                    tip.Opacity = opacity;
                    if (tip.Content is Border container) container.Opacity = opacity;
                }
            QueueSave();
        }
        void ApplyLabelBackgroundOpacityLive()
        {
            settings.LabelBackgroundOpacity = (int)labelBackgroundOpacity.Value;
            var background = GetLabelBackgroundBrush();
            labelPreviewBorder.Background = background;
            foreach (var popup in fixedLabelPopups)
                if (popup.Child is Border container) container.Background = background;
            foreach (var visual in hoverVisuals)
                if (visual.NameTip?.Content is Border container) container.Background = background;
            QueueSave();
        }
        void ApplyLabelOpacityLive()
        {
            settings.LabelBorderOpacity = (int)labelBorderOpacity.Value;
            settings.LabelUnderlineOpacity = (int)labelUnderlineOpacity.Value;
            settings.LabelShadowOpacity = (int)labelShadowOpacity.Value;
            RefreshLabelPreview();
            RefreshExistingDockLabels();
            QueueSave();
        }
        void ApplyLabelBorderOpacityLive()
        {
            settings.LabelBorderOpacity = (int)labelBorderOpacity.Value;
            var outlineColor = GetLabelOutlineColor();
            var outlineAlpha = (byte)Math.Clamp((int)Math.Round(settings.LabelBorderOpacity * 255 / 100d), 0, 255);
            var outlineBrush = new SolidColorBrush(Color.FromArgb(outlineAlpha, outlineColor.R, outlineColor.G, outlineColor.B));
            var outlineThickness = settings.LabelOutline ? new Thickness(1) : new Thickness(0);

            // Opacity changes only the outline's paint. Avoid measuring or
            // repositioning popup captions on every slider tick; that caused
            // a small visible movement and made the opacity change hard to see.
            labelPreviewBorder.BorderBrush = outlineBrush;
            labelPreviewBorder.BorderThickness = outlineThickness;
            foreach (var popup in fixedLabelPopups)
                if (popup.Child is Border container)
                {
                    container.BorderBrush = outlineBrush;
                    container.BorderThickness = outlineThickness;
                }
            foreach (var visual in hoverVisuals)
                if (visual.NameTip?.Content is Border tipContainer)
                {
                    tipContainer.BorderBrush = outlineBrush;
                    tipContainer.BorderThickness = outlineThickness;
                }

            QueueSave();
        }

        var behavior = Tab(tabs, "Comportamento");
        Section(behavior, "Ocultação automática", "O dock permanece visível enquanto menus, configurações ou arraste estiverem ativos.");
        var autoHide = Check("Ocultar o dock quando não estiver em uso", settings.AutoHide); behavior.Children.Add(autoHide);
        behavior.Children.Add(new TextBlock { Text = Translate("A ocultação automática só funciona quando o Dock está encostado a uma das bordas da tela."), Tag = "A ocultação automática só funciona quando o Dock está encostado a uma das bordas da tela.", TextWrapping = TextWrapping.Wrap, Foreground = new SolidColorBrush(Color.FromRgb(150, 165, 178)), FontSize = 11, Margin = new Thickness(24, -4, 0, 8) });
        autoHideSettingsControl = autoHide;
        var hideTransition = Slider(behavior, "Duração ao ocultar o dock", 0, 2000, settings.HideTransitionMilliseconds, " ms", 10);
        var showTransition = Slider(behavior, "Duração ao mostrar o dock", 0, 2000, settings.ShowTransitionMilliseconds, " ms", 10);
        var hideDelay = Slider(behavior, "Atraso antes de ocultar", 0, 2000, settings.HideDelayMilliseconds, " ms", 10);
        var showDelay = Slider(behavior, "Atraso antes de mostrar", 0, 2000, settings.ShowDelayMilliseconds, " ms", 10);
        behavior.Children.Add(new TextBlock { Text = Translate("0 ms = instantâneo"), Tag = "0 ms = instantâneo", Foreground = new SolidColorBrush(Color.FromRgb(150, 165, 178)), FontSize = 11, Margin = new Thickness(0, -4, 0, 10) });
        var launch = Combo(behavior, "Efeito ao lançar ícone", new[] { "Nenhum", "Efeitos UberIcon", "Salto" }, settings.LaunchEffect);
        var popup = Slider(behavior, "Atraso das dicas", 0, 2000, settings.PopupDelayMilliseconds, " ms", 10);
        var showToolTips = Check("Mostrar dicas ao passar o mouse", settings.ShowToolTips); behavior.Children.Add(showToolTips);
        var bringFront = Check("Trazer para frente ao posicionar o mouse", settings.BringToFrontOnHover); behavior.Children.Add(bringFront);
        var hideAfterLaunch = Check("Ocultar após iniciar um item", settings.HideAfterLaunch); behavior.Children.Add(hideAfterLaunch);
        var disableAnimations = Check("Desativar animações do dock", settings.DisableMinimizeAnimations); behavior.Children.Add(disableAnimations);
        hideTransition.IsEnabled = showTransition.IsEnabled = !settings.DisableMinimizeAnimations;
        disableAnimations.Checked += (_, _) => hideTransition.IsEnabled = showTransition.IsEnabled = false;
        disableAnimations.Unchecked += (_, _) => hideTransition.IsEnabled = showTransition.IsEnabled = true;

        var about = Tab(tabs, "Sobre"); about.Children.Add(new TextBlock { Text = "NOCTURNE DOCK", FontSize = 24, Foreground = accent, Margin = new Thickness(0, 8, 0, 8) });
        about.Children.Add(new TextBlock { Text = Translate("Versão 1.1.0 · Dock portátil para Windows · Atalhos, separadores, temas e vários docks independentes. · As opções são aplicadas na hora."), Tag = "Versão 1.1.0 · Dock portátil para Windows · Atalhos, separadores, temas e vários docks independentes. · As opções são aplicadas na hora.", TextWrapping = TextWrapping.Wrap, Foreground = new SolidColorBrush(Color.FromRgb(183, 195, 202)), LineHeight = 24 });
        Section(about, "Dicas rápidas");
        void Tip(string key) => about.Children.Add(new TextBlock
        {
            Text = "• " + Translate(key), Tag = key, Uid = "TIP",
            TextWrapping = TextWrapping.Wrap, Foreground = new SolidColorBrush(Color.FromRgb(183, 195, 202)),
            FontSize = 12, LineHeight = 20, Margin = new Thickness(0, 2, 0, 5)
        });
        Tip("Segure Ctrl + Shift e arraste qualquer parte do dock para movê-lo; solte perto de uma borda para encaixá-lo e mudar sua orientação.");
        Tip("Com o mouse sobre o dock, segure Ctrl e role para cima para aumentar os ícones e a barra, ou para baixo para diminuí-los.");
        Tip("Clique em + para adicionar um arquivo ou aplicativo ao dock.");
        Tip("Arraste arquivos e pastas do Explorador para o dock para fixá-los.");
        Tip("Arraste os ícones dentro do dock para reordená-los. Arraste um ícone para fora para removê-lo.");
        Tip("Segure Ctrl enquanto arrasta um ícone para fora do dock para criar um atalho na área de trabalho; o item original permanece no dock.");
        Tip("Separadores são removidos ao arrastá-los para fora do dock, com ou sem Ctrl.");
        Tip("Clique com o botão direito em um ícone para alterar o destino, trocar a imagem ou removê-lo. No separador, escolha o estilo.");
        Tip("No menu do dock, crie um dock novo com as predefinições ou duplique o atual com suas configurações e itens.");
        Tip("Use as abas Ícones, Posição, Estilo e Comportamento para ajustar aparência, local e animações.");
        Tip("Na aba Backups, escolha o horário, o escopo e a retenção das cópias automáticas; ao passar de 10, a mais antiga é removida.");
        AddAboutLinks(about);

        var backupTab = tabs.Items.OfType<TabItem>().Single(item => Equals(item.Tag, "Backups"));
        tabs.Items.Remove(backupTab);
        tabs.Items.Insert(tabs.Items.Count - 1, backupTab);
        var styleTab = tabs.Items.OfType<TabItem>().Single(item => Equals(item.Tag, "Estilo"));
        tabs.Items.Remove(styleTab);
        tabs.Items.Insert(1, styleTab);

        var refreshingTranslations = false;
        var translatedCombos = new[] { language, layer, quality, effect, monitor, edge, theme, dockShape, launch }.Concat(new[] { backupFrequency, backupScope }.OfType<ComboBox>()).ToArray();
        void RelocalizeSettingsDialog(IReadOnlyDictionary<ComboBox, string> selectedValues)
        {
            refreshingTranslations = true;
            try
            {
                dialog.Title = $"{Translate("Configurações do")} {DockDisplayName}";
                windowTitle.Text = dialog.Title;
                minimizeWindow.ToolTip = Translate("Minimizar");
                maximizeWindow.ToolTip = Translate(dialog.WindowState == WindowState.Maximized ? "Restaurar" : "Maximizar");
                closeWindow.ToolTip = Translate("Fechar");
                void UpdateElement(DependencyObject element)
                {
                    switch (element)
                    {
                        case TextBlock text when text.Tag is string key && key != "NOCTURNE_PROFILE_VERSION":
                            text.Text = text.Uid == "UPPER" ? Translate(key).ToUpperInvariant() : text.Uid == "TIP" ? "• " + Translate(key) : Translate(key);
                            break;
                        case TextBlock text when text.Tag is SliderLabelMetadata sliderLabel:
                            var sliderValueText = sliderLabel.Formatter?.Invoke(sliderLabel.Slider.Value) ?? $"{sliderLabel.Slider.Value:0.#}{sliderLabel.Unit}";
                            text.Text = $"{Translate(sliderLabel.Caption)} · {sliderValueText}";
                            break;
                        case CheckBox check when check.Tag is string key:
                            check.Content = Translate(key);
                            if (key == "Indicadores de aplicativos em execução") check.ToolTip = Translate("Mostra o estado do aplicativo: aberto, minimizado ou em segundo plano.");
                            break;
                        case RadioButton radio when radio.Tag is string key:
                            radio.Content = Translate(key);
                            break;
                        case Button button when button.Tag is string key:
                            button.Content = Translate(key);
                            break;
                        case TabItem tab when tab.Tag is string key:
                            tab.Header = Translate(key);
                            break;
                        case ComboBox combo when combo.Tag is string[] choices:
                            var selected = selectedValues.TryGetValue(combo, out var canonical) ? canonical : choices[0];
                            var isLanguagePicker = combo.Uid == "Idioma";
                            var translatedChoices = isLanguagePicker ? choices : choices.Select(Translate).ToArray();
                            combo.ItemsSource = translatedChoices;
                            combo.SelectedItem = isLanguagePicker ? selected : Translate(selected);
                            combo.Width = MeasureComboWidth(translatedChoices);
                            break;
                    }

                }
                foreach (var element in FindSettingsChildren<DependencyObject>(dialog.Content as DependencyObject ?? dialog))
                    UpdateElement(element);
            }
            finally { refreshingTranslations = false; }
        }
        void ApplyPositionSlidersLive(bool offsetChanged)
        {
            if (!dialog.IsLoaded || syncingPositionSettings) return;

            if (settings.Edge == "Livre")
            {
                if (offsetChanged) positionOffsetEdited = true;
                else positionSpacingEdited = true;
                ApplyLive(true);
                return;
            }

            settings.Offset = (int)offset.Value;
            settings.VerticalCompensation = (int)compensation.Value - 5;
            positionOffsetEdited = false;
            positionSpacingEdited = false;

            // These controls only move the dock along or away from its current
            // edge. Recompute its position and the external caption popups
            // directly; rebuilding the dock items here caused flicker and
            // delayed captions until the slider settled.
            ApplyDockPosition(GetWorkArea(), IsDockVerticallyArranged, Math.Clamp(settings.DockThickness, 0, 5));
            RefreshOpenCaptionPlacements();
            QueueSave();
        }

        void ApplyLive(bool deferItemRender = false)
        {
            var clockVisibilityChanged = settings.ShowClock != (showClock.IsChecked == true);
            settings.SaveConfiguration = save.IsChecked == true; settings.StartWithWindows = startup.IsChecked == true;
            settings.RunningIndicators = indicators.IsChecked == true;
            if (isPrimary)
            {
                settings.ExitOnClose = exitOnClose.IsChecked == true;
                settings.ShowTrayIcon = showTrayIcon.IsChecked == true;
                settings.StartHidden = startHidden.IsChecked == true && !settings.ExitOnClose;
                startHidden.IsEnabled = !settings.ExitOnClose;
            }
            if (isPrimary && backupFrequency is not null && backupScope is not null && retention is not null)
            {
                var nextFrequency = ComboValue(backupFrequency);
                var nextScope = ComboValue(backupScope);
                if (settings.AutomaticBackupFrequency != nextFrequency || settings.AutomaticBackupScope != nextScope)
                    settings.LastAutomaticBackupPeriod = "";
                settings.AutomaticBackupsEnabled = automaticBackups.IsChecked == true;
                settings.AutomaticBackupFrequency = nextFrequency;
                settings.AutomaticBackupScope = nextScope;
                settings.BackupRetentionCount = (int)retention.Value;
            }
            settings.ShowShortcutNamePopups = shortcutNamePopups.IsChecked == true;
            settings.ShowSettingsButton = showSettingsButton.IsChecked == true;
            settings.ShowClock = showClock.IsChecked == true;
            var clockVisualIndex = clockVisibilityChanged
                ? hoverVisuals.FindIndex(visual => visual.IsClock)
                : -1;
            if (clockVisualIndex >= 0)
            {
                var clockVisual = hoverVisuals[clockVisualIndex];
                clockVisual.Slot.Visibility = settings.ShowClock ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
                if (clockVisual.Scale is not null) clockVisual.Scale.ScaleX = clockVisual.Scale.ScaleY = 1;
                if (hoverTargetScales.Count == hoverVisuals.Count) hoverTargetScales[clockVisualIndex] = 1;
                if (!settings.ShowClock && clockVisual.NameTip is { IsOpen: true } clockTip)
                {
                    clockTip.IsOpen = false;
                    if (clockTip.Content is UIElement clockTipContent)
                    {
                        clockTipContent.BeginAnimation(UIElement.OpacityProperty, null);
                        clockTipContent.Opacity = 0;
                    }
                }
            }
            settings.ShowRecycleBin = showRecycleBin.IsChecked == true;
            settings.ShowAddButton = showAddButton.IsChecked == true;
            NormalizeSystemDockletEntries();
            settings.ClockShowSeconds = clockSeconds.IsChecked == true; settings.Locked = locked.IsChecked == true;
            settings.Layer = ComboValue(layer); settings.AlwaysOnTop = settings.Layer == "Sempre acima";
            settings.Quality = ComboValue(quality); settings.IconSize = (int)size.Value; settings.ItemSpacing = (int)spacing.Value; settings.IconOpacity = iconOpacity.Value / 100; settings.HoverIconAura = hoverAura.IsChecked == true;
            settings.OpaqueMagnification = opaque.IsChecked == true; settings.HoverEffect = ComboValue(effect);
            settings.Magnification = MagnificationFromSlider(magnification.Value); settings.MagnificationScale = (int)scale.Value; settings.MagnificationTime = (int)magnificationTime.Value; settings.MagnificationSpeed = (int)magnificationSpeed.Value;
            settings.Magnify = settings.HoverEffect != "Nenhum";
            var positionControlsEdited = positionEdgeEdited || positionMonitorEdited || positionOffsetEdited || positionSpacingEdited;
            var resolvedFreeDockEdge = false;
            if (positionEdgeEdited)
            {
                settings.Edge = ComboValue(edge);
                settings.FreeDockEdge = settings.Edge;
            }
            else if (positionControlsEdited && settings.Edge == "Livre")
            {
                // A free dock's edge combo displays Inferior as a UI fallback.
                // Offset or spacing changes must keep its real orientation
                // (FreeDockEdge) instead of silently snapping a vertical dock
                // to the bottom of the screen.
                settings.Edge = IsDockEdge(settings.FreeDockEdge)
                    ? settings.FreeDockEdge
                    : ComboValue(edge);
                settings.FreeDockEdge = settings.Edge;
                settings.Left = settings.Top = -1;
                resolvedFreeDockEdge = true;
            }
            if (positionMonitorEdited) settings.MonitorDeviceName = screens[Math.Clamp(monitor.SelectedIndex, 0, screens.Length - 1)].DeviceName;
            if (positionOffsetEdited) settings.Offset = (int)offset.Value;
            if (positionSpacingEdited) settings.VerticalCompensation = (int)compensation.Value - 5;
            // These flags represent edits waiting to be applied. Clear them
            // now so later, unrelated settings changes cannot reapply a stale
            // edge/monitor/offset and unexpectedly move the dock elsewhere.
            ResetPositionSettingsEditFlags();
            if (resolvedFreeDockEdge) SyncPositionSettingsControls();
            var selectedTheme = ComboValue(theme);
            var previousThemeAccent = GetPalette().Accent;
            var themeChanged = !string.Equals(settings.Theme, selectedTheme, StringComparison.Ordinal);
            settings.Theme = selectedTheme;
            if (themeChanged)
            {
                // A theme change re-links caption text to the new theme color,
                // outline, and shadow colors even if they were set manually
                // under the previous theme. Later manual edits set the flags again.
                settings.LabelColorCustom = false;
                settings.LabelShadowColorCustom = false;
                settings.LabelBorderColorCustom = false;
                var themeCaptionColor = GetPalette().Accent.ToString();
                settings.LabelColor = themeCaptionColor;
                settings.LabelShadowColor = themeCaptionColor;
                settings.LabelBorderColor = themeCaptionColor;
            }
            settings.DockShape = ComboValue(dockShape); settings.Opacity = dockOpacity.Value / 100;
            settings.DockThickness = DockThicknessFromSliderValue(dockThickness.Value);
            settings.SoftBorder = softBorder.IsChecked == true; settings.BorderOpacity = (int)borderOpacity.Value;
            settings.ShowLabels = fixedLabels.IsChecked == true;
            settings.LabelShadow = shadow.IsChecked == true;
            settings.LabelBorder = underline.IsChecked == true;
            settings.LabelOutline = outline.IsChecked == true;
            settings.LabelBackground = labelBackground.IsChecked == true;
            settings.LabelOpacity = (int)labelOpacity.Value;
            settings.LabelBackgroundOpacity = (int)labelBackgroundOpacity.Value;
            settings.LabelBorderOpacity = (int)labelBorderOpacity.Value;
            settings.LabelUnderlineOpacity = (int)labelUnderlineOpacity.Value;
            settings.LabelShadowOpacity = (int)labelShadowOpacity.Value;
            RefreshLabelPreview();
            settings.AutoHide = autoHide.IsChecked == true; settings.HideDelayMilliseconds = (int)hideDelay.Value;
            settings.ShowDelayMilliseconds = (int)showDelay.Value;
            settings.HideTransitionMilliseconds = (int)hideTransition.Value; settings.ShowTransitionMilliseconds = (int)showTransition.Value; settings.LaunchEffect = ComboValue(launch);
            settings.PopupDelayMilliseconds = (int)popup.Value; settings.ShowToolTips = showToolTips.IsChecked == true; settings.BringToFrontOnHover = bringFront.IsChecked == true;
            settings.HideAfterLaunch = hideAfterLaunch.IsChecked == true; settings.DisableMinimizeAnimations = disableAnimations.IsChecked == true;
            if (settings.DisableMinimizeAnimations)
            {
                hoverAnimationTimer.Stop();
                hoverTargetScales.Clear();
                hoverTargetScales.AddRange(hoverVisuals.Select(_ => 1d));
                hoverTargetOffsets.Clear();
                hoverTargetOffsets.AddRange(hoverVisuals.Select(_ => 0d));
                hoverTargetOpacities.Clear();
                hoverTargetOpacities.AddRange(hoverVisuals.Select(visual => visual.IconVisual is null ? settings.IconOpacity : Math.Clamp(settings.IconOpacity, 0, 1)));
                hoverTargetGlowOpacities.Clear();
                hoverTargetGlowOpacities.AddRange(hoverVisuals.Select(_ => 0d));
                for (var index = 0; index < hoverVisuals.Count; index++)
                {
                    var visual = hoverVisuals[index];
                    if (visual.Scale is not null) { visual.Scale.ScaleX = 1; visual.Scale.ScaleY = 1; }
                    if (visual.LabelFollow is not null) visual.LabelFollow.Y = 0;
                    if (visual.NameTip is not null) visual.NameTip.VerticalOffset = 4;
                    ApplyHoverOffset(index, 0);
                    ApplyHoverOpacity(index, settings.IconOpacity);
                    ApplyHoverGlow(index, 0);
                }
                if (visibilityTransitionActive)
                {
                    visibilityTransitionTimer.Stop(); visibilityTransitionClock.Stop();
                    Left = visibilityTransitionToLeft; Top = visibilityTransitionToTop;
                    visibilityTransitionActive = false;
                }
                if (!isHidden) OpenFixedDockLabels();
            }
            var previousLanguage = settings.Language;
            settings.Language = language.SelectedItem?.ToString() ?? SupportedLanguages[0];
            if (settings.Language != previousLanguage)
            foreach (var otherDock in Application.Current.Windows.OfType<MainWindow>().Where(dock => !ReferenceEquals(dock, this)))
            {
                otherDock.settings.Language = settings.Language;
                otherDock.ApplyAppearance();
                otherDock.SetupTrayIcon();
                otherDock.QueueSave();
            }
            ApplyStartupSetting(); SetupTrayIcon();
            UpdateAutoHideMode();
            ApplyAppearance();
            // Keep settings above other applications when applying dock options.
            dialog.Topmost = true;
            var dialogHandle = new WindowInteropHelper(dialog).Handle;
            if (dialogHandle != IntPtr.Zero)
                SetWindowPos(dialogHandle, new IntPtr(-1), 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0010);
            if (themeChanged)
            {
                // Keep the same icon slots and popup HWNDs alive. Rebuilding
                // the item tree closes every caption and visibly flashes it.
                RefreshDockThemeVisuals(previousThemeAccent);
            }
            else if (deferItemRender) { settingsRenderTimer.Stop(); settingsRenderTimer.Start(); }
            else if (clockVisibilityChanged && clockVisualIndex >= 0)
            {
                settingsRenderTimer.Stop();
                DockItems.UpdateLayout();
                UpdateLayout();
                RefreshOpenCaptionPlacements();
                SynchronizeOpenCaptionZOrder();
            }
            else { settingsRenderTimer.Stop(); RenderItems(); }
            QueueSave();
        }
        fontPickerButton.Click += (_, _) =>
        {
            ShowLabelFontPicker(dialog, picked =>
            {
                settings.LabelFont = picked.Family;
                settings.LabelFontStyle = picked.Style;
                settings.LabelFontSize = picked.Size;
                settings.LabelColor = picked.Color;
                settings.LabelColorCustom = ParseLabelColor(picked.Color, GetPalette().Accent) != GetPalette().Accent;
                RefreshLabelPreview();
                RefreshExistingDockLabels();
                QueueSave();
            });
        };
        shadowColorButton.Click += (_, _) =>
        {
            ShowLabelColorPicker(dialog, "Escolher cor da sombra", GetLabelShadowColor().ToString(), "LabelShadowColorEditor", color =>
            {
                settings.LabelShadowColor = color;
                settings.LabelShadowColorCustom = ParseLabelColor(color, GetPalette().Accent) != GetPalette().Accent;
                RefreshLabelPreview();
                RefreshExistingDockLabels();
                QueueSave();
            });
        };
        borderColorButton.Click += (_, _) =>
        {
            ShowLabelColorPicker(dialog, "Escolher cor do contorno", GetLabelOutlineColor().ToString(), "LabelBorderColorEditor", color =>
            {
                settings.LabelBorderColor = color;
                settings.LabelBorderColorCustom = ParseLabelColor(color, GetPalette().Accent) != GetPalette().Accent;
                RefreshLabelPreview();
                RefreshExistingDockLabels();
                QueueSave();
            });
        };
        void ApplyIconOpacityLive()
        {
            settings.IconOpacity = iconOpacity.Value / 100;
            if (hoverTargetOpacities.Count != hoverVisuals.Count)
            {
                hoverTargetOpacities.Clear();
                hoverTargetOpacities.AddRange(hoverVisuals.Select(_ => settings.IconOpacity));
            }
            var emphasizeFocus = settings.OpaqueMagnification && settings.HoverEffect != "Nenhum";
            for (var index = 0; index < hoverVisuals.Count; index++)
            {
                var opacity = settings.IconOpacity;
                if (emphasizeFocus && index != hoverFocusedIndex) opacity *= .88;
                hoverTargetOpacities[index] = opacity;
                ApplyHoverOpacity(index, opacity);
            }
            QueueSave();
        }
        void ApplyLabelStyleLive()
        {
            if (!dialog.IsLoaded || refreshingTranslations) return;
            settings.LabelShadow = shadow.IsChecked == true;
            settings.LabelBorder = underline.IsChecked == true;
            settings.LabelOutline = outline.IsChecked == true;
            settings.LabelBackground = labelBackground.IsChecked == true;
            RefreshLabelPreview();
            RefreshExistingDockLabels();
            RefreshOpenCaptionPlacements();
            QueueSave();
        }
        foreach (var labelOption in new[] { shadow, underline, outline, labelBackground })
        {
            labelOption.Checked += (_, _) => ApplyLabelStyleLive();
            labelOption.Unchecked += (_, _) => ApplyLabelStyleLive();
        }
        var checkboxes = new List<CheckBox> { save, startup, indicators, fixedLabels, shortcutNamePopups, showSettingsButton, showClock, showAddButton, clockSeconds, showRecycleBin, locked, opaque, hoverAura, autoHide, showToolTips, bringFront, hideAfterLaunch, disableAnimations };
        if (isPrimary) { checkboxes.Add(showTrayIcon); checkboxes.Add(startHidden); checkboxes.Add(automaticBackups); }
        checkboxes.Add(softBorder);
        fixedLabels.Checked += (_, _) =>
        {
            if (dialog.IsLoaded && !refreshingTranslations) shortcutNamePopups.IsChecked = false;
        };
        shortcutNamePopups.Checked += (_, _) =>
        {
            if (dialog.IsLoaded && !refreshingTranslations) fixedLabels.IsChecked = false;
        };
        foreach (var box in checkboxes)
        {
            box.Checked += (_, _) => { if (!syncingDockItemSettingsControls && !(ReferenceEquals(box, showClock) && syncingClockSetting)) ApplyLive(); };
            box.Unchecked += (_, _) => { if (!syncingDockItemSettingsControls && !(ReferenceEquals(box, showClock) && syncingClockSetting)) ApplyLive(); };
        }
        if (isPrimary)
        {
            startHidden.IsEnabled = !settings.ExitOnClose;
            exitOnClose.Checked += (_, _) => ApplyLive();
            closeSettingsOnly.Checked += (_, _) => ApplyLive();
        }
        monitor.SelectionChanged += (_, _) => { if (!refreshingTranslations && !syncingPositionSettings) positionMonitorEdited = true; };
        edge.SelectionChanged += (_, _) => { if (!refreshingTranslations && !syncingPositionSettings) positionEdgeEdited = true; };
        offset.ValueChanged += (_, _) => { if (!syncingPositionSettings) ApplyPositionSlidersLive(offsetChanged: true); };
        compensation.ValueChanged += (_, _) => { if (!syncingPositionSettings) ApplyPositionSlidersLive(offsetChanged: false); };
        foreach (var combo in new[] { layer, quality, effect, monitor, edge, theme, dockShape, launch }.Concat(new[] { backupFrequency, backupScope }.OfType<ComboBox>())) combo.SelectionChanged += (_, _) =>
        {
            if (!dialog.IsLoaded || refreshingTranslations || syncingPositionSettings) return;
            ApplyLive();
            if (ReferenceEquals(combo, theme))
            {
                var next = GetPalette().Accent;
                var oldAccent = accent;
                accent = settingsAccentBrush = new SolidColorBrush(next);
                settingsAccentHighlightBrush = new SolidColorBrush(Color.FromArgb(30, next.R, next.G, next.B));
                settingsAccentSelectedBrush = new SolidColorBrush(Color.FromArgb(58, next.R, next.G, next.B));
                dialog.Resources["SettingsAccent"] = accent;
                dialog.Resources["SettingsAccentHighlight"] = settingsAccentHighlightBrush;
                dialog.Resources["SettingsAccentSelected"] = settingsAccentSelectedBrush;
                dialog.Resources["SettingsTabHoverGlow"] = new DropShadowEffect
                {
                    Color = next,
                    BlurRadius = 9,
                    ShadowDepth = 0,
                    Opacity = .18,
                    RenderingBias = RenderingBias.Quality
                };
                dialog.Resources[SystemColors.ControlLightBrushKey] = accent;
                dialog.Resources[SystemColors.HighlightBrushKey] = new SolidColorBrush(Color.FromArgb(75, next.R, next.G, next.B));
                dialog.Resources[typeof(ScrollBar)] = CreateModernScrollBarStyle(next);
                foreach (var element in FindSettingsChildren<DependencyObject>(dialog))
                {
                    if (element is TextBlock textBlock && ReferenceEquals(textBlock.Foreground, oldAccent)) textBlock.Foreground = accent;
                    if (element is Control control && ReferenceEquals(control.Foreground, oldAccent)) control.Foreground = accent;
                    if (element is ScrollViewer scroller)
                        scroller.Resources[typeof(ScrollBar)] = CreateModernScrollBarStyle(next);
                    if (element is ComboBox comboBox)
                    {
                        comboBox.Resources["SettingsAccent"] = accent;
                        comboBox.Resources["SettingsAccentHighlight"] = settingsAccentHighlightBrush;
                        comboBox.Resources["SettingsAccentSelected"] = settingsAccentSelectedBrush;
                        comboBox.Resources[SystemColors.HighlightBrushKey] = new SolidColorBrush(Color.FromArgb(75, next.R, next.G, next.B));
                        comboBox.Resources[typeof(ScrollBar)] = CreateModernScrollBarStyle(next);
                    }
                    if (element is Slider sliderControl)
                    {
                        var rail = Color.FromRgb(49, 59, 68);
                        sliderControl.Foreground = accent;
                        sliderControl.Resources[SystemColors.ControlLightBrushKey] = accent;
                        sliderControl.Resources[SystemColors.HighlightBrushKey] = accent;
                        var refreshedStyle = new Style(typeof(Slider));
                        refreshedStyle.Setters.Add(new Setter(Control.TemplateProperty, CreateSliderTemplate(next, rail)));
                        sliderControl.Style = refreshedStyle;
                    }
                }
                RefreshOpenLabelPickerThemes(next);
            }
        };
        language.SelectionChanged += (_, _) =>
        {
            if (!dialog.IsLoaded || refreshingTranslations) return;
            var previousLanguage = settings.Language;
            var selectedValues = translatedCombos.ToDictionary(combo => combo, ComboValue);
            ApplyLive();
            if (settings.Language != previousLanguage)
            {
                RelocalizeSettingsDialog(selectedValues);
                SaveSettings();
            }
        };
        iconOpacity.ValueChanged += (_, _) => { if (dialog.IsLoaded) ApplyIconOpacityLive(); };
        labelOpacity.ValueChanged += (_, _) => { if (dialog.IsLoaded) ApplyLabelOverallOpacityLive(); };
        labelBorderOpacity.ValueChanged += (_, _) => { if (dialog.IsLoaded) ApplyLabelBorderOpacityLive(); };
        labelUnderlineOpacity.ValueChanged += (_, _) => { if (dialog.IsLoaded) ApplyLabelOpacityLive(); };
        labelShadowOpacity.ValueChanged += (_, _) => { if (dialog.IsLoaded) ApplyLabelOpacityLive(); };
        labelBackgroundOpacity.ValueChanged += (_, _) => { if (dialog.IsLoaded) ApplyLabelBackgroundOpacityLive(); };
        foreach (var slider in new[] { size, spacing, magnification, scale, magnificationTime, magnificationSpeed, dockOpacity, dockThickness, borderOpacity, hideDelay, showDelay, hideTransition, showTransition, popup }.Concat(retention is null ? Array.Empty<Slider>() : new[] { retention })) slider.ValueChanged += (_, _) => { if (dialog.IsLoaded && !syncingWheelSize && !syncingPositionSettings) ApplyLive(true); };
        dialog.Show();
    }

    private static IEnumerable<T> FindSettingsChildren<T>(DependencyObject root) where T : DependencyObject
    {
        var pending = new Stack<DependencyObject>();
        var visited = new HashSet<DependencyObject>();
        pending.Push(root);
        while (pending.Count > 0)
        {
            var current = pending.Pop();
            if (!visited.Add(current)) continue;
            if (current is T match) yield return match;
            foreach (var child in LogicalTreeHelper.GetChildren(current).OfType<DependencyObject>()) pending.Push(child);
            if (current is Visual or Visual3D)
                for (var i = 0; i < VisualTreeHelper.GetChildrenCount(current); i++) pending.Push(VisualTreeHelper.GetChild(current, i));
        }
    }

    private CheckBox Check(string caption, bool value) => new() { Content = Translate(caption), Tag = caption, IsChecked = value, Foreground = new SolidColorBrush(Color.FromRgb(210, 220, 225)), Margin = new Thickness(0, 6, 0, 6) };
    private ComboBox Combo(Panel panel, string caption, string[] choices, string selected, bool translateChoices = true)
    {
        var dark = new SolidColorBrush(Color.FromRgb(18, 23, 30));
        var field = new SolidColorBrush(Color.FromRgb(25, 32, 40));
        var foreground = new SolidColorBrush(Color.FromRgb(220, 229, 232));
        var outline = new SolidColorBrush(Color.FromRgb(54, 67, 75));
        var accent = settingsAccentBrush ?? new SolidColorBrush(GetPalette().Accent);
        Label(panel, caption); var displayChoices = translateChoices ? choices.Select(Translate).ToArray() : choices;
        var displaySelected = translateChoices ? Translate(selected) : selected;
        var combo = new ComboBox { ItemsSource = displayChoices, SelectedItem = displayChoices.Contains(displaySelected) ? displaySelected : displayChoices[0], Tag = choices, Uid = caption, Margin = new Thickness(0, 6, 0, 13), MinHeight = 36, Width = MeasureComboWidth(displayChoices), HorizontalAlignment = HorizontalAlignment.Left, MaxDropDownHeight = 320, Background = field, Foreground = foreground, BorderBrush = outline, BorderThickness = new Thickness(1), Padding = new Thickness(10, 0, 10, 0), FontSize = 12 };
        combo.Resources["SettingsAccent"] = accent;
        combo.Resources["SettingsAccentHighlight"] = settingsAccentHighlightBrush ?? accent;
        combo.Resources["SettingsAccentSelected"] = settingsAccentSelectedBrush ?? accent;
        combo.Resources[typeof(ScrollBar)] = CreateModernScrollBarStyle(GetPalette().Accent);
        combo.Resources[SystemColors.WindowBrushKey] = combo.Background;
        combo.Resources[SystemColors.WindowTextBrushKey] = combo.Foreground;
        combo.Resources[SystemColors.HighlightBrushKey] = settingsAccentHighlightBrush ?? new SolidColorBrush(Color.FromArgb(75, GetPalette().Accent.R, GetPalette().Accent.G, GetPalette().Accent.B));
        combo.Resources[SystemColors.HighlightTextBrushKey] = combo.Foreground;
        var itemStyle = new Style(typeof(ComboBoxItem));
        itemStyle.Setters.Add(new Setter(Control.BackgroundProperty, Brushes.Transparent)); itemStyle.Setters.Add(new Setter(Control.ForegroundProperty, foreground)); itemStyle.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(10, 7, 10, 7))); itemStyle.Setters.Add(new Setter(Control.TemplateProperty, CreateComboItemTemplate(field, outline, foreground, settingsAccentHighlightBrush ?? accent, settingsAccentSelectedBrush ?? accent)));
        combo.ItemContainerStyle = itemStyle;
        var comboTemplate = new ControlTemplate(typeof(ComboBox));
        var grid = new FrameworkElementFactory(typeof(Grid));
        var frame = new FrameworkElementFactory(typeof(Border)); frame.Name = "ComboFrame"; frame.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty)); frame.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty)); frame.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty)); frame.SetValue(Border.CornerRadiusProperty, new CornerRadius(9)); grid.AppendChild(frame);
        var selectedContent = new FrameworkElementFactory(typeof(ContentPresenter)); selectedContent.SetValue(ContentPresenter.ContentSourceProperty, "SelectionBoxItem"); selectedContent.SetValue(FrameworkElement.MarginProperty, new Thickness(10, 0, 32, 0)); selectedContent.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center); selectedContent.SetValue(UIElement.IsHitTestVisibleProperty, false); grid.AppendChild(selectedContent);
        var arrow = new FrameworkElementFactory(typeof(TextBlock)); arrow.SetValue(TextBlock.TextProperty, "⌄"); arrow.SetValue(TextBlock.ForegroundProperty, new DynamicResourceExtension("SettingsAccent")); arrow.SetValue(TextBlock.FontSizeProperty, 16d); arrow.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Right); arrow.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center); arrow.SetValue(FrameworkElement.MarginProperty, new Thickness(0, 0, 12, 2)); arrow.SetValue(UIElement.IsHitTestVisibleProperty, false); grid.AppendChild(arrow);
        var toggleTemplate = new ControlTemplate(typeof(ToggleButton)); var toggleBorder = new FrameworkElementFactory(typeof(Border)); toggleBorder.SetValue(Border.BackgroundProperty, Brushes.Transparent); toggleTemplate.VisualTree = toggleBorder;
        var toggle = new FrameworkElementFactory(typeof(ToggleButton)); toggle.SetValue(Control.BackgroundProperty, Brushes.Transparent); toggle.SetValue(Control.BorderThicknessProperty, new Thickness(0)); toggle.SetValue(Control.FocusableProperty, false); toggle.SetValue(FrameworkElement.CursorProperty, Cursors.Hand); toggle.SetValue(Control.TemplateProperty, toggleTemplate); toggle.SetBinding(ToggleButton.IsCheckedProperty, new Binding("IsDropDownOpen") { RelativeSource = new RelativeSource(RelativeSourceMode.TemplatedParent), Mode = BindingMode.TwoWay }); grid.AppendChild(toggle);
        var popup = new FrameworkElementFactory(typeof(Popup)); popup.Name = "PART_Popup"; popup.SetValue(Popup.PlacementProperty, PlacementMode.Bottom); popup.SetValue(Popup.AllowsTransparencyProperty, true); popup.SetValue(Popup.FocusableProperty, false); popup.SetValue(Popup.StaysOpenProperty, true); popup.SetBinding(Popup.IsOpenProperty, new Binding("IsDropDownOpen") { RelativeSource = new RelativeSource(RelativeSourceMode.TemplatedParent), Mode = BindingMode.TwoWay }); popup.SetBinding(Popup.PlacementTargetProperty, new Binding(".") { RelativeSource = new RelativeSource(RelativeSourceMode.TemplatedParent) });
        var popupFrame = new FrameworkElementFactory(typeof(Border)); popupFrame.SetValue(Border.BackgroundProperty, dark); popupFrame.SetValue(Border.BorderBrushProperty, outline); popupFrame.SetValue(Border.BorderThicknessProperty, new Thickness(1)); popupFrame.SetValue(Border.CornerRadiusProperty, new CornerRadius(9)); popupFrame.SetValue(Border.PaddingProperty, new Thickness(4)); popupFrame.SetValue(UIElement.ClipToBoundsProperty, true); popupFrame.SetValue(Panel.BackgroundProperty, dark);
        var scroll = new FrameworkElementFactory(typeof(ScrollViewer)); scroll.SetValue(ScrollViewer.MaxHeightProperty, 260d); scroll.SetValue(ScrollViewer.VerticalScrollBarVisibilityProperty, ScrollBarVisibility.Auto); scroll.SetValue(ScrollViewer.HorizontalScrollBarVisibilityProperty, ScrollBarVisibility.Disabled); scroll.SetValue(ScrollViewer.CanContentScrollProperty, true);
        var items = new FrameworkElementFactory(typeof(ItemsPresenter)); items.SetValue(ItemsPresenter.SnapsToDevicePixelsProperty, true); scroll.AppendChild(items); popupFrame.AppendChild(scroll); popup.AppendChild(popupFrame); grid.AppendChild(popup);
        comboTemplate.VisualTree = grid;
        var comboHover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true }; comboHover.Setters.Add(new Setter(Border.BorderBrushProperty, new DynamicResourceExtension("SettingsAccent"), "ComboFrame")); comboTemplate.Triggers.Add(comboHover);
        var comboOpen = new Trigger { Property = ComboBox.IsDropDownOpenProperty, Value = true }; comboOpen.Setters.Add(new Setter(Border.BorderBrushProperty, new DynamicResourceExtension("SettingsAccent"), "ComboFrame")); comboTemplate.Triggers.Add(comboOpen);
        var comboStyle = new Style(typeof(ComboBox)); comboStyle.Setters.Add(new Setter(Control.TemplateProperty, comboTemplate)); comboStyle.Setters.Add(new Setter(ItemsControl.ItemContainerStyleProperty, itemStyle)); combo.Style = comboStyle;
        panel.Children.Add(combo); return combo;
    }

    private static ControlTemplate CreateComboItemTemplate(Brush background, Brush outline, Brush foreground, Brush accentHighlight, Brush accentSelected)
    {
        var template = new ControlTemplate(typeof(ComboBoxItem));
        var border = new FrameworkElementFactory(typeof(Border)); border.Name = "ItemFrame"; border.SetValue(Border.BackgroundProperty, Brushes.Transparent); border.SetValue(Border.CornerRadiusProperty, new CornerRadius(6)); border.SetValue(Border.PaddingProperty, new Thickness(9, 6, 9, 6));
        var content = new FrameworkElementFactory(typeof(ContentPresenter)); content.SetValue(ContentPresenter.ContentSourceProperty, "Content"); content.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center); border.AppendChild(content); template.VisualTree = border;
        var highlighted = new Trigger { Property = ComboBoxItem.IsHighlightedProperty, Value = true }; highlighted.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("SettingsAccentHighlight"), "ItemFrame")); highlighted.Setters.Add(new Setter(Control.ForegroundProperty, foreground)); template.Triggers.Add(highlighted);
        var selected = new Trigger { Property = ComboBoxItem.IsSelectedProperty, Value = true }; selected.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("SettingsAccentSelected"), "ItemFrame")); selected.Setters.Add(new Setter(Control.ForegroundProperty, foreground)); template.Triggers.Add(selected);
        return template;
    }

    private static Color GetPaletteAccent(Brush brush) => brush is SolidColorBrush solid ? solid.Color : Color.FromRgb(91, 166, 255);
    private double MeasureComboWidth(IEnumerable<string> choices)
    {
        var maximumTextWidth = 0d;
        foreach (var choice in choices)
        {
            var measure = new TextBlock { Text = choice, FontSize = 12, FontFamily = new System.Windows.Media.FontFamily("Segoe UI") };
            measure.Measure(new Size(1200, 40));
            maximumTextWidth = Math.Max(maximumTextWidth, measure.DesiredSize.Width);
        }
        return Math.Clamp(Math.Ceiling(maximumTextWidth + 58), 132, 520);
    }

    private Slider Slider(Panel panel, string caption, double minimum, double maximum, double value, string unit, double step = 1, Func<double, string>? valueFormatter = null)
    {
        string FormatValue(double rawValue) => valueFormatter?.Invoke(rawValue) ?? $"{rawValue:0.#}{unit}";
        var label = new TextBlock { Text = $"{Translate(caption)} · {FormatValue(value)}", Foreground = new SolidColorBrush(Color.FromRgb(205, 217, 224)) }; panel.Children.Add(label);
        var accentColor = GetPalette().Accent; var accent = new SolidColorBrush(accentColor); var rail = new SolidColorBrush(Color.FromRgb(49, 59, 68));
        var slider = new Slider { Minimum = minimum, Maximum = maximum, Value = Math.Clamp(value, minimum, maximum), TickFrequency = step, IsSnapToTickEnabled = true, IsMoveToPointEnabled = true, Margin = new Thickness(0, 4, 0, 13), Foreground = accent, Background = rail, Height = 30, Cursor = Cursors.Hand };
        label.Tag = new SliderLabelMetadata(caption, slider, unit, valueFormatter); label.Uid = unit;
        slider.Resources[SystemColors.ControlBrushKey] = rail; slider.Resources[SystemColors.ControlLightBrushKey] = accent; slider.Resources[SystemColors.ControlDarkBrushKey] = rail; slider.Resources[SystemColors.HighlightBrushKey] = accent;
        var sliderStyle = new Style(typeof(Slider)); sliderStyle.Setters.Add(new Setter(Control.TemplateProperty, CreateSliderTemplate(accentColor, rail.Color))); slider.Style = sliderStyle;
        slider.ValueChanged += (_, _) => label.Text = $"{Translate(caption)} · {FormatValue(slider.Value)}";
        panel.Children.Add(slider); return slider;
    }

    private static ControlTemplate CreateSliderTemplate(Color accent, Color rail)
    {
        var accentHex = accent.ToString(); var railHex = rail.ToString();
        var xaml = $@"
<ControlTemplate xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation"" xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"" TargetType=""{{x:Type Slider}}""><Grid Height=""28"" VerticalAlignment=""Center""><Track x:Name=""PART_Track"" Minimum=""{{TemplateBinding Minimum}}"" Maximum=""{{TemplateBinding Maximum}}"" Value=""{{TemplateBinding Value}}"" Orientation=""Horizontal"" IsDirectionReversed=""{{TemplateBinding IsDirectionReversed}}""><Track.DecreaseRepeatButton><RepeatButton Command=""Slider.DecreaseLarge"" Focusable=""False"" IsTabStop=""False"" Background=""{accentHex}""><RepeatButton.Template><ControlTemplate TargetType=""{{x:Type RepeatButton}}""><Border Height=""4"" Background=""{{TemplateBinding Background}}"" CornerRadius=""2""/></ControlTemplate></RepeatButton.Template></RepeatButton></Track.DecreaseRepeatButton><Track.IncreaseRepeatButton><RepeatButton Command=""Slider.IncreaseLarge"" Focusable=""False"" IsTabStop=""False"" Background=""{railHex}""><RepeatButton.Template><ControlTemplate TargetType=""{{x:Type RepeatButton}}""><Border Height=""4"" Background=""{{TemplateBinding Background}}"" CornerRadius=""2""/></ControlTemplate></RepeatButton.Template></RepeatButton></Track.IncreaseRepeatButton><Track.Thumb><Thumb Width=""17"" Height=""17"" Cursor=""Hand""><Thumb.Template><ControlTemplate TargetType=""{{x:Type Thumb}}""><Border Background=""{accentHex}"" BorderBrush=""#FF0B1215"" BorderThickness=""2"" CornerRadius=""9""/></ControlTemplate></Thumb.Template></Thumb></Track.Thumb></Track></Grid></ControlTemplate>";
        return (ControlTemplate)XamlReader.Parse(xaml);
    }

    private StackPanel Tab(TabControl tabs, string title)
    {
        var content = new StackPanel { Margin = new Thickness(20) };
        var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Content = content, Background = new SolidColorBrush(Color.FromRgb(18, 23, 30)) };
        scroll.Resources[typeof(ScrollBar)] = CreateModernScrollBarStyle(GetPalette().Accent);
        var frame = new Border { CornerRadius = new CornerRadius(11), Background = scroll.Background, BorderBrush = new SolidColorBrush(Color.FromRgb(35, 44, 53)), BorderThickness = new Thickness(1), ClipToBounds = true, Child = scroll };
        tabs.Items.Add(new TabItem { Header = Translate(title), Tag = title, Content = frame });
        return content;
    }

    private static Style CreateModernScrollBarStyle(Color accentColor)
    {
        var style = new Style(typeof(ScrollBar));
        style.Setters.Add(new Setter(Control.BackgroundProperty, Brushes.Transparent));
        style.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(0)));
        style.Setters.Add(new Setter(FrameworkElement.WidthProperty, 6d));
        style.Setters.Add(new Setter(FrameworkElement.HeightProperty, double.NaN));
        var accent = accentColor.ToString();
        const string rail = "#FF161E28";
        var templateXaml = $@"
<ControlTemplate xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation"" xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"" TargetType=""{{x:Type ScrollBar}}"">
  <Grid Background=""Transparent"">
    <Border Background=""{rail}"" CornerRadius=""4"" Margin=""2,3""/>
    <Track x:Name=""PART_Track"" Orientation=""{{TemplateBinding Orientation}}"" Minimum=""{{TemplateBinding Minimum}}"" Maximum=""{{TemplateBinding Maximum}}"" Value=""{{TemplateBinding Value}}"" ViewportSize=""{{TemplateBinding ViewportSize}}"" IsDirectionReversed=""True""><Track.Thumb><Thumb><Thumb.Template><ControlTemplate TargetType=""{{x:Type Thumb}}""><Border x:Name=""ThumbSurface"" Background=""{accent}"" CornerRadius=""4"" Margin=""1""/><ControlTemplate.Triggers><Trigger Property=""IsMouseOver"" Value=""True""><Setter TargetName=""ThumbSurface"" Property=""Opacity"" Value=""0.82""/></Trigger></ControlTemplate.Triggers></ControlTemplate></Thumb.Template></Thumb></Track.Thumb></Track>
  </Grid>
  <ControlTemplate.Triggers><Trigger Property=""Orientation"" Value=""Horizontal""><Setter TargetName=""PART_Track"" Property=""IsDirectionReversed"" Value=""False""/></Trigger></ControlTemplate.Triggers>
</ControlTemplate>";
        var template = (ControlTemplate)XamlReader.Parse(templateXaml);
        var horizontal = new Trigger { Property = ScrollBar.OrientationProperty, Value = Orientation.Horizontal };
        horizontal.Setters.Add(new Setter(FrameworkElement.WidthProperty, double.NaN));
        horizontal.Setters.Add(new Setter(FrameworkElement.HeightProperty, 6d));
        style.Triggers.Add(horizontal);
        style.Setters.Add(new Setter(Control.TemplateProperty, template));
        return style;
    }

    private void Label(Panel panel, string value) => panel.Children.Add(new TextBlock { Text = Translate(value), Tag = value, Foreground = new SolidColorBrush(Color.FromRgb(205, 217, 224)) });
    private static void ApplyDarkWindowChrome(Window window)
    {
        try
        {
            var handle = new WindowInteropHelper(window).Handle;
            var enabled = 1; var darkCaption = 0x000C0D10; var lightText = 0x00E6E1DA; var rounded = 2;
            DwmSetWindowAttribute(handle, 20, ref enabled, sizeof(int));
            DwmSetWindowAttribute(handle, 35, ref darkCaption, sizeof(int));
            DwmSetWindowAttribute(handle, 36, ref lightText, sizeof(int));
            DwmSetWindowAttribute(handle, 33, ref rounded, sizeof(int));
        }
        catch { }
    }
    [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int valueSize);
    private void ApplyStartupSetting()
    {
        if (!isPrimary || Application.Current is not App) return;
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true);
            if (key is null) return;
            if (settings.StartWithWindows) key.SetValue("NocturneDock", $"\"{Environment.ProcessPath}\" --startup");
            else key.DeleteValue("NocturneDock", false);
        }
        catch { }
    }
    private void DockMouseEnter(object sender, MouseEventArgs e)
    {
        hideTimer.Stop();
        if (isHidden) { showTimer.Interval = TimeSpan.FromMilliseconds(settings.ShowDelayMilliseconds); showTimer.Start(); }
        else if (settings.BringToFrontOnHover) Topmost = true;
        SynchronizeOpenCaptionZOrder();
    }
    private void DockMouseLeave(object sender, MouseEventArgs e)
    {
        showTimer.Stop();
        // Hover can temporarily promote a normal dock to the topmost window
        // band. Restore its configured layer as soon as the pointer leaves so
        // the Windows taskbar can cover the dock at the screen edge again.
        if (!shiftDockDragPending) RestoreConfiguredZOrder();
        if (IsAutoHideActive && !isHidden && !contextMenuOpen && !settingsDialogOpen && dragEntry is null && !externalFileDragActive) { hideTimer.Interval = TimeSpan.FromMilliseconds(settings.HideDelayMilliseconds); hideTimer.Start(); }
    }
    private void SettingsButton_Click(object sender, RoutedEventArgs e) => OpenSettings();
    private void UpdateClockDocklets()
    {
        foreach (var label in FindVisualChildren<TextBlock>(DockItems).Where(t => t.Tag is DockEntry { DockletType: "Relógio" })) label.Text = GetClockText();
        clockTickCount++;
        if (clockTickCount % 2 == 0) RefreshRunningIndicators();
    }
    private string GetClockText() => DateTime.Now.ToString(settings.ClockShowSeconds ? "HH:mm:ss" : "HH:mm");
    private static IEnumerable<T> FindVisualChildren<T>(DependencyObject parent) where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T match) yield return match;
            foreach (var nested in FindVisualChildren<T>(child)) yield return nested;
        }
    }
    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        entryDragWatchdogTimer.Stop();
        StopEntryDragMouseHook();
        StopDragCaptionTracking();
        shiftDockDragPending = false;
        shiftDockDragging = false;
        dockLeftMouseDown = false;
        if (dragSource is not null) dragSource.Opacity = 1;
        dragSource = null;
        dragEntry = null;
        isReordering = false;
        dragCtrlPressed = false;
        CloseDragPreview();
        CloseDockSnapPreview();
        if (Shell.IsMouseCaptureWithin) Mouse.Capture(null);
        if (isPrimary && !settings.ExitOnClose && !explicitApplicationExitRequested && !explicitDockExitRequested && !removeDockOnClose)
        {
            e.Cancel = true;
            SaveSettings();
            SetupTrayIcon();
            if (settingsWindow is { IsLoaded: true }) settingsWindow.Close();
            return;
        }
        backupScheduleTimer.Stop();
        settingsRenderTimer.Stop(); hideTimer.Stop(); showTimer.Stop(); revealTimer.Stop(); externalDragMonitorTimer.Stop(); clockTimer.Stop(); saveTimer.Stop(); visibilityTransitionTimer.Stop(); hoverAnimationTimer.Stop();
        if (!explicitApplicationExitRequested && !backupRestoreInProgress
            && Application.Current.Windows.OfType<MainWindow>().Any(dock => !ReferenceEquals(dock, this) && dock.IsLoaded))
            isPrimary = false;
        if (!removeDockOnClose) SaveSettings();
        if (removeDockOnClose || !isPrimary)
        {
            if (removeDockOnClose)
            {
                try
                {
                    var files = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(manifestFile)) ?? new();
                    files.Remove(System.IO.Path.GetFileName(settingsFile));
                    File.WriteAllText(manifestFile, JsonSerializer.Serialize(files));
                    if (File.Exists(settingsFile)) File.Delete(settingsFile);
                }
                catch (Exception ex)
                {
                    ShowDockMessage("Não foi possível remover definitivamente o dock. Ele pode voltar a iniciar na próxima abertura.\n" + ex.Message, "Nocturne Dock", image: MessageBoxImage.Warning);
                }
            }
        }
    }
}

internal sealed class DarkTrayRenderer : WinForms.ToolStripProfessionalRenderer
{
    public DarkTrayRenderer() : base(new DarkTrayColors()) { }
    protected override void OnRenderToolStripBackground(WinForms.ToolStripRenderEventArgs e)
    {
        if (e.ToolStrip is not WinForms.ToolStripDropDown) { base.OnRenderToolStripBackground(e); return; }
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var bounds = new System.Drawing.Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
        using var path = RoundedPath(bounds, 12);
        using var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(13, 18, 25));
        e.Graphics.FillPath(brush, path);
    }
    protected override void OnRenderToolStripBorder(WinForms.ToolStripRenderEventArgs e)
    {
        if (e.ToolStrip is not WinForms.ToolStripDropDown) { base.OnRenderToolStripBorder(e); return; }
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var bounds = new System.Drawing.Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
        using var path = RoundedPath(bounds, 12);
        using var pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(105, 91, 166, 255));
        e.Graphics.DrawPath(pen, path);
    }
    protected override void OnRenderMenuItemBackground(WinForms.ToolStripItemRenderEventArgs e)
    {
        if (!e.Item.Selected || !e.Item.Enabled || e.ToolStrip is not WinForms.ToolStripDropDown)
        {
            if (e.Item.Selected && e.Item.Enabled) base.OnRenderMenuItemBackground(e);
            return;
        }
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var bounds = new System.Drawing.Rectangle(5, e.Item.Bounds.Y + 1, Math.Max(0, e.ToolStrip.Width - 11), Math.Max(0, e.Item.Bounds.Height - 2));
        using var path = RoundedPath(bounds, 7);
        using var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(55, 91, 166, 255));
        e.Graphics.FillPath(brush, path);
    }
    protected override void OnRenderItemText(WinForms.ToolStripItemTextRenderEventArgs e)
    {
        var color = e.Item.Enabled ? System.Drawing.Color.FromArgb(220, 229, 232) : System.Drawing.Color.FromArgb(118, 132, 143);
        WinForms.TextRenderer.DrawText(e.Graphics, e.Text, e.TextFont, e.TextRectangle, color, e.TextFormat);
    }

    private static System.Drawing.Drawing2D.GraphicsPath RoundedPath(System.Drawing.Rectangle bounds, int radius)
    {
        var diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        if (diameter <= 0) { path.AddRectangle(bounds); return path; }
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal static class TrayMenuWindowStyle
{
    public static void ApplyRoundedCorners(WinForms.ContextMenuStrip menu)
    {
        if (menu.IsDisposed || menu.Width <= 0 || menu.Height <= 0) return;
        try
        {
            var preference = 2; // DWMWCP_ROUND
            _ = DwmSetWindowAttribute(menu.Handle, 33, ref preference, sizeof(int)); // DWMWA_WINDOW_CORNER_PREFERENCE
        }
        catch (System.DllNotFoundException) { }
        catch (System.EntryPointNotFoundException) { }
    }

    [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int valueSize);
}

internal sealed class DarkTrayColors : WinForms.ProfessionalColorTable
{
    private static readonly System.Drawing.Color Background = System.Drawing.Color.FromArgb(18, 23, 31);
    private static readonly System.Drawing.Color Accent = System.Drawing.Color.FromArgb(91, 166, 255);
    public override System.Drawing.Color ToolStripDropDownBackground => Background;
    public override System.Drawing.Color MenuItemSelected => System.Drawing.Color.FromArgb(38, 52, 70);
    public override System.Drawing.Color MenuItemBorder => System.Drawing.Color.FromArgb(125, Accent);
    public override System.Drawing.Color ImageMarginGradientBegin => Background;
    public override System.Drawing.Color ImageMarginGradientMiddle => Background;
    public override System.Drawing.Color ImageMarginGradientEnd => Background;
    public override System.Drawing.Color SeparatorDark => System.Drawing.Color.FromArgb(70, Accent);
    public override System.Drawing.Color SeparatorLight => Background;
}


