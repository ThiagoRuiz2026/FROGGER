using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ROGGER
{
    public class ObjetoMovil
    {
        public Texture2D Textura { get; set; }
        public Rectangle Area { get; set; }
        public float Velocidad { get; set; }
        public int Direccion { get; set; }

        public ObjetoMovil(Texture2D textura, Rectangle area,
            float velocidad, int direccion)
        {
            Textura = textura;
            Area = area;
            Velocidad = velocidad;
            Direccion = direccion;
        }

        public virtual void Actualizar(GameTime tiempo)
        {
            float delta = (float)tiempo.ElapsedGameTime.TotalSeconds;

            Area = new Rectangle(
                Area.X + (int)(Velocidad * Direccion * delta),
                Area.Y,
                Area.Width,
                Area.Height
            );
        }

        public void Dibujar(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Textura, Area, Color.White);
        }
    }
}
