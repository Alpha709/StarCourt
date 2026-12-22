@echo off
echo StarCourt V6.5 - one-time local debug test. Do not close this window during the test.
echo Wait for the sidebar, then open New Chat. Startup allowance: 150s. Preview: 180s. Normal relaunch follows.
echo Inline StarCourt: left-click theme, right-click settings. No separate button window. Save work before automatic restart.
echo Starting Codex checks now...
powershell.exe -NoProfile -File "%~dp0test65.ps1"
echo If the test client is still running, use Ctrl+Q to exit it before opening Codex normally.
pause



