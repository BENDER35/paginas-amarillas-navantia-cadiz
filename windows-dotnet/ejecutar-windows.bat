@echo off
rem Ejecuta la version Windows ya publicada (publish\).
setlocal
cd /d %~dp0
if exist publish\PaginasAmarillasNavantiaCadiz.exe (
  publish\PaginasAmarillasNavantiaCadiz.exe %*
) else (
  echo Primero compila con compilar-windows.bat
)
pause
