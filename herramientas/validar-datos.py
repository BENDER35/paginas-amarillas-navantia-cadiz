#!/usr/bin/env python3
"""Valida datos/contactos.csv: cabecera, ids unicos, sin telefonos/correos inventados mal formados."""
import csv, re, sys, pathlib
raiz = pathlib.Path(__file__).resolve().parent.parent
ruta = raiz / "datos" / "contactos.csv"
esperados = ["id","organizacion","centro","persona","cargo","telefono","email","direccion","municipio","provincia","web","notas","fuente"]
errores = []
with ruta.open(encoding="utf-8", newline="") as f:
    filas = list(csv.DictReader(f))
    cab = f if False else None
with ruta.open(encoding="utf-8", newline="") as f:
    lector = csv.reader(f)
    cabecera = next(lector)
if cabecera != esperados:
    errores.append(f"Cabecera inesperada: {cabecera} != {esperados}")
ids = set()
centros_cadiz = 0
for n, fila in enumerate(filas, start=2):
    if fila["id"] in ids: errores.append(f"Linea {n}: id duplicado {fila['id']}")
    ids.add(fila["id"])
    for campo in ("organizacion","centro","municipio","provincia","web","fuente"):
        if not fila[campo].strip(): errores.append(f"Linea {n}: falta {campo}")
    tel = fila["telefono"].strip()
    if tel and not re.fullmatch(r"[+0-9][0-9\s\-]{6,19}", tel):
        errores.append(f"Linea {n}: telefono con formato dudoso: {tel!r}")
    email = fila["email"].strip()
    if email and not re.fullmatch(r"[^@\s]+@[^@\s]+\.[^@\s]+", email):
        errores.append(f"Linea {n}: email invalido: {email!r}")
    web = fila["web"].strip()
    if web and not web.startswith(("http://","https://")):
        errores.append(f"Linea {n}: web sin http(s):// {web!r}")
    if "cadiz" in (fila["provincia"]+fila["municipio"]+fila["centro"]).lower():
        centros_cadiz += 1
    # Nada de datos personales inventados: si no hay telefono verificado, debe quedar vacio.
for clave, texto in [("Puerto Real","puerto real"),("La Carraca","carraca"),("Rota","rota"),("Presidente","ricardo")]:
    todo = " ".join(" ".join(f.values()) for f in filas).lower()
    if texto not in todo:
        errores.append(f"Falta un registro clave: {clave} ({texto})")
if len(filas) < 5: errores.append(f"Solo hay {len(filas)} filas; se esperaban al menos 5")
if centros_cadiz < 3: errores.append(f"Solo {centros_cadiz} registros de Cadiz; se esperaban al menos 3")
if errores:
    print("ERRORES DE VALIDACION:")
    for e in errores: print(" -", e)
    sys.exit(1)
print(f"OK: {len(filas)} contactos validos, {centros_cadiz} de Cadiz/Bahia de Cadiz, ids unicos, formatos correctos.")
