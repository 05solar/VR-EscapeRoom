@echo off
setlocal
if not exist "%~dp0Game\Play\LastSpring.exe" goto missing
if not exist "%~dp0Game\Play\LastSpring_Data\globalgamemanagers" goto missing
cd /d "%~dp0Game" || exit /b 1
start "" "Play\LastSpring.exe" -vr -force-d3d11
exit /b %errorlevel%

:missing
chcp 65001 >nul
echo 게임 실행 파일을 찾지 못했습니다.
echo 실행용 CMD와 같은 위치에 Game 폴더를 두고 Game\Play 폴더 전체를 확인하세요.
pause
exit /b 1
