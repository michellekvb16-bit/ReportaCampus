using ReportaCampus.Models;
using ReportaCampus.Services;

namespace ReportaCampus.Pages;

// Recibe el número del reporte desde la ruta "detalle?numero=10"
public partial class DetallePage : ContentPage, IQueryAttributable
{
    private Reporte? reporte;

    public DetallePage()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("numero", out var valor) && int.TryParse(valor?.ToString(), out var numero))
            reporte = AppState.Buscar(numero);
        Mostrar();
    }

    private void Mostrar()
    {
        if (reporte is null) return;

        LblCodigo.Text = reporte.Codigo;
        LblTitulo.Text = reporte.Titulo;
        LblLugar.Text = reporte.Lugar;
        LblEstado.Text = reporte.EstadoTexto;
        LblEstado.TextColor = Paleta.Estado(reporte.Estado, "texto");
        ChipEstado.BackgroundColor = Paleta.Estado(reporte.Estado, "fondo");
        LblTecnico.Text = reporte.TecnicoTexto;
        LblUrgencia.Text = reporte.UrgenciaTexto;

        Anillo.Progreso = reporte.Progreso;
        Anillo.Texto = reporte.PasoTexto;
        Anillo.ColorAnillo = Paleta.Estado(reporte.Estado, "anillo");

        ListaMensajes.ItemsSource = reporte.Mensajes;
    }

    private async void OnEnviarTapped(object? sender, TappedEventArgs e) => await Enviar();

    private async void OnEntryCompleted(object? sender, EventArgs e) => await Enviar();

    private async Task Enviar()
    {
        var texto = TxtMensaje.Text?.Trim() ?? "";
        if (reporte is null || texto.Length == 0) return;

        TxtMensaje.Text = "";
        reporte.Mensajes.Add(MensajeChat.Usuario(texto));

        if (reporte.Tecnico is Tecnico tecnico)
        {
            // Respuesta simulada del técnico
            await Task.Delay(1500);
            reporte.Mensajes.Add(MensajeChat.DeTecnico(tecnico, "¡Anotado! Te aviso apenas tenga novedades."));
        }
        else
        {
            reporte.Mensajes.Add(MensajeChat.Sistema("Le llegará al técnico apenas se asigne"));
        }
    }

    private async void OnVolverTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("..");
}
