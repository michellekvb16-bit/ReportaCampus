using System.Collections.ObjectModel;

namespace ReportaCampus.Models;

public enum EstadoReporte { Pendiente, EnProceso, Resuelto }

public enum Urgencia { Baja, Media, Alta }

public enum TipoMensaje { Bot, Usuario, Sistema, Tecnico, Estado }

// Un mensaje del chat (con Remi o con el técnico)
public class MensajeChat
{
    public TipoMensaje Tipo { get; init; }
    public string Texto { get; init; } = "";
    public string Autor { get; init; } = "";      // "Jorge · Técnico"
    public string Iniciales { get; init; } = "";  // "JA"

    public static MensajeChat Bot(string texto) => new() { Tipo = TipoMensaje.Bot, Texto = texto };
    public static MensajeChat Usuario(string texto) => new() { Tipo = TipoMensaje.Usuario, Texto = texto };
    public static MensajeChat Sistema(string texto) => new() { Tipo = TipoMensaje.Sistema, Texto = texto };
    public static MensajeChat Estado(string texto) => new() { Tipo = TipoMensaje.Estado, Texto = texto };
    public static MensajeChat DeTecnico(Tecnico t, string texto) => new()
    {
        Tipo = TipoMensaje.Tecnico,
        Texto = texto,
        Autor = $"{t.PrimerNombre} · Técnico",
        Iniciales = t.Iniciales
    };
}

public class Tecnico
{
    public string Nombre { get; init; } = "";
    public string Iniciales { get; init; } = "";
    public string PrimerNombre => Nombre.Split(' ')[0];
}

// Un reporte de daño
public class Reporte
{
    public int Numero { get; init; }
    public string Titulo { get; init; } = "";
    public string Danio { get; init; } = "";
    public string Lugar { get; init; } = "";       // "Sistemas · Aula 204"
    public string Grupo { get; set; } = "HOY";     // HOY, ESTA SEMANA, OCTUBRE...
    public string Hace { get; init; } = "ahora";   // "hace 5 min", "ayer"
    public bool EsMio { get; init; } = true;
    public EstadoReporte Estado { get; set; }
    public Urgencia Urgencia { get; set; } = Urgencia.Media;
    public Tecnico? Tecnico { get; set; }
    public int Paso { get; set; } = 1;             // 1 Reportado · 2 Asignado · 3 En proceso · 4 Resuelto
    public string Foto { get; init; } = "Sin foto";
    public ObservableCollection<MensajeChat> Mensajes { get; } = new();

    // Propiedades para la interfaz
    public string Codigo => $"REP-{Numero:0000}";
    public double Progreso => Paso / 4.0;
    public string PasoTexto => $"{Paso}/4";
    public string LugarHace => $"{Lugar} · {Hace}";
    public string UrgenciaTexto => Urgencia.ToString();
    public string TecnicoTexto => Tecnico?.Nombre ?? "Sin asignar";

    public string EstadoTexto => Estado switch
    {
        EstadoReporte.Pendiente => "Pendiente",
        EstadoReporte.EnProceso => "En proceso",
        _ => "Resuelto"
    };

    public string Resumen => Estado switch
    {
        EstadoReporte.Resuelto => $"Resuelto por {Tecnico?.PrimerNombre ?? "Mantenimiento"}",
        _ when Tecnico is not null => $"{Tecnico.PrimerNombre} lo está revisando",
        _ => "Esperando a un técnico"
    };
}

// Grupo para el CollectionView agrupado (HOY, ESTA SEMANA...)
public class GrupoReportes : List<Reporte>
{
    public string Nombre { get; }

    public GrupoReportes(string nombre, IEnumerable<Reporte> reportes) : base(reportes)
    {
        Nombre = nombre;
    }
}
