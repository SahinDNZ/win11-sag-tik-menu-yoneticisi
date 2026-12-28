using System;

namespace SagTikDegistir
{
    public sealed class LangPack
    {
        public string Code;
        public string NativeName;
        public string EnglishName;
        public bool IsRtl;

        public string AppTitle;
        public string TooltipMin;
        public string TooltipMax;
        public string TooltipRestore;
        public string TooltipClose;

        public string NavSwitch;
        public string NavLanguage;
        public string NavAbout;

        public string SwitchTitle;
        public string SwitchSubtitle;

        public string Win11Title;
        public string Win11Subtitle;
        public string PreviewCopy;
        public string PreviewPaste;
        public string PreviewRename;
        public string PreviewShowMore;

        public string ClassicTitle;
        public string ClassicSubtitle;
        public string PreviewOpen;
        public string PreviewEdit;
        public string PreviewDelete;
        public string PreviewProperties;

        public string ActiveBadge;
        public string ApplyBtn;
        public string RestartExplorerBtn;
        public string VersionPrefix;

        public string InfoDefault;
        public string InfoUnsupportedOs;
        public string InfoRegCreateFailed;
        public string InfoApplied;
        public string InfoRegError;
        public string InfoRestarting;
        public string InfoRestartFailed;
        public string InfoRestartError;
        public string InfoRestartSuccess;

        public string LangTitle;
        public string LangSubtitle;
        public string LangActiveHint;

        public string AboutTitle;
        public string AboutDevSection;
        public string AboutDevKey;
        public string AboutTechKey;
        public string AboutTechVal;
        public string AboutSysKey;
        public string AboutSysVal;

        public string AboutMethodSection;
        public string AboutMethodIntro;
        public string AboutMethodBullets;

        public string AboutLinksSection;
        public string AboutLink1;
        public string AboutLink2;
        public string AboutLink3;
        public string AboutLink4;
        public string LinkOpenErrorTitle;
        public string LinkOpenErrorPrefix;
    }

    public static class Localization
    {
        public static readonly LangPack[] Languages = BuildLanguages();

        public static LangPack Get(string code)
        {
            if (!string.IsNullOrEmpty(code))
            {
                for (int i = 0; i < Languages.Length; i++)
                {
                    if (string.Equals(Languages[i].Code, code, StringComparison.OrdinalIgnoreCase))
                    {
                        return Languages[i];
                    }
                }
            }
            return Languages[0];
        }

