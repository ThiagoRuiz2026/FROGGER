using Microsoft.Xna.Framework;

namespace ROGGER.Mundo;

public class Camara
{
    public Vector2 Posicion { get; private set; }

    private const float AlturaJugador = 512f;

    public void Seguir(float posicionY)
    {
        float objetivoY = posicionY - AlturaJugador;

        Posicion = new Vector2(
            0,
            MathHelper.Lerp(Posicion.Y, objetivoY, 0.18f));
    }
}