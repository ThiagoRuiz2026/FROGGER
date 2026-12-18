using System;
using System.Collections.Generic;

namespace ROGGER.Datos;

public static class Busqueda
{
    public static PerfilUsuario Binaria(
        List<PerfilUsuario> usuariosOrdenados,
        string nombre)
    {
        int izquierda = 0;
        int derecha = usuariosOrdenados.Count - 1;

        while (izquierda <= derecha)
        {
            int medio = (izquierda + derecha) / 2;

            int comparacion = string.Compare(
                usuariosOrdenados[medio].Nombre,
                nombre,
                StringComparison.OrdinalIgnoreCase);

            if (comparacion == 0)
                return usuariosOrdenados[medio];

            if (comparacion < 0)
                izquierda = medio + 1;
            else
                derecha = medio - 1;
        }

        return null;
    }
}

