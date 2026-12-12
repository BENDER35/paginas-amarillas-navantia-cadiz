# paginas amarillas de la surcusal de navantia en cadiz

> **Páginas Amarillas de la sucursal de Navantia en Cádiz** (Bahía de Cádiz).
> Buscador de datos de contacto y personas de referencia de los centros de
> **Navantia en la Bahía de Cádiz**: Astillero de Puerto Real, Arsenal de La
> Carraca (San Fernando), Astillero de Cádiz, Base Naval de Rota y Navantia
> Training Center, además de la sede central y su presidente como persona
> de referencia corporativa.

- 🐧 **Linux:** versión en **Java** (`java/buscador.jar`, código en `java/src/`)
- 🪟 **Windows:** versión en **.NET 8** (`windows-dotnet/`, se publica un `.exe` para `win-x64`)
- 🌐 Espejo bidireccional **GitHub ⇄ GitLab** (automático por CI, ver `docs/MIRROR.md`)

Idiomas: [Español](README.md) · [English](README_english.md) · [Euskera](README_euskera.md) · [Bable / Asturianu](README_bable.md)
Guías didácticas: [`docs/GUIA_espanol.md`](docs/GUIA_espanol.md) · [`docs/GUIA_english.md`](docs/GUIA_english.md) · [`docs/GUIA_euskera.md`](docs/GUIA_euskera.md) · [`docs/GUIA_bable.md`](docs/GUIA_bable.md)

> ⚠️ **Datos honestos:** solo se incluye información pública verificable, con
> su fuente en cada fila de `datos/contactos.csv`. Donde no hay un teléfono o
> correo público verificado, el campo queda vacío y el programa dice
> «(consultar web oficial)»: **no se inventa ningún teléfono ni email**.
> Navantia no tiene una única «sucursal de Cádiz»: su presencia es la
> **Bahía de Cádiz** (varios centros en San Fernando, Puerto Real, Cádiz y Rota).

## Uso rápido

### Linux (Java)

```bash
cd java && ./compilar.sh
cd ..
java -jar java/buscador.jar --listar
java -jar java/buscador.jar --buscar "puerto real"   # sin acentos: vale «cadiz»
java -jar java/buscador.jar --centro carraca
java -jar java/buscador.jar --persona ricardo        # presidente de Navantia
java -jar java/buscador.jar                          # menú interactivo
```

### Windows (.NET)

```bat
cd windows-dotnet
compilar-windows.bat
ejecutar-windows.bat --buscar "puerto real"
```

O con el código fuente: `dotnet run --project windows-dotnet\PaginasAmarillasNavantiaCadizWindows -- --listar`

## Opciones (ambas versiones)

| Opción | Qué hace |
|---|---|
| *(sin argumentos)* | Menú interactivo: listar / buscar / por centro / por persona |
| `--listar` | Lista todos los contactos |
| `--buscar TEXTO` | Busca en todos los campos (ignora acentos y mayúsculas) |
| `--centro TEXTO` | Busca solo por centro |
| `--persona TEXTO` | Busca por persona de referencia |
| `--csv RUTA` | Usa otro archivo en lugar de `datos/contactos.csv` |
| `--ayuda` | Muestra la ayuda |

## Probar todo

```bash
./probar-todo.sh   # datos + Java + .NET (compilable también en Linux)
```

## Centros incluidos

Puerto Real (Calle Aurora 15) · La Carraca, San Fernando (C/ Arsenal de la Carraca s/n) ·
Astillero de Cádiz · Base Naval de Rota · Navantia Training Center (San Fernando) ·
Sede central en Madrid (C/ Velázquez 132) como referencia corporativa.

## Repositorios (espejo)

- GitHub: <https://github.com/BENDER35/paginas-amarillas-navantia-cadiz>
- GitLab: <https://gitlab.com/BENDER_5000/paginas-amarillas-navantia-cadiz>

Licencia MIT. Proyecto independiente de búsqueda sobre datos públicos; no es un producto oficial de Navantia.

<!-- PLATAFORMAS:INICIO -->
## Plataformas: Windows · Android (APK) · Termux y espejo GitHub <-> GitLab

| Plataforma | Versión en este repo | Uso |
|---|---|---|
| Linux | Programa principal del repo (`probar-todo.sh`) | Ejecuta el programa como indica el README principal |
| Windows | `windows/paginas-amarillas-navantia-cadiz.cmd` / `windows/paginas-amarillas-navantia-cadiz.ps1`, o el proyecto .NET: `windows-dotnet/PaginasAmarillasNavantiaCadizWindows/PaginasAmarillasNavantiaCadizWindows.csproj` | `powershell -ExecutionPolicy Bypass -File windows\paginas-amarillas-navantia-cadiz.ps1 --list` · `windows\paginas-amarillas-navantia-cadiz.cmd` |
| Android (APK) | `android/paginas-amarillas-navantia-cadiz.apk` (WebView + puente a Termux) | Instala el APK y pulsa «Ejecutar en Termux» (requiere Termux de F-Droid) |
| Termux | `termux/paginas-amarillas-navantia-cadiz.sh` | `bash termux/paginas-amarillas-navantia-cadiz.sh --install` · `bash termux/paginas-amarillas-navantia-cadiz.sh --list` · `bash termux/paginas-amarillas-navantia-cadiz.sh --run 1` |

- **Espejo bidireccional automático:** GitHub: https://github.com/BENDER35/paginas-amarillas-navantia-cadiz · GitLab: https://gitlab.com/BENDER_5000/paginas-amarillas-navantia-cadiz
- GitLab → GitHub: *push mirror* nativo de GitLab (Settings → Repository → Mirroring) + respaldo `mirror-pull-gitlab.yml`.
- GitHub → GitLab: workflow `mirror-to-gitlab.yml` + `scripts/mirror.sh --to gitlab` (sin `--force`; si diverge, avisa).
- Verificar sin escribir: `bash scripts/mirror.sh --to gitlab --verify` y `bash scripts/mirror.sh --to github --verify`.
- Detalle completo y comandos de compilación: [`PLATAFORMAS.md`](PLATAFORMAS.md).
<!-- PLATAFORMAS:FIN -->
