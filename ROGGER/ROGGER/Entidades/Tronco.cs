using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ROGGER
{
    public class Tronco : ObjetoMovil
    {
        public Tronco(Texture2D textura, Rectangle area,
            float velocidad, int direccion)
            : base(textura, area, velocidad, direccion)
        {
        }
    }
}
