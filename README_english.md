# paginas amarillas de la surcusal de navantia en cadiz — English

> **Yellow Pages of the Navantia branch in Cadiz** (Bay of Cadiz).
> Search contact details and reference people for **Navantia centres in the
> Bay of Cadiz**: Puerto Real shipyard, La Carraca Arsenal (San Fernando),
> Cadiz shipyard, Rota Naval Base and the Navantia Training Center, plus
> headquarters and its president as a corporate reference person.

- 🐧 **Linux:** **Java** version (`java/buscador.jar`, source in `java/src/`)
- 🪟 **Windows:** **.NET 8** version (`windows-dotnet/`, published as a `win-x64` `.exe`)
- 🌐 Automatic bidirectional **GitHub ⇄ GitLab** mirror (see `docs/MIRROR.md`)

Languages: [Español](README.md) · [English](README_english.md) · [Euskera](README_euskera.md) · [Bable / Asturianu](README_bable.md)
Teaching guides: [`docs/GUIA_english.md`](docs/GUIA_english.md) · [`docs/GUIA_espanol.md`](docs/GUIA_espanol.md) · [`docs/GUIA_euskera.md`](docs/GUIA_euskera.md) · [`docs/GUIA_bable.md`](docs/GUIA_bable.md)

> ⚠️ **Honest data:** only verifiable public information is included, with its
> source in every row of `datos/contactos.csv`. Where no verified public phone
> or email exists, the field stays empty and the program prints
> “(consultar web oficial)” — **no phone number or email is ever invented**.
> Navantia has no single “Cadiz branch”: its presence is the **Bay of Cadiz**
> (several centres in San Fernando, Puerto Real, Cadiz and Rota).

## Quick use

```bash
# Linux (Java)
cd java && ./compilar.sh && cd ..
java -jar java/buscador.jar --listar
java -jar java/buscador.jar --buscar "puerto real"
java -jar java/buscador.jar --centro carraca
java -jar java/buscador.jar --persona ricardo
java -jar java/buscador.jar            # interactive menu
```

```bat
rem Windows (.NET)
cd windows-dotnet
compilar-windows.bat
ejecutar-windows.bat --buscar "puerto real"
```

## Options (both versions)

| Option | What it does |
|---|---|
| *(no arguments)* | Interactive menu |
| `--listar` | List every contact |
| `--buscar TEXT` | Search all fields (accent/case-insensitive) |
| `--centro TEXT` | Search by centre only |
| `--persona TEXT` | Search by reference person |
| `--csv PATH` | Use a different CSV file |
| `--ayuda` | Show help |

Test everything: `./probar-todo.sh`

Repositories: GitHub <https://github.com/BENDER35/paginas-amarillas-navantia-cadiz> ·
GitLab <https://gitlab.com/BENDER_5000/paginas-amarillas-navantia-cadiz>

MIT licence. Independent search project over public data; not an official Navantia product.
