#!/bin/bash
# Prueba la version .NET (Windows) compilando en Linux: dotnet run con las mismas busquedas que Java.
set -eu
cd "$(dirname "$0")/.."
PROJ=windows-dotnet/PaginasAmarillasNavantiaCadizWindows/PaginasAmarillasNavantiaCadizWindows.csproj
echo "--- .NET listar ---"
dotnet run --project "$PROJ" -c Release -- --listar | tee /tmp/pa-dotnet-listar.txt
grep -qi "Puerto Real" /tmp/pa-dotnet-listar.txt
grep -qi "Carraca" /tmp/pa-dotnet-listar.txt
echo "--- .NET buscar: puerto real ---"
dotnet run --project "$PROJ" -c Release --no-build -- --buscar "puerto real" | tee /tmp/pa-dotnet-pr.txt
grep -qi "Aurora 15" /tmp/pa-dotnet-pr.txt
echo "--- .NET centro: carraca ---"
dotnet run --project "$PROJ" -c Release --no-build -- --centro carraca | tee /tmp/pa-dotnet-carraca.txt
grep -qi "San Fernando" /tmp/pa-dotnet-carraca.txt
echo "--- .NET persona: ricardo ---"
dotnet run --project "$PROJ" -c Release --no-build -- --persona ricardo | tee /tmp/pa-dotnet-persona.txt
grep -qi "Presidente" /tmp/pa-dotnet-persona.txt
echo "--- .NET interactiva (stdin) ---"
printf "1\n2\nrota\n0\n" | dotnet run --project "$PROJ" -c Release --no-build | tee /tmp/pa-dotnet-inter.txt
grep -qi "Rota" /tmp/pa-dotnet-inter.txt
echo "--- .NET ayuda ---"
dotnet run --project "$PROJ" -c Release --no-build -- --ayuda | grep -qi "Navantia"
echo "TODO .NET OK"
