using System;
using System.Collections.Generic;

namespace ROGGER
{
    public class Busqueda
    {
        public int BusquedaBinaria(
            List<PerfilUsuario> usuarios, string nombre)
        {
            int izquierda = 0;
            int derecha = usuarios.Count - 1;

            while (izquierda <= derecha)
            {
                int medio = (izquierda + derecha) / 2;

                int comparacion = string.Compare(
                    usuarios[medio].Nombre,
                    nombre,
                    StringComparison.OrdinalIgnoreCase
                );

                if (comparacion == 0)
                    return medio;

                if (comparacion < 0)
                    izquierda = medio + 1;
                else
                    derecha = medio - 1;
            }

            return -1;
        }
    }
}