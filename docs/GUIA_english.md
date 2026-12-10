# Teaching guide — Yellow Pages of the Navantia branch in Cadiz

A step-by-step guide to learn the program by searching yourself.
No programming needed: just a terminal (Linux) or CMD/PowerShell (Windows).

## 1. What is this program?

It is a **searchable phone book** (like the old Yellow Pages) for Navantia
centres around the **Bay of Cadiz**. All data lives in one readable file,
`datos/contactos.csv`, which you can also open in a text editor or spreadsheet.

- **Linux** → **Java** version.
- **Windows** → **.NET** version.

Both do *exactly the same thing*; pick yours.

## 2. The centres you will find

| Centre | Town | Search it for… |
|---|---|---|
| Puerto Real shipyard (Matagorda) | Puerto Real | repairs and shipbuilding, Calle Aurora 15 |
| La Carraca Arsenal / Naval Base | San Fernando | naval facilities, C/ Arsenal de la Carraca s/n |
| Cadiz shipyard | Cadiz | centre in the city itself |
| Rota Naval Base | Rota | facilities at the Rota base |
| Navantia Training Center | San Fernando | training |
| Headquarters (president: Ricardo Domínguez García-Baquero) | Madrid | corporate reference for all of Navantia |

> Exercise: search `carraca`, then `rota`, then `training`. Notice accents are
> optional: `cadiz` matches “Cádiz”.

## 3. First search (Linux)

```bash
cd java && ./compilar.sh     # builds buscador.jar
cd ..
java -jar java/buscador.jar --listar
java -jar java/buscador.jar --buscar "puerto real"
java -jar java/buscador.jar --centro carraca
java -jar java/buscador.jar --persona ricardo
java -jar java/buscador.jar  # menu: 1 list · 2 search · 3 centre · 4 person · 0 exit
```

If you see “Sin resultados” (no results), try a shorter word (`cadiz`, `real`).

## 4. First search (Windows)

1. Install the [.NET 8 SDK](https://dotnet.microsoft.com/download).
2. Go into `windows-dotnet` and run `compilar-windows.bat`.
3. Run `ejecutar-windows.bat --buscar "puerto real"`.

## 5. What if a phone number is blank?

It shows “(consultar web oficial)” on purpose. This program **never invents**
phone numbers or emails: it only publishes data whose source is cited in the
CSV `fuente` column. For a centre’s current phone, visit
<https://www.navantia.es/> and use its contact form.

## 6. Adding or fixing a contact (exercise)

1. Open `datos/contactos.csv` in an editor.
2. Copy a row, give it a new `id`, fill in the fields. Do **not** put commas
   inside a field unless you wrap it in `"…"`.
3. Add a phone only if you verified it; otherwise leave it blank.
4. Check: `python3 herramientas/validar-datos.py` should print “OK”.

## 7. Prove everything works

```bash
./probar-todo.sh   # validates the CSV, tests Java, tests .NET
```

On Windows: `windows-dotnet\probar.bat`.

## 8. Recap checklist

- [ ] I can list every centre.
- [ ] I can search without typing accents.
- [ ] I can filter by centre and by person.
- [ ] I understand why a phone may be blank (unverified source).
- [ ] I can add a CSV row and validate it.
