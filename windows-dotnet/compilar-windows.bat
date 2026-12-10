@echo off
rem Compila/publica la version Windows (.NET 8) como .exe para win-x64.
rem Requiere el SDK de .NET 8+ (https://dotnet.microsoft.com/download).
setlocal
cd /d %~dp0
dotnet publish PaginasAmarillasNavantiaCadizWindows\PaginasAmarillasNavantiaCadizWindows.csproj -c Release -r win-x64 --self-contained false -o publish
if not exist publish\datos mkdir publish\datos
copy /Y ..\datos\contactos.csv publish\datos\
echo OK: windows-dotnet\publish\PaginasAmarillasNavantiaCadiz.exe
pause
