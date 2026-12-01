using System;

namespace ROGGER.Mundo;

public class Dificultad
{
    public int ObtenerNivel(int distancia)
    {
        return Math.Min(10, 1 + distancia / 20);
    }

    public float ObtenerMultiplicador(int distancia)
    {
        return 1f + Math.Min(2.5f, distancia * 0.012f);
    }

    public float ObtenerVelocidad(float velocidadBase, int distancia)
    {
        return velocidadBase * ObtenerMultiplicador(distancia);
    }
}