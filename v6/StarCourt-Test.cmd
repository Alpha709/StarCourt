@echo off
echo StarCourt V6.4 - one-time local debug test. Do not close this window during the test.
echo Wait for the sidebar, then open New Chat. Startup allowance: 150s. Preview: 45s. Normal relaunch follows.
powershell.exe -NoProfile -File "%~dp0test64.ps1"
echo If the test client is still running, use Ctrl+Q to exit it before opening Codex normally.
pause

