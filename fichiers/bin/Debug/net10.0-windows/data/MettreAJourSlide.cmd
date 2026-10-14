@echo off
chcp 65001 >nul
title Mise a jour de secours de Slide
echo Mise a jour de secours de Slide...
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0MettreAJourSlide.ps1" %*
