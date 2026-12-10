import java.io.*;
import java.nio.charset.StandardCharsets;
import java.nio.file.*;
import java.text.Normalizer;
import java.util.*;

/**
 * Paginas Amarillas de la sucursal de Navantia en Cadiz — version Linux (Java).
 * Busca centros, personas de referencia y datos de contacto publicos
 * en datos/contactos.csv. No inventa telefonos ni correos: si un campo
 * esta vacio, indica que hay que consultar la web oficial.
 *
 * Uso:
 *   java -jar buscador.jar              -> menu interactivo
 *   java -jar buscador.jar --listar
 *   java -jar buscador.jar --buscar puerto real
 *   java -jar buscador.jar --centro carraca
 *   java -jar buscador.jar --persona ricardo
 *   java -jar buscador.jar --buscar cadiz --csv datos/contactos.csv
 */
public class PaginasAmarillasNavantiaCadiz {
    static final String TITULO = "Paginas Amarillas de la sucursal de Navantia en Cadiz";
    static final String[] CAMPOS = {"id","organizacion","centro","persona","cargo","telefono","email","direccion","municipio","provincia","web","notas","fuente"};

    record Contacto(Map<String,String> v) {
        String get(String k){ return v.getOrDefault(k,""); }
        String texto(){ return String.join(" ", v.values()).toLowerCase(Locale.ROOT); }
        void imprimir(){
            System.out.println("--------------------------------------------------");
            System.out.println("ID: " + get("id") + " | " + get("organizacion") + " — " + get("centro"));
            if (!get("persona").isBlank()) System.out.println("Persona de referencia: " + get("persona") + (get("cargo").isBlank()?"":" ("+get("cargo")+")"));
            else if (!get("cargo").isBlank()) System.out.println("Cargo/area: " + get("cargo"));
            System.out.println("Telefono: " + (get("telefono").isBlank() ? "(consultar web oficial)" : get("telefono")));
            System.out.println("Email: " + (get("email").isBlank() ? "(consultar web oficial)" : get("email")));
            System.out.println("Direccion: " + get("direccion") + ", " + get("municipio") + " (" + get("provincia") + ")");
            System.out.println("Web: " + get("web"));
            System.out.println("Notas: " + get("notas"));
            System.out.println("Fuente: " + get("fuente"));
        }
    }

    static String norm(String s){
        if (s==null) return "";
        String n = Normalizer.normalize(s, Normalizer.Form.NFD);
        n = n.replaceAll("\\p{InCombiningDiacriticalMarks}+","");
        return n.toLowerCase(Locale.ROOT).trim();
    }

    static List<List<String>> parseCsv(String texto){
        List<List<String>> filas = new ArrayList<>();
        List<String> fila = new ArrayList<>();
        StringBuilder campo = new StringBuilder();
        boolean enComillas = false;
        for (int i=0;i<texto.length();i++){
            char c = texto.charAt(i);
            if (enComillas){
                if (c=='"'){
                    if (i+1<texto.length() && texto.charAt(i+1)=='"'){ campo.append('"'); i++; }
                    else enComillas=false;
                } else campo.append(c);
            } else if (c=='"') enComillas=true;
            else if (c==','){ fila.add(campo.toString()); campo.setLength(0); }
            else if (c=='\n'){ fila.add(campo.toString()); campo.setLength(0); filas.add(fila); fila=new ArrayList<>(); }
            else if (c!='\r') campo.append(c);
        }
        if (campo.length()>0 || !fila.isEmpty()){ fila.add(campo.toString()); filas.add(fila); }
        return filas;
    }

    static Path buscarCsv(String rutaArg){
        List<Path> candidatos = new ArrayList<>();
        if (rutaArg!=null && !rutaArg.isBlank()) candidatos.add(Path.of(rutaArg));
        Path cwd = Path.of("").toAbsolutePath();
        Path exe = null;
        try {
            var loc = PaginasAmarillasNavantiaCadiz.class.getProtectionDomain().getCodeSource().getLocation();
            if (loc!=null) exe = Path.of(loc.toURI());
        } catch (Exception ignored) {}
        List<Path> bases = new ArrayList<>();
        bases.add(cwd);
        if (exe!=null) bases.add(exe.toAbsolutePath().getParent());
        for (Path b: bases){
            if (b==null) continue;
            for (int i=0;i<5;i++){
                candidatos.add(b.resolve("datos/contactos.csv"));
                candidatos.add(b.resolve("contactos.csv"));
                candidatos.add(b.resolve("../datos/contactos.csv"));
                b = b.getParent(); if (b==null) break;
            }
        }
        for (Path p: candidatos) if (Files.exists(p)) return p;
        return candidatos.isEmpty()? Path.of("datos/contactos.csv") : candidatos.get(0);
    }

