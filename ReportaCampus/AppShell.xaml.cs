using ReportaCampus.Pages;

namespace ReportaCampus;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Siempre en modo claro, aunque el sistema esté en modo oscuro
        if (Application.Current is not null)
            Application.Current.UserAppTheme = AppTheme.Light;

        // Pantallas que se abren encima de otra
        Routing.RegisterRoute("enviado", typeof(EnviadoPage));
        Routing.RegisterRoute("detalle", typeof(DetallePage));
    }
}
