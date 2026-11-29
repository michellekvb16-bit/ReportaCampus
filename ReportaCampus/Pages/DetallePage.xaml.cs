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
        FilaAcciones.IsVisible = reporte.EsMio;   // solo el dueño edita o elimina
    }

    // ---- UPDATE ----
    private async void OnEditarClicked(object? sender, EventArgs e)
    {
        if (reporte is null) return;

        string? titulo = await DisplayPromptAsync("Editar reporte", "Título del daño",
            accept: "Siguiente", cancel: "Cancelar", initialValue: reporte.Titulo, maxLength: 60);
        if (string.IsNullOrWhiteSpace(titulo)) return;

        string? lugar = await DisplayPromptAsync("Editar reporte", "Lugar (edificio · aula)",
            accept: "Siguiente", cancel: "Cancelar", initialValue: reporte.Lugar, maxLength: 60);
        if (string.IsNullOrWhiteSpace(lugar)) return;

        string urgenciaElegida = await DisplayActionSheet("Urgencia", "Cancelar", null, "Alta", "Media", "Baja");
        var urgencia = urgenciaElegida switch
        {
            "Alta" => Urgencia.Alta,
            "Media" => Urgencia.Media,
            "Baja" => Urgencia.Baja,
            _ => (Urgencia?)null
        };
        if (urgencia is null) return;

        AppState.Actualizar(reporte, titulo, lugar, urgencia.Value);
        Mostrar();
    }

    // ---- DELETE ----
    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        if (reporte is null) return;

        bool confirmar = await DisplayAlert("Eliminar reporte",
            $"¿Seguro que quieres eliminar {reporte.Codigo}? No se puede deshacer.", "Eliminar", "Cancelar");
        if (!confirmar) return;

        AppState.Eliminar(reporte);
        await Shell.Current.GoToAsync("..");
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
