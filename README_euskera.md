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

---

## Lege-oharra

- **Izaki ez-ofiziala:** Proiektu hau herritarren ekimen informatiboa da, eta ez du loturarik datuak biltzen diren administrazio, erakunde edo enpresarekin. Ez da arreta edo tramiteetarako bide ofizial bat.
- **Egiazintasuna eta eguneratzea:** Datuak iturri publiko eta ofizialetatik datoz, hala adierazita dagoenean, baina akatsak izan ditzakete edo eguneratu gabe gelditu daitezke aurretiko abisurik gabe. Egiaztatu informazioa beti iturri ofizialean, erabilera ofizial edo garrantzitsuren aurretik.
- **Datu pertsonalak:** Harremanetarako datu publikoak bakarrik sartzen dira (kargu publikoak, zentralitako eta zerbitzuetako telefonoak, eta erakunde-webguneak). Kaltetutako pertsona bazara eta zure datuen zuzenketa, eguneratzea edo ezabatzea eskatu nahi baduzu, ireki *issue* bat biltegi honetan edo jarri harremanetan proiektuaren titularrarekin. Tratamendua (EB) 2016/679 Erregelamenduaren (DBEO/GDPR) eta 3/2018 Lege Organikoaren (LOPDGDD) arabera egiten da.
- **Jabetza intelektuala eta berrerabilpena:** Kodea `LICENSE` fitxategian adierazitako lizentziaren babesean banatzen da, halakorik badago. Hirugarrenen datuak eta edukiak dagozkien titularrenak dira, eta iturri bakoitzak argitaratutako baldintzak errespetatuz berrerabili behar dira (adibidez, open data baldintzak edo ODbL lizentzia, hala dagokionean).
- **Erantzukizuna:** Egilea ez da informazioaren erabileraz, horretan oinarritutako erabakietatik sortutako kalteez, ezta estekatutako guneetako edukiez ere erantzule egiten. Proiektu hau erabiltzeak lege-oharra onartzea dakar.
- **Larrialdiak eta curriculumak bidaltzea:** Ez erabili direktorio honetako telefonoak, helbide elektronikoak ezta helbideak ere larrialdietarako edo erakunderen edo enpresaren giza baliabideen sailera zure curriculuma bidaltzeko. Larrialdi-kasu batean deitu 112 zenbakira edo jarri harremanetan zuzenean dagokion zerbitzu ofizialarekin, eta zure curriculuma bidaltzeko erabili erakunde edo enpresa bakoitzaren lan-kanal ofizialak bakarrik. Proiektu hau informazio-direktorio bat baino ez da, eta ez da arreta, izapide edo langileen hautaketarako bide ofizial bat.

<!-- email-linkedin-v1.1.0 -->
## Posta elektronikoaren eta LinkedInen bidezko bilaketa (v1.1.0, 2026-12-13)

Serie honetako datu-base guztiek posta elektronikoaren eta LinkedIn kontuaren bidezko bilaketa onartzen dute. Mendekotasunik gabeko tresna komun:

```bash
python3 buscar_contactos.py --email testua
python3 buscar_contactos.py --linkedin enpresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

`email_verificacion` zutabeak posta bakoitzaren egoera erakusten du (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) eta `linkedin` zutabeak egiaztatutako enpresa orria dauka existitzen bada. Xehetasunak: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
