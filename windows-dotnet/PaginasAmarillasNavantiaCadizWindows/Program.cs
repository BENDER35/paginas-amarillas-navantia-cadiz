using System.Globalization;
using System.Text;

// Paginas Amarillas de la sucursal de Navantia en Cadiz — version Windows (.NET).
// Busca centros, personas de referencia y datos de contacto publicos
// en datos\contactos.csv. No inventa telefonos ni correos: si un campo
// esta vacio, indica que hay que consultar la web oficial.
//
// Uso:
//   PaginasAmarillasNavantiaCadiz.exe              -> menu interactivo
//   PaginasAmarillasNavantiaCadiz.exe --listar
//   PaginasAmarillasNavantiaCadiz.exe --buscar puerto real
//   PaginasAmarillasNavantiaCadiz.exe --centro carraca
//   PaginasAmarillasNavantiaCadiz.exe --persona ricardo
//   PaginasAmarillasNavantiaCadiz.exe --buscar cadiz --csv datos\contactos.csv

const string Titulo = "Paginas Amarillas de la sucursal de Navantia en Cadiz";
string[] campos = { "id","organizacion","centro","persona","cargo","telefono","email","direccion","municipio","provincia","web","notas","fuente" };

string Norm(string? s)
{
    if (string.IsNullOrEmpty(s)) return "";
    var n = s.Normalize(NormalizationForm.FormD);
    var sb = new StringBuilder();
    foreach (var ch in n)
        if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(ch);
    return sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant().Trim();
}

List<List<string>> ParseCsv(string texto)
{
    var filas = new List<List<string>>();
    var fila = new List<string>();
    var campo = new StringBuilder();
    bool enComillas = false;
    for (int i = 0; i < texto.Length; i++)
    {
        char c = texto[i];
        if (enComillas)
        {
            if (c == '"')
            {
                if (i + 1 < texto.Length && texto[i + 1] == '"') { campo.Append('"'); i++; }
                else enComillas = false;
            }
            else campo.Append(c);
        }
        else if (c == '"') enComillas = true;
        else if (c == ',') { fila.Add(campo.ToString()); campo.Clear(); }
        else if (c == '\n') { fila.Add(campo.ToString()); campo.Clear(); filas.Add(fila); fila = new List<string>(); }
        else if (c != '\r') campo.Append(c);
    }
    if (campo.Length > 0 || fila.Count > 0) { fila.Add(campo.ToString()); filas.Add(fila); }
    return filas;
}

string? BuscarCsv(string? rutaArg)
{
    var candidatos = new List<string>();
    if (!string.IsNullOrWhiteSpace(rutaArg)) candidatos.Add(rutaArg);
    var bases = new List<string> { Directory.GetCurrentDirectory() };
    var exeDir = AppContext.BaseDirectory;
    if (!string.IsNullOrEmpty(exeDir)) bases.Add(exeDir);
    foreach (var b0 in bases)
    {
        var b = b0;
        for (int i = 0; i < 5 && !string.IsNullOrEmpty(b); i++)
        {
            candidatos.Add(Path.Combine(b, "datos", "contactos.csv"));
            candidatos.Add(Path.Combine(b, "contactos.csv"));
            var padre = Directory.GetParent(b);
            if (padre == null) break;
            b = padre.FullName;
        }
    }
    foreach (var c in candidatos) if (File.Exists(c)) return c;
    return candidatos.Count > 0 ? candidatos[0] : Path.Combine("datos", "contactos.csv");
}

string Get(Dictionary<string,string> v, string k) => v.TryGetValue(k, out var x) ? x : "";

void Imprimir(Dictionary<string,string> v)
{
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"ID: {Get(v,"id")} | {Get(v,"organizacion")} — {Get(v,"centro")}");
    if (!string.IsNullOrWhiteSpace(Get(v,"persona")))
        Console.WriteLine($"Persona de referencia: {Get(v,"persona")}" + (string.IsNullOrWhiteSpace(Get(v,"cargo")) ? "" : $" ({Get(v,"cargo")})"));
    else if (!string.IsNullOrWhiteSpace(Get(v,"cargo")))
        Console.WriteLine($"Cargo/area: {Get(v,"cargo")}");
    Console.WriteLine($"Telefono: {(string.IsNullOrWhiteSpace(Get(v,"telefono")) ? "(consultar web oficial)" : Get(v,"telefono"))}");
    Console.WriteLine($"Email: {(string.IsNullOrWhiteSpace(Get(v,"email")) ? "(consultar web oficial)" : Get(v,"email"))}");
    Console.WriteLine($"Direccion: {Get(v,"direccion")}, {Get(v,"municipio")} ({Get(v,"provincia")})");
    Console.WriteLine($"Web: {Get(v,"web")}");
    Console.WriteLine($"Notas: {Get(v,"notas")}");
    Console.WriteLine($"Fuente: {Get(v,"fuente")}");
}

