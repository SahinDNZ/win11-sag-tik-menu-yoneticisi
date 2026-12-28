#Requires -Version 5.1
<#
.SYNOPSIS
    App.cs WPF uygulamasini harici bagimlilik ve internet olmadan
    SagTikDegistir.exe (v2.2.10) olarak derler ve pencere basligindaki
    cark+imlec simgesini EXE ikonu (app.ico) olarak gomer.
    Gelistirici: Sahin Deniz
#>
$ErrorActionPreference = 'Stop'

$root    = $PSScriptRoot
$csFile  = Join-Path $root 'App.cs'
$locFile = Join-Path $root 'Localization.cs'
$icoFile = Join-Path $root 'app.ico'
$outExe  = Join-Path $root 'SagTikDegistir.exe'

if (-not (Test-Path $csFile)) {
    throw "Kaynak dosya bulunamadi: $csFile"
}
if (-not (Test-Path $locFile)) {
    throw "Dil dosyasi bulunamadi: $locFile"
}

$fwDir = Get-ChildItem "$env:WINDIR\Microsoft.NET\Framework64\v4*" -Directory -ErrorAction SilentlyContinue |
         Select-Object -First 1 -ExpandProperty FullName
if (-not $fwDir) {
    $fwDir = Get-ChildItem "$env:WINDIR\Microsoft.NET\Framework\v4*" -Directory -ErrorAction SilentlyContinue |
             Select-Object -First 1 -ExpandProperty FullName
}
if (-not $fwDir) {
    throw "Yerel .NET Framework 4.x dizini bulunamadi."
}

$csc    = Join-Path $fwDir 'csc.exe'
$wpfDir = Join-Path $fwDir 'WPF'

if (-not (Test-Path $csc)) {
    throw "Yerel .NET C# derleyicisi (csc.exe) bulunamadi."
}

# * Pencere basligindaki cark + fare imleci vektorunden cok boyutlu (16..256px) app.ico uret
function New-AppIconFile([string]$OutPath) {
    Add-Type -AssemblyName PresentationCore, PresentationFramework, WindowsBase

    $sizes = @(16, 24, 32, 48, 64, 256)
    $pngFrames = New-Object System.Collections.Generic.List[byte[]]

    foreach ($sz in $sizes) {
        $canvas = New-Object System.Windows.Controls.Canvas
        $canvas.Width = 24
        $canvas.Height = 24

        # * Mavi cark (Segoe MDL2 Assets \uE713)
        $gear = New-Object System.Windows.Controls.TextBlock
        $gear.Text = [char]0xE713
        $gear.FontFamily = New-Object System.Windows.Media.FontFamily('Segoe MDL2 Assets')
        $gear.FontSize = 18
        $gear.Foreground = New-Object System.Windows.Media.SolidColorBrush([System.Windows.Media.Color]::FromRgb(0x0B, 0x6E, 0xF5))
        [System.Windows.Controls.Canvas]::SetLeft($gear, 4.5)
        [System.Windows.Controls.Canvas]::SetTop($gear, 1.5)
        [void]$canvas.Children.Add($gear)

        # * Beyaz dolgulu koyu kenarlikli fare imleci
        $pointer = New-Object System.Windows.Shapes.Polygon
        $pts = New-Object System.Windows.Media.PointCollection
        @(
            @(2.0, 6.0),
            @(2.0, 20.5),
            @(6.4, 16.6),
            @(9.6, 22.0),
            @(11.8, 20.9),
            @(8.6, 15.5),
            @(13.6, 15.5)
        ) | ForEach-Object { [void]$pts.Add((New-Object System.Windows.Point($_[0], $_[1]))) }
        $pointer.Points = $pts
        $pointer.Fill = [System.Windows.Media.Brushes]::White
        $pointer.Stroke = New-Object System.Windows.Media.SolidColorBrush([System.Windows.Media.Color]::FromRgb(0x1E, 0x29, 0x3B))
        $pointer.StrokeThickness = 1.25
        $pointer.StrokeLineJoin = [System.Windows.Media.PenLineJoin]::Round
        [void]$canvas.Children.Add($pointer)

        $vb = New-Object System.Windows.Controls.Viewbox
        $vb.Width = $sz
        $vb.Height = $sz
        $vb.Child = $canvas
        $vb.Measure((New-Object System.Windows.Size($sz, $sz)))
        $vb.Arrange((New-Object System.Windows.Rect(0, 0, $sz, $sz)))
        $vb.UpdateLayout()

        $rtb = New-Object System.Windows.Media.Imaging.RenderTargetBitmap($sz, $sz, 96, 96, [System.Windows.Media.PixelFormats]::Pbgra32)
        $rtb.Render($vb)

        $enc = New-Object System.Windows.Media.Imaging.PngBitmapEncoder
        $enc.Frames.Add([System.Windows.Media.Imaging.BitmapFrame]::Create($rtb))
        $ms = New-Object System.IO.MemoryStream
        $enc.Save($ms)
        $pngFrames.Add($ms.ToArray())
        $ms.Dispose()
    }

    # * Standart PNG-gomulu ICO dosya basligi + dizin girisleri
    $fs = [System.IO.File]::Create($OutPath)
    $bw = New-Object System.IO.BinaryWriter($fs)
    try {
        $count = $sizes.Count
        $bw.Write([uint16]0)      # Reserved
        $bw.Write([uint16]1)      # Type: Icon
        $bw.Write([uint16]$count) # Image count

        $offset = 6 + ($count * 16)
        for ($i = 0; $i -lt $count; $i++) {
            $dim = if ($sizes[$i] -ge 256) { [byte]0 } else { [byte]$sizes[$i] }
            $data = $pngFrames[$i]
            $bw.Write($dim)               # Width
            $bw.Write($dim)               # Height
            $bw.Write([byte]0)            # Color count
            $bw.Write([byte]0)            # Reserved
            $bw.Write([uint16]1)          # Planes
            $bw.Write([uint16]32)         # BitCount
            $bw.Write([uint32]$data.Length)
            $bw.Write([uint32]$offset)
            $offset += $data.Length
        }
        for ($i = 0; $i -lt $count; $i++) {
            $bw.Write($pngFrames[$i])
        }
    }
    finally {
        $bw.Dispose()
        $fs.Dispose()
    }
}

$tmpDir = Join-Path $env:TEMP ("SagTikBuild_" + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $tmpDir | Out-Null

try {
    New-AppIconFile -OutPath $icoFile

    $manifestPath = Join-Path $tmpDir 'app.manifest'

    # * Windows 11 uyumluluk + PerMonitorV2 yuksek DPI destegi + UAC yonetici manifesti
    @'
<?xml version="1.0" encoding="utf-8"?>
<assembly manifestVersion="1.0" xmlns="urn:schemas-microsoft-com:asm.v1">
  <assemblyIdentity version="2.2.10.0" name="SagTikDegistir.app"/>
  <trustInfo xmlns="urn:schemas-microsoft-com:asm.v2">
    <security>
      <requestedPrivileges xmlns="urn:schemas-microsoft-com:asm.v3">
        <requestedExecutionLevel level="requireAdministrator" uiAccess="false" />
      </requestedPrivileges>
    </security>
  </trustInfo>
  <compatibility xmlns="urn:schemas-microsoft-com:compatibility.v1">
    <application>
      <supportedOS Id="{8e0f7a12-bfb3-4fe8-b9a5-48fd50a15a9a}" />
    </application>
  </compatibility>
  <application xmlns="urn:schemas-microsoft-com:asm.v3">
    <windowsSettings>
      <dpiAware xmlns="http://schemas.microsoft.com/SMI/2005/WindowsSettings">true/PM</dpiAware>
      <dpiAwareness xmlns="http://schemas.microsoft.com/SMI/2016/WindowsSettings">PerMonitorV2</dpiAwareness>
    </windowsSettings>
  </application>
</assembly>
'@ | Set-Content -Path $manifestPath -Encoding UTF8

    Write-Host "Derleniyor: $outExe ..."
    & $csc /nologo /target:winexe /optimize+ /utf8output `
        "/out:$outExe" `
        "/win32icon:$icoFile" `
        "/win32manifest:$manifestPath" `
        "/r:$wpfDir\PresentationFramework.dll" `
        "/r:$wpfDir\PresentationCore.dll" `
        "/r:$wpfDir\WindowsBase.dll" `
        "/r:$fwDir\System.Xaml.dll" `
        "$csFile" `
        "$locFile"

    if ($LASTEXITCODE -ne 0) {
        throw "csc.exe derleme hatasi (Kod: $LASTEXITCODE)"
    }

    $info = Get-Item $outExe
    Write-Host "[OK] Basariyla olusturuldu: $outExe ($([math]::Round($info.Length / 1KB, 1)) KB)" -ForegroundColor Green
}
finally {
    Remove-Item -Path $tmpDir -Recurse -Force -ErrorAction SilentlyContinue
}
