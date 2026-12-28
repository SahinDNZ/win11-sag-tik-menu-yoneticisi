using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;

[assembly: AssemblyTitle("Sağ Tık Menü Yöneticisi")]
[assembly: AssemblyDescription("Windows 11 yeni ve klasik sağ tık menüsü arasında geçiş aracı")]
[assembly: AssemblyCompany("Şahin Deniz")]
[assembly: AssemblyProduct("Sağ Tık Menü Yöneticisi")]
[assembly: AssemblyCopyright("Geliştirici: Şahin Deniz")]
[assembly: AssemblyVersion("2.2.10.0")]
[assembly: AssemblyFileVersion("2.2.10.0")]
[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]

namespace SagTikDegistir
{
    public static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDpiAwarenessContext(IntPtr value);

        [STAThread]
        public static void Main()
        {
            // * Tum ekranlarda ve yuksek DPI olceklemelerinde (125%-200%) keskin goruntu icin Per-Monitor V2 DPI
            try { SetProcessDpiAwarenessContext(new IntPtr(-4)); } catch { }

            var app = new Application();
            app.ShutdownMode = ShutdownMode.OnMainWindowClose;
            app.Run(new MainWindow());
        }
    }

    public class MainWindow : Window
    {
        private const string AppVersion = "2.2.10";
        private const string ClsidKeyPath = @"Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}";
        private const string InprocKeyPath = ClsidKeyPath + @"\InprocServer32";
        private const string PrefsKeyPath = @"Software\SagTikMenuYoneticisi";

        // * Renk paleti (Windows 11 Fluent / Mica esintili)
        private static readonly Color AccentBlue = Color.FromRgb(0x00, 0x67, 0xC0);
        private static readonly Color AccentBlueBright = Color.FromRgb(0x0B, 0x6E, 0xF5);
        private static readonly Color AccentBlueHover = Color.FromRgb(0x00, 0x5A, 0xA8);
        private static readonly Color TextPrimary = Color.FromRgb(0x1A, 0x1A, 0x1A);
        private static readonly Color TextSecondary = Color.FromRgb(0x5A, 0x62, 0x70);
        private static readonly Color BorderLight = Color.FromRgb(0xE2, 0xE8, 0xF0);
        private static readonly Color BadgeBgGreen = Color.FromRgb(0xD8, 0xF5, 0xD2);
        private static readonly Color BadgeFgGreen = Color.FromRgb(0x16, 0x65, 0x34);

        // * P/Invoke: Windows 11 yuvarlatilmis pencere koseleri
        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        // * Durum degiskenleri
        private bool _isWin11;
        private int _winBuild;
        private bool _activeIsClassic;
        private bool _selectedIsClassic;
        private bool _isBusy;
        private LangPack _lang;
        private int _activeTab;

        // * Gezinme (Sol Menu) kontrolleri
        private Border _navSwitchItem;
        private Border _navSwitchPill;
        private Border _navLangItem;
        private Border _navLangPill;
        private Border _navAboutItem;
        private Border _navAboutPill;
        private Grid _switchView;
        private ScrollViewer _langView;
        private ScrollViewer _aboutView;

        // * Kart kontrolleri
        private Border _win11Card;
        private Border _win11CardGlow;
        private Ellipse _win11RadioOuter;
        private Ellipse _win11RadioInner;
        private Border _win11ActiveBadge;

        private Border _classicCard;
        private Border _classicCardGlow;
        private Ellipse _classicRadioOuter;
        private Ellipse _classicRadioInner;
        private Border _classicActiveBadge;

        // * Aksiyon & Bilgi cubugu
        private Button _applyButton;
        private Button _restartButton;
        private Border _infoBar;
        private TextBlock _infoIconText;
        private TextBlock _infoText;
        private Button _maxRestoreBtn;

        public MainWindow()
        {
            _lang = Localization.Get(LoadSavedLanguage());

            Title = _lang.AppTitle;
            Width = 960;
            Height = 600;
            MinWidth = 840;
            MinHeight = 540;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = false;
            ResizeMode = ResizeMode.CanResize;
            FontFamily = new FontFamily("Segoe UI Variable, Segoe UI");
            Background = CreateWindowBackground();

            // * Metinleri bulaniklastirmadan modern Windows 11 vektor netligiyle (Ideal + ClearType) ciz
            UseLayoutRounding = true;
            SnapsToDevicePixels = true;
            TextOptions.SetTextFormattingMode(this, TextFormattingMode.Ideal);
            TextOptions.SetTextRenderingMode(this, TextRenderingMode.ClearType);

            // * Standart pencere yeniden boyutlandirma ve snap destegi (WindowChrome)
            var chrome = new System.Windows.Shell.WindowChrome
            {
                CaptionHeight = 46,
                ResizeBorderThickness = new Thickness(6),
                GlassFrameThickness = new Thickness(0),
                CornerRadius = new CornerRadius(10)
            };
            System.Windows.Shell.WindowChrome.SetWindowChrome(this, chrome);

            SourceInitialized += OnSourceInitialized;
            StateChanged += OnWindowStateChanged;

            CheckWindows11();
            _activeIsClassic = ReadIsClassicActive();
            _selectedIsClassic = _activeIsClassic;

            RebuildUI(0);
        }

        private string LoadSavedLanguage()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(PrefsKeyPath))
                {
                    if (key != null)
                    {
                        return Convert.ToString(key.GetValue("Language", "tr"));
                    }
                }
            }
            catch
            {
                // * Tercih okunamazsa varsayilan Turkce ile ac
            }
            return "tr";
        }

        private void SaveLanguage(string code)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(PrefsKeyPath))
                {
                    if (key != null)
                    {
                        key.SetValue("Language", code, RegistryValueKind.String);
                    }
                }
            }
            catch
            {
                // * Kayit defterine yazilamazsa yalnizca bu oturumda uygula
            }
        }

        private void SelectLanguage(string code)
        {
            if (string.IsNullOrEmpty(code)) return;
            if (string.Equals(_lang.Code, code, StringComparison.OrdinalIgnoreCase)) return;

            SaveLanguage(code);
            _lang = Localization.Get(code);
            Title = _lang.AppTitle;
            RebuildUI(_activeTab);
        }

        private void RebuildUI(int tabIndex)
        {
            Content = BuildLayout();
            UpdateCardSelectionUI();
            UpdateActiveBadgeUI();
            ShowView(tabIndex);

            if (!_isWin11)
            {
                _applyButton.IsEnabled = false;
                SetInfoMessage(string.Format(_lang.InfoUnsupportedOs, _winBuild), true);
            }

            if (WindowState == WindowState.Maximized)
            {
                var rootBorder = Content as Border;
                if (rootBorder != null)
                {
                    rootBorder.Padding = new Thickness(7);
                }
                if (_maxRestoreBtn != null)
                {
                    _maxRestoreBtn.Content = "\uE923";
                    _maxRestoreBtn.ToolTip = _lang.TooltipRestore;
                }
            }
        }

        private void OnSourceInitialized(object sender, EventArgs e)
        {
            try
            {
                IntPtr hwnd = new WindowInteropHelper(this).Handle;
                int preference = 2; // DWMWCP_ROUND
                DwmSetWindowAttribute(hwnd, 33, ref preference, sizeof(int));
            }
            catch
            {
                // * Eski Windows surumlerinde yoksay
            }
        }

        private void OnWindowStateChanged(object sender, EventArgs e)
        {
            if (_maxRestoreBtn != null)
            {
                _maxRestoreBtn.Content = (WindowState == WindowState.Maximized) ? "\uE923" : "\uE922";
                _maxRestoreBtn.ToolTip = (WindowState == WindowState.Maximized) ? _lang.TooltipRestore : _lang.TooltipMax;
            }
            // * Ekran kaplandiginda gorev cubugu altinda kalmamasi icin kenar boslugu
            var rootBorder = Content as Border;
            if (rootBorder != null)
            {
                rootBorder.Padding = (WindowState == WindowState.Maximized) ? new Thickness(7) : new Thickness(0);
            }
        }

        private Brush CreateWindowBackground()
        {
            var brush = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 1)
            };
            brush.GradientStops.Add(new GradientStop(Color.FromRgb(0xEB, 0xF3, 0xFC), 0.0));
            brush.GradientStops.Add(new GradientStop(Color.FromRgb(0xF5, 0xF8, 0xFD), 0.45));
            brush.GradientStops.Add(new GradientStop(Color.FromRgb(0xE4, 0xEF, 0xFD), 1.0));
            return brush;
        }

        private UIElement BuildWindowBackdrop()
        {
            // * Gorseldeki Windows 11 Bloom esintili yumusak mavi-beyaz buzlu arka plan
            var backdrop = new Grid { Background = CreateWindowBackground(), IsHitTestVisible = false };

            var bottomLeftGlow = new Border
            {
                Background = new RadialGradientBrush
                {
                    Center = new Point(0.08, 0.92),
                    GradientOrigin = new Point(0.08, 0.92),
                    RadiusX = 0.55,
                    RadiusY = 0.65,
                    GradientStops = new GradientStopCollection
                    {
                        new GradientStop(Color.FromArgb(0x66, 0x6B, 0xA8, 0xFF), 0.0),
                        new GradientStop(Color.FromArgb(0x22, 0x93, 0xC5, 0xFD), 0.5),
                        new GradientStop(Color.FromArgb(0x00, 0xFF, 0xFF, 0xFF), 1.0)
                    }
                }
            };

            var bottomRightGlow = new Border
            {
                Background = new RadialGradientBrush
                {
                    Center = new Point(0.95, 0.88),
                    GradientOrigin = new Point(0.95, 0.88),
                    RadiusX = 0.50,
                    RadiusY = 0.60,
                    GradientStops = new GradientStopCollection
                    {
                        new GradientStop(Color.FromArgb(0x5E, 0x5B, 0x9B, 0xF8), 0.0),
                        new GradientStop(Color.FromArgb(0x1E, 0x93, 0xC5, 0xFD), 0.55),
                        new GradientStop(Color.FromArgb(0x00, 0xFF, 0xFF, 0xFF), 1.0)
                    }
                }
            };

            backdrop.Children.Add(bottomLeftGlow);
            backdrop.Children.Add(bottomRightGlow);
            return backdrop;
        }

        private UIElement BuildLayout()
        {
            var outerFrame = new Border
            {
                BorderBrush = new SolidColorBrush(Color.FromArgb(0x55, 0x94, 0xB4, 0xD8)),
                BorderThickness = new Thickness(1)
            };

            var layeredRoot = new Grid();
            layeredRoot.Children.Add(BuildWindowBackdrop());

            var rootGrid = new Grid();
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(48) });
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // * Ust baslik cubugu
            var titleBar = BuildTitleBar();
            Grid.SetRow(titleBar, 0);
            rootGrid.Children.Add(titleBar);

            // * Govde: Sol menu + Ana icerik (Arapca icin RTL, baslik cubugu LTR kalir)
            var bodyGrid = new Grid
            {
                Margin = new Thickness(14, 4, 14, 14),
                FlowDirection = _lang.IsRtl ? FlowDirection.RightToLeft : FlowDirection.LeftToRight
            };
            bodyGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(188) });
            bodyGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            bodyGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var sidebar = BuildSidebar();
            Grid.SetColumn(sidebar, 0);
            bodyGrid.Children.Add(sidebar);

            var mainCard = new Border
            {
                Background = Brushes.Transparent,
                BorderBrush = new SolidColorBrush(Color.FromArgb(0x90, 0xD8, 0xE5, 0xF5)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(34, 26, 34, 20)
            };

            var contentHost = new Grid();
            _switchView = BuildSwitchView();
            _langView = BuildLanguageView();
            _aboutView = BuildAboutView();
            contentHost.Children.Add(_switchView);
            contentHost.Children.Add(_langView);
            contentHost.Children.Add(_aboutView);

            // * Sag alt surum etiketi
            var versionLabel = new TextBlock
            {
                Text = _lang.VersionPrefix + " " + AppVersion,
                FontSize = 11.5,
                Foreground = new SolidColorBrush(Color.FromRgb(0x88, 0x92, 0xA0)),
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 2, -6)
            };
            contentHost.Children.Add(versionLabel);

            mainCard.Child = contentHost;
            var mainCardHost = WrapWithShadow(
                mainCard,
                new SolidColorBrush(Color.FromArgb(0xE2, 0xFF, 0xFF, 0xFF)),
                Color.FromRgb(0x1E, 0x3A, 0x5F), 20, 2, 0.06);
            Grid.SetColumn(mainCardHost, 2);
            bodyGrid.Children.Add(mainCardHost);

            Grid.SetRow(bodyGrid, 1);
            rootGrid.Children.Add(bodyGrid);

            layeredRoot.Children.Add(rootGrid);
            outerFrame.Child = layeredRoot;
            return outerFrame;
        }

        private UIElement BuildTitleBar()
        {
            var bar = new Grid
            {
                Background = new SolidColorBrush(Color.FromArgb(0x66, 0xFF, 0xFF, 0xFF))
            };
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var leftPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(16, 0, 0, 0)
            };
            leftPanel.Children.Add(BuildAppIcon());
            leftPanel.Children.Add(new TextBlock
            {
                Text = _lang.AppTitle,
                FontSize = 13.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(TextPrimary),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(10, 0, 0, 0)
            });
            Grid.SetColumn(leftPanel, 0);
            bar.Children.Add(leftPanel);

            // * Pencere kontrol butonlari
            var controls = new StackPanel { Orientation = Orientation.Horizontal };
            var minBtn = CreateCaptionButton("\uE921", _lang.TooltipMin, false);
            minBtn.Click += delegate { WindowState = WindowState.Minimized; };

            _maxRestoreBtn = CreateCaptionButton("\uE922", _lang.TooltipMax, false);
            _maxRestoreBtn.Click += delegate
            {
                WindowState = (WindowState == WindowState.Maximized) ? WindowState.Normal : WindowState.Maximized;
            };

            var closeBtn = CreateCaptionButton("\uE8BB", _lang.TooltipClose, true);
            closeBtn.Click += delegate { Close(); };

            controls.Children.Add(minBtn);
            controls.Children.Add(_maxRestoreBtn);
            controls.Children.Add(closeBtn);
            Grid.SetColumn(controls, 1);
            bar.Children.Add(controls);

            return bar;
        }

        private UIElement BuildAppIcon()
        {
            // * Gorseldeki cark + imlec ikonunun vektor cizimi
            var canvas = new Canvas { Width = 22, Height = 22 };

            var gear = new TextBlock
            {
                Text = "\uE713",
                FontFamily = new FontFamily("Segoe MDL2 Assets"),
                FontSize = 17,
                Foreground = new SolidColorBrush(AccentBlueBright)
            };
            Canvas.SetLeft(gear, 3);
            Canvas.SetTop(gear, 1);
            canvas.Children.Add(gear);

            var pointer = new Polygon
            {
                Points = new PointCollection
                {
                    new Point(1, 5),
                    new Point(1, 18),
                    new Point(5, 14.5),
                    new Point(8, 19.5),
                    new Point(10, 18.5),
                    new Point(7, 13.5),
                    new Point(11.5, 13.5)
                },
                Fill = Brushes.White,
                Stroke = new SolidColorBrush(Color.FromRgb(0x1E, 0x29, 0x3B)),
                StrokeThickness = 1.1,
                StrokeLineJoin = PenLineJoin.Round
            };
            canvas.Children.Add(pointer);
            return canvas;
        }

        private Button CreateCaptionButton(string glyph, string tooltip, bool isClose)
        {
            var btn = new Button
            {
                Content = glyph,
                ToolTip = tooltip,
                Width = 46,
                Height = 46,
                FontFamily = new FontFamily("Segoe MDL2 Assets"),
                FontSize = 10,
                Foreground = new SolidColorBrush(TextPrimary),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand,
                Focusable = false
            };
            System.Windows.Shell.WindowChrome.SetIsHitTestVisibleInChrome(btn, true);

            var template = new ControlTemplate(typeof(Button));
            var bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "bd";
            bd.SetValue(Border.BackgroundProperty, Brushes.Transparent);
            var cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            template.VisualTree = bd;

            var hoverTrigger = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            if (isClose)
            {
                hoverTrigger.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromRgb(0xC4, 0x2B, 0x1C)), "bd"));
                hoverTrigger.Setters.Add(new Setter(Control.ForegroundProperty, Brushes.White));
            }
            else
            {
                hoverTrigger.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(0x1A, 0x00, 0x00, 0x00)), "bd"));
            }
            template.Triggers.Add(hoverTrigger);
            btn.Template = template;
            return btn;
        }

        private UIElement BuildSidebar()
        {
            var sideCard = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0xA8, 0xFF, 0xFF, 0xFF)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(0x60, 0xD0, 0xDE, 0xEE)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(10, 14, 10, 14)
            };

            var stack = new StackPanel();

            _navSwitchItem = CreateNavItem("\uE8AB", _lang.NavSwitch, out _navSwitchPill, delegate { ShowView(0); });
            _navLangItem = CreateNavItem("\uE774", _lang.NavLanguage, out _navLangPill, delegate { ShowView(1); });
            _navAboutItem = CreateNavItem("\uE946", _lang.NavAbout, out _navAboutPill, delegate { ShowView(2); });

            stack.Children.Add(_navSwitchItem);
            stack.Children.Add(_navLangItem);
            stack.Children.Add(_navAboutItem);

            sideCard.Child = stack;
            return sideCard;
        }

        private Border CreateNavItem(string glyph, string label, out Border pill, Action onClick)
        {
            var item = new Border
            {
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(10, 10, 12, 10),
                Margin = new Thickness(0, 0, 0, 4),
                Cursor = Cursors.Hand,
                Background = Brushes.Transparent
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(6) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(24) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            pill = new Border
            {
                Width = 3,
                Height = 16,
                CornerRadius = new CornerRadius(1.5),
                Background = new SolidColorBrush(AccentBlue),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                Visibility = Visibility.Hidden
            };
            Grid.SetColumn(pill, 0);
            grid.Children.Add(pill);

            var icon = new TextBlock
            {
                Text = glyph,
                FontFamily = new FontFamily("Segoe MDL2 Assets"),
                FontSize = 14,
                Foreground = new SolidColorBrush(Color.FromRgb(0x33, 0x41, 0x55)),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            Grid.SetColumn(icon, 1);
            grid.Children.Add(icon);

            var text = new TextBlock
            {
                Text = label,
                FontSize = 13.5,
                FontWeight = FontWeights.Medium,
                Foreground = new SolidColorBrush(TextPrimary),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(8, 0, 0, 0)
            };
            Grid.SetColumn(text, 2);
            grid.Children.Add(text);

            item.Child = grid;
            item.MouseLeftButtonUp += delegate { onClick(); };
            item.MouseEnter += delegate
            {
                if (item.Tag == null || !(bool)item.Tag)
                {
                    item.Background = new SolidColorBrush(Color.FromArgb(0x14, 0x00, 0x67, 0xC0));
                }
            };
            item.MouseLeave += delegate
            {
                if (item.Tag == null || !(bool)item.Tag)
                {
                    item.Background = Brushes.Transparent;
                }
            };

            return item;
        }

        private void ShowView(int tabIndex)
        {
            _activeTab = tabIndex;
            _switchView.Visibility = (tabIndex == 0) ? Visibility.Visible : Visibility.Collapsed;
            _langView.Visibility = (tabIndex == 1) ? Visibility.Visible : Visibility.Collapsed;
            _aboutView.Visibility = (tabIndex == 2) ? Visibility.Visible : Visibility.Collapsed;

            SetNavActive(_navSwitchItem, _navSwitchPill, tabIndex == 0);
            SetNavActive(_navLangItem, _navLangPill, tabIndex == 1);
            SetNavActive(_navAboutItem, _navAboutPill, tabIndex == 2);
        }

        private void SetNavActive(Border item, Border pill, bool active)
        {
            item.Tag = active;
            item.Background = active
                ? new SolidColorBrush(Color.FromArgb(0x1F, 0x00, 0x67, 0xC0))
                : Brushes.Transparent;
            pill.Visibility = active ? Visibility.Visible : Visibility.Hidden;
        }

        private Grid BuildSwitchView()
        {
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Baslik
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Kartlar
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Butonlar
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Bilgi cubugu

            // * Baslik bolumu
            var header = new StackPanel { Margin = new Thickness(0, 0, 0, 18) };
            header.Children.Add(new TextBlock
            {
                Text = _lang.SwitchTitle,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(TextPrimary)
            });
            header.Children.Add(new TextBlock
            {
                Text = _lang.SwitchSubtitle,
                FontSize = 13.5,
                Foreground = new SolidColorBrush(TextSecondary),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 6, 0, 0)
            });
            Grid.SetRow(header, 0);
            grid.Children.Add(header);

            // * Iki secim karti
            var cardsGrid = new Grid { Margin = new Thickness(0, 0, 0, 18) };
            cardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            cardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            _win11Card = BuildStyleCard(
                _lang.Win11Title,
                _lang.Win11Subtitle,
                BuildWin11Preview(),
                out _win11RadioOuter,
                out _win11RadioInner,
                out _win11ActiveBadge,
                delegate
                {
                    _selectedIsClassic = false;
                    UpdateCardSelectionUI();
                });

            _classicCard = BuildStyleCard(
                _lang.ClassicTitle,
                _lang.ClassicSubtitle,
                BuildClassicPreview(),
                out _classicRadioOuter,
                out _classicRadioInner,
                out _classicActiveBadge,
                delegate
                {
                    _selectedIsClassic = true;
                    UpdateCardSelectionUI();
                });

            var win11Host = WrapWithSelectableGlow(_win11Card, out _win11CardGlow);
            var classicHost = WrapWithSelectableGlow(_classicCard, out _classicCardGlow);

            Grid.SetColumn(win11Host, 0);
            Grid.SetColumn(classicHost, 2);
            cardsGrid.Children.Add(win11Host);
            cardsGrid.Children.Add(classicHost);
            Grid.SetRow(cardsGrid, 1);
            grid.Children.Add(cardsGrid);

            // * Aksiyon butonlari satiri
            var btnGrid = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            btnGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.45, GridUnitType.Star) });
            btnGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            btnGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            _applyButton = CreatePrimaryButton(_lang.ApplyBtn);
            _applyButton.Click += OnApplyClick;

            _restartButton = CreateSecondaryButton("\uE72C", _lang.RestartExplorerBtn);
            _restartButton.Click += OnRestartExplorerClick;

            Grid.SetColumn(_applyButton, 0);
            Grid.SetColumn(_restartButton, 2);
            btnGrid.Children.Add(_applyButton);
            btnGrid.Children.Add(_restartButton);
            Grid.SetRow(btnGrid, 2);
            grid.Children.Add(btnGrid);

            // * Alt bilgi cubugu
            _infoBar = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0xF3, 0xF7, 0xFC)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0xDC, 0xE6, 0xF2)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(14, 10, 14, 10),
                Margin = new Thickness(0, 0, 90, 0)
            };
            var infoRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            _infoIconText = new TextBlock
            {
                Text = "\uE946",
                FontFamily = new FontFamily("Segoe MDL2 Assets"),
                FontSize = 15,
                Foreground = new SolidColorBrush(AccentBlue),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0)
            };
            _infoText = new TextBlock
            {
                Text = _lang.InfoDefault,
                FontSize = 12.5,
                Foreground = new SolidColorBrush(TextSecondary),
                TextWrapping = TextWrapping.Wrap,
                VerticalAlignment = VerticalAlignment.Center
            };
            infoRow.Children.Add(_infoIconText);
            infoRow.Children.Add(_infoText);
            _infoBar.Child = infoRow;

            Grid.SetRow(_infoBar, 3);
            grid.Children.Add(_infoBar);

            return grid;
        }

        private Border BuildStyleCard(
            string title,
            string subtitle,
            UIElement preview,
            out Ellipse radioOuter,
            out Ellipse radioInner,
            out Border activeBadge,
            Action onSelect)
        {
            var card = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0xF2, 0xFA, 0xFC, 0xFF)),
                BorderBrush = new SolidColorBrush(BorderLight),
                BorderThickness = new Thickness(1.5),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(20, 18, 20, 16),
                Cursor = Cursors.Hand
            };

            var layout = new Grid();
            layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Baslik + Radio
            layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Aciklama
            layout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Onizleme
            layout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(28) }); // Aktif rozeti

            // * Ust satir: Baslik + Radio dairesi
            var topRow = new Grid();
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var titleBlock = new TextBlock
            {
                Text = title,
                FontSize = 16.5,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(TextPrimary),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(titleBlock, 0);
            topRow.Children.Add(titleBlock);

            var radioGrid = new Grid { Width = 20, Height = 20, VerticalAlignment = VerticalAlignment.Center };
            radioOuter = new Ellipse
            {
                Width = 18,
                Height = 18,
                Stroke = new SolidColorBrush(Color.FromRgb(0xB8, 0xC4, 0xD4)),
                StrokeThickness = 1.6,
                Fill = Brushes.White
            };
            radioInner = new Ellipse
            {
                Width = 18,
                Height = 18,
                Fill = new SolidColorBrush(AccentBlueBright),
                Visibility = Visibility.Collapsed
            };
            radioGrid.Children.Add(radioOuter);
            radioGrid.Children.Add(radioInner);
            Grid.SetColumn(radioGrid, 1);
            topRow.Children.Add(radioGrid);

            Grid.SetRow(topRow, 0);
            layout.Children.Add(topRow);

            // * Aciklama
            var subBlock = new TextBlock
            {
                Text = subtitle,
                FontSize = 12.5,
                Foreground = new SolidColorBrush(TextSecondary),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 6, 16, 12)
            };
            Grid.SetRow(subBlock, 1);
            layout.Children.Add(subBlock);

            // * Onizleme kutusu
            var previewWrap = new Grid
            {
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            previewWrap.Children.Add(preview);
            Grid.SetRow(previewWrap, 2);
            layout.Children.Add(previewWrap);

            // * "Su anda aktif" yesil rozet
            activeBadge = new Border
            {
                Background = new SolidColorBrush(BadgeBgGreen),
                CornerRadius = new CornerRadius(11),
                Padding = new Thickness(12, 3, 12, 3),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom,
                Visibility = Visibility.Hidden
            };
            activeBadge.Child = new TextBlock
            {
                Text = _lang.ActiveBadge,
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(BadgeFgGreen)
            };
            Grid.SetRow(activeBadge, 3);
            layout.Children.Add(activeBadge);

            card.Child = layout;
            card.MouseLeftButtonUp += delegate { onSelect(); };
            return card;
        }

        private UIElement BuildWin11Preview()
        {
            var box = new Border
            {
                Width = 198,
                Background = new SolidColorBrush(Color.FromRgb(0xFC, 0xFD, 0xFF)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0xE2, 0xE8, 0xF0)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(12, 10, 12, 10)
            };

            var stack = new StackPanel();
            stack.Children.Add(CreatePreviewRow("\uE8C8", _lang.PreviewCopy, AccentBlueBright));
            stack.Children.Add(CreatePreviewRow("\uE77F", _lang.PreviewPaste, AccentBlueBright));
            stack.Children.Add(CreatePreviewRow("\uE8AC", _lang.PreviewRename, AccentBlueBright));

            stack.Children.Add(new Border
            {
                Height = 1,
                Background = new SolidColorBrush(Color.FromRgb(0xEA, 0xEF, 0xF5)),
                Margin = new Thickness(0, 6, 0, 6)
            });

            stack.Children.Add(new TextBlock
            {
                Text = _lang.PreviewShowMore,
                FontSize = 11.5,
                Foreground = new SolidColorBrush(TextPrimary),
                Margin = new Thickness(24, 2, 0, 2)
            });

            box.Child = stack;
            return WrapWithShadow(box, new SolidColorBrush(Color.FromRgb(0xFC, 0xFD, 0xFF)), Colors.Black, 14, 2, 0.08);
        }

        private UIElement CreatePreviewRow(string glyph, string text, Color iconColor)
        {
            var row = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 4, 0, 4)
            };
            row.Children.Add(new TextBlock
            {
                Text = glyph,
                FontFamily = new FontFamily("Segoe MDL2 Assets"),
                FontSize = 12,
                Foreground = new SolidColorBrush(iconColor),
                Width = 22,
                VerticalAlignment = VerticalAlignment.Center
            });
            row.Children.Add(new TextBlock
            {
                Text = text,
                FontSize = 12,
                Foreground = new SolidColorBrush(TextPrimary),
                VerticalAlignment = VerticalAlignment.Center
            });
            return row;
        }

        private UIElement BuildClassicPreview()
        {
            var box = new Border
            {
                Width = 198,
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(0xD5, 0xDC, 0xE4)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(2),
                Padding = new Thickness(14, 8, 14, 8)
            };

            var stack = new StackPanel();
            string[] items =
            {
                _lang.PreviewOpen,
                _lang.PreviewEdit,
                _lang.PreviewCopy,
                _lang.PreviewPaste,
                _lang.PreviewDelete,
                _lang.PreviewProperties
            };
            for (int i = 0; i < items.Length; i++)
            {
                stack.Children.Add(new TextBlock
                {
                    Text = items[i],
                    FontSize = 12,
                    Foreground = new SolidColorBrush(TextPrimary),
                    Margin = new Thickness(0, 3, 0, 3)
                });
            }

            box.Child = stack;
            return WrapWithShadow(box, Brushes.White, Colors.Black, 10, 2, 0.08);
        }

        private ScrollViewer BuildLanguageView()
        {
            var scroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Margin = new Thickness(0, 0, 0, 14)
            };

            var stack = new StackPanel { Margin = new Thickness(0, 0, 6, 4) };

            stack.Children.Add(new TextBlock
            {
                Text = _lang.LangTitle,
                FontSize = 22,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(TextPrimary)
            });
            stack.Children.Add(new TextBlock
            {
                Text = _lang.LangSubtitle,
                FontSize = 12.5,
                Foreground = new SolidColorBrush(TextSecondary),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 3, 0, 14)
            });

            // * 13 dil icin secim kartlari (3 sutun, kaydirma gerektirmeden sigar)
            var grid = new System.Windows.Controls.Primitives.UniformGrid
            {
                Columns = 3,
                Margin = new Thickness(-4, 0, -4, 6)
            };

            for (int i = 0; i < Localization.Languages.Length; i++)
            {
                LangPack p = Localization.Languages[i];
                bool isActive = string.Equals(p.Code, _lang.Code, StringComparison.OrdinalIgnoreCase);
                string targetCode = p.Code;

                var card = new Border
                {
                    Background = isActive
                        ? new SolidColorBrush(Color.FromRgb(0xEF, 0xF6, 0xFF))
                        : new SolidColorBrush(Color.FromArgb(0xF2, 0xFA, 0xFC, 0xFF)),
                    BorderBrush = isActive
                        ? new SolidColorBrush(AccentBlueBright)
                        : new SolidColorBrush(BorderLight),
                    BorderThickness = new Thickness(isActive ? 1.6 : 1),
                    CornerRadius = new CornerRadius(9),
                    Padding = new Thickness(12, 9, 12, 9),
                    Margin = new Thickness(4),
                    Cursor = Cursors.Hand
                };

                var row = new Grid();
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var textStack = new StackPanel();
                textStack.Children.Add(new TextBlock
                {
                    Text = p.NativeName,
                    FontSize = 13,
                    FontWeight = isActive ? FontWeights.Bold : FontWeights.SemiBold,
                    Foreground = new SolidColorBrush(TextPrimary),
                    TextTrimming = TextTrimming.CharacterEllipsis
                });
                textStack.Children.Add(new TextBlock
                {
                    Text = p.EnglishName,
                    FontSize = 11,
                    Foreground = new SolidColorBrush(TextSecondary),
                    Margin = new Thickness(0, 1, 0, 0)
                });
                Grid.SetColumn(textStack, 0);
                row.Children.Add(textStack);

                if (isActive)
                {
                    var check = new TextBlock
                    {
                        Text = "\uE73E",
                        FontFamily = new FontFamily("Segoe MDL2 Assets"),
                        FontSize = 13,
                        FontWeight = FontWeights.Bold,
                        Foreground = new SolidColorBrush(AccentBlueBright),
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    Grid.SetColumn(check, 1);
                    row.Children.Add(check);
                }

                card.Child = row;
                card.MouseLeftButtonUp += delegate { SelectLanguage(targetCode); };
                if (!isActive)
                {
                    card.MouseEnter += delegate { card.Background = new SolidColorBrush(Color.FromRgb(0xF0, 0xF5, 0xFC)); };
                    card.MouseLeave += delegate { card.Background = new SolidColorBrush(Color.FromArgb(0xF2, 0xFA, 0xFC, 0xFF)); };
                }

                grid.Children.Add(card);
            }
            stack.Children.Add(grid);

            stack.Children.Add(new TextBlock
            {
                Text = _lang.LangActiveHint,
                FontSize = 11.8,
                Foreground = new SolidColorBrush(TextSecondary),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(2, 4, 0, 0)
            });

            scroll.Content = stack;
            return scroll;
        }

        private ScrollViewer BuildAboutView()
        {
            var scroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Margin = new Thickness(0, 0, 0, 14)
            };

            var stack = new StackPanel { Margin = new Thickness(0, 0, 6, 4) };

            stack.Children.Add(new TextBlock
            {
                Text = _lang.AboutTitle,
                FontSize = 22,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(TextPrimary)
            });
            stack.Children.Add(new TextBlock
            {
                Text = _lang.AppTitle + " — " + _lang.VersionPrefix + " " + AppVersion,
                FontSize = 12.5,
                Foreground = new SolidColorBrush(TextSecondary),
                Margin = new Thickness(0, 3, 0, 12)
            });

            // * Kart 1: Gelistirici & Genel Bilgi
            var devContent = new StackPanel();
            devContent.Children.Add(CreateKeyValueRow(_lang.AboutDevKey, "Şahin Deniz"));
            devContent.Children.Add(CreateKeyValueRow(_lang.AboutTechKey, _lang.AboutTechVal));
            devContent.Children.Add(CreateKeyValueRow(_lang.AboutSysKey, _lang.AboutSysVal));
            stack.Children.Add(CreateAboutSection(_lang.AboutDevSection, devContent));

            // * Kart 2: Yontem ve Gecerlilik Kaniti
            var methodContent = new StackPanel();
            methodContent.Children.Add(new TextBlock
            {
                Text = _lang.AboutMethodIntro,
                FontSize = 12,
                Foreground = new SolidColorBrush(TextSecondary),
                TextWrapping = TextWrapping.Wrap
            });

            var regCodeBox = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0xF1, 0xF5, 0xF9)),
                BorderBrush = new SolidColorBrush(BorderLight),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(9, 5, 9, 5),
                Margin = new Thickness(0, 6, 0, 6),
                FlowDirection = FlowDirection.LeftToRight
            };
            regCodeBox.Child = new TextBlock
            {
                Text = @"HKCU\Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\InprocServer32",
                FontFamily = new FontFamily("Consolas"),
                FontSize = 11.5,
                Foreground = new SolidColorBrush(Color.FromRgb(0x0F, 0x17, 0x2A)),
                TextWrapping = TextWrapping.Wrap
            };
            methodContent.Children.Add(regCodeBox);

            methodContent.Children.Add(new TextBlock
            {
                Text = _lang.AboutMethodBullets,
                FontSize = 11.8,
                Foreground = new SolidColorBrush(TextSecondary),
                TextWrapping = TextWrapping.Wrap
            });
            stack.Children.Add(CreateAboutSection(_lang.AboutMethodSection, methodContent));

            // * Kart 3: Ilgili Resmi Microsoft Dokumantasyonlari
            var linksContent = new StackPanel();
            linksContent.Children.Add(CreateOfficialLink(
                _lang.AboutLink1,
                "https://blogs.windows.com/windowsdeveloper/2021/07/19/extending-the-context-menu-and-share-dialog-in-windows-11/"));
            linksContent.Children.Add(CreateOfficialLink(
                _lang.AboutLink2,
                "https://learn.microsoft.com/en-us/windows/win32/com/inprocserver32"));
            linksContent.Children.Add(CreateOfficialLink(
                _lang.AboutLink3,
                "https://learn.microsoft.com/en-us/windows/win32/sysinfo/hkey-classes-root-key"));
            linksContent.Children.Add(CreateOfficialLink(
                _lang.AboutLink4,
                "https://learn.microsoft.com/en-us/dotnet/desktop/wpf/overview/?view=netframeworkdesktop-4.8"));
            stack.Children.Add(CreateAboutSection(_lang.AboutLinksSection, linksContent));

            scroll.Content = stack;
            return scroll;
        }

        private Border CreateAboutSection(string title, UIElement body)
        {
            var box = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0xF2, 0xFA, 0xFC, 0xFF)),
                BorderBrush = new SolidColorBrush(BorderLight),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(14, 10, 14, 10),
                Margin = new Thickness(0, 0, 0, 9)
            };

            var stack = new StackPanel();
            stack.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 13.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(TextPrimary),
                Margin = new Thickness(0, 0, 0, 5)
            });
            stack.Children.Add(body);
            box.Child = stack;
            return box;
        }

        private UIElement CreateKeyValueRow(string key, string value)
        {
            var row = new Grid { Margin = new Thickness(0, 2, 0, 2) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(145) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var k = new TextBlock
            {
                Text = key + ":",
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(TextPrimary)
            };
            var v = new TextBlock
            {
                Text = value,
                FontSize = 12.5,
                Foreground = new SolidColorBrush(TextSecondary),
                TextWrapping = TextWrapping.Wrap
            };
            Grid.SetColumn(k, 0);
            Grid.SetColumn(v, 1);
            row.Children.Add(k);
            row.Children.Add(v);
            return row;
        }

        private UIElement CreateOfficialLink(string label, string url)
        {
            var tb = new TextBlock
            {
                Margin = new Thickness(0, 2, 0, 2),
                TextWrapping = TextWrapping.Wrap,
                FontSize = 12
            };
            var link = new Hyperlink(new Run(label))
            {
                NavigateUri = new Uri(url),
                Foreground = new SolidColorBrush(AccentBlue),
                TextDecorations = null
            };
            link.RequestNavigate += OnHyperlinkNavigate;
            link.MouseEnter += delegate { link.TextDecorations = TextDecorations.Underline; };
            link.MouseLeave += delegate { link.TextDecorations = null; };
            tb.Inlines.Add(new Run("• ") { Foreground = new SolidColorBrush(TextSecondary) });
            tb.Inlines.Add(link);
            return tb;
        }

        private void OnHyperlinkNavigate(object sender, RequestNavigateEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(_lang.LinkOpenErrorPrefix + ex.Message, _lang.LinkOpenErrorTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            }
            e.Handled = true;
        }

        private Button CreatePrimaryButton(string text)
        {
            var btn = new Button
            {
                Content = text,
                Height = 42,
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White,
                Cursor = Cursors.Hand
            };

            // * Golgeyi metin iceren Border yerine arka plandaki kardes katmana vererek ClearType keskinligini koru
            var template = new ControlTemplate(typeof(Button));
            var root = new FrameworkElementFactory(typeof(Grid));

            var shadow = new FrameworkElementFactory(typeof(Border));
            shadow.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            shadow.SetValue(Border.BackgroundProperty, new SolidColorBrush(AccentBlueBright));
            shadow.SetValue(UIElement.IsHitTestVisibleProperty, false);
            shadow.SetValue(UIElement.EffectProperty, new DropShadowEffect
            {
                Color = AccentBlue,
                BlurRadius = 12,
                ShadowDepth = 2,
                Opacity = 0.25
            });
            root.AppendChild(shadow);

            var bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "bd";
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            bd.SetValue(Border.BackgroundProperty, new SolidColorBrush(AccentBlueBright));
            var cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            root.AppendChild(bd);

            template.VisualTree = root;

            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(AccentBlueHover), "bd"));
            template.Triggers.Add(hover);

            var disabled = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
            disabled.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromRgb(0xA0, 0xB8, 0xD4)), "bd"));
            template.Triggers.Add(disabled);

            btn.Template = template;
            return btn;
        }

        private Button CreateSecondaryButton(string glyph, string text)
        {
            var panel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            panel.Children.Add(new TextBlock
            {
                Text = glyph,
                FontFamily = new FontFamily("Segoe MDL2 Assets"),
                FontSize = 13.5,
                Foreground = new SolidColorBrush(TextPrimary),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0)
            });
            panel.Children.Add(new TextBlock
            {
                Text = text,
                FontSize = 13,
                FontWeight = FontWeights.Medium,
                Foreground = new SolidColorBrush(TextPrimary),
                VerticalAlignment = VerticalAlignment.Center
            });

            var btn = new Button
            {
                Content = panel,
                Height = 42,
                Cursor = Cursors.Hand
            };

            var template = new ControlTemplate(typeof(Button));
            var bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "bd";
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            bd.SetValue(Border.BackgroundProperty, new SolidColorBrush(Color.FromRgb(0xF8, 0xFA, 0xFD)));
            bd.SetValue(Border.BorderBrushProperty, new SolidColorBrush(Color.FromRgb(0xD0, 0xDB, 0xE8)));
            bd.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            var cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            template.VisualTree = bd;

            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromRgb(0xEC, 0xF2, 0xFA)), "bd"));
            template.Triggers.Add(hover);

            var disabled = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
            disabled.Setters.Add(new Setter(UIElement.OpacityProperty, 0.55, "bd"));
            template.Triggers.Add(disabled);

            btn.Template = template;
            return btn;
        }

        // * Golgeyi metin icermeyen ayri bir arka katmana alarak hem buzlu cam hissini hem de vektor keskinligini korur
        private UIElement WrapWithShadow(Border content, Brush backdropFill, Color shadowColor, double blur, double depth, double opacity)
        {
            var host = new Grid();
            var shadow = new Border
            {
                Background = backdropFill,
                CornerRadius = content.CornerRadius,
                IsHitTestVisible = false,
                Effect = new DropShadowEffect
                {
                    Color = shadowColor,
                    BlurRadius = blur,
                    ShadowDepth = depth,
                    Opacity = opacity
                }
            };
            host.Children.Add(shadow);
            host.Children.Add(content);
            return host;
        }

        private UIElement WrapWithSelectableGlow(Border card, out Border glowLayer)
        {
            var host = new Grid();
            glowLayer = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0xEC, 0xF5, 0xFA, 0xFF)),
                CornerRadius = card.CornerRadius,
                IsHitTestVisible = false,
                Visibility = Visibility.Hidden,
                Effect = new DropShadowEffect
                {
                    Color = AccentBlueBright,
                    BlurRadius = 16,
                    ShadowDepth = 0,
                    Opacity = 0.16
                }
            };
            host.Children.Add(glowLayer);
            host.Children.Add(card);
            return host;
        }

        private void UpdateCardSelectionUI()
        {
            ApplyCardVisual(_win11Card, _win11CardGlow, _win11RadioOuter, _win11RadioInner, !_selectedIsClassic);
            ApplyCardVisual(_classicCard, _classicCardGlow, _classicRadioOuter, _classicRadioInner, _selectedIsClassic);
        }

        private void ApplyCardVisual(Border card, Border glowLayer, Ellipse outer, Ellipse inner, bool selected)
        {
            if (selected)
            {
                card.BorderBrush = new SolidColorBrush(AccentBlueBright);
                card.BorderThickness = new Thickness(1.6);
                card.Background = Brushes.Transparent;
                glowLayer.Visibility = Visibility.Visible;
                outer.Stroke = new SolidColorBrush(AccentBlueBright);
                inner.Visibility = Visibility.Visible;
            }
            else
            {
                card.BorderBrush = new SolidColorBrush(Color.FromArgb(0x90, 0xDC, 0xE5, 0xF0));
                card.BorderThickness = new Thickness(1);
                card.Background = new SolidColorBrush(Color.FromArgb(0xB8, 0xFF, 0xFF, 0xFF));
                glowLayer.Visibility = Visibility.Hidden;
                outer.Stroke = new SolidColorBrush(Color.FromRgb(0xC2, 0xCC, 0xDA));
                inner.Visibility = Visibility.Collapsed;
            }
        }

        private void UpdateActiveBadgeUI()
        {
            _win11ActiveBadge.Visibility = _activeIsClassic ? Visibility.Hidden : Visibility.Visible;
            _classicActiveBadge.Visibility = _activeIsClassic ? Visibility.Visible : Visibility.Hidden;
        }

        private void SetInfoMessage(string message, bool isError)
        {
            _infoText.Text = message;
            if (isError)
            {
                _infoBar.Background = new SolidColorBrush(Color.FromRgb(0xFE, 0xF2, 0xF2));
                _infoBar.BorderBrush = new SolidColorBrush(Color.FromRgb(0xFE, 0xCA, 0xCA));
                _infoIconText.Text = "\uE783";
                _infoIconText.Foreground = new SolidColorBrush(Color.FromRgb(0xDC, 0x26, 0x26));
                _infoText.Foreground = new SolidColorBrush(Color.FromRgb(0x99, 0x1B, 0x1B));
            }
            else
            {
                _infoBar.Background = new SolidColorBrush(Color.FromRgb(0xF0, 0xFD, 0xF4));
                _infoBar.BorderBrush = new SolidColorBrush(Color.FromRgb(0xBB, 0xF7, 0xD0));
                _infoIconText.Text = "\uE73E";
                _infoIconText.Foreground = new SolidColorBrush(BadgeFgGreen);
                _infoText.Foreground = new SolidColorBrush(BadgeFgGreen);
            }
        }

        private void CheckWindows11()
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    if (key == null)
                    {
                        _isWin11 = false;
                        return;
                    }
                    string installType = Convert.ToString(key.GetValue("InstallationType", ""));
                    object majorObj = key.GetValue("CurrentMajorVersionNumber");
                    int major = (majorObj != null) ? Convert.ToInt32(majorObj) : 0;
                    int build = 0;
                    int.TryParse(Convert.ToString(key.GetValue("CurrentBuildNumber", "0")), out build);

                    _winBuild = build;
                    _isWin11 = string.Equals(installType, "Client", StringComparison.OrdinalIgnoreCase)
                               && major == 10
                               && build >= 22000;
                }
            }
            catch
            {
                _isWin11 = false;
            }
        }

        private bool ReadIsClassicActive()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(InprocKeyPath))
                {
                    if (key == null) return false;
                    object val = key.GetValue("", null);
                    return val != null && string.IsNullOrEmpty(Convert.ToString(val));
                }
            }
            catch
            {
                return false;
            }
        }

        private void OnApplyClick(object sender, RoutedEventArgs e)
        {
            if (_isBusy || !_isWin11) return;

            try
            {
                if (_selectedIsClassic)
                {
                    using (RegistryKey key = Registry.CurrentUser.CreateSubKey(InprocKeyPath))
                    {
                        if (key == null)
                        {
                            SetInfoMessage(_lang.InfoRegCreateFailed, true);
                            return;
                        }
                        key.SetValue("", "", RegistryValueKind.String);
                    }
                }
                else
                {
                    Registry.CurrentUser.DeleteSubKeyTree(ClsidKeyPath, false);
                }

                _activeIsClassic = ReadIsClassicActive();
                UpdateActiveBadgeUI();

                string label = _activeIsClassic ? _lang.ClassicTitle : _lang.Win11Title;
                SetInfoMessage(string.Format(_lang.InfoApplied, label), false);
            }
            catch (Exception ex)
            {
                SetInfoMessage(string.Format(_lang.InfoRegError, ex.Message), true);
            }
        }

        private void OnRestartExplorerClick(object sender, RoutedEventArgs e)
        {
            if (_isBusy) return;
            _isBusy = true;
            _applyButton.IsEnabled = false;
            _restartButton.IsEnabled = false;

            _infoBar.Background = new SolidColorBrush(Color.FromRgb(0xF3, 0xF7, 0xFC));
            _infoBar.BorderBrush = new SolidColorBrush(Color.FromRgb(0xDC, 0xE6, 0xF2));
            _infoIconText.Text = "\uE72C";
            _infoIconText.Foreground = new SolidColorBrush(AccentBlue);
            _infoText.Foreground = new SolidColorBrush(TextSecondary);
            _infoText.Text = _lang.InfoRestarting;

            string msgRestartFailed = _lang.InfoRestartFailed;
            string msgRestartErrorFmt = _lang.InfoRestartError;
            string msgRestartSuccess = _lang.InfoRestartSuccess;

            Task.Run(delegate
            {
                string error = null;
                try
                {
                    Process[] explorers = Process.GetProcessesByName("explorer");
                    for (int i = 0; i < explorers.Length; i++)
                    {
                        try
                        {
                            explorers[i].Kill();
                            explorers[i].WaitForExit(3000);
                        }
                        catch
                        {
                            // * Zaten kapanmissa yoksay
                        }
                    }

                    Thread.Sleep(900);

                    // * Windows otomatik baslattiysa cift acma; baslatmadiysa baslat
                    if (Process.GetProcessesByName("explorer").Length == 0)
                    {
                        string explorerPath = System.IO.Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                            "explorer.exe");
                        Process.Start(new ProcessStartInfo(explorerPath) { UseShellExecute = true });
                        Thread.Sleep(800);
                    }

                    if (Process.GetProcessesByName("explorer").Length == 0)
                    {
                        error = msgRestartFailed;
                    }
                }
                catch (Exception ex)
                {
                    error = string.Format(msgRestartErrorFmt, ex.Message);
                }

                Dispatcher.Invoke(delegate
                {
                    _isBusy = false;
                    _applyButton.IsEnabled = _isWin11;
                    _restartButton.IsEnabled = true;

                    if (error != null)
                    {
                        SetInfoMessage(error, true);
                    }
                    else
                    {
                        SetInfoMessage(msgRestartSuccess, false);
                    }
                });
            });
        }
    }
}
