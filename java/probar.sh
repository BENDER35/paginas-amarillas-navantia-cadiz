#!/bin/bash
# Prueba la version Java (Linux): compila y hace busquedas reales + interactiva por stdin.
set -eu
cd "$(dirname "$0")/.."
./java/compilar.sh
JAR=java/buscador.jar
echo "--- listar ---"
java -jar "$JAR" --listar | tee /tmp/pa-java-listar.txt
grep -qi "Puerto Real" /tmp/pa-java-listar.txt
grep -qi "Carraca" /tmp/pa-java-listar.txt
echo "--- buscar sin acentos: cadiz ---"
java -jar "$JAR" --buscar cadiz | tee /tmp/pa-java-buscar.txt
grep -qi "Cadiz" /tmp/pa-java-buscar.txt
echo "--- buscar: puerto real ---"
java -jar "$JAR" --buscar "puerto real" | tee /tmp/pa-java-pr.txt
grep -qi "Aurora 15" /tmp/pa-java-pr.txt
echo "--- centro: carraca ---"
java -jar "$JAR" --centro carraca | tee /tmp/pa-java-carraca.txt
grep -qi "San Fernando" /tmp/pa-java-carraca.txt
echo "--- persona: ricardo ---"
java -jar "$JAR" --persona ricardo | tee /tmp/pa-java-persona.txt
grep -qi "Presidente" /tmp/pa-java-persona.txt
echo "--- interactiva (stdin) ---"
printf "1\n2\nrota\n0\n" | java -jar "$JAR" | tee /tmp/pa-java-inter.txt
grep -qi "Rota" /tmp/pa-java-inter.txt
echo "--- ayuda ---"
java -jar "$JAR" --ayuda | grep -qi "Navantia"
echo "TODO JAVA OK"