        private static LangPack[] BuildLanguages()
        {
            return new LangPack[]
            {
                // 1. Turkce (Varsayilan)
                new LangPack
                {
                    Code = "tr", NativeName = "Türkçe", EnglishName = "Turkish", IsRtl = false,
                    AppTitle = "Sağ Tık Menü Yöneticisi",
                    TooltipMin = "Simge Durumuna Küçült", TooltipMax = "Ekranı Kapla", TooltipRestore = "Geri Yükle", TooltipClose = "Kapat",
                    NavSwitch = "Değiştir", NavLanguage = "Dil", NavAbout = "Hakkında",
                    SwitchTitle = "Sağ Tık Menü Stilini Seçin",
                    SwitchSubtitle = "Windows 11'in modern görünümü ile klasik menünün işlevselliği arasında kolayca geçiş yapın.",
                    Win11Title = "Windows 11 Yeni Menü",
                    Win11Subtitle = "Modern, yuvarlatılmış köşeler ve daha kompakt bir görünüm.",
                    PreviewCopy = "Kopyala", PreviewPaste = "Yapıştır", PreviewRename = "Yeniden Adlandır", PreviewShowMore = "Daha fazla seçenek göster",
                    ClassicTitle = "Klasik Menü (Windows 10)",
                    ClassicSubtitle = "Geleneksel, düz metin listesi ve tüm seçenekler tek ekranda.",
                    PreviewOpen = "Aç", PreviewEdit = "Düzenle", PreviewDelete = "Sil", PreviewProperties = "Özellikler",
                    ActiveBadge = "Şu anda aktif",
                    ApplyBtn = "Değişiklikleri Uygula",
                    RestartExplorerBtn = "Windows Gezgini'ni Yeniden Başlat",
                    VersionPrefix = "Sürüm",
                    InfoDefault = "Değişikliklerin etkili olması için Windows Gezgini'nin yeniden başlatılması gerekir.",
                    InfoUnsupportedOs = "Bu araç yalnızca Windows 11 (Build 22000+) üzerinde çalışır. Mevcut sistemde değişiklik yapılamaz (Build {0}).",
                    InfoRegCreateFailed = "Kayıt defteri anahtarı oluşturulamadı.",
                    InfoApplied = "{0} uygulandı. Değişikliğin etkili olması için Windows Gezgini'ni yeniden başlatın.",
                    InfoRegError = "Kayıt defteri güncellenemedi: {0}",
                    InfoRestarting = "Windows Gezgini yeniden başlatılıyor...",
                    InfoRestartFailed = "Windows Gezgini otomatik başlatılamadı. Ctrl+Shift+Esc ile explorer.exe başlatabilirsiniz.",
                    InfoRestartError = "Windows Gezgini yeniden başlatılırken hata oluştu: {0}",
                    InfoRestartSuccess = "Windows Gezgini başarıyla yeniden başlatıldı.",
                    LangTitle = "Dil Seçimi",
                    LangSubtitle = "Uygulama arayüzü için tercih ettiğiniz dili seçin.",
                    LangActiveHint = "Seçilen dil anında uygulanır ve bir sonraki açılışta hatırlanır.",
                    AboutTitle = "Hakkında",
                    AboutDevSection = "Geliştirici ve Teknik Altyapı",
                    AboutDevKey = "Geliştirici",
                    AboutTechKey = "Dil & Kütüphane",
                    AboutTechVal = "C# 5 / .NET Framework 4.8 — WPF (Windows Presentation Foundation), harici bağımlılık yok",
                    AboutSysKey = "Sistem Gereksinimi",
                    AboutSysVal = "Yalnızca Windows 11 (Client, Build 22000+) — Kullanım sorumluluğu kullanıcıya aittir.",
                    AboutMethodSection = "Kullanılan Yöntem ve Kodun Geçerliliği",
                    AboutMethodIntro = "Sistem dosyalarına dokunmadan yalnızca geçerli kullanıcı (HKCU) kayıt defterinde değişiklik yapar:",
                    AboutMethodBullets = "• Klasik Menü: InprocServer32 anahtarı boş varsayılan değerle eklenir; Windows.UI.FileExplorer.dll geçersiz kılınır ve Gezgin klasik menüye döner.\n• Windows 11 Yeni Menü: İlgili CLSID anahtarı silinerek modern menü geri yüklenir.\n• Not: Bu geçersiz kılma yöntemi Microsoft tarafından resmi ayar olarak belgelenmemiştir; gelecek Windows 11 güncellemelerinde değişebilir.",
                    AboutLinksSection = "İlgili Resmi Microsoft Dokümantasyonları",
                    AboutLink1 = "Microsoft Windows Developer Blog — Extending the Context Menu and Share Dialog in Windows 11",
                    AboutLink2 = "Microsoft Learn (Win32 COM) — InprocServer32 Kayıt Defteri Anahtarı",
                    AboutLink3 = "Microsoft Learn (Windows Registry) — HKCU\\Software\\Classes ve HKEY_CLASSES_ROOT",
                    AboutLink4 = "Microsoft Learn (.NET Framework 4.8) — WPF (Windows Presentation Foundation) Genel Bakış",
                    LinkOpenErrorTitle = "Hata", LinkOpenErrorPrefix = "Bağlantı açılamadı: "
                },

                // 2. English
                new LangPack
                {
                    Code = "en", NativeName = "English", EnglishName = "English", IsRtl = false,
                    AppTitle = "Context Menu Manager",
                    TooltipMin = "Minimize", TooltipMax = "Maximize", TooltipRestore = "Restore", TooltipClose = "Close",
                    NavSwitch = "Switch", NavLanguage = "Language", NavAbout = "About",
                    SwitchTitle = "Choose Context Menu Style",
                    SwitchSubtitle = "Easily switch between Windows 11's modern look and the full classic menu.",
                    Win11Title = "Windows 11 New Menu",
                    Win11Subtitle = "Modern, rounded corners and a more compact appearance.",
                    PreviewCopy = "Copy", PreviewPaste = "Paste", PreviewRename = "Rename", PreviewShowMore = "Show more options",
                    ClassicTitle = "Classic Menu (Windows 10)",
                    ClassicSubtitle = "Traditional plain list with all options visible on one screen.",
                    PreviewOpen = "Open", PreviewEdit = "Edit", PreviewDelete = "Delete", PreviewProperties = "Properties",
                    ActiveBadge = "Currently active",
                    ApplyBtn = "Apply Changes",
                    RestartExplorerBtn = "Restart Windows Explorer",
                    VersionPrefix = "Version",
                    InfoDefault = "Windows Explorer must be restarted for changes to take effect.",
                    InfoUnsupportedOs = "This tool only works on Windows 11 (Build 22000+). Changes are disabled on this system (Build {0}).",
                    InfoRegCreateFailed = "Failed to create registry key.",
                    InfoApplied = "{0} applied. Restart Windows Explorer for the change to take effect.",
                    InfoRegError = "Could not update registry: {0}",
                    InfoRestarting = "Restarting Windows Explorer...",
                    InfoRestartFailed = "Could not restart Explorer automatically. Press Ctrl+Shift+Esc and run explorer.exe.",
                    InfoRestartError = "Error restarting Windows Explorer: {0}",
                    InfoRestartSuccess = "Windows Explorer restarted successfully.",
                    LangTitle = "Language",
                    LangSubtitle = "Select your preferred display language below.",
                    LangActiveHint = "Changes apply immediately and are remembered next time you open the app.",
                    AboutTitle = "About",
                    AboutDevSection = "Developer & Technical Stack",
                    AboutDevKey = "Developer",
                    AboutTechKey = "Language & Library",
                    AboutTechVal = "C# 5 / .NET Framework 4.8 — WPF (Windows Presentation Foundation), zero external dependencies",
                    AboutSysKey = "System Requirement",
                    AboutSysVal = "Windows 11 only (Client, Build 22000+) — Use at your own risk.",
                    AboutMethodSection = "Method & Validity",
                    AboutMethodIntro = "Modifies only the current user (HKCU) registry without touching system files:",
                    AboutMethodBullets = "• Classic Menu: Adds InprocServer32 with an empty default value to override Windows.UI.FileExplorer.dll and fall back to the classic menu.\n• Windows 11 New Menu: Deletes the CLSID override key to restore the modern menu.\n• Note: This registry override is not officially documented by Microsoft and may change in future Windows 11 updates.",
                    AboutLinksSection = "Related Official Microsoft Documentation",
                    AboutLink1 = "Microsoft Windows Developer Blog — Extending the Context Menu and Share Dialog in Windows 11",
                    AboutLink2 = "Microsoft Learn (Win32 COM) — InprocServer32 Registry Key",
                    AboutLink3 = "Microsoft Learn (Windows Registry) — HKCU\\Software\\Classes and HKEY_CLASSES_ROOT",
                    AboutLink4 = "Microsoft Learn (.NET Framework 4.8) — WPF (Windows Presentation Foundation) Overview",
                    LinkOpenErrorTitle = "Error", LinkOpenErrorPrefix = "Could not open link: "
                },

                // 3. Deutsch (German)
                new LangPack
                {
                    Code = "de", NativeName = "Deutsch", EnglishName = "German", IsRtl = false,
                    AppTitle = "Kontextmenü-Manager",
                    TooltipMin = "Minimieren", TooltipMax = "Maximieren", TooltipRestore = "Wiederherstellen", TooltipClose = "Schließen",
                    NavSwitch = "Wechseln", NavLanguage = "Sprache", NavAbout = "Über",
                    SwitchTitle = "Kontextmenü-Stil wählen",
                    SwitchSubtitle = "Wechseln Sie einfach zwischen dem modernen Windows 11-Design und dem klassischen Menü.",
                    Win11Title = "Windows 11 Neues Menü",
                    Win11Subtitle = "Modern, abgerundete Ecken und eine kompaktere Darstellung.",
                    PreviewCopy = "Kopieren", PreviewPaste = "Einfügen", PreviewRename = "Umbenennen", PreviewShowMore = "Weitere Optionen anzeigen",
                    ClassicTitle = "Klassisches Menü (Windows 10)",
                    ClassicSubtitle = "Traditionelle Liste mit allen Optionen auf einen Blick.",
                    PreviewOpen = "Öffnen", PreviewEdit = "Bearbeiten", PreviewDelete = "Löschen", PreviewProperties = "Eigenschaften",
                    ActiveBadge = "Derzeit aktiv",
                    ApplyBtn = "Änderungen anwenden",
                    RestartExplorerBtn = "Windows-Explorer neu starten",
                    VersionPrefix = "Version",
                    InfoDefault = "Der Windows-Explorer muss neu gestartet werden, damit Änderungen wirksam werden.",
                    InfoUnsupportedOs = "Dieses Tool funktioniert nur unter Windows 11 (Build 22000+). Auf diesem System deaktiviert (Build {0}).",
                    InfoRegCreateFailed = "Registrierungsschlüssel konnte nicht erstellt werden.",
                    InfoApplied = "{0} angewendet. Starten Sie den Windows-Explorer neu, um die Änderung zu aktivieren.",
                    InfoRegError = "Registrierung konnte nicht aktualisiert werden: {0}",
                    InfoRestarting = "Windows-Explorer wird neu gestartet...",
                    InfoRestartFailed = "Explorer konnte nicht automatisch gestartet werden. Starten Sie explorer.exe über Strg+Umschalt+Esc.",
                    InfoRestartError = "Fehler beim Neustarten des Windows-Explorers: {0}",
                    InfoRestartSuccess = "Windows-Explorer erfolgreich neu gestartet.",
                    LangTitle = "Sprache",
                    LangSubtitle = "Wählen Sie Ihre bevorzugte Anzeigesprache unten aus.",
                    LangActiveHint = "Die ausgewählte Sprache wird sofort angewendet und gespeichert.",
                    AboutTitle = "Über",
                    AboutDevSection = "Entwickler & Technik",
                    AboutDevKey = "Entwickler",
                    AboutTechKey = "Sprache & Bibliothek",
                    AboutTechVal = "C# 5 / .NET Framework 4.8 — WPF (Windows Presentation Foundation), keine externen Abhängigkeiten",
                    AboutSysKey = "Systemanforderung",
                    AboutSysVal = "Nur Windows 11 (Client, Build 22000+) — Nutzung auf eigene Verantwortung.",
                    AboutMethodSection = "Methode & Gültigkeit",
                    AboutMethodIntro = "Ändert nur die Registrierung des aktuellen Benutzers (HKCU), ohne Systemdateien anzutasten:",
                    AboutMethodBullets = "• Klassisches Menü: Fügt InprocServer32 mit leerem Standardwert hinzu, um Windows.UI.FileExplorer.dll zu überschreiben.\n• Windows 11 Neues Menü: Löscht den CLSID-Schlüssel, um das moderne Menü wiederherzustellen.\n• Hinweis: Diese Methode ist von Microsoft nicht offiziell dokumentiert und kann sich mit künftigen Updates ändern.",
                    AboutLinksSection = "Verwandte offizielle Microsoft-Dokumentation",
                    AboutLink1 = "Microsoft Windows Developer Blog — Extending the Context Menu and Share Dialog in Windows 11",
                    AboutLink2 = "Microsoft Learn (Win32 COM) — InprocServer32-Registrierungsschlüssel",
                    AboutLink3 = "Microsoft Learn (Windows Registry) — HKCU\\Software\\Classes und HKEY_CLASSES_ROOT",
                    AboutLink4 = "Microsoft Learn (.NET Framework 4.8) — WPF-Übersicht",
                    LinkOpenErrorTitle = "Fehler", LinkOpenErrorPrefix = "Link konnte nicht geöffnet werden: "
                },

                // 4. Русский (Russian)
                new LangPack
                {
                    Code = "ru", NativeName = "Русский", EnglishName = "Russian", IsRtl = false,
                    AppTitle = "Менеджер контекстного меню",
                    TooltipMin = "Свернуть", TooltipMax = "Развернуть", TooltipRestore = "Восстановить", TooltipClose = "Закрыть",
                    NavSwitch = "Переключить", NavLanguage = "Язык", NavAbout = "О программе",
                    SwitchTitle = "Выберите стиль контекстного меню",
                    SwitchSubtitle = "Легко переключайтесь между современным видом Windows 11 и классическим меню.",
                    Win11Title = "Новое меню Windows 11",
                    Win11Subtitle = "Современный вид, скруглённые углы и компактное расположение.",
                    PreviewCopy = "Копировать", PreviewPaste = "Вставить", PreviewRename = "Переименовать", PreviewShowMore = "Показать дополнительные параметры",
                    ClassicTitle = "Классическое меню (Windows 10)",
                    ClassicSubtitle = "Традиционный список со всеми пунктами на одном экране.",
                    PreviewOpen = "Открыть", PreviewEdit = "Изменить", PreviewDelete = "Удалить", PreviewProperties = "Свойства",
                    ActiveBadge = "Сейчас активно",
                    ApplyBtn = "Применить изменения",
                    RestartExplorerBtn = "Перезапустить Проводник",
                    VersionPrefix = "Версия",
                    InfoDefault = "Для вступления изменений в силу необходимо перезапустить Проводник Windows.",
                    InfoUnsupportedOs = "Эта программа работает только в Windows 11 (сборка 22000+). Изменения отключены (сборка {0}).",
                    InfoRegCreateFailed = "Не удалось создать раздел реестра.",
                    InfoApplied = "Применено: {0}. Перезапустите Проводник Windows для активации.",
                    InfoRegError = "Не удалось обновить реестр: {0}",
                    InfoRestarting = "Перезапуск Проводника Windows...",
                    InfoRestartFailed = "Не удалось автоматически запустить Проводник. Запустите explorer.exe через Ctrl+Shift+Esc.",
                    InfoRestartError = "Ошибка перезапуска Проводника Windows: {0}",
                    InfoRestartSuccess = "Проводник Windows успешно перезапущен.",
                    LangTitle = "Выбор языка",
                    LangSubtitle = "Выберите предпочитаемый язык интерфейса ниже.",
                    LangActiveHint = "Язык применяется мгновенно и сохраняется при следующем запуске.",
                    AboutTitle = "О программе",
                    AboutDevSection = "Разработчик и технологии",
                    AboutDevKey = "Разработчик",
                    AboutTechKey = "Язык и библиотека",
                    AboutTechVal = "C# 5 / .NET Framework 4.8 — WPF (Windows Presentation Foundation), без внешних зависимостей",
                    AboutSysKey = "Требования",
                    AboutSysVal = "Только Windows 11 (Client, сборка 22000+) — Использование на ваш страх и риск.",
                    AboutMethodSection = "Метод и обоснованность",
                    AboutMethodIntro = "Изменяет только реестр текущего пользователя (HKCU), не затрагивая системные файлы:",
                    AboutMethodBullets = "• Классическое меню: Создаёт раздел InprocServer32 с пустым значением по умолчанию, переопределяя Windows.UI.FileExplorer.dll.\n• Новое меню Windows 11: Удаляет раздел CLSID, возвращая современное меню.\n• Примечание: Этот способ не является официально документированной настройкой Microsoft и может измениться в будущих обновлениях.",
                    AboutLinksSection = "Официальная документация Microsoft",
                    AboutLink1 = "Microsoft Windows Developer Blog — Extending the Context Menu and Share Dialog in Windows 11",
                    AboutLink2 = "Microsoft Learn (Win32 COM) — Раздел реестра InprocServer32",
                    AboutLink3 = "Microsoft Learn (Windows Registry) — HKCU\\Software\\Classes и HKEY_CLASSES_ROOT",
                    AboutLink4 = "Microsoft Learn (.NET Framework 4.8) — Обзор WPF",
                    LinkOpenErrorTitle = "Ошибка", LinkOpenErrorPrefix = "Не удалось открыть ссылку: "
                },

                // 5. العربية (Arabic - RTL)
                new LangPack
                {
                    Code = "ar", NativeName = "العربية", EnglishName = "Arabic", IsRtl = true,
                    AppTitle = "مدير قائمة النقر بزر الفأرة الأيمن",
                    TooltipMin = "تصغير", TooltipMax = "تكبير", TooltipRestore = "استعادة", TooltipClose = "إغلاق",
                    NavSwitch = "تبديل", NavLanguage = "اللغة", NavAbout = "حول",
                    SwitchTitle = "اختر نمط قائمة النقر الأيمن",
                    SwitchSubtitle = "تنقل بسهولة بين المظهر الحديث لنظام Windows 11 والقائمة الكلاسيكية الكاملة.",
                    Win11Title = "قائمة Windows 11 الجديدة",
                    Win11Subtitle = "تصميم عصري بحواف دائرية ومظهر أكثر إيجازاً.",
                    PreviewCopy = "نسخ", PreviewPaste = "لصق", PreviewRename = "إعادة تسمية", PreviewShowMore = "إظهار مزيد من الخيارات",
                    ClassicTitle = "القائمة الكلاسيكية (Windows 10)",
                    ClassicSubtitle = "قائمة نصية تقليدية تعرض جميع الخيارات في شاشة واحدة.",
                    PreviewOpen = "فتح", PreviewEdit = "تحرير", PreviewDelete = "حذف", PreviewProperties = "خصائص",
                    ActiveBadge = "نشط حالياً",
                    ApplyBtn = "تطبيق التغييرات",
                    RestartExplorerBtn = "إعادة تشغيل مستكشف Windows",
                    VersionPrefix = "الإصدار",
                    InfoDefault = "يجب إعادة تشغيل مستكشف Windows حتى تصبح التغييرات سارية المفعول.",
                    InfoUnsupportedOs = "تعمل هذه الأداة على Windows 11 فقط (الإصدار 22000+). تم تعطيل التغييرات على هذا النظام (Build {0}).",
                    InfoRegCreateFailed = "تعذر إنشاء مفتاح السجل.",
                    InfoApplied = "تم تطبيق {0}. أعد تشغيل مستكشف Windows لتفعيل التغيير.",
                    InfoRegError = "تعذر تحديث السجل: {0}",
                    InfoRestarting = "جارٍ إعادة تشغيل مستكشف Windows...",
                    InfoRestartFailed = "تعذر تشغيل المستكشف تلقائياً. استخدم Ctrl+Shift+Esc لتشغيل explorer.exe.",
                    InfoRestartError = "حدث خطأ أثناء إعادة تشغيل مستكشف Windows: {0}",
                    InfoRestartSuccess = "تمت إعادة تشغيل مستكشف Windows بنجاح.",
                    LangTitle = "اختيار اللغة",
                    LangSubtitle = "اختر لغة الواجهة المفضلة لديك أدناه.",
                    LangActiveHint = "يتم تطبيق اللغة فوراً وحفظها للمرة القادمة.",
                    AboutTitle = "حول",
                    AboutDevSection = "المطور والبنية التقنية",
                    AboutDevKey = "المطور",
                    AboutTechKey = "اللغة والمكتبة",
                    AboutTechVal = "C# 5 / .NET Framework 4.8 — WPF (Windows Presentation Foundation)، بدون مكتبات خارجية",
                    AboutSysKey = "متطلبات النظام",
                    AboutSysVal = "Windows 11 فقط (Client، إصدار 22000+) — الاستخدام على مسؤولية المستخدم.",
                    AboutMethodSection = "الطريقة وصحة الكود",
                    AboutMethodIntro = "يعدّل سجل المستخدم الحالي فقط (HKCU) دون المساس بملفات النظام:",
                    AboutMethodBullets = "• القائمة الكلاسيكية: إضافة InprocServer32 بقيمة افتراضية فارغة لتجاوز Windows.UI.FileExplorer.dll والعودة للقائمة الكلاسيكية.\n• قائمة Windows 11 الجديدة: حذف مفتاح CLSID لاستعادة القائمة الحديثة.\n• ملاحظة: هذه الطريقة غير موثقة رسمياً من Microsoft وقد تتغير في التحديثات المستقبلية.",
                    AboutLinksSection = "وثائق Microsoft الرسمية ذات الصلة",
                    AboutLink1 = "Microsoft Windows Developer Blog — Extending the Context Menu and Share Dialog in Windows 11",
                    AboutLink2 = "Microsoft Learn (Win32 COM) — مفتاح السجل InprocServer32",
                    AboutLink3 = "Microsoft Learn (Windows Registry) — HKCU\\Software\\Classes و HKEY_CLASSES_ROOT",
                    AboutLink4 = "Microsoft Learn (.NET Framework 4.8) — نظرة عامة على WPF",
                    LinkOpenErrorTitle = "خطأ", LinkOpenErrorPrefix = "تعذر فتح الرابط: "
                },

                // 6. 简体中文 (Chinese Simplified)
                new LangPack
                {
                    Code = "zh", NativeName = "简体中文", EnglishName = "Chinese", IsRtl = false,
                    AppTitle = "右键菜单管理器",
                    TooltipMin = "最小化", TooltipMax = "最大化", TooltipRestore = "还原", TooltipClose = "关闭",
                    NavSwitch = "切换", NavLanguage = "语言", NavAbout = "关于",
                    SwitchTitle = "选择右键菜单样式",
                    SwitchSubtitle = "在 Windows 11 现代外观与经典完整菜单之间轻松切换。",
                    Win11Title = "Windows 11 新版菜单",
                    Win11Subtitle = "现代圆角设计，界面更加紧凑简洁。",
                    PreviewCopy = "复制", PreviewPaste = "粘贴", PreviewRename = "重命名", PreviewShowMore = "显示更多选项",
                    ClassicTitle = "经典菜单 (Windows 10)",
                    ClassicSubtitle = "传统纯文本列表，所有选项一屏显示。",
                    PreviewOpen = "打开", PreviewEdit = "编辑", PreviewDelete = "删除", PreviewProperties = "属性",
                    ActiveBadge = "当前已启用",
                    ApplyBtn = "应用更改",
                    RestartExplorerBtn = "重启 Windows 资源管理器",
                    VersionPrefix = "版本",
                    InfoDefault = "需要重启 Windows 资源管理器才能使更改生效。",
                    InfoUnsupportedOs = "此工具仅支持 Windows 11 (Build 22000+)。当前系统已禁用更改 (Build {0})。",
                    InfoRegCreateFailed = "无法创建注册表项。",
                    InfoApplied = "已应用 {0}。请重启 Windows 资源管理器以使更改生效。",
                    InfoRegError = "无法更新注册表：{0}",
                    InfoRestarting = "正在重启 Windows 资源管理器...",
                    InfoRestartFailed = "无法自动启动资源管理器。请按 Ctrl+Shift+Esc 手动运行 explorer.exe。",
                    InfoRestartError = "重启 Windows 资源管理器时出错：{0}",
                    InfoRestartSuccess = "Windows 资源管理器已成功重启。",
                    LangTitle = "语言设置",
                    LangSubtitle = "请在下方选择您偏好的界面语言。",
                    LangActiveHint = "所选语言立即生效，并在下次启动时自动记住。",
                    AboutTitle = "关于",
                    AboutDevSection = "开发者与技术架构",
                    AboutDevKey = "开发者",
                    AboutTechKey = "语言与框架",
                    AboutTechVal = "C# 5 / .NET Framework 4.8 — WPF (Windows Presentation Foundation)，零外部依赖",
                    AboutSysKey = "系统要求",
                    AboutSysVal = "仅限 Windows 11 (Client, Build 22000+) — 使用风险由用户自行承担。",
                    AboutMethodSection = "实现原理与有效性",
                    AboutMethodIntro = "不修改任何系统文件，仅修改当前用户 (HKCU) 注册表：",
                    AboutMethodBullets = "• 经典菜单：添加默认值为空的 InprocServer32 项，覆盖 Windows.UI.FileExplorer.dll 以恢复经典菜单。\n• Windows 11 新版菜单：删除该 CLSID 项即可恢复现代菜单。\n• 注意：此注册表覆盖方式并非 Microsoft 官方文档支持设置，未来更新可能会改变此行为。",
                    AboutLinksSection = "相关 Microsoft 官方文档",
                    AboutLink1 = "Microsoft Windows Developer Blog — Extending the Context Menu and Share Dialog in Windows 11",
                    AboutLink2 = "Microsoft Learn (Win32 COM) — InprocServer32 注册表项",
                    AboutLink3 = "Microsoft Learn (Windows Registry) — HKCU\\Software\\Classes 与 HKEY_CLASSES_ROOT",
                    AboutLink4 = "Microsoft Learn (.NET Framework 4.8) — WPF 概述",
                    LinkOpenErrorTitle = "错误", LinkOpenErrorPrefix = "无法打开链接："
                },

                // 7. 日本語 (Japanese)
                new LangPack
                {
                    Code = "ja", NativeName = "日本語", EnglishName = "Japanese", IsRtl = false,
                    AppTitle = "右クリックメニュー管理",
                    TooltipMin = "最小化", TooltipMax = "最大化", TooltipRestore = "元に戻す", TooltipClose = "閉じる",
                    NavSwitch = "切替", NavLanguage = "言語", NavAbout = "このアプリについて",
                    SwitchTitle = "右クリックメニューのスタイルを選択",
                    SwitchSubtitle = "Windows 11 のモダンな外観とクラシックメニューを簡単に切り替えられます。",
                    Win11Title = "Windows 11 新メニュー",
                    Win11Subtitle = "角丸のモダンなデザインでコンパクトな表示。",
                    PreviewCopy = "コピー", PreviewPaste = "貼り付け", PreviewRename = "名前の変更", PreviewShowMore = "その他のオプションを表示",
                    ClassicTitle = "クラシックメニュー (Windows 10)",
                    ClassicSubtitle = "すべての項目を一覧表示する従来のメニュー。",
                    PreviewOpen = "開く", PreviewEdit = "編集", PreviewDelete = "削除", PreviewProperties = "プロパティ",
                    ActiveBadge = "現在有効",
                    ApplyBtn = "変更を適用",
                    RestartExplorerBtn = "エクスプローラーを再起動",
                    VersionPrefix = "バージョン",
                    InfoDefault = "変更を反映するには Windows エクスプローラーの再起動が必要です。",
                    InfoUnsupportedOs = "このツールは Windows 11 (Build 22000+) 専用です。現在のシステムでは変更できません (Build {0})。",
                    InfoRegCreateFailed = "レジストリキーを作成できませんでした。",
                    InfoApplied = "{0} を適用しました。反映するにはエクスプローラーを再起動してください。",
                    InfoRegError = "レジストリの更新に失敗しました: {0}",
                    InfoRestarting = "Windows エクスプローラーを再起動しています...",
                    InfoRestartFailed = "エクスプローラーを自動起動できませんでした。Ctrl+Shift+Esc から explorer.exe を起動してください。",
                    InfoRestartError = "エクスプローラーの再起動中にエラーが発生しました: {0}",
                    InfoRestartSuccess = "Windows エクスプローラーを再起動しました。",
                    LangTitle = "言語設定",
                    LangSubtitle = "下から表示言語を選択してください。",
                    LangActiveHint = "選択した言語はすぐに反映され、次回起動時も保持されます。",
                    AboutTitle = "このアプリについて",
                    AboutDevSection = "開発者・技術構成",
                    AboutDevKey = "開発者",
                    AboutTechKey = "言語・ライブラリ",
                    AboutTechVal = "C# 5 / .NET Framework 4.8 — WPF (Windows Presentation Foundation)、外部依存なし",
                    AboutSysKey = "動作環境",
                    AboutSysVal = "Windows 11 専用 (Client, Build 22000+) — ご利用は自己責任でお願いします。",
                    AboutMethodSection = "仕組みと有効性",
                    AboutMethodIntro = "システムファイルは変更せず、現在のユーザー (HKCU) のレジストリのみを変更します:",
                    AboutMethodBullets = "• クラシックメニュー: 既定値が空の InprocServer32 キーを追加し、Windows.UI.FileExplorer.dll を上書きします。\n• Windows 11 新メニュー: 該当する CLSID キーを削除して元のモダンメニューに戻します。\n• 注意: このレジストリ上書き方法は Microsoft の公式設定ではなく、今後のアップデートで変更される可能性があります。",
                    AboutLinksSection = "関連する Microsoft 公式ドキュメント",
                    AboutLink1 = "Microsoft Windows Developer Blog — Extending the Context Menu and Share Dialog in Windows 11",
                    AboutLink2 = "Microsoft Learn (Win32 COM) — InprocServer32 レジストリキー",
                    AboutLink3 = "Microsoft Learn (Windows Registry) — HKCU\\Software\\Classes と HKEY_CLASSES_ROOT",
                    AboutLink4 = "Microsoft Learn (.NET Framework 4.8) — WPF の概要",
                    LinkOpenErrorTitle = "エラー", LinkOpenErrorPrefix = "リンクを開けませんでした: "
                },

                // 8. Português (Portuguese)
                new LangPack
                {
                    Code = "pt", NativeName = "Português", EnglishName = "Portuguese", IsRtl = false,
                    AppTitle = "Gerenciador de Menu de Contexto",
                    TooltipMin = "Minimizar", TooltipMax = "Maximizar", TooltipRestore = "Restaurar", TooltipClose = "Fechar",
                    NavSwitch = "Alternar", NavLanguage = "Idioma", NavAbout = "Sobre",
                    SwitchTitle = "Escolha o estilo do menu de contexto",
                    SwitchSubtitle = "Alterne facilmente entre o visual moderno do Windows 11 e o menu clássico completo.",
                    Win11Title = "Novo Menu do Windows 11",
                    Win11Subtitle = "Moderno, cantos arredondados e visual mais compacto.",
                    PreviewCopy = "Copiar", PreviewPaste = "Colar", PreviewRename = "Renomear", PreviewShowMore = "Mostrar mais opções",
                    ClassicTitle = "Menu Clássico (Windows 10)",
                    ClassicSubtitle = "Lista tradicional com todas as opções em uma única tela.",
                    PreviewOpen = "Abrir", PreviewEdit = "Editar", PreviewDelete = "Excluir", PreviewProperties = "Propriedades",
                    ActiveBadge = "Ativo no momento",
                    ApplyBtn = "Aplicar Alterações",
                    RestartExplorerBtn = "Reiniciar o Windows Explorer",
                    VersionPrefix = "Versão",
                    InfoDefault = "É necessário reiniciar o Windows Explorer para que as alterações entrem em vigor.",
                    InfoUnsupportedOs = "Esta ferramenta funciona apenas no Windows 11 (Build 22000+). Desativada neste sistema (Build {0}).",
                    InfoRegCreateFailed = "Não foi possível criar a chave do registro.",
                    InfoApplied = "{0} aplicado. Reinicie o Windows Explorer para ativar a alteração.",
                    InfoRegError = "Não foi possível atualizar o registro: {0}",
                    InfoRestarting = "Reiniciando o Windows Explorer...",
                    InfoRestartFailed = "Não foi possível iniciar o Explorer automaticamente. Use Ctrl+Shift+Esc para executar explorer.exe.",
                    InfoRestartError = "Erro ao reiniciar o Windows Explorer: {0}",
                    InfoRestartSuccess = "Windows Explorer reiniciado com sucesso.",
                    LangTitle = "Idioma",
                    LangSubtitle = "Selecione o idioma preferido abaixo.",
                    LangActiveHint = "O idioma selecionado é aplicado imediatamente e salvo para o próximo uso.",
                    AboutTitle = "Sobre",
                    AboutDevSection = "Desenvolvedor e Tecnologia",
                    AboutDevKey = "Desenvolvedor",
                    AboutTechKey = "Linguagem e Biblioteca",
                    AboutTechVal = "C# 5 / .NET Framework 4.8 — WPF (Windows Presentation Foundation), sem dependências externas",
                    AboutSysKey = "Requisito do Sistema",
                    AboutSysVal = "Somente Windows 11 (Client, Build 22000+) — Use por sua própria conta e risco.",
                    AboutMethodSection = "Método e Validade",
                    AboutMethodIntro = "Altera apenas o registro do usuário atual (HKCU) sem modificar arquivos do sistema:",
                    AboutMethodBullets = "• Menu Clássico: Adiciona InprocServer32 com valor padrão vazio para substituir Windows.UI.FileExplorer.dll.\n• Novo Menu do Windows 11: Remove a chave CLSID para restaurar o menu moderno.\n• Nota: Este método não é documentado oficialmente pela Microsoft e pode mudar em atualizações futuras.",
                    AboutLinksSection = "Documentação Oficial Relacionada da Microsoft",
                    AboutLink1 = "Microsoft Windows Developer Blog — Extending the Context Menu and Share Dialog in Windows 11",
                    AboutLink2 = "Microsoft Learn (Win32 COM) — Chave de Registro InprocServer32",
                    AboutLink3 = "Microsoft Learn (Windows Registry) — HKCU\\Software\\Classes e HKEY_CLASSES_ROOT",
                    AboutLink4 = "Microsoft Learn (.NET Framework 4.8) — Visão geral do WPF",
                    LinkOpenErrorTitle = "Erro", LinkOpenErrorPrefix = "Não foi possível abrir o link: "
                },

                // 9. Español (Spanish - Secilen 1)
                new LangPack
                {
                    Code = "es", NativeName = "Español", EnglishName = "Spanish", IsRtl = false,
                    AppTitle = "Gestor del Menú Contextual",
                    TooltipMin = "Minimizar", TooltipMax = "Maximizar", TooltipRestore = "Restaurar", TooltipClose = "Cerrar",
                    NavSwitch = "Cambiar", NavLanguage = "Idioma", NavAbout = "Acerca de",
                    SwitchTitle = "Elige el estilo del menú contextual",
                    SwitchSubtitle = "Cambia fácilmente entre el aspecto moderno de Windows 11 y el menú clásico completo.",
                    Win11Title = "Menú Nuevo de Windows 11",
                    Win11Subtitle = "Moderno, esquinas redondeadas y aspecto más compacto.",
                    PreviewCopy = "Copiar", PreviewPaste = "Pegar", PreviewRename = "Cambiar nombre", PreviewShowMore = "Mostrar más opciones",
                    ClassicTitle = "Menú Clásico (Windows 10)",
                    ClassicSubtitle = "Lista tradicional con todas las opciones en una sola pantalla.",
                    PreviewOpen = "Abrir", PreviewEdit = "Editar", PreviewDelete = "Eliminar", PreviewProperties = "Propiedades",
                    ActiveBadge = "Activo ahora",
                    ApplyBtn = "Aplicar Cambios",
                    RestartExplorerBtn = "Reiniciar el Explorador de Windows",
                    VersionPrefix = "Versión",
                    InfoDefault = "Es necesario reiniciar el Explorador de Windows para aplicar los cambios.",
                    InfoUnsupportedOs = "Esta herramienta solo funciona en Windows 11 (Build 22000+). Deshabilitada en este sistema (Build {0}).",
                    InfoRegCreateFailed = "No se pudo crear la clave del registro.",
                    InfoApplied = "{0} aplicado. Reinicia el Explorador de Windows para ver el cambio.",
                    InfoRegError = "No se pudo actualizar el registro: {0}",
                    InfoRestarting = "Reiniciando el Explorador de Windows...",
                    InfoRestartFailed = "No se pudo iniciar el Explorador automáticamente. Pulsa Ctrl+Shift+Esc y ejecuta explorer.exe.",
                    InfoRestartError = "Error al reiniciar el Explorador de Windows: {0}",
                    InfoRestartSuccess = "Explorador de Windows reiniciado correctamente.",
                    LangTitle = "Idioma",
                    LangSubtitle = "Selecciona tu idioma preferido abajo.",
                    LangActiveHint = "El idioma se aplica al instante y se recuerda en el próximo inicio.",
                    AboutTitle = "Acerca de",
                    AboutDevSection = "Desarrollador y Tecnología",
                    AboutDevKey = "Desarrollador",
                    AboutTechKey = "Lenguaje y Biblioteca",
                    AboutTechVal = "C# 5 / .NET Framework 4.8 — WPF (Windows Presentation Foundation), sin dependencias externas",
                    AboutSysKey = "Requisitos",
                    AboutSysVal = "Solo Windows 11 (Client, Build 22000+) — Uso bajo responsabilidad del usuario.",
                    AboutMethodSection = "Método y Validez",
                    AboutMethodIntro = "Solo modifica el registro del usuario actual (HKCU) sin tocar archivos del sistema:",
                    AboutMethodBullets = "• Menú Clásico: Crea InprocServer32 con valor predeterminado vacío para anular Windows.UI.FileExplorer.dll.\n• Menú Nuevo de Windows 11: Elimina la clave CLSID para restaurar el menú moderno.\n• Nota: Este método no está documentado oficialmente por Microsoft y puede cambiar en futuras actualizaciones.",
                    AboutLinksSection = "Documentación Oficial Relacionada de Microsoft",
                    AboutLink1 = "Microsoft Windows Developer Blog — Extending the Context Menu and Share Dialog in Windows 11",
                    AboutLink2 = "Microsoft Learn (Win32 COM) — Clave de registro InprocServer32",
                    AboutLink3 = "Microsoft Learn (Windows Registry) — HKCU\\Software\\Classes y HKEY_CLASSES_ROOT",
                    AboutLink4 = "Microsoft Learn (.NET Framework 4.8) — Descripción general de WPF",
                    LinkOpenErrorTitle = "Error", LinkOpenErrorPrefix = "No se pudo abrir el enlace: "
                },

                // 10. Français (French - Secilen 2)
                new LangPack
                {
                    Code = "fr", NativeName = "Français", EnglishName = "French", IsRtl = false,
                    AppTitle = "Gestionnaire du Menu Contextuel",
                    TooltipMin = "Réduire", TooltipMax = "Agrandir", TooltipRestore = "Restaurer", TooltipClose = "Fermer",
                    NavSwitch = "Changer", NavLanguage = "Langue", NavAbout = "À propos",
                    SwitchTitle = "Choisir le style du menu contextuel",
                    SwitchSubtitle = "Basculez facilement entre l'apparence moderne de Windows 11 et le menu classique.",
                    Win11Title = "Nouveau Menu Windows 11",
                    Win11Subtitle = "Moderne, coins arrondis et affichage plus compact.",
                    PreviewCopy = "Copier", PreviewPaste = "Coller", PreviewRename = "Renommer", PreviewShowMore = "Afficher plus d'options",
                    ClassicTitle = "Menu Classique (Windows 10)",
                    ClassicSubtitle = "Liste traditionnelle avec toutes les options sur un seul écran.",
                    PreviewOpen = "Ouvrir", PreviewEdit = "Modifier", PreviewDelete = "Supprimer", PreviewProperties = "Propriétés",
                    ActiveBadge = "Actuellement actif",
                    ApplyBtn = "Appliquer les modifications",
                    RestartExplorerBtn = "Redémarrer l'Explorateur Windows",
                    VersionPrefix = "Version",
                    InfoDefault = "L'Explorateur Windows doit être redémarré pour que les modifications prennent effet.",
                    InfoUnsupportedOs = "Cet outil fonctionne uniquement sur Windows 11 (Build 22000+). Désactivé sur ce système (Build {0}).",
                    InfoRegCreateFailed = "Impossible de créer la clé de registre.",
                    InfoApplied = "{0} appliqué. Redémarrez l'Explorateur Windows pour activer le changement.",
                    InfoRegError = "Impossible de mettre à jour le registre : {0}",
                    InfoRestarting = "Redémarrage de l'Explorateur Windows...",
                    InfoRestartFailed = "Impossible de relancer l'Explorateur automatiquement. Utilisez Ctrl+Maj+Échap pour lancer explorer.exe.",
                    InfoRestartError = "Erreur lors du redémarrage de l'Explorateur : {0}",
                    InfoRestartSuccess = "Explorateur Windows redémarré avec succès.",
                    LangTitle = "Langue",
                    LangSubtitle = "Choisissez votre langue d'affichage ci-dessous.",
                    LangActiveHint = "La langue sélectionnée s'applique immédiatement et est mémorisée.",
                    AboutTitle = "À propos",
                    AboutDevSection = "Développeur et Architecture",
                    AboutDevKey = "Développeur",
                    AboutTechKey = "Langage et Bibliothèque",
                    AboutTechVal = "C# 5 / .NET Framework 4.8 — WPF (Windows Presentation Foundation), aucune dépendance externe",
                    AboutSysKey = "Configuration requise",
                    AboutSysVal = "Windows 11 uniquement (Client, Build 22000+) — Utilisation aux risques de l'utilisateur.",
                    AboutMethodSection = "Méthode et Validité",
                    AboutMethodIntro = "Modifie uniquement le registre de l'utilisateur actuel (HKCU) sans toucher aux fichiers système :",
                    AboutMethodBullets = "• Menu Classique : Ajoute InprocServer32 avec une valeur par défaut vide pour remplacer Windows.UI.FileExplorer.dll.\n• Nouveau Menu Windows 11 : Supprime la clé CLSID pour restaurer le menu moderne.\n• Note : Cette méthode n'est pas officiellement documentée par Microsoft et peut évoluer lors de futures mises à jour.",
                    AboutLinksSection = "Documentation Officielle Microsoft Associée",
                    AboutLink1 = "Microsoft Windows Developer Blog — Extending the Context Menu and Share Dialog in Windows 11",
                    AboutLink2 = "Microsoft Learn (Win32 COM) — Clé de registre InprocServer32",
                    AboutLink3 = "Microsoft Learn (Windows Registry) — HKCU\\Software\\Classes et HKEY_CLASSES_ROOT",
                    AboutLink4 = "Microsoft Learn (.NET Framework 4.8) — Vue d'ensemble de WPF",
                    LinkOpenErrorTitle = "Erreur", LinkOpenErrorPrefix = "Impossible d'ouvrir le lien : "
                },

                // 11. Italiano (Italian - Secilen 3)
                new LangPack
                {
                    Code = "it", NativeName = "Italiano", EnglishName = "Italian", IsRtl = false,
                    AppTitle = "Gestore Menu Contestuale",
                    TooltipMin = "Riduci a icona", TooltipMax = "Ingrandisci", TooltipRestore = "Ripristina", TooltipClose = "Chiudi",
                    NavSwitch = "Cambia", NavLanguage = "Lingua", NavAbout = "Informazioni",
                    SwitchTitle = "Scegli lo stile del menu contestuale",
                    SwitchSubtitle = "Passa facilmente dal design moderno di Windows 11 al menu classico completo.",
                    Win11Title = "Nuovo Menu Windows 11",
                    Win11Subtitle = "Moderno, angoli arrotondati e aspetto più compatto.",
                    PreviewCopy = "Copia", PreviewPaste = "Incolla", PreviewRename = "Rinomina", PreviewShowMore = "Mostra altre opzioni",
                    ClassicTitle = "Menu Classico (Windows 10)",
                    ClassicSubtitle = "Elenco tradizionale con tutte le opzioni in un'unica schermata.",
                    PreviewOpen = "Apri", PreviewEdit = "Modifica", PreviewDelete = "Elimina", PreviewProperties = "Proprietà",
                    ActiveBadge = "Attualmente attivo",
                    ApplyBtn = "Applica Modifiche",
                    RestartExplorerBtn = "Riavvia Esplora file",
                    VersionPrefix = "Versione",
                    InfoDefault = "È necessario riavviare Esplora file per applicare le modifiche.",
                    InfoUnsupportedOs = "Questo strumento funziona solo su Windows 11 (Build 22000+). Disabilitato su questo sistema (Build {0}).",
                    InfoRegCreateFailed = "Impossibile creare la chiave di registro.",
                    InfoApplied = "{0} applicato. Riavvia Esplora file per rendere effettiva la modifica.",
                    InfoRegError = "Impossibile aggiornare il registro: {0}",
                    InfoRestarting = "Riavvio di Esplora file in corso...",
                    InfoRestartFailed = "Impossibile avviare Esplora file automaticamente. Premi Ctrl+Maiusc+Esc ed esegui explorer.exe.",
                    InfoRestartError = "Errore durante il riavvio di Esplora file: {0}",
                    InfoRestartSuccess = "Esplora file riavviato correttamente.",
                    LangTitle = "Lingua",
                    LangSubtitle = "Seleziona la lingua preferita qui sotto.",
                    LangActiveHint = "La lingua selezionata viene applicata subito e salvata.",
                    AboutTitle = "Informazioni",
                    AboutDevSection = "Sviluppatore e Tecnologia",
                    AboutDevKey = "Sviluppatore",
                    AboutTechKey = "Linguaggio e Libreria",
                    AboutTechVal = "C# 5 / .NET Framework 4.8 — WPF (Windows Presentation Foundation), nessuna dipendenza esterna",
                    AboutSysKey = "Requisiti",
                    AboutSysVal = "Solo Windows 11 (Client, Build 22000+) — Uso a proprio rischio.",
                    AboutMethodSection = "Metodo e Validità",
                    AboutMethodIntro = "Modifica solo il registro dell'utente corrente (HKCU) senza toccare i file di sistema:",
                    AboutMethodBullets = "• Menu Classico: Aggiunge InprocServer32 con valore predefinito vuoto per sostituire Windows.UI.FileExplorer.dll.\n• Nuovo Menu Windows 11: Elimina la chiave CLSID per ripristinare il menu moderno.\n• Nota: Questo metodo non è ufficialmente documentato da Microsoft e potrebbe cambiare con aggiornamenti futuri.",
                    AboutLinksSection = "Documentazione Ufficiale Microsoft Correlata",
                    AboutLink1 = "Microsoft Windows Developer Blog — Extending the Context Menu and Share Dialog in Windows 11",
                    AboutLink2 = "Microsoft Learn (Win32 COM) — Chiave di registro InprocServer32",
                    AboutLink3 = "Microsoft Learn (Windows Registry) — HKCU\\Software\\Classes e HKEY_CLASSES_ROOT",
                    AboutLink4 = "Microsoft Learn (.NET Framework 4.8) — Panoramica di WPF",
                    LinkOpenErrorTitle = "Errore", LinkOpenErrorPrefix = "Impossibile aprire il link: "
                },

                // 12. 한국어 (Korean - Secilen 4)
                new LangPack
                {
                    Code = "ko", NativeName = "한국어", EnglishName = "Korean", IsRtl = false,
                    AppTitle = "우클릭 메뉴 관리자",
                    TooltipMin = "최소화", TooltipMax = "최대화", TooltipRestore = "이전 크기로 복원", TooltipClose = "닫기",
                    NavSwitch = "전환", NavLanguage = "언어", NavAbout = "정보",
                    SwitchTitle = "우클릭 메뉴 스타일 선택",
                    SwitchSubtitle = "Windows 11의 최신 디자인과 클래식 전체 메뉴 사이를 간편하게 전환하세요.",
                    Win11Title = "Windows 11 새 메뉴",
                    Win11Subtitle = "둥근 모서리와 간결한 최신 디자인.",
                    PreviewCopy = "복사", PreviewPaste = "붙여넣기", PreviewRename = "이름 바꾸기", PreviewShowMore = "더 많은 옵션 표시",
                    ClassicTitle = "클래식 메뉴 (Windows 10)",
                    ClassicSubtitle = "모든 옵션을 한 화면에 표시하는 기존 목록 스타일.",
                    PreviewOpen = "열기", PreviewEdit = "편집", PreviewDelete = "삭제", PreviewProperties = "속성",
                    ActiveBadge = "현재 사용 중",
                    ApplyBtn = "변경 사항 적용",
                    RestartExplorerBtn = "Windows 탐색기 다시 시작",
                    VersionPrefix = "버전",
                    InfoDefault = "변경 사항을 적용하려면 Windows 탐색기를 다시 시작해야 합니다.",
                    InfoUnsupportedOs = "이 도구는 Windows 11(Build 22000+)에서만 작동합니다. 현재 시스템에서는 비활성화되었습니다(Build {0}).",
                    InfoRegCreateFailed = "레지스트리 키를 생성할 수 없습니다.",
                    InfoApplied = "{0}이(가) 적용되었습니다. 변경 사항을 반영하려면 Windows 탐색기를 다시 시작하세요.",
                    InfoRegError = "레지스트리를 업데이트할 수 없습니다: {0}",
                    InfoRestarting = "Windows 탐색기를 다시 시작하는 중...",
                    InfoRestartFailed = "탐색기를 자동으로 시작하지 못했습니다. Ctrl+Shift+Esc를 눌러 explorer.exe를 실행하세요.",
                    InfoRestartError = "Windows 탐색기 다시 시작 오류: {0}",
                    InfoRestartSuccess = "Windows 탐색기가 성공적으로 다시 시작되었습니다.",
                    LangTitle = "언어 선택",
                    LangSubtitle = "아래에서 원하는 표시 언어를 선택하세요.",
                    LangActiveHint = "선택한 언어는 즉시 적용되며 다음 실행 시에도 유지됩니다.",
                    AboutTitle = "정보",
                    AboutDevSection = "개발자 및 기술 스택",
                    AboutDevKey = "개발자",
                    AboutTechKey = "언어 및 라이브러리",
                    AboutTechVal = "C# 5 / .NET Framework 4.8 — WPF (Windows Presentation Foundation), 외부 종속성 없음",
                    AboutSysKey = "시스템 요구 사항",
                    AboutSysVal = "Windows 11 전용 (Client, Build 22000+) — 사용 책임은 사용자에게 있습니다.",
                    AboutMethodSection = "동작 방식 및 유효성",
                    AboutMethodIntro = "시스템 파일을 건드리지 않고 현재 사용자(HKCU) 레지스트리만 수정합니다:",
                    AboutMethodBullets = "• 클래식 메뉴: 기본값이 비어 있는 InprocServer32 키를 추가하여 Windows.UI.FileExplorer.dll을 재정의합니다.\n• Windows 11 새 메뉴: 해당 CLSID 키를 삭제하여 최신 메뉴로 복원합니다.\n• 참고: 이 레지스트리 재정의 방식은 Microsoft 공식 설정으로 문서화되어 있지 않으며 향후 업데이트에서 변경될 수 있습니다.",
                    AboutLinksSection = "관련 Microsoft 공식 문서",
                    AboutLink1 = "Microsoft Windows Developer Blog — Extending the Context Menu and Share Dialog in Windows 11",
                    AboutLink2 = "Microsoft Learn (Win32 COM) — InprocServer32 레지스트리 키",
                    AboutLink3 = "Microsoft Learn (Windows Registry) — HKCU\\Software\\Classes 및 HKEY_CLASSES_ROOT",
                    AboutLink4 = "Microsoft Learn (.NET Framework 4.8) — WPF 개요",
                    LinkOpenErrorTitle = "오류", LinkOpenErrorPrefix = "링크를 열 수 없습니다: "
                },

                // 13. Polski (Polish - Secilen 5)
                new LangPack
                {
                    Code = "pl", NativeName = "Polski", EnglishName = "Polish", IsRtl = false,
                    AppTitle = "Menedżer Menu Kontekstowego",
                    TooltipMin = "Minimalizuj", TooltipMax = "Maksymalizuj", TooltipRestore = "Przywróć", TooltipClose = "Zamknij",
                    NavSwitch = "Przełącz", NavLanguage = "Język", NavAbout = "O programie",
                    SwitchTitle = "Wybierz styl menu kontekstowego",
                    SwitchSubtitle = "Łatwo przełączaj się między nowoczesnym wyglądem Windows 11 a klasycznym menu.",
                    Win11Title = "Nowe Menu Windows 11",
                    Win11Subtitle = "Nowoczesny styl, zaokrąglone rogi i kompaktowy wygląd.",
                    PreviewCopy = "Kopiuj", PreviewPaste = "Wklej", PreviewRename = "Zmień nazwę", PreviewShowMore = "Pokaż więcej opcji",
                    ClassicTitle = "Klasyczne Menu (Windows 10)",
                    ClassicSubtitle = "Tradycyjna lista ze wszystkimi opcjami na jednym ekranie.",
                    PreviewOpen = "Otwórz", PreviewEdit = "Edytuj", PreviewDelete = "Usuń", PreviewProperties = "Właściwości",
                    ActiveBadge = "Obecnie aktywne",
                    ApplyBtn = "Zastosuj zmiany",
                    RestartExplorerBtn = "Uruchom ponownie Eksplorator Windows",
                    VersionPrefix = "Wersja",
                    InfoDefault = "Aby zmiany zaczęły obowiązywać, należy ponownie uruchomić Eksplorator Windows.",
                    InfoUnsupportedOs = "To narzędzie działa wyłącznie w Windows 11 (kompilacja 22000+). Zmiany są wyłączone (Build {0}).",
                    InfoRegCreateFailed = "Nie udało się utworzyć klucza rejestru.",
                    InfoApplied = "Zastosowano: {0}. Uruchom ponownie Eksplorator Windows, aby aktywować zmianę.",
                    InfoRegError = "Nie można zaktualizować rejestru: {0}",
                    InfoRestarting = "Ponowne uruchamianie Eksploratora Windows...",
                    InfoRestartFailed = "Nie udało się automatycznie uruchomić Eksploratora. Naciśnij Ctrl+Shift+Esc i uruchom explorer.exe.",
                    InfoRestartError = "Błąd ponownego uruchamiania Eksploratora Windows: {0}",
                    InfoRestartSuccess = "Eksplorator Windows został pomyślnie uruchomiony ponownie.",
                    LangTitle = "Wybór języka",
                    LangSubtitle = "Wybierz preferowany język interfejsu poniżej.",
                    LangActiveHint = "Wybrany język jest stosowany natychmiast i zapamiętywany.",
                    AboutTitle = "O programie",
                    AboutDevSection = "Autor i Technologia",
                    AboutDevKey = "Autor",
                    AboutTechKey = "Język i Biblioteka",
                    AboutTechVal = "C# 5 / .NET Framework 4.8 — WPF (Windows Presentation Foundation), bez zewnętrznych zależności",
                    AboutSysKey = "Wymagania",
                    AboutSysVal = "Tylko Windows 11 (Client, Build 22000+) — Używasz na własną odpowiedzialność.",
                    AboutMethodSection = "Metoda i Poprawność",
                    AboutMethodIntro = "Modyfikuje wyłącznie rejestr bieżącego użytkownika (HKCU), bez naruszania plików systemowych:",
                    AboutMethodBullets = "• Klasyczne Menu: Dodaje klucz InprocServer32 z pustą wartością domyślną, nadpisując Windows.UI.FileExplorer.dll.\n• Nowe Menu Windows 11: Usuwa klucz CLSID, przywracając nowoczesne menu.\n• Uwaga: Ta metoda nadpisania rejestru nie jest oficjalnie dokumentowana przez Microsoft i może ulec zmianie w przyszłych aktualizacjach.",
                    AboutLinksSection = "Powiązana Oficjalna Dokumentacja Microsoft",
                    AboutLink1 = "Microsoft Windows Developer Blog — Extending the Context Menu and Share Dialog in Windows 11",
                    AboutLink2 = "Microsoft Learn (Win32 COM) — Klucz rejestru InprocServer32",
                    AboutLink3 = "Microsoft Learn (Windows Registry) — HKCU\\Software\\Classes i HKEY_CLASSES_ROOT",
                    AboutLink4 = "Microsoft Learn (.NET Framework 4.8) — Przegląd WPF",
                    LinkOpenErrorTitle = "Błąd", LinkOpenErrorPrefix = "Nie udało się otworzyć linku: "
                }
            };
        }
    }
}
