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

---

## Legal notice

- **Unofficial nature:** This is a citizen, information-only initiative, with no affiliation to the administration, body or company whose data are collected here. It is not an official service or processing channel.
- **Accuracy and updates:** The data come from public, official sources where stated, but may contain errors or become outdated without prior notice. Always verify the information at the official source before any official or relevant use.
- **Personal data:** Only public contact data are included (public offices, switchboard/service phone numbers and institutional websites). If you are an affected person and wish to request correction, updating or deletion of your data, please open an issue in this repository or contact the project owner. Processing complies with Regulation (EU) 2016/679 (GDPR) and Spanish Organic Law 3/2018 (LOPDGDD).
- **Intellectual property and reuse:** The code is distributed under the licence stated in `LICENSE`, if any. Third-party data and content belong to their respective owners and must be reused in accordance with the terms published by each source (for example, open data terms or the ODbL licence where applicable).
- **Liability:** The author is not liable for how the information is used, for damage arising from decisions based on it, or for the content of linked sites. Using this project implies acceptance of this notice.
- **Emergencies and submitting CVs:** Do not use the phone numbers, email addresses or postal addresses in this directory for emergencies or to send your CV to the human resources department of any body or company listed here. In an emergency call 112 or contact the relevant official service directly, and to submit your CV use only the official employment channels of each body or company. This project is only an information directory and is not an official channel for assistance, processing or staff recruitment.

<!-- email-linkedin-v1.1.0 -->
## Search by email and LinkedIn (v1.1.0, 2026-12-13)

Every database in this series supports searching by email address and by LinkedIn account. Common dependency-free tool:

```bash
python3 buscar_contactos.py --email text
python3 buscar_contactos.py --linkedin company
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

The `email_verificacion` column shows each email's status (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) and the `linkedin` column holds the verified corporate page when one exists. Per-repository detail: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
