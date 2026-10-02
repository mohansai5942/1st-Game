@echo off
setlocal

set "UNITY_EXE=D:\Unity Engine\Editors\6000.3.25f1\Editor\Unity.exe"
set "PROJECT=D:\Unity Engine\Projects\MohanBattleRoyale"

if not exist "%UNITY_EXE%" (
  echo ERROR: Unity 6.3 executable not found:
  echo %UNITY_EXE%
  pause
  exit /b 1
)

if not exist "%PROJECT%\Assets" (
  echo ERROR: Unity project not found:
  echo %PROJECT%
  echo Open/clone this repository into that project path first.
  pause
  exit /b 1
)

echo.
echo === Mohan Game Builder ===
echo Unity: %UNITY_EXE%
echo Project: %PROJECT%
echo.
echo Closing any running Unity Editor for this project is recommended.
echo.

"%UNITY_EXE%" -batchmode -quit -nographics -projectPath "%PROJECT%" -executeMethod GTAPrototypeBuilder.Build -logFile "%PROJECT%\MohanGameBuild.log"

if errorlevel 1 (
  echo.
  echo BUILD FAILED. Check:
  echo %PROJECT%\MohanGameBuild.log
  pause
  exit /b 1
)

echo.
echo BUILD COMPLETE.
echo Scene:
echo %PROJECT%\Assets\_Game\Scenes\GTAPrototype.unity
echo.
pause
endlocal
