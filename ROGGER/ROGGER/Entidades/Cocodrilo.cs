using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ROGGER.Entidades;

public class Cocodrilo : ObjetoMovil
{
    private float temporizador;

    public bool BocaAbierta { get; private set; }

    public Rectangle CajaCabeza
    {
        get
        {
            int anchoCabeza = Ancho / 3;
            int xCabeza = Sentido > 0
                ? (int)(X + Ancho - anchoCabeza)
                : (int)X;

            return new Rectangle(
                xCabeza,
                (int)Y,
                anchoCabeza,
                Alto);
        }
    }

    public Cocodrilo(
        float x,
        float y,
        int ancho,
        float velocidad,
        int sentido)
        : base(x, y, ancho, 64, velocidad, sentido)
    {
        EsPlataforma = true;
    }

    public override void Actualizar(float delta, int anchoMundo)
    {
        base.Actualizar(delta, anchoMundo);

        temporizador += delta;

        if (temporizador >= 1.3f)
        {
            temporizador = 0;
            BocaAbierta = !BocaAbierta;
        }
    }

    public override void Dibujar(
        SpriteBatch spriteBatch,
        Texture2D textura,
        Vector2 camara)
    {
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
