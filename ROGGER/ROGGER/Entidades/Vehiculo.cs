using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ROGGER.Entidades;

public class Vehiculo : ObjetoMovil
{
    public TipoObjeto Tipo { get; private set; }

    public Vehiculo(
        TipoObjeto tipo,
        float x,
        float y,
        int ancho,
        int alto,
        float velocidad,
        int sentido)
        : base(x, y, ancho, alto, velocidad, sentido)
    {
        Tipo = tipo;
        EsPlataforma = false;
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
