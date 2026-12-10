# paginas amarillas de la surcusal de navantia en cadiz — Euskera

> **Cadizeko Navantiaren sukurtsalaren orri horiak** (Cadizko badia).
> **Cadizko badian dauden Navantiaren zentroetako** harremanetarako datuak eta
> erreferentziazko pertsonak bilatzeko tresna: Puerto Realeko ontziola,
> La Carracako arsenal (San Fernando), Cadizko ontziola, Rotako itsas-basea
> eta Navantia Training Center, eta egoitza nagusia bere presidentearekin
> erreferentzia korporatibo gisa.

- 🐧 **Linux:** **Java** bertsioa (`java/buscador.jar`, iturburi-kodea `java/src/`-an)
- 🪟 **Windows:** **.NET 8** bertsioa (`windows-dotnet/`, `win-x64` `.exe` gisa argitaratzen da)
- 🌐 **GitHub ⇄ GitLab** ispilu bidirekzional automatikoa (ikus `docs/MIRROR.md`)

Hizkuntzak: [Español](README.md) · [English](README_english.md) · [Euskera](README_euskera.md) · [Bable / Asturianu](README_bable.md)
Gida didaktikoak: [`docs/GUIA_euskera.md`](docs/GUIA_euskera.md) · [`docs/GUIA_espanol.md`](docs/GUIA_espanol.md) · [`docs/GUIA_english.md`](docs/GUIA_english.md) · [`docs/GUIA_bable.md`](docs/GUIA_bable.md)

> ⚠️ **Datu zintzoak:** egiaztagarria den informazio publikoa soilik sartzen da,
> `datos/contactos.csv`-ko ilara bakoitzean bere iturriarekin. Egiaztautako
> telefono edo posta elektronikoko helbide publikorik ez badago, eremua hutsik
> geratzen da eta programak «(consultar web oficial)» idazten du:
> **ez da telefono-zenbakirik ez posta elektronikokorik asmatzen**.
> Navantiak ez du «Cadizko sukurtsal» bakarra: bere presentzia **Cadizko badia**
> da (San Fernando, Puerto Real, Cadiz eta Rotako hainbat zentro).

## Erabilera azkarra

```bash
# Linux (Java)
cd java && ./compilar.sh && cd ..
java -jar java/buscador.jar --listar
java -jar java/buscador.jar --buscar "puerto real"
java -jar java/buscador.jar --centro carraca
java -jar java/buscador.jar --persona ricardo
java -jar java/buscador.jar            # menu interaktiboa
```

```bat
rem Windows (.NET)
cd windows-dotnet
compilar-windows.bat
ejecutar-windows.bat --buscar "puerto real"
```

## Aukerak (bi bertsioetan)

| Aukera | Zer egiten duen |
|---|---|
| *(argumenturik gabe)* | Menu interaktiboa |
| `--listar` | Harreman guztiak zerrendatu |
| `--buscar TESTUA` | Eremu guztietan bilatu (azentu/hizki-larriarekiko indiferentea) |
| `--centro TESTUA` | Zentroaren arabera bilatu |
| `--persona TESTUA` | Erreferentziazko pertsonaren arabera bilatu |
| `--csv BIDEA` | `datos/contactos.csv` bestelakoa erabili |
| `--ayuda` | Laguntza erakutsi |

Den-dena probatu: `./probar-todo.sh`

Biltegiak: GitHub <https://github.com/BENDER35/paginas-amarillas-navantia-cadiz> ·
GitLab <https://gitlab.com/BENDER_5000/paginas-amarillas-navantia-cadiz>

MIT lizentzia. Datu publikoen gaineko bilaketa-proiektu independentea; ez da Navantiaren produktu ofiziala.
