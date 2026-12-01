using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ROGGER.Entidades;

public class Tronco : ObjetoMovil
{
    public TipoObjeto Tipo { get; private set; }

    public Tronco(
        TipoObjeto tipo,
        float x,
        float y,
        int ancho,
        float velocidad,
        int sentido)
        : base(x, y, ancho, 64, velocidad, sentido)
    {
        Tipo = tipo;
        EsPlataforma = true;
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
