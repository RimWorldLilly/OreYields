@echo off
setlocal

rem Always run from the mod root so all paths below use the same base.
cd /d "%~dp0"

rem RimWorld 1.7 installation is expected two levels above Mods/<ModName>.
set "GAME_ROOT=..\.."
set "HARMONY_PATH=%GAME_ROOT%\..\..\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll"
set "PROJECT=Source\YieldPatch\YieldPatch.csproj"
set "OUTPUT=1.7\Assemblies\YieldPatch.dll"

echo.
echo [Ore Yields] RimWorld 1.7 Release build
echo.

where dotnet >nul 2>&1
if errorlevel 1 (
    echo [ERROR] .NET SDK was not found. Install .NET SDK 10.
    exit /b 1
)

dotnet --list-sdks | findstr /B "10." >nul
if errorlevel 1 (
    echo [ERROR] .NET SDK 10 is required. Check the installed SDKs.
    dotnet --list-sdks
    exit /b 1
)

if not exist "%GAME_ROOT%\Assembly-CSharp.dll" (
    echo [ERROR] Cannot find "%GAME_ROOT%\Assembly-CSharp.dll"
    echo Check that this mod is located in RimWorld\Mods\OreYields.
    exit /b 1
)

if not exist "%GAME_ROOT%\UnityStubs.dll" (
    echo [ERROR] Cannot find "%GAME_ROOT%\UnityStubs.dll"
    exit /b 1
)

if not exist "%HARMONY_PATH%" (
    echo [ERROR] Cannot find Harmony 3.0:
    echo "%HARMONY_PATH%"
    exit /b 1
)

if not exist "%PROJECT%" (
    echo [ERROR] Cannot find project:
    echo "%PROJECT%"
    exit /b 1
)

dotnet build "%PROJECT%" --configuration Release --nologo
if errorlevel 1 (
    echo.
    echo [ERROR] Build failed.
    exit /b 1
)

if not exist "%OUTPUT%" (
    echo.
    echo [ERROR] Build reported success, but output DLL was not found:
    echo "%OUTPUT%"
    exit /b 1
)

echo.
echo [SUCCESS] Build completed:
echo "%OUTPUT%"
exit /b 0
