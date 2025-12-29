# Hello World Windows Program

This is a simple Windows Forms application that displays "Press B" and shows "Hello World" when the user presses the B key.

## Building from Source

### Requirements
- Windows Operating System
- .NET Framework 4.0 or later (usually pre-installed on Windows)

### Build Instructions

1. Open Command Prompt or PowerShell
2. Navigate to the `src` directory:
   ```
   cd installer/src
   ```
3. Run the build script:
   ```
   build.bat
   ```
4. The executable `HelloWorld.exe` will be created in the `installer` folder

### Manual Build (Alternative)

If you have Visual Studio or the .NET SDK installed, you can compile manually:

```bash
csc.exe /target:winexe /out:..\HelloWorld.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll HelloWorld.cs
```

Or use the full path to csc.exe:
```bash
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /out:..\HelloWorld.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll HelloWorld.cs
```

## How It Works

1. The program opens a window displaying "Press B"
2. When the user presses the 'B' key (uppercase or lowercase)
3. A new window appears showing "Hello World"

## Source Code

The source code is written in C# and uses Windows Forms for the GUI:
- `HelloWorld.cs` - Main program file

## Security Note

This is a simple educational program. The executable is compiled from the source code provided in this directory. You can always review the source code and compile it yourself for security verification.
