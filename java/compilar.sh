#!/bin/bash
# Compila la version Java (Linux) y genera buscador.jar con manifiesto ejecutable.
set -eu
cd "$(dirname "$0")"
mkdir -p build/clases
javac -encoding UTF-8 -d build/clases src/PaginasAmarillasNavantiaCadiz.java
echo "Main-Class: PaginasAmarillasNavantiaCadiz" > build/manifest.txt
jar --create --file buscador.jar --manifest=build/manifest.txt -C build/clases .
echo "OK: java/buscador.jar"
