using System;
using System.Collections.Generic;
using System.Linq;

namespace ROGGER.Mundo;

public class MapaNivel
{
    private readonly Dictionary<int, Carril> carriles = new();

    private readonly TipoCarril[,] matriz =
        new TipoCarril[256, 12];

    public IEnumerable<Carril> Carriles => carriles.Values;

    public bool ContieneFila(int fila)
    {
        return carriles.ContainsKey(fila);
    }

    public Carril ObtenerCarril(int fila)
    {
        return carriles.TryGetValue(fila, out Carril carril)
            ? carril
            : null;
    }

    public void AgregarCarril(Carril carril)
    {
        carriles[carril.Fila] = carril;

        int indice = Math.Abs(carril.Fila % 256);

        for (int columna = 0; columna < 12; columna++)
            matriz[indice, columna] = carril.Tipo;
    }

    public TipoCarril ObtenerTipoCelda(int fila, int columna)
    {
        return matriz[Math.Abs(fila % 256), columna];
    }

    public void EliminarFilasAnteriores(int filaMinima)
    {
        foreach (int fila in carriles.Keys
                     .Where(f => f < filaMinima)
                     .ToList())
        {
            carriles.Remove(fila);
        }
    }
}
