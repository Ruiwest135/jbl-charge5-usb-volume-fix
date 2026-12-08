@echo off
echo Compiling Charge5UsbController.exe using Windows built-in .NET Framework...
set CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe

"%CSC%" /nologo /optimize+ /target:winexe /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:"%~dp0Charge5UsbController.exe" "%~dp0Charge5UsbController.cs"
if %ERRORLEVEL% NEQ 0 (
    echo Compilation failed!
    pause
    exit /b %ERRORLEVEL%
)
echo Done! Charge5UsbController.exe built successfully.
pause
