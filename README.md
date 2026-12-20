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

---

## Aviso legal

- **Carácter no oficial:** Este proyecto es una iniciativa ciudadana e informativa, sin vinculación con la administración, organismo o empresa cuyos datos se recopilan. No es un canal oficial de atención ni de tramitación.
- **Veracidad y actualización:** Los datos proceden de fuentes públicas y oficiales cuando así se indica, pero pueden contener errores o quedar desactualizados sin previo aviso. Verifica siempre la información en la fuente oficial antes de cualquier uso oficial o relevante.
- **Datos personales:** Solo se incluyen datos de contacto públicos (cargos, teléfonos de centralita/servicios y webs institucionales). Si eres una persona afectada y quieres solicitar la corrección, actualización o eliminación de tus datos, abre un *issue* en este repositorio o contacta con la persona titular del proyecto. El tratamiento se realiza conforme al Reglamento (UE) 2016/679 (RGPD) y la Ley Orgánica 3/2018 (LOPDGDD).
- **Propiedad intelectual y reutilización:** El código se distribuye bajo la licencia indicada en `LICENSE`, si existe. Los datos y contenidos de terceros pertenecen a sus respectivos titulares y deben reutilizarse respetando las condiciones publicadas por cada fuente (por ejemplo, términos de *open data* o licencia ODbL cuando proceda).
- **Responsabilidad:** La persona autora no responde del uso que se haga de la información ni de los daños derivados de decisiones tomadas basándose en ella, ni de los contenidos de los sitios enlazados. El uso de este proyecto implica aceptar este aviso.
- **Emergencias y envío de currículums:** No utilices los teléfonos, correos electrónicos ni direcciones de este directorio para casos de emergencia ni para enviar tu currículum al departamento de recursos humanos de ningún organismo o empresa. En caso de emergencia llama al 112 o contacta directamente con el servicio oficial correspondiente, y para enviar tu currículum utiliza únicamente los canales oficiales de empleo de cada organismo o empresa. Este proyecto es solo un directorio informativo y no es un canal oficial de atención, tramitación ni selección de personal.

<!-- email-linkedin-v1.1.0 -->
## Búsqueda por correo y LinkedIn (v1.1.0, 2026-12-13)

Todas las bases de datos de esta serie aceptan búsqueda por correo electrónico y por cuenta de LinkedIn. Herramienta común sin dependencias:

```bash
python3 buscar_contactos.py --email texto
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

La columna `email_verificacion` indica el estado de cada correo (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) y la columna `linkedin` contiene la página corporativa verificada cuando existe. Detalle por repositorio: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.

---

## Versión para Linux de bajos recursos / equipos antiguos (release aparte)

Se publica una release separada **`v2026.12.20-lowres`** pensada para equipos con pocos recursos o hardware antiguo.

### Qué incluye (cuando aplica)
- `*-lowres-linux-x86_64.zip` / `.tar.gz`: paquete portable para Linux (incluye scripts `.py`/`.sh`, `.jar` Java si existe, y datos). Funciona en PCs antiguos con Linux 32/64-bit y pocos recursos.
- `*_lowres_amd64.deb`: paquete Debian/Ubuntu (amd64) que instala el contenido en `/opt/<app>/` y un lanzador en `/usr/local/bin/`.
- Para repos con Java: se incluye JAR ejecutable (`java -jar ...`) compatible con JRE 8+ (apto para equipos antiguos).
- Para repos con Python: script ejecutable con Python 3 (sin dependencias pesadas).
- Para repos con .NET: se incluye código fuente y se recomienda la build framework-dependent para bajo consumo; binarios self-contained solo en arquitecturas soportadas.

### Recomendaciones para equipos antiguos / bajos recursos
- Linux: usar el `.deb` o el `.tar.gz` portable. Preferir el JAR/script (mínimo consumo de RAM).
- Windows antiguo: usar el `.jar` con JRE 8+ o el `.exe` si se incluye.
- Evitar ejecutar varias búsquedas en paralelo; usar `--help` para opciones de límite.
- No requiere GPU ni servicios en segundo plano.
