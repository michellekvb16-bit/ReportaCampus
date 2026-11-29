using System.Globalization;
using ReportaCampus.Models;

namespace ReportaCampus.Services;

// Datos de ejemplo de la app (sin servidor)
public static class AppState
{
    public const string NombreUsuario = "María";
    public const string InicialesUsuario = "ML";

    public static readonly Tecnico Jorge = new() { Nombre = "Jorge Andrade", Iniciales = "JA" };
    public static readonly Tecnico Ana = new() { Nombre = "Ana Vega", Iniciales = "AV" };
    public static readonly Tecnico Luis = new() { Nombre = "Luis Mena", Iniciales = "LM" };
    public static readonly List<Tecnico> Tecnicos = new() { Jorge, Ana, Luis };

    public static List<Reporte> Reportes { get; } = CrearDatosIniciales();

    public static Reporte? Buscar(int numero) => Reportes.FirstOrDefault(r => r.Numero == numero);

    // El reporte activo más reciente del usuario (para "Lo último" en Inicio)
    public static Reporte? UltimoActivo => Reportes
        .Where(r => r.EsMio && r.Estado != EstadoReporte.Resuelto)
        .OrderByDescending(r => r.Numero)
        .FirstOrDefault();

    // Crea el reporte que se armó conversando con Remi
    public static Reporte CrearReporte(string edificio, string aula, string danio, string foto)
    {
        var reporte = new Reporte
        {
            Numero = Reportes.Max(r => r.Numero) + 1,
            Titulo = TituloDesde(danio),
            Danio = danio,
            Lugar = $"{edificio} · {aula}",
            Grupo = "HOY",
            Hace = "ahora",
            Estado = EstadoReporte.Pendiente,
            Urgencia = danio is "Proyector" or "Computadora" ? Urgencia.Alta : Urgencia.Media,
            Foto = foto
        };
        reporte.Mensajes.Add(MensajeChat.Sistema($"Reportaste el daño · hoy, {DateTime.Now:HH:mm}"));
        Reportes.Insert(0, reporte);
        return reporte;
    }

    // ---- UPDATE: cambia título, lugar o urgencia de un reporte ----
    public static void Actualizar(Reporte reporte, string titulo, string lugar, Urgencia urgencia)
    {
        reporte.Titulo = titulo.Trim();
        reporte.Lugar = lugar.Trim();
        reporte.Urgencia = urgencia;
        reporte.Mensajes.Add(MensajeChat.Sistema($"Editaste el reporte · hoy, {DateTime.Now:HH:mm}"));
    }

    // ---- DELETE: elimina un reporte de la lista ----
    public static bool Eliminar(Reporte reporte) => Reportes.Remove(reporte);

    private static string TituloDesde(string danio) => danio switch
    {
        "Proyector" => "Proyector no funciona",
        "Computadora" => "Computadora con fallas",
        "Mobiliario" => "Mobiliario dañado",
        "Otra cosa" => "Daño reportado",
        _ => char.ToUpper(danio[0]) + danio[1..]
    };

