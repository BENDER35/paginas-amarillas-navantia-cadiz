@echo off
rem Lanzador Windows para paginas amarillas de la surcusal de navantia en cadiz (delega en el .ps1 de esta carpeta)
setlocal
powershell -ExecutionPolicy Bypass -File "%~dp0paginas-amarillas-navantia-cadiz.ps1" %*
exit /b %ERRORLEVEL%
