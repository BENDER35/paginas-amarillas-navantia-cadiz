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

---

## Avisu llegal

- **Carácter non oficial:** Esti proyeutu ye una iniciativa ciudadana ya informativa, ensin vinculación cola alministración, organismu o empresa de la que se recueyen los datos. Nun ye un canal oficial d'atención nin de tramitación.
- **Veracidá y actualización:** Los datos vienen de fontes públiques y oficiales cuando asina s'indica, pero pueden contener fallos o quedar desactualizaos ensin preavisu. Verifica siempre la información na fonte oficial enantes de cualquier usu oficial o relevante.
- **Datos personales:** Solo s'inclúin datos de contautu públicos (cargos, teléfonos de centralina/servicios y webs institucionales). Si yes una persona afeutada y quies solicitar la correición, actualización o eliminación de los tos datos, abre un *issue* nesti repositoriu o contauta cola persona titular del proyeutu. El tratamientu realízase conforme al Reglamentu (UE) 2016/679 (RGPD) y la Llei Orgánica 3/2018 (LOPDGDD).
- **Propiedá intelectual y reutilización:** El códigu distribúise baxo la llicencia indicada en `LICENSE`, si esiste. Los datos y conteníos de terceros pertenecen a los sos correspondientes titulares y tienen que reutilizase respetando les condiciones publicaes por cada fonte (por exemplu, términos d'*open data* o llicencia ODbL cuando proceda).
- **Responsabilidá:** La persona autora nun responde del usu que se faiga de la información nin de los daños derivaos de decisiones tomaes basándose nella, nin de los conteníos de los sitios enllazaos. L'usu d'esti proyeutu implica aceptar esti avisu.
- **Emerxencies y unviu de currículums:** Nun uses los teléfonos, correos electrónicos nin direiciones d'esti direutoriu pa casos d'emerxencia nin pa unviar el tos currículum al departamentu de recursos humanos de nengún organismu nin empresa. Nuna emerxencia llama al 112 o contauta direutamente col serviciu oficial correspondiente, y pa unviar el tos currículum usa namái los canales oficiales d'emplegu de cada organismu o empresa. Esti proyeutu ye namái un direutoriu informativu y nun ye un canal oficial d'atención, tramitación nin selección de personal.

<!-- email-linkedin-v1.1.0 -->
## Busca por corréu electrónicu y LinkedIn (v1.1.0, 2026-12-13)

Toles les bases de datos d'esta serie acepten busca por corréu electrónicu y por cuenta de LinkedIn. Ferramienta común ensin dependencies:

```bash
python3 buscar_contactos.py --email testu
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

La columna `email_verificacion` amuesa l'estáu de cada corréu (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) y la columna `linkedin` contién la páxina corporativa verificada cuando esiste. Detalle por repositoriu: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