void Mostrar(List<Dictionary<string,string>> lista)
{
    if (lista.Count == 0)
    {
        Console.WriteLine("Sin resultados. Prueba con: cadiz, puerto real, carraca, rota, presidente, training");
        return;
    }
    foreach (var c in lista) Imprimir(c);
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Total: {lista.Count}");
}

List<Dictionary<string,string>> Filtrar(List<Dictionary<string,string>> todos, string? campo, string texto)
{
    var q = Norm(texto);
    var outList = new List<Dictionary<string,string>>();
    foreach (var c in todos)
    {
        string hay = campo == null ? Norm(string.Join(" ", c.Values)) : Norm(Get(c, campo));
        if (q.Length == 0 || hay.Contains(q)) outList.Add(c);
    }
    return outList;
}

void Ayuda()
{
    Console.WriteLine($"{Titulo} (Windows/.NET)");
    Console.WriteLine("Uso:");
    Console.WriteLine("  (sin argumentos)        Menu interactivo");
    Console.WriteLine("  --listar                Listar todos los contactos");
    Console.WriteLine("  --buscar TEXTO          Buscar en todos los campos (sin acentos)");
    Console.WriteLine("  --centro TEXTO          Buscar por centro");
    Console.WriteLine("  --persona TEXTO         Buscar por persona de referencia");
    Console.WriteLine("  --csv RUTA              Ruta alternativa a contactos.csv");
    Console.WriteLine("  --ayuda                 Esta ayuda");
    Console.WriteLine("Ejemplos: --buscar \"puerto real\" | --centro carraca | --persona ricardo");
}

// --- main ---
Console.OutputEncoding = Encoding.UTF8;
string? csvArg = null;
var resto = new List<string>();
for (int i = 0; i < args.Length; i++)
{
    if (args[i] == "--csv" && i + 1 < args.Length) csvArg = args[++i];
    else resto.Add(args[i]);
}
var csv = BuscarCsv(csvArg);
if (csv == null || !File.Exists(csv))
{
    Console.Error.WriteLine($"No se encuentra datos\\contactos.csv (buscado en {csv}).");
    Console.Error.WriteLine("Ejecuta desde la raiz del proyecto o usa --csv RUTA.");
    return 2;
}
var filas = ParseCsv(File.ReadAllText(csv, Encoding.UTF8));
var todos = new List<Dictionary<string,string>>();
for (int i = 1; i < filas.Count; i++)
{
    var f = filas[i];
    if (f.All(String.IsNullOrWhiteSpace)) continue;
    var m = new Dictionary<string,string>();
    for (int j = 0; j < campos.Length; j++) m[campos[j]] = j < f.Count ? f[j].Trim() : "";
    todos.Add(m);
}

if (resto.Count == 0)
{
    Console.WriteLine($"{Titulo} — {todos.Count} contactos (Bahia de Cadiz)");
    Console.WriteLine("Menu: 1=Listar  2=Buscar texto  3=Por centro  4=Por persona  0=Salir");
    while (true)
    {
        Console.Write("> ");
        var op = Console.ReadLine();
        if (op == null) break;
        op = op.Trim();
        if (op.Length == 0) continue;
        if (op == "0" || op.Equals("salir", StringComparison.OrdinalIgnoreCase) || op.Equals("exit", StringComparison.OrdinalIgnoreCase) || op.Equals("quit", StringComparison.OrdinalIgnoreCase)) break;
        if (op == "1") Mostrar(todos);
        else if (op is "2" or "3" or "4")
        {
            Console.Write("Texto a buscar: ");
            var qInter = Console.ReadLine();
            if (qInter == null) break;
            string? campo = op == "2" ? null : op == "3" ? "centro" : "persona";
            Mostrar(Filtrar(todos, campo, qInter.Trim()));
        }
        else Console.WriteLine("Opcion no valida: usa 1,2,3,4,0");
    }
    return 0;
}

string modo = resto[0];
string q = resto.Count > 1 ? string.Join(" ", resto.Skip(1)) : "";
switch (modo)
{
    case "--ayuda": case "-h": case "--help": Ayuda(); break;
    case "--listar": Mostrar(todos); break;
    case "--buscar": Mostrar(Filtrar(todos, null, q)); break;
    case "--centro": Mostrar(Filtrar(todos, "centro", q)); break;
    case "--persona": Mostrar(Filtrar(todos, "persona", q)); break;
    default:
        Console.Error.WriteLine($"Opcion desconocida: {modo}");
        Ayuda();
        return 2;
}
return 0;
