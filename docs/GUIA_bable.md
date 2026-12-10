# Guía didáctica — Páxines marielles de la sucursal de Navantia en Cádiz (bable)

Guía pasu a pasu pa deprender el programa buscándolo todo tu mesmu.
Nun fai falta programar: namás una terminal (Linux) o CMD/PowerShell (Windows).

## 1. ¿Qué ye esti programa?

Ye una **axenda telefónica de consulta**: un buscador (como les antigües
Páxines Marielles) sobre los centros de Navantia na **bahía de Cádiz**.
Tolos datos viven nun únicu ficheru llexible, `datos/contactos.csv`, que
tamién puedes abrir con un editor de testu o una fueya de cálculu.

- **Linux** → versión en **Java**.
- **Windows** → versión en **.NET**.

Dambes faen *esautamente lo mesmo*; escueye la tuya.

## 2. Los centros que vas atopar

| Centru | Conceyu | Vas sirvir pa buscar… |
|---|---|---|
| Astilleru de Puerto Real (Matagorda) | Puerto Real | reparaciones y construcción naval, cai Aurora 15 |
| Arsenal de La Carraca / Base Naval | San Fernando | instalaciones navales, C/ Arsenal de la Carraca s/n |
| Astilleru de Cádiz | Cádiz | centru na propia capital |
| Base Naval de Rota | Rota | instalaciones na base de Rota |
| Navantia Training Center | San Fernando | formación |
| Sede central (presidente: Ricardo Domínguez García-Baquero) | Madrid | referencia corporativa de toa Navantia |

> Exerciciu: busca `carraca`, llueu `rota`, llueu `training`. Fíxate que
> puedes escribir ensin acentos: `cadiz` atopa «Cádiz».

## 3. Primer busca (Linux)

```bash
cd java && ./compilar.sh     # crea buscador.jar
cd ..
java -jar java/buscador.jar --listar
java -jar java/buscador.jar --buscar "puerto real"
java -jar java/buscador.jar --centro carraca
java -jar java/buscador.jar --persona ricardo
java -jar java/buscador.jar  # menú: 1 llistar · 2 buscar · 3 centru · 4 persona · 0 salir
```

Si ves «Sin resultados», prueba una pallabra más curtia (`cadiz`, `real`).

## 4. Primer busca (Windows)

1. Instala'l SDK de [.NET 8](https://dotnet.microsoft.com/download).
2. Entra en `windows-dotnet` y executa `compilar-windows.bat`.
3. Executa `ejecutar-windows.bat --buscar "puerto real"`.

## 5. ¿Y si un teléfonu sale vacíu?

Sale «(consultar web oficial)» a mou propósito. Esti programa **nunca inventa**
teléfonos nin correos: solu publica datos con fonte citada na columna
`fuente` del CSV. Si necesitas el teléfonu actual d'un centru, entra en
<https://www.navantia.es/> y sigue'l so formulariu de contautu.

## 6. Amestar o correxir un contautu (exerciciu)

1. Abre `datos/contactos.csv` con un editor.
2. Copia una fila, cámbiala'l `id` por unu nuevu y rellena los campos.
   **Non** pongas comes dientro d'un campu ensin entrecomillalo con `"…"`.
3. Si ties un teléfonu verificáu, ponlo; si non, déxalo vacíu.
4. Comprueba: `python3 herramientas/validar-datos.py` tien que dicir «OK».

## 7. Probar que too funciona

```bash
./probar-todo.sh   # valida'l CSV, prueba Java y prueba .NET
```

En Windows: `windows-dotnet\probar.bat`.

## 8. Repasu

- [ ] Sé llistar tolos centros.
- [ ] Sé buscar ensin escribir acentos.
- [ ] Sé filtrar pol centru y pola persona.
- [ ] Entiendo por qué un teléfonu puede quedar vacíu (fonte nun verificada).
- [ ] Sé amestar una fila al CSV y validala.
