using Microsoft.Maui.Controls.Shapes;
using ReportaCampus.Models;
using ReportaCampus.Services;

namespace ReportaCampus.Controls;

public partial class TarjetaAsignacion : ContentView
{
    private readonly Reporte reporte;
    private Tecnico? elegido;
    private readonly Dictionary<Tecnico, (Border Circulo, Label Texto)> avatares = new();

    // Avisa a la página para que actualice los contadores
    public event EventHandler? Asignado;

    public TarjetaAsignacion(Reporte reporte)
    {
        InitializeComponent();
        this.reporte = reporte;

        LblTitulo.Text = reporte.Titulo;
        LblLugar.Text = reporte.LugarHace;
        LblUrgencia.Text = reporte.UrgenciaTexto;
        ChipUrgencia.BackgroundColor = Paleta.Urgencia(reporte.Urgencia, "fondo");
        LblUrgencia.TextColor = Paleta.Urgencia(reporte.Urgencia, "texto");

        // Un avatar circular por técnico (Border con StrokeShape Ellipse)
        foreach (var tecnico in AppState.Tecnicos)
        {
            var texto = new Label
            {
                Text = tecnico.Iniciales,
                FontFamily = Paleta.FuenteTitulo,
                FontSize = 11,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };
            var circulo = new Border
            {
                WidthRequest = 34,
                HeightRequest = 34,
                StrokeThickness = 0,
                StrokeShape = new Ellipse(),
                Content = texto
            };
            // El toque va en un Grid transparente: en Windows el Border con Ellipse no siempre recibe clics
            var zona = new Grid { WidthRequest = 34, HeightRequest = 34, BackgroundColor = Colors.Transparent };
            zona.Add(circulo);
            var toque = new TapGestureRecognizer();
            toque.Tapped += (_, _) => { elegido = tecnico; Pintar(); };
            zona.GestureRecognizers.Add(toque);

            Avatares.Add(zona);
            avatares[tecnico] = (circulo, texto);
        }
        Pintar();
    }

    private void Pintar()
    {
        foreach (var (tecnico, vista) in avatares)
        {
            bool seleccionado = tecnico == elegido;
            vista.Circulo.BackgroundColor = seleccionado ? Paleta.VerdeAzulado : Paleta.GrisSuave;
            vista.Texto.TextColor = seleccionado ? Colors.White : Paleta.Tinta;
        }

        // El botón se "enciende" en coral solo cuando ya hay un técnico elegido
        BtnAsignar.BackgroundColor = elegido is null ? Paleta.GrisSuave : Paleta.Coral;
        BtnAsignar.TextColor = elegido is null ? Paleta.TextoSuave : Paleta.Tinta;
    }

    private void OnAsignarClicked(object? sender, EventArgs e)
    {
        if (elegido is null) return;

        reporte.Tecnico = elegido;
        reporte.Estado = EstadoReporte.EnProceso;
        reporte.Paso = 2;
        reporte.Mensajes.Add(MensajeChat.Sistema($"Asignado a {elegido.PrimerNombre} · hoy, {DateTime.Now:HH:mm}"));

        FilaAsignar.IsVisible = false;
        LblConfirmacion.Text = $"Asignado a {elegido.Nombre} · ya fue notificado";
        Confirmacion.IsVisible = true;

        Asignado?.Invoke(this, EventArgs.Empty);
    }
}
