using System.Linq;
using Microsoft.Xna.Framework;
using ROGGER.Entidades;

namespace ROGGER.Mundo;

public class GestorColisiones
{
    public CausaMuerte Comprobar(
        Jugador jugador,
        Carril carril)
    {
        if (carril == null)
            return CausaMuerte.Ninguna;

        Rectangle cajaJugador = jugador.Caja;

        if (carril.Tipo == TipoCarril.Calle)
        {
            foreach (ObjetoMovil objeto in carril.Objetos)
            {
                if (objeto is Vehiculo &&
                    objeto.Caja.Intersects(cajaJugador))
                {
                    return CausaMuerte.Atropellado;
                }
            }
        }

        if (carril.Tipo == TipoCarril.Agua)
        {
            ObjetoMovil plataforma = carril.Objetos.FirstOrDefault(
                objeto =>
                    objeto.EsPlataforma &&
                    objeto.EsSolido &&
                    objeto.Caja.Intersects(cajaJugador));

            if (plataforma == null)
                return CausaMuerte.Ahogado;

            if (plataforma is Cocodrilo cocodrilo &&
                cocodrilo.BocaAbierta &&
                cocodrilo.CajaCabeza.Intersects(cajaJugador))
            {
                return CausaMuerte.Cocodrilo;
            }

            jugador.PlataformaActual = plataforma;
        }
        else
        {
            jugador.PlataformaActual = null;
        }

        return CausaMuerte.Ninguna;
    }
}
