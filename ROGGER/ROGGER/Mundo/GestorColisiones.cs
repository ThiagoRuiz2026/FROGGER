using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace ROGGER
{
    public class GestorColisiones
    {
        public bool HayColision(Rectangle jugador,
            List<ObjetoMovil> objetos)
        {
            foreach (ObjetoMovil objeto in objetos)
            {
                if (jugador.Intersects(objeto.Area))
                    return true;
            }

            return false;
        }

        public ObjetoMovil ObtenerColision(Rectangle jugador,
            List<ObjetoMovil> objetos)
        {
            foreach (ObjetoMovil objeto in objetos)
            {
                if (jugador.Intersects(objeto.Area))
                    return objeto;
            }

            return null;
        }
    }
}

