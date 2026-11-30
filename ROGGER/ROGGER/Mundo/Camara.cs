using Microsoft.Xna.Framework;

namespace ROGGER
{
    public class Camara
    {
        public Vector2 Posicion { get; set; }

        public Matrix ObtenerTransformacion()
        {
            return Matrix.CreateTranslation(
                -Posicion.X,
                -Posicion.Y,
                0
            );
        }

        public void Seguir(Vector2 objetivo)
        {
            Posicion = objetivo;
        }
    }
}