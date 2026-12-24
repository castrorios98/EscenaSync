@echo off
setlocal
cd /d "%~dp0"
set "FX=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
if not exist "%FX%\csc.exe" set "FX=%WINDIR%\Microsoft.NET\Framework\v4.0.30319"
if not exist "%FX%\csc.exe" goto missing
if not exist "%FX%\WPF\PresentationFramework.dll" goto missing
if not exist "bin" mkdir "bin"
"%FX%\csc.exe" /nologo /optimize+ /target:winexe /platform:anycpu /codepage:65001 /win32manifest:EscenaSync.manifest /out:bin\EscenaSync.exe /resource:"assets\brand\prisma-logo-512.png",PrismaLogo.png /reference:"%FX%\WPF\WindowsBase.dll" /reference:"%FX%\WPF\PresentationCore.dll" /reference:"%FX%\WPF\PresentationFramework.dll" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Xml.Linq.dll /reference:System.Xaml.dll EscenaSync.cs EscenaSync.Theme.cs EscenaSync.UI.cs
if errorlevel 1 goto failed
start "" "%CD%\bin\EscenaSync.exe"
exit /b 0
:missing
echo No se encontro .NET Framework 4.x con WPF en Windows.
goto failed
:failed
echo No se pudo iniciar EscenaSync.
pause
exit /b 1
