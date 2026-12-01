using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ROGGER.Entidades;

public class Tortuga : ObjetoMovil
{
    private float temporizador;
    private int estado;

    public bool Sumergida { get; private set; }

    public int EstadoVisual => estado % 3;

    public Tortuga(
        float x,
        float y,
        float velocidad,
        int sentido)
        : base(x, y, 64, 64, velocidad, sentido)
    {
        EsPlataforma = true;
    }

    public override void Actualizar(float delta, int anchoMundo)
    {
        base.Actualizar(delta, anchoMundo);

        temporizador += delta;

        if (temporizador >= 2.5f)
        {
            temporizador = 0;
            estado++;

            if (estado >= 4)
                estado = 0;

            Sumergida = estado == 3;
            EsSolido = !Sumergida;
        }
    }

    public override void Dibujar(
        SpriteBatch spriteBatch,
        Texture2D textura,
        Vector2 camara)
    {
        if (Sumergida)
            return;

        spriteBatch.Draw(
            textura,
            new Rectangle(
                (int)(X - camara.X),
                (int)(Y - camara.Y),
                Ancho,
                Alto),
            Color.White);
    }
}
