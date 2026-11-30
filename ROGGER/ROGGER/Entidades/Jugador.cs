using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace ROGGER
{
    public class Jugador
    {
        public Rectangle Area { get; set; }

        public int Saltos { get; set; }
        public int CarrilesPasados { get; set; }
        public int Muertes { get; set; }

        private Texture2D textura;
        private KeyboardState anterior;

        public Jugador(Texture2D textura)
        {
            this.textura = textura;
            ReiniciarPosicion();
        }

        public void Actualizar()
        {
            KeyboardState teclado = Keyboard.GetState();

            if (teclado.IsKeyDown(Keys.Up) &&
                anterior.IsKeyUp(Keys.Up))
                Mover(Direccion.Arriba);

            if (teclado.IsKeyDown(Keys.Down) &&
                anterior.IsKeyUp(Keys.Down))
                Mover(Direccion.Abajo);

            if (teclado.IsKeyDown(Keys.Left) &&
                anterior.IsKeyUp(Keys.Left))
                Mover(Direccion.Izquierda);

            if (teclado.IsKeyDown(Keys.Right) &&
                anterior.IsKeyUp(Keys.Right))
                Mover(Direccion.Derecha);

            anterior = teclado;
        }

        private void Mover(Direccion direccion)
        {
            switch (direccion)
            {
                case Direccion.Arriba:
                    Area = new Rectangle(Area.X, Area.Y - 40, 36, 36);
                    Saltos++;
                    break;

                case Direccion.Abajo:
                    Area = new Rectangle(Area.X, Area.Y + 40, 36, 36);
                    Saltos++;
                    break;

                case Direccion.Izquierda:
                    Area = new Rectangle(Area.X - 40, Area.Y, 36, 36);
                    Saltos++;
                    break;

                case Direccion.Derecha:
                    Area = new Rectangle(Area.X + 40, Area.Y, 36, 36);
                    Saltos++;
                    break;
            }
        }

        public void ReiniciarPosicion()
        {
            Area = new Rectangle(380, 660, 36, 36);
        }

        public void Dibujar(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(textura, Area, Color.White);
        }
    }
}
