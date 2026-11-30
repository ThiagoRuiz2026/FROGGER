using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ROGGER
{
    public class Carril
    {
        public TipoCarril Tipo { get; set; }
        public Rectangle Area { get; set; }

        public List<ObjetoMovil> Objetos { get; private set; }

        public Carril(TipoCarril tipo, Rectangle area)
        {
            Tipo = tipo;
            Area = area;
            Objetos = new List<ObjetoMovil>();
        }

        public void AgregarObjeto(ObjetoMovil objeto)
        {
            Objetos.Add(objeto);
        }

        public void Actualizar(GameTime tiempo)
        {
            foreach (ObjetoMovil objeto in Objetos)
            {
                objeto.Actualizar(tiempo);
            }

            foreach (ObjetoMovil objeto in Objetos)
            {
                if (objeto.Area.Right < 0)
                    objeto.Area = new Rectangle(820, objeto.Area.Y,
                        objeto.Area.Width, objeto.Area.Height);

                if (objeto.Area.Left > 820)
                    objeto.Area = new Rectangle(-objeto.Area.Width,
                        objeto.Area.Y, objeto.Area.Width,
                        objeto.Area.Height);
            }
        }

        public void AumentarVelocidad(float multiplicador)
        {
            foreach (ObjetoMovil objeto in Objetos)
                objeto.Velocidad *= multiplicador;
        }

        public void Dibujar(SpriteBatch spriteBatch)
        {
            foreach (ObjetoMovil objeto in Objetos)
                objeto.Dibujar(spriteBatch);
        }
    }
}


