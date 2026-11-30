using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ROGGER
{
    public class Cocodrilo : ObjetoMovil
    {
        public Cocodrilo(Texture2D textura, Rectangle area,
            float velocidad, int direccion)
            : base(textura, area, velocidad, direccion)
        {
        }
    }
}
