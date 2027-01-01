@echo off
setlocal
cd /d "%~dp0"
if not exist bin mkdir bin
set "TEMP=%LOCALAPPDATA%\Temp"
set "TMP=%TEMP%"
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
for %%I in ("%CSC%") do set "WPF=%%~dpIWPF"
"%CSC%" /nologo /codepage:65001 /lib:"%WPF%" /r:UIAutomationClient.dll /r:UIAutomationTypes.dll /optimize+ /define:TEST /target:exe /main:Runner /out:bin\Tests.exe Engine.cs WindowsInput.cs Tray.cs Tests\*.cs || exit /b 1
bin\Tests.exe || exit /b 1
"%CSC%" /nologo /codepage:65001 /lib:"%WPF%" /r:UIAutomationClient.dll /r:UIAutomationTypes.dll /optimize+ /target:winexe /win32icon:GoViet.ico /out:bin\GoViet.exe Engine.cs WindowsInput.cs Tray.cs || exit /b 1
