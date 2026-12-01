using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ROGGER.Entidades;

public abstract class ObjetoMovil
{
    public float X { get; set; }
    public float Y { get; set; }

    public float Velocidad { get; set; }
    public int Sentido { get; set; }

    public int Ancho { get; set; }
    public int Alto { get; set; }

    public bool EsPlataforma { get; protected set; }
    public bool EsSolido { get; set; } = true;

    public Rectangle Caja =>
        new((int)X, (int)Y, Ancho, Alto);

    protected ObjetoMovil(
        float x,
        float y,
        int ancho,
        int alto,
        float velocidad,
        int sentido)
    {
        X = x;
        Y = y;
        Ancho = ancho;
        Alto = alto;
        Velocidad = velocidad;
        Sentido = sentido;
    }

    public virtual void Actualizar(float delta, int anchoMundo)
    {
        X += Velocidad * Sentido * delta;

        if (Sentido > 0 && X > anchoMundo)
            X = -Ancho;

        if (Sentido < 0 && X + Ancho < 0)
            X = anchoMundo;
    }

    public abstract void Dibujar(
        SpriteBatch spriteBatch,
        Texture2D textura,
        Vector2 camara);
}
