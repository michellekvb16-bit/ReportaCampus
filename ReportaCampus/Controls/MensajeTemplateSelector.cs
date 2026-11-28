using ReportaCampus.Models;

namespace ReportaCampus.Controls;

// Elige la plantilla de cada burbuja del chat según quién habla
public class MensajeTemplateSelector : DataTemplateSelector
{
    public DataTemplate? BotTemplate { get; set; }
    public DataTemplate? UsuarioTemplate { get; set; }
    public DataTemplate? SistemaTemplate { get; set; }
    public DataTemplate? TecnicoTemplate { get; set; }
    public DataTemplate? EstadoTemplate { get; set; }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        var mensaje = (MensajeChat)item;
        return mensaje.Tipo switch
        {
            TipoMensaje.Usuario => UsuarioTemplate!,
            TipoMensaje.Sistema => SistemaTemplate!,
            TipoMensaje.Tecnico => TecnicoTemplate!,
            TipoMensaje.Estado => EstadoTemplate!,
            _ => BotTemplate!
        };
    }
}
