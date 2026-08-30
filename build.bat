@echo off
setlocal EnableExtensions
rem DIRJAM / 定向干扰 — standalone BepInEx plugin (not compiled into Oritasy).
set GAME=d:\Steam\steamapps\common\Nuclear Option
set MANAGED=%GAME%\NuclearOption_Data\Managed
set BEP=%GAME%\BepInEx\core
set ROOT=%~dp0
set PLUGINS=%GAME%\BepInEx\plugins
set DIST=%ROOT%dist
set OUT=%ROOT%Dirjam.dll
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
cd /d "%ROOT%"

if not exist "%CSC%" (
  echo csc.exe not found
  exit /b 1
)

"%CSC%" /noconfig /nostdlib /nologo /optimize+ /target:library /platform:anycpu /langversion:5 ^
  /out:"%OUT%" ^
  /r:"%MANAGED%\mscorlib.dll" ^
  /r:"%MANAGED%\netstandard.dll" ^
  /r:"%MANAGED%\System.dll" ^
  /r:"%MANAGED%\System.Core.dll" ^
  /r:"%BEP%\BepInEx.dll" ^
  /r:"%BEP%\0Harmony.dll" ^
  /r:"%MANAGED%\Assembly-CSharp.dll" ^
  /r:"%MANAGED%\Mirage.dll" ^
  /r:"%MANAGED%\UnityEngine.CoreModule.dll" ^
  /r:"%MANAGED%\UnityEngine.dll" ^
  /r:"%MANAGED%\UnityEngine.PhysicsModule.dll" ^
  /r:"%MANAGED%\UnityEngine.IMGUIModule.dll" ^
  /r:"%MANAGED%\UnityEngine.TextRenderingModule.dll" ^
  /r:"%MANAGED%\UnityEngine.InputLegacyModule.dll" ^
  src\DirjamPlugin.cs ^
  src\DirjamLang.cs ^
  src\DirjamUtil.cs ^
  src\DirjamYield.cs ^
  src\DirjamBoard.cs ^
  src\DirjamPatches.cs

if errorlevel 1 (
  echo DIRJAM BUILD FAILED
  exit /b 1
)

echo Built: %OUT%
if not exist "%DIST%" mkdir "%DIST%"
copy /Y "%OUT%" "%DIST%\Dirjam.dll" >nul

if exist "%PLUGINS%\Dirjam.dll.off" (
  if exist "%PLUGINS%\Dirjam.dll" del /f /q "%PLUGINS%\Dirjam.dll"
  ren "%PLUGINS%\Dirjam.dll.off" Dirjam.dll
)
if exist "%PLUGINS%\Dirjam.dll" del /f /q "%PLUGINS%\Dirjam.dll" 2>nul
copy /Y "%OUT%" "%PLUGINS%\Dirjam.dll"
if errorlevel 1 (
  echo INSTALL FAILED - close the game and rebuild
  exit /b 1
)

echo Installed: %PLUGINS%\Dirjam.dll
endlocal
