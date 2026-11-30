using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ROGGER
{
    public class Tortuga : ObjetoMovil
    {
        public Tortuga(Texture2D textura, Rectangle area,
            float velocidad, int direccion)
            : base(textura, area, velocidad, direccion)
        {
        }
    }
}