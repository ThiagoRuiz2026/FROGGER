using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ROGGER
{
    public class Vehiculo : ObjetoMovil
    {
        public Vehiculo(Texture2D textura, Rectangle area,
            float velocidad, int direccion)
            : base(textura, area, velocidad, direccion)
        {
        }
    }
}