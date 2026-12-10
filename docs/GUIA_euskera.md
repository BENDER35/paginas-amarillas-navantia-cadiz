# Gida didaktikoa — Cadizeko Navantiaren sukurtsalaren orri horiak

Urratsez urrats gida, programa zuk zeuk bilatuz ikasteko.
Ez da programaziorik behar: terminal bat (Linux) edo CMD/PowerShell (Windows) besterik ez.

## 1. Zer da programa hau?

Bilagarria den **telefono-agenda** bat da (lehengo Orri Horien antzera)
**Cadizko badian** dauden Navantiaren zentroentzat. Datu guztiak irakurtzeko
erraza den fitxategi bakarrean bizi dira: `datos/contactos.csv`. Testu-editore
batekin edo kalkulu-orri batekin ere ireki dezakezu.

- **Linux** → **Java** bertsioa.
- **Windows** → **.NET** bertsioa.

Biek *zehazki gauza bera* egiten dute; aukeratu zurea.

## 2. Aurkituko dituzun zentroak

| Zentroa | Herria | Bilatu honetarako… |
|---|---|---|
| Puerto Realeko ontziola (Matagorda) | Puerto Real | konponketak eta itsasontzi-eraikuntza, Calle Aurora 15 |
| La Carracako arsenal / Itsas-basea | San Fernando | itsas-instalazioak, C/ Arsenal de la Carraca s/n |
| Cadizko ontziola | Cadiz | hirian bertan dagoen zentroa |
| Rotako itsas-basea | Rota | Rotako baseko instalazioak |
| Navantia Training Center | San Fernando | prestakuntza |
| Egoitza nagusia (presidentea: Ricardo Domínguez García-Baquero) | Madril | Navantia osorako erreferentzia korporatiboa |

> Ariketa: bilatu `carraca`, gero `rota`, gero `training`. Konturatu azentuak
> idaztea ez dela beharrezkoa: `cadiz` hitzak «Cádiz» aurkitzen du.

## 3. Lehenengo bilaketa (Linux)

```bash
cd java && ./compilar.sh     # buscador.jar sortzen du
cd ..
java -jar java/buscador.jar --listar
java -jar java/buscador.jar --buscar "puerto real"
java -jar java/buscador.jar --centro carraca
java -jar java/buscador.jar --persona ricardo
java -jar java/buscador.jar  # menua: 1 zerrendatu · 2 bilatu · 3 zentroa · 4 pertsona · 0 irten
```

«Sin resultados» (emaitzarik ez) ikusten baduzu, saiatu hitz laburrago batekin (`cadiz`, `real`).

## 4. Lehenengo bilaketa (Windows)

1. Instalatu [.NET 8 SDK](https://dotnet.microsoft.com/download) delakoa.
2. Sartu `windows-dotnet` karpetan eta exekutatu `compilar-windows.bat`.
3. Exekutatu `ejecutar-windows.bat --buscar "puerto real"`.

## 5. Zer gertatzen da telefono bat hutsik badago?

«(consultar web oficial)» agertzen da nahita. Programak **inoiz ez ditu**
telefono-zenbakirik ez posta elektronikokorik asmatzen: CSVko `fuente`
zutabean aipatutako iturria duten datuak soilik argitaratzen ditu. Zentro
baten egungo telefonorako, sar zaitez <https://www.navantia.es/> helbidean
eta erabili bere harremanetarako formularioa.

## 6. Harreman bat gehitu edo zuzendu (ariketa)

1. Ireki `datos/contactos.csv` editore batekin.
2. Kopiatu ilara bat, eman `id` berri bat eta bete eremuak. **Ez** jarri
   komarik eremu baten barruan, `"…"` artean jarri ezean.
3. Egiaztatutako telefonoa baduzu jarri; bestela, utzi hutsik.
4. Egiaztatu: `python3 herramientas/validar-datos.py` komandoak «OK» esan behar du.

## 7. Dena funtzionatzen duela frogatu

```bash
./probar-todo.sh   # CSV baliozkotzen du, Java probatzen du, .NET probatzen du
```

Windowsen: `windows-dotnet\probar.bat`.

## 8. Errepasa

- [ ] Zentro guztiak zerrenda ditzaket.
- [ ] Akezturik gabe bil dezaket.
- [ ] Zentroaren eta pertsonaren arabera iragaz dezaket.
- [ ] Ulertzen dut zergatik egon daitekeen telefono bat hutsik (iturri egiaztatu gabea).
- [ ] CSV ilara bat gehitu eta baliozkotu dezaket.
