# Guía didáctica — Páginas Amarillas de la sucursal de Navantia en Cádiz

Guía paso a paso para aprender el programa buscándolo todo tú mismo/a.
No hace falta programar: solo una terminal (Linux) o CMD/PowerShell (Windows).

## 1. ¿Qué es este programa?

Es una **agenda telefónica de consulta**: un buscador (como las antiguas
Páginas Amarillas) sobre los centros de Navantia en la **Bahía de Cádiz**.
Todos los datos viven en un único archivo legible, `datos/contactos.csv`,
que también puedes abrir con un editor de texto o una hoja de cálculo.

- **Linux** → versión en **Java**.
- **Windows** → versión en **.NET**.

Ambas hacen *exactamente lo mismo*; elige la tuya.

## 2. Los centros que encontrarás

| Centro | Municipio | Te servirá para buscar… |
|---|---|---|
| Astillero de Puerto Real (Matagorda) | Puerto Real | reparaciones y construcción naval, Calle Aurora 15 |
| Arsenal de La Carraca / Base Naval | San Fernando | instalaciones navales, C/ Arsenal de la Carraca s/n |
| Astillero de Cádiz | Cádiz | centro en la propia capital |
| Base Naval de Rota | Rota | instalaciones en la base de Rota |
| Navantia Training Center | San Fernando | formación |
| Sede central (presidente: Ricardo Domínguez García-Baquero) | Madrid | referencia corporativa de toda Navantia |

> Ejercicio: busca `carraca`, luego `rota`, luego `training`. Observa que
> puedes escribir sin acentos: `cadiz` encuentra «Cádiz».

## 3. Primera búsqueda (Linux)

```bash
cd java && ./compilar.sh     # crea buscador.jar
cd ..
java -jar java/buscador.jar --listar
java -jar java/buscador.jar --buscar "puerto real"
java -jar java/buscador.jar --centro carraca
java -jar java/buscador.jar --persona ricardo
java -jar java/buscador.jar  # menú: 1 listar · 2 buscar · 3 centro · 4 persona · 0 salir
```

Si ves «Sin resultados», prueba una palabra más corta (`cadiz`, `real`).

## 4. Primera búsqueda (Windows)

1. Instala el SDK de [.NET 8](https://dotnet.microsoft.com/download).
2. Entra en `windows-dotnet` y ejecuta `compilar-windows.bat`.
3. Ejecuta `ejecutar-windows.bat --buscar "puerto real"`.

## 5. ¿Y si un teléfono sale vacío?

Sale «(consultar web oficial)» a propósito. Este programa **nunca inventa**
teléfonos ni correos: solo publica datos con fuente citada en la columna
`fuente` del CSV. Si necesitas el teléfono actual de un centro, entra en
<https://www.navantia.es/> y sigue su formulario de contacto.

## 6. Añadir o corregir un contacto (ejercicio)

1. Abre `datos/contactos.csv` con un editor.
2. Copia una fila, cambia el `id` por uno nuevo y rellena los campos.
   **No** pongas comas dentro de un campo sin entrecomillarlo con `"…"`.
3. Si tienes un teléfono verificado, ponlo; si no, déjalo vacío.
4. Comprueba: `python3 herramientas/validar-datos.py` debe decir «OK».

## 7. Probar que todo funciona

```bash
./probar-todo.sh   # valida el CSV, prueba Java y prueba .NET
```

En Windows: `windows-dotnet\probar.bat`.

## 8. Repaso

- [ ] Sé listar todos los centros.
- [ ] Sé buscar sin escribir acentos.
- [ ] Sé filtrar por centro y por persona.
- [ ] Entiendo por qué un teléfono puede quedar vacío (fuente no verificada).
- [ ] Sé añadir una fila al CSV y validarla.