    // "Lunes, 9 de noviembre"
    public static string FechaHoy()
    {
        try
        {
            var texto = DateTime.Now.ToString("dddd, d 'de' MMMM", new CultureInfo("es-EC"));
            return char.ToUpper(texto[0]) + texto[1..];
        }
        catch (CultureNotFoundException)
        {
            return DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    public static string Saludo() => DateTime.Now.Hour switch
    {
        < 12 => "Buenos días",
        < 19 => "Buenas tardes",
        _ => "Buenas noches"
    };

    private static List<Reporte> CrearDatosIniciales()
    {
        var lista = new List<Reporte>();

        // ---- Activos de María ----
        var proyector = new Reporte
        {
            Numero = 12, Titulo = "Proyector no enciende", Danio = "Proyector",
            Lugar = "Sistemas · Aula 204", Grupo = "HOY", Hace = "hace 5 min",
            Estado = EstadoReporte.Pendiente, Urgencia = Urgencia.Alta
        };
        proyector.Mensajes.Add(MensajeChat.Sistema("Reportaste el daño · hoy, 07:52"));

        var silla = new Reporte
        {
            Numero = 11, Titulo = "Silla con respaldo roto", Danio = "Mobiliario",
            Lugar = "Sistemas · Aula 102", Grupo = "ESTA SEMANA", Hace = "ayer",
            Estado = EstadoReporte.Pendiente, Urgencia = Urgencia.Baja
        };
        silla.Mensajes.Add(MensajeChat.Sistema("Reportaste el daño · ayer, 16:40"));

        var pc = new Reporte
        {
            Numero = 10, Titulo = "PC sin conexión a internet", Danio = "Computadora",
            Lugar = "Lab. Redes · Puesto 07", Grupo = "ESTA SEMANA", Hace = "hace 2 días",
            Estado = EstadoReporte.EnProceso, Urgencia = Urgencia.Media, Tecnico = Jorge, Paso = 3
        };
        pc.Mensajes.Add(MensajeChat.Sistema("Reportaste el daño · 08 nov, 10:24"));
        pc.Mensajes.Add(MensajeChat.Sistema("Asignado a Jorge · 08 nov, 15:02"));
        pc.Mensajes.Add(MensajeChat.DeTecnico(Jorge,
            "Revisé el equipo: es la tarjeta de red. Mañana la cambio. Mientras, usen el puesto 08."));
        pc.Mensajes.Add(MensajeChat.Usuario("¡Gracias Jorge! Aviso al profesor."));
        pc.Mensajes.Add(MensajeChat.Estado("Estado: En proceso · hoy, 08:10"));

        var aire = new Reporte
        {
            Numero = 9, Titulo = "Aire acondicionado gotea", Danio = "Otra cosa",
            Lugar = "Biblioteca · Sala 2", Grupo = "ESTA SEMANA", Hace = "hace 3 días",
            Estado = EstadoReporte.EnProceso, Urgencia = Urgencia.Media, Tecnico = Ana, Paso = 3
        };
        aire.Mensajes.Add(MensajeChat.Sistema("Reportaste el daño · 06 nov, 11:15"));
        aire.Mensajes.Add(MensajeChat.Sistema("Asignado a Ana · 06 nov, 13:30"));
        aire.Mensajes.Add(MensajeChat.DeTecnico(Ana, "Ya pedí el repuesto del drenaje. Llega el jueves."));

        // ---- Reporte de otra persona (lo ve el administrador) ----
        var fuga = new Reporte
        {
            Numero = 13, Titulo = "Fuga en lavabo", Danio = "Otra cosa",
            Lugar = "Química · Baños P1", Grupo = "ESTA SEMANA", Hace = "ayer", EsMio = false,
            Estado = EstadoReporte.Pendiente, Urgencia = Urgencia.Media
        };

        lista.AddRange(new[] { fuga, proyector, silla, pc, aire });

        // ---- 8 resueltos de María ----
        string[,] resueltos =
        {
            { "Luz del aula parpadea", "Sistemas · Aula 101" },
            { "Enchufe suelto", "Lab. Redes · Puesto 03" },
            { "Puerta no cierra", "Sistemas · Aula 204" },
            { "Pizarra manchada", "Eléctrica · Aula 12" },
            { "Mouse dañado", "Lab. Redes · Puesto 11" },
            { "Ventana atascada", "Biblioteca · Sala 1" },
            { "Teclado sin teclas", "Lab. Redes · Puesto 05" },
            { "Silla coja", "Química · Aula 3" }
        };
        for (int i = 0; i < resueltos.GetLength(0); i++)
        {
            var tecnico = Tecnicos[i % Tecnicos.Count];
            var r = new Reporte
            {
                Numero = 8 - i, Titulo = resueltos[i, 0], Lugar = resueltos[i, 1],
                Grupo = "OCTUBRE", Hace = "octubre", Estado = EstadoReporte.Resuelto,
                Urgencia = Urgencia.Baja, Tecnico = tecnico, Paso = 4
            };
            r.Mensajes.Add(MensajeChat.Sistema($"Asignado a {tecnico.PrimerNombre}"));
            r.Mensajes.Add(MensajeChat.DeTecnico(tecnico, "Listo, quedó arreglado."));
            r.Mensajes.Add(MensajeChat.Estado("Estado: Resuelto"));
            lista.Add(r);
        }

        return lista;
    }
}
