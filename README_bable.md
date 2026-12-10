# paginas amarillas de la surcusal de navantia en cadiz — Bable

> **Páxines marielles de la sucursal de Navantia en Cádiz** (bahía de Cádiz).
> Buscador de datos de contautu y persones de referencia de los centros de
> **Navantia na bahía de Cádiz**: astilleru de Puerto Real, Arsenal de La
> Carraca (San Fernando), astilleru de Cádiz, Base Naval de Rota y Navantia
> Training Center, amás de la sede central col so presidente como persona
> de referencia corporativa.

- 🐧 **Linux:** versión en **Java** (`java/buscador.jar`, códigu fonte en `java/src/`)
- 🪟 **Windows:** versión en **.NET 8** (`windows-dotnet/`, publícase como `.exe` pa `win-x64`)
- 🌐 Espeyu bidireccional **GitHub ⇄ GitLab** automáticu (ver `docs/MIRROR.md`)

Idiomes: [Español](README.md) · [English](README_english.md) · [Euskera](README_euskera.md) · [Bable / Asturianu](README_bable.md)
Guíes didáctiques: [`docs/GUIA_bable.md`](docs/GUIA_bable.md) · [`docs/GUIA_espanol.md`](docs/GUIA_espanol.md) · [`docs/GUIA_english.md`](docs/GUIA_english.md) · [`docs/GUIA_euskera.md`](docs/GUIA_euskera.md)

> ⚠️ **Datos honrados:** solu s'inclúi información pública verificable, cola so
> fonte en cada fila de `datos/contactos.csv`. Onde nun hai un teléfonu o un
> corréu públicu verificáu, el campu queda vacíu y el programa diz
> «(consultar web oficial)»: **nun s'inventa nengún teléfonu nin corréu**.
> Navantia nun tien una única «sucursal de Cádiz»: la so presencia ye la
> **bahía de Cádiz** (varios centros en San Fernando, Puerto Real, Cádiz y Rota).

## Usu rápidu

```bash
# Linux (Java)
cd java && ./compilar.sh && cd ..
java -jar java/buscador.jar --listar
java -jar java/buscador.jar --buscar "puerto real"
java -jar java/buscador.jar --centro carraca
java -jar java/buscador.jar --persona ricardo
java -jar java/buscador.jar            # menú interactivu
```

```bat
rem Windows (.NET)
cd windows-dotnet
compilar-windows.bat
ejecutar-windows.bat --buscar "puerto real"
```

## Opciones (nes dambes versiones)

| Opción | Qué fai |
|---|---|
| *(ensin argumentos)* | Menú interactivu |
| `--listar` | Llistar tolos contautos |
| `--buscar TESTU` | Buscar en tolos campos (ensin acentos nin mayúscules) |
| `--centro TESTU` | Buscar namás pol centru |
| `--persona TESTU` | Buscar pola persona de referencia |
| `--csv RUTA` | Usar otru ficheru en cuenta de `datos/contactos.csv` |
| `--ayuda` | Amosar l'ayuda |

Probar todo: `./probar-todo.sh`

Repositorios: GitHub <https://github.com/BENDER35/paginas-amarillas-navantia-cadiz> ·
GitLab <https://gitlab.com/BENDER_5000/paginas-amarillas-navantia-cadiz>

Llicencia MIT. Proyeutu independiente de busca sobre datos públicos; nun ye un productu oficial de Navantia.
