using System;
using System.Collections.Generic;

namespace ROGGER
{
    public class Ordenamiento
    {
        public void OrdenarPorInsercion(
            List<PerfilUsuario> usuarios)
        {
            for (int i = 1; i < usuarios.Count; i++)
            {
                PerfilUsuario actual = usuarios[i];
                int j = i - 1;

                while (j >= 0 &&
                    string.Compare(
                        usuarios[j].Nombre,
                        actual.Nombre,
                        StringComparison.OrdinalIgnoreCase
                    ) > 0)
                {
                    usuarios[j + 1] = usuarios[j];
                    j--;
                }

                usuarios[j + 1] = actual;
            }
        }

        public void OrdenarPorSeleccion(
            List<PerfilUsuario> usuarios)
        {
            for (int i = 0; i < usuarios.Count - 1; i++)
            {
                int mayor = i;

                for (int j = i + 1; j < usuarios.Count; j++)
                {
                    if (usuarios[j].HighScore >
                        usuarios[mayor].HighScore)
                        mayor = j;
                }

                PerfilUsuario auxiliar = usuarios[i];
                usuarios[i] = usuarios[mayor];
                usuarios[mayor] = auxiliar;
            }
        }
    }
}