    static List<Contacto> cargar(Path csv) throws IOException {
        String texto = Files.readString(csv, StandardCharsets.UTF_8);
        var filas = parseCsv(texto);
        List<Contacto> out = new ArrayList<>();
        if (filas.isEmpty()) return out;
        var cab = filas.get(0);
        for (int i=1;i<filas.size();i++){
            var f = filas.get(i);
            if (f.stream().allMatch(String::isBlank)) continue;
            Map<String,String> m = new LinkedHashMap<>();
            for (int j=0;j<CAMPOS.length;j++) m.put(CAMPOS[j], j<f.size()? f.get(j).trim() : "");
            out.add(new Contacto(m));
        }
        return out;
    }

    static void mostrar(List<Contacto> lista){
        if (lista.isEmpty()){ System.out.println("Sin resultados. Prueba con: cadiz, puerto real, carraca, rota, presidente, training"); return; }
        for (var c: lista) c.imprimir();
        System.out.println("--------------------------------------------------");
        System.out.println("Total: " + lista.size());
    }

    static List<Contacto> filtrar(List<Contacto> todos, String campo, String texto){
        String q = norm(texto);
        List<Contacto> out = new ArrayList<>();
        for (var c: todos){
            String hay = campo==null ? norm(c.texto()) : norm(c.get(campo));
            if (q.isEmpty() || hay.contains(q)) out.add(c);
        }
        return out;
    }

    static void ayuda(){
        System.out.println(TITULO + " (Linux/Java)");
        System.out.println("Uso:");
        System.out.println("  (sin argumentos)        Menu interactivo");
        System.out.println("  --listar                Listar todos los contactos");
        System.out.println("  --buscar TEXTO          Buscar en todos los campos (sin acentos)");
        System.out.println("  --centro TEXTO          Buscar por centro");
        System.out.println("  --persona TEXTO         Buscar por persona de referencia");
        System.out.println("  --csv RUTA              Ruta alternativa a contactos.csv");
        System.out.println("  --ayuda                 Esta ayuda");
        System.out.println("Ejemplos: --buscar \"puerto real\" | --centro carraca | --persona ricardo");
    }

    public static void main(String[] args) throws Exception {
        String csvArg=null; List<String> resto=new ArrayList<>();
        for (int i=0;i<args.length;i++){
            if (args[i].equals("--csv") && i+1<args.length) csvArg=args[++i];
            else resto.add(args[i]);
        }
        Path csv = buscarCsv(csvArg);
        if (!Files.exists(csv)){
            System.err.println("No se encuentra datos/contactos.csv (buscado en " + csv.toAbsolutePath() + ").");
            System.err.println("Ejecuta desde la raiz del proyecto o usa --csv RUTA.");
            System.exit(2);
        }
        List<Contacto> todos = cargar(csv);
        if (resto.isEmpty()){
            // Interactivo; con stdin cerrado/EOF sale limpiamente (util en pruebas).
            Scanner sc = new Scanner(System.in, StandardCharsets.UTF_8);
            System.out.println(TITULO + " — " + todos.size() + " contactos (Bahia de Cadiz)");
            System.out.println("Menu: 1=Listar  2=Buscar texto  3=Por centro  4=Por persona  0=Salir");
            while (true){
                System.out.print("> ");
                if (!sc.hasNextLine()) break;
                String op = sc.nextLine().trim();
                if (op.isEmpty()) continue;
                if (op.equals("0") || op.equalsIgnoreCase("salir") || op.equalsIgnoreCase("exit") || op.equalsIgnoreCase("quit")) break;
                if (op.equals("1")) mostrar(todos);
                else if (op.equals("2")||op.equals("3")||op.equals("4")){
                    System.out.print("Texto a buscar: ");
                    if (!sc.hasNextLine()) break;
                    String q = sc.nextLine().trim();
                    String campo = op.equals("2")?null:op.equals("3")?"centro":"persona";
                    mostrar(filtrar(todos,campo,q));
                } else System.out.println("Opcion no valida: usa 1,2,3,4,0");
            }
            return;
        }
        String modo = resto.get(0);
        String q = resto.size()>1 ? String.join(" ", resto.subList(1,resto.size())) : "";
        switch (modo){
            case "--ayuda","-h","--help" -> ayuda();
            case "--listar" -> mostrar(todos);
            case "--buscar" -> mostrar(filtrar(todos,null,q));
            case "--centro" -> {
                // --centro sin texto lista centros via buscar en centro=""; con texto filtra
                mostrar(filtrar(todos,"centro",q));
            }
            case "--persona" -> mostrar(filtrar(todos,"persona",q));
            default -> { System.err.println("Opcion desconocida: "+modo); ayuda(); System.exit(2); }
        }
    }
}
