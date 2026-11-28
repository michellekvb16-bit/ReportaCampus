using Microsoft.Maui.Graphics;
using ReportaCampus.Services;

namespace ReportaCampus.Controls;

// Anillo de progreso: un GraphicsView que se dibuja a sí mismo (IDrawable).
// Uso: <controls:AnilloProgreso Progreso="0.75" ColorAnillo="#C99A1A" Texto="3/4" />
public class AnilloProgreso : GraphicsView, IDrawable
{
    public static readonly BindableProperty ProgresoProperty = BindableProperty.Create(
        nameof(Progreso), typeof(double), typeof(AnilloProgreso), 0.0, propertyChanged: Redibujar);

    public static readonly BindableProperty ColorAnilloProperty = BindableProperty.Create(
        nameof(ColorAnillo), typeof(Color), typeof(AnilloProgreso), Color.FromArgb("#C99A1A"), propertyChanged: Redibujar);

    public static readonly BindableProperty TextoProperty = BindableProperty.Create(
        nameof(Texto), typeof(string), typeof(AnilloProgreso), "", propertyChanged: Redibujar);

    public static readonly BindableProperty GrosorProperty = BindableProperty.Create(
        nameof(Grosor), typeof(double), typeof(AnilloProgreso), 4.0, propertyChanged: Redibujar);

    public double Progreso { get => (double)GetValue(ProgresoProperty); set => SetValue(ProgresoProperty, value); }
    public Color ColorAnillo { get => (Color)GetValue(ColorAnilloProperty); set => SetValue(ColorAnilloProperty, value); }
    public string Texto { get => (string)GetValue(TextoProperty); set => SetValue(TextoProperty, value); }
    public double Grosor { get => (double)GetValue(GrosorProperty); set => SetValue(GrosorProperty, value); }

    public AnilloProgreso()
    {
        Drawable = this;
        BackgroundColor = Colors.Transparent;
    }

    private static void Redibujar(BindableObject vista, object anterior, object nuevo)
        => ((AnilloProgreso)vista).Invalidate();

    public void Draw(ICanvas canvas, RectF area)
    {
        float grosor = (float)Grosor;
        float lado = Math.Min(area.Width, area.Height) - grosor;
        if (lado <= 0) return;
        float x = area.Center.X - lado / 2;
        float y = area.Center.Y - lado / 2;

        canvas.StrokeSize = grosor;
        canvas.StrokeLineCap = LineCap.Round;

        // Pista gris de fondo
        canvas.StrokeColor = Paleta.GrisSuave;
        canvas.DrawEllipse(x, y, lado, lado);

        // Arco de avance (empieza arriba y avanza en sentido horario)
        double progreso = Math.Clamp(Progreso, 0, 1);
        canvas.StrokeColor = ColorAnillo;
        if (progreso >= 0.999)
        {
            canvas.DrawEllipse(x, y, lado, lado);
        }
        else if (progreso > 0)
        {
            float barrido = (float)(360 * progreso);
            canvas.DrawArc(x, y, lado, lado, 90, 90 - barrido, true, false);
        }

        // Texto al centro (por ejemplo "3/4")
        if (!string.IsNullOrEmpty(Texto))
        {
            canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;
            canvas.FontSize = lado * 0.28f;
            canvas.FontColor = Paleta.Tinta;
            canvas.DrawString(Texto, area,
                Microsoft.Maui.Graphics.HorizontalAlignment.Center,
                Microsoft.Maui.Graphics.VerticalAlignment.Center);
        }
    }
}
