@echo off
echo Building HelloWorld.exe...
echo.

REM Check if csc.exe is available
where csc.exe >nul 2>nul
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: C# compiler (csc.exe) not found.
    echo.
    echo Please ensure you have .NET Framework installed.
    echo The compiler is typically located at:
    echo C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
    echo.
    echo You can add it to PATH or run this from a Developer Command Prompt.
    pause
    exit /b 1
)

REM Compile the C# program
csc.exe /target:winexe /out:..\HelloWorld.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll HelloWorld.cs

if %ERRORLEVEL% EQU 0 (
    echo.
    echo SUCCESS! HelloWorld.exe has been created in the installer folder.
    echo.
) else (
    echo.
    echo ERROR: Compilation failed.
    echo.
)

pause
