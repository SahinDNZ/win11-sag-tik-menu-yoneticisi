@echo off
setlocal EnableExtensions
chcp 65001 >nul

:: ============================================================
:: Windows 11 Sag Tik Menusu Degistirici (Toggle)
:: Yapimci: Sahin Deniz
:: ============================================================

:: * Yonetici (Administrator) yetkisi kontrolu; yoksa UAC ile yeniden baslat
net session >nul 2>&1
if not errorlevel 1 goto :ADMIN_OK

:: ! Sonsuz dongu korumasi: zaten yukseltme denendiyse tekrar baslatma
if /i "%~1"=="--elevated" (
    echo [HATA] Yonetici yetkisi alinamadi. Lutfen sag tiklayip "Yonetici olarak calistir" secin.
    pause
    exit /b 1
)

echo Yonetici yetkisi isteniyor...
set "SCRIPT_PATH=%~f0"
powershell -NoProfile -ExecutionPolicy Bypass -Command "Start-Process -FilePath $env:SCRIPT_PATH -ArgumentList '--elevated' -Verb RunAs"
if errorlevel 1 (
    echo [HATA] Yonetici izni alinamadi veya UAC iptal edildi.
    pause
    exit /b 1
)
exit /b 0

:ADMIN_OK
title Windows 11 Sag Tik Menusu Degistirici - Sahin Deniz
echo ============================================================
echo   Windows 11 Sag Tik Menusu Degistirici (Eski / Yeni)
echo   Yapimci: Şahin Deniz
echo ============================================================
echo   UYARI: Bu program yalnizca Windows 11'de calisir.
echo   SORUMLULUK REDDI: Bu aracin kullanimindan dogabilecek
echo   herhangi bir sorun veya veri kaybinda yapimci (Şahin Deniz)
echo   hicbir sorumluluk kabul etmez.
echo ============================================================
echo.

:: * Kesin Windows 11 kontrolu: Client + Major 10 (0xa) + Build >= 22000
set "WIN_BUILD_RAW="
set "WIN_MAJOR="
set "WIN_TYPE="
set "VER_KEY=HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion"

for /f "tokens=3" %%A in ('reg query "%VER_KEY%" /v CurrentBuildNumber 2^>nul ^| findstr /i "CurrentBuildNumber"') do set "WIN_BUILD_RAW=%%A"
for /f "tokens=3" %%A in ('reg query "%VER_KEY%" /v CurrentMajorVersionNumber 2^>nul ^| findstr /i "CurrentMajorVersionNumber"') do set "WIN_MAJOR=%%A"
for /f "tokens=3" %%A in ('reg query "%VER_KEY%" /v InstallationType 2^>nul ^| findstr /i "InstallationType"') do set "WIN_TYPE=%%A"

:: * Sayisal donusum (bos veya bozuk degerde sozdizimi hatasini onler)
set /a WIN_BUILD=0
if defined WIN_BUILD_RAW set /a WIN_BUILD=WIN_BUILD_RAW 2>nul

if /i not "%WIN_TYPE%"=="Client" goto :UNSUPPORTED_OS
if /i not "%WIN_MAJOR%"=="0xa" goto :UNSUPPORTED_OS
if %WIN_BUILD% lss 22000 goto :UNSUPPORTED_OS
goto :OS_OK

:UNSUPPORTED_OS
echo [HATA] Bu program yalnizca Windows 11 ^(Client, Build 22000+^) uzerinde calisir.
echo        Algilanan sistem: Tip=%WIN_TYPE%, Major=%WIN_MAJOR%, Build=%WIN_BUILD%
echo.
pause
exit /b 1

:OS_OK
echo [BILGI] Sistem dogrulandi: Windows 11 ^(Build %WIN_BUILD%^) ^| Kullanici: %USERNAME%
echo.

set "CLSID_KEY=HKCU\Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}"
set "REG_KEY=%CLSID_KEY%\InprocServer32"

:: * Mevcut kayit defteri durumunu sorgula
reg query "%REG_KEY%" >nul 2>&1
set "QUERY_RC=%errorlevel%"

if "%QUERY_RC%"=="0" goto :RESTORE_WIN11
if "%QUERY_RC%"=="1" goto :ENABLE_WIN10

echo [HATA] Kayit defteri sorgulanirken beklenmeyen hata olustu ^(Kod: %QUERY_RC%^).
echo        Kayit defteri erisimi ilke ^(Group Policy^) ile kisitlanmis olabilir.
echo.
pause
exit /b %QUERY_RC%

:ENABLE_WIN10
reg add "%REG_KEY%" /ve /f >nul 2>&1
if errorlevel 1 (
    echo [HATA] Kayit defteri anahtari olusturulamadi ^(Kod: %errorlevel%^).
    echo.
    pause
    exit /b 1
)
echo [OK] Eski (Windows 10) sag tik menusu aktif edildi.
goto :RESTART_EXPLORER

:RESTORE_WIN11
reg delete "%CLSID_KEY%" /f >nul 2>&1
if errorlevel 1 (
    echo [HATA] Kayit defteri anahtari silinemedi ^(Kod: %errorlevel%^).
    echo.
    pause
    exit /b 1
)
echo [OK] Yeni (Windows 11) sag tik menusu geri yuklendi.
goto :RESTART_EXPLORER

:RESTART_EXPLORER
echo.
echo Windows Gezgini yeniden baslatiliyor...
taskkill /f /im explorer.exe >nul 2>&1
timeout /t 1 /nobreak >nul

:: * Windows Explorer'i otomatik baslattiysa cift acma; baslatmadiysa ac ve dogrula
tasklist /fi "imagename eq explorer.exe" 2>nul | find /i "explorer.exe" >nul
if errorlevel 1 (
    start "" "%SystemRoot%\explorer.exe"
    timeout /t 1 /nobreak >nul
    tasklist /fi "imagename eq explorer.exe" 2>nul | find /i "explorer.exe" >nul
    if errorlevel 1 (
        echo [UYARI] Windows Gezgini otomatik baslatilamadi. Ctrl+Shift+Esc ile explorer.exe baslatabilirsiniz.
        goto :DONE
    )
)
echo [OK] Windows Gezgini yeniden baslatildi.

:DONE
echo.
echo Islem tamamlandi. Cikis yapmak icin bir tusa basin...
pause >nul
exit /b 0
