using System.Collections.Generic;

namespace ROGGER.Mundo;

public class ColaAparicion
{
    private readonly Queue<int> filas = new();

    public int Cantidad => filas.Count;

    public void Agregar(int fila)
    {
        filas.Enqueue(fila);
    }

    public bool IntentarObtener(out int fila)
    {
        if (filas.Count > 0)
        {
            fila = filas.Dequeue();
            return true;
        }

        fila = -1;
        return false;
    }

    public void Limpiar()
    {
        filas.Clear();
    }
}