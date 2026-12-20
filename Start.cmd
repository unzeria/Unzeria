@echo off
setlocal
pushd "%~dp0"
title UNZERIA Markets - Bitunix
echo UNZERIA Markets - Fenster waehrend der Nutzung offen lassen.
powershell.exe -NoProfile -Command "$ErrorActionPreference='Stop'; Add-Type -Path (Resolve-Path '.\Marktdaten.cs').Path; [UnzeriaLocal]::Run((Resolve-Path '.\UNZERIA-Bitunix.html').Path)"
if errorlevel 1 pause
popd
