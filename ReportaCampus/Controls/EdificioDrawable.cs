using Microsoft.Maui.Graphics;
using ReportaCampus.Services;

namespace ReportaCampus.Controls;

// Ilustración de los edificios del campus en la tarjeta de Inicio
public class EdificioDrawable : IDrawable
{
    private static readonly Color EdificioOscuro = Color.FromArgb("#1C6A6E");
    private static readonly Color VentanaOscura = Color.FromArgb("#8CC7BC");
    private static readonly Color VentanaClara = Color.FromArgb("#A9D6CC");

    public void Draw(ICanvas canvas, RectF a)
    {
        float w = a.Width, h = a.Height;

        // Edificio izquierdo
        float ix = a.X, iy = a.Y + h * 0.42f, iw = w * 0.2f;
        canvas.FillColor = EdificioOscuro;
        canvas.FillRoundedRectangle(ix, iy, iw, h * 0.58f + 2, 6);
        canvas.FillColor = VentanaOscura;
        for (int f = 0; f < 2; f++)
            for (int c = 0; c < 2; c++)
                canvas.FillRoundedRectangle(ix + iw * 0.15f + c * iw * 0.42f, iy + h * 0.1f + f * h * 0.2f, iw * 0.3f, h * 0.1f, 2);

        // Edificio central
        float cx = a.X + w * 0.28f, cy = a.Y + h * 0.18f, cw = w * 0.32f;
        canvas.FillColor = Paleta.Menta;
        canvas.FillRoundedRectangle(cx, cy, cw, h * 0.82f + 2, 6);
        for (int f = 0; f < 3; f++)
        {
            for (int c = 0; c < 3; c++)
            {
                // Una ventana coral: ahí está el daño
                canvas.FillColor = (f == 0 && c == 2) ? Paleta.Coral : VentanaClara;
                canvas.FillRoundedRectangle(cx + cw * 0.1f + c * cw * 0.3f, cy + h * 0.1f + f * h * 0.2f, cw * 0.2f, h * 0.1f, 2);
            }
        }

        // Edificio derecho
        canvas.FillColor = EdificioOscuro;
        canvas.FillRoundedRectangle(a.X + w * 0.66f, a.Y + h * 0.5f, w * 0.16f, h * 0.5f + 2, 6);

        // Globo de alerta "!"
        float radio = h * 0.12f;
        float gx = cx + cw * 0.95f, gy = cy - radio * 0.1f;
        canvas.FillColor = Paleta.Coral;
        canvas.FillCircle(gx, gy, radio);
        canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;
        canvas.FontSize = radio * 1.3f;
        canvas.FontColor = Colors.White;
        canvas.DrawString("!", gx - radio, gy - radio, radio * 2, radio * 2,
            Microsoft.Maui.Graphics.HorizontalAlignment.Center,
            Microsoft.Maui.Graphics.VerticalAlignment.Center);
    }
}
