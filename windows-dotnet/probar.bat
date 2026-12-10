@echo off
rem Prueba la version Windows: compila y hace busquedas de ejemplo.
setlocal
cd /d %~dp0\..
dotnet run --project windows-dotnet\PaginasAmarillasNavantiaCadizWindows\PaginasAmarillasNavantiaCadizWindows.csproj -c Release -- --listar
dotnet run --project windows-dotnet\PaginasAmarillasNavantiaCadizWindows\PaginasAmarillasNavantiaCadizWindows.csproj -c Release --no-build -- --buscar "puerto real"
dotnet run --project windows-dotnet\PaginasAmarillasNavantiaCadizWindows\PaginasAmarillasNavantiaCadizWindows.csproj -c Release --no-build -- --centro carraca
dotnet run --project windows-dotnet\PaginasAmarillasNavantiaCadizWindows\PaginasAmarillasNavantiaCadizWindows.csproj -c Release --no-build -- --persona ricardo
echo TODO .NET OK
pause
