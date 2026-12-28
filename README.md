# Sağ Tık Menü Yöneticisi (Windows 11)

Windows 11'in modern sağ tık menüsü ile klasik Windows 10 sağ tık menüsü arasında tek tıkla geçiş yapmanızı sağlayan, harici bağımlılığı olmayan hafif ve açık kaynaklı bir masaüstü uygulaması.

![Sağ Tık Menü Yöneticisi Arayüzü](docs/screenshot.png)

## Özellikler

- **Tek Tıkla Geçiş:** Windows 11 Yeni Menü ile Klasik Menü (Windows 10) arasında güvenli geçiş.
- **Canlı Durum Algılama:** Sistemde hangi menünün aktif olduğunu otomatik okur ve **"Şu anda aktif"** rozetiyle gösterir.
- **Windows Gezgini Yeniden Başlatma:** Değişikliklerin anında etkili olması için arayüzü dondurmadan `explorer.exe`'yi yeniden başlatır.
- **Sıfır Harici Bağımlılık:** Saf **C# 5 / .NET Framework 4.8 — WPF** ile yazılmıştır; yalnızca Windows'ta yerleşik bulunan `csc.exe` ile tek bir `~64 KB` `.exe` dosyasına derlenir.
- **Yüksek DPI Uyumlu:** Per-Monitor V2 DPI desteği ile %100–%200 ölçekli tüm ekranlarda net görünür.
- **13 Dil Desteği:** Türkçe, İngilizce, Almanca, Rusça, Arapça (RTL), Çince, Japonca, Portekizce, İspanyolca, Fransızca, İtalyanca, Korece ve Lehçe.
- **Komut Satırı Alternatifi:** Arayüzsüz kullanım için [sag_tik_degistir.cmd](sag_tik_degistir.cmd) betiği de dahildir.

## Sistem Gereksinimleri

- **İşletim Sistemi:** Yalnızca Windows 11 (`Client`, Build `22000` ve üzeri)
- **Çalışma Zamanı:** .NET Framework 4.8 (Windows 11 ile yerleşik olarak gelir)

## Kullanım

1. `SagTikDegistir.exe` dosyasını çalıştırın (veya kendiniz derleyin).
2. İstediğiniz menü stilini seçin: **Windows 11 Yeni Menü** veya **Klasik Menü (Windows 10)**.
3. **Değişiklikleri Uygula** butonuna tıklayın.
4. Değişikliğin etkili olması için **Windows Gezgini'ni Yeniden Başlat** butonuna tıklayın.

## Kaynaktan Derleme

Herhangi bir Visual Studio, SDK veya internet bağlantısı gerekmez. PowerShell üzerinde:

```powershell
powershell -STA -NoProfile -ExecutionPolicy Bypass -File .\build_exe.ps1
```

Bu komut `app.ico` simgesini oluşturur ve `App.cs` dosyasını `SagTikDegistir.exe` olarak derler.

## Nasıl Çalışır?

Uygulama sistem dosyalarına dokunmaz; yalnızca geçerli kullanıcının (`HKCU`) kayıt defterinde şu anahtarı yönetir:

```text
HKCU\Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\InprocServer32
```

- **Klasik Menü (Windows 10):** `InprocServer32` alt anahtarı varsayılan değeri boş (`""`) olarak oluşturulur; bu sayede `Windows.UI.FileExplorer.dll` geçersiz kılınır ve Gezgin klasik menüye döner.
- **Windows 11 Yeni Menü:** İlgili CLSID anahtarı silinerek varsayılan modern menü geri yüklenir.

> [!NOTE]
> Bu kayıt defteri geçersiz kılma yöntemi Microsoft tarafından resmi bir ayar olarak belgelenmemiştir; gelecek Windows 11 güncellemelerinde davranış değişebilir.

## İlgili Resmi Microsoft Dokümantasyonları

- [Microsoft Windows Developer Blog — Extending the Context Menu and Share Dialog in Windows 11](https://blogs.windows.com/windowsdeveloper/2021/07/19/extending-the-context-menu-and-share-dialog-in-windows-11/)
- [Microsoft Learn (Win32 COM) — InprocServer32 Kayıt Defteri Anahtarı](https://learn.microsoft.com/en-us/windows/win32/com/inprocserver32)
- [Microsoft Learn (Windows Registry) — HKCU\Software\Classes ve HKEY_CLASSES_ROOT](https://learn.microsoft.com/en-us/windows/win32/sysinfo/hkey-classes-root-key)
- [Microsoft Learn (.NET Framework 4.8) — WPF (Windows Presentation Foundation) Genel Bakış](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/overview/?view=netframeworkdesktop-4.8)

## Sorumluluk Reddi

Bu aracın kullanımından doğabilecek her türlü sorun veya veri kaybında geliştirici hiçbir sorumluluk kabul etmez.

## Geliştirici & Lisans

- **Geliştirici:** Şahin Deniz
- **Sürüm:** 2.2.10
- **Lisans:** [MIT License](LICENSE)
