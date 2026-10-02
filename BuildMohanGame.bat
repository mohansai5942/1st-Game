@echo off
setlocal
title Mohan Game Builder

REM Use the folder containing this BAT as the Unity project.
set "PROJECT=%~dp0"
set "UNITY_EXE=D:\Unity Engine\Editors\6000.3.25f1\Editor\Unity.exe"

echo.
echo ==========================================
echo       MOHAN UNITY GAME BUILDER
echo ==========================================
echo.
echo Project:
echo %PROJECT%
echo.
echo Unity:
echo %UNITY_EXE%
echo.

if not exist "%UNITY_EXE%" (
  echo ERROR: Unity 6.3 executable not found.
  echo Expected:
  echo %UNITY_EXE%
  echo.
  pause
  exit /b 1
)

if not exist "%PROJECT%Assets" (
  echo ERROR: This BAT is not inside a Unity project.
  echo.
  echo The folder containing BuildMohanGame.bat must also contain:
  echo   Assets
  echo   Packages
  echo   ProjectSettings
  echo.
  echo Current folder:
  echo %PROJECT%
  echo.
  pause
  exit /b 1
)

echo Make sure Unity Editor is CLOSED before continuing.
echo.
pause

echo.
echo Building GTA-style prototype...
echo This can take a few minutes. Do not close this window.
echo.

"%UNITY_EXE%" -batchmode -quit -nographics -projectPath "%PROJECT%" -executeMethod GTAPrototypeBuilder.Build -logFile "%PROJECT%MohanGameBuild.log"

set "EXITCODE=%ERRORLEVEL%"

echo.
if "%EXITCODE%"=="0" (
  echo ==========================================
  echo BUILD COMPLETE
  echo ==========================================
  echo.
  echo Generated scene:
  echo %PROJECT%Assets\_Game\Scenes\GTAPrototype.unity
  echo.
  echo Log:
  echo %PROJECT%MohanGameBuild.log
) else (
  echo ==========================================
  echo BUILD FAILED - code %EXITCODE%
  echo ==========================================
  echo.
  echo Build log saved to:
  echo %PROJECT%MohanGameBuild.log
  echo.
  echo -------- LAST 120 LOG LINES --------
  if exist "%PROJECT%MohanGameBuild.log" powershell -NoProfile -Command "Get-Content -LiteralPath '%PROJECT%MohanGameBuild.log' -Tail 120"
  echo -------- END LOG --------
  echo.
  echo If you see an error above, take a screenshot and send it to ChatGPT.
)
echo.
pause
endlocal
