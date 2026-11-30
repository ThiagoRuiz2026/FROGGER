using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace ROGGER
{
    public class GestorArchivos
    {
        private string ruta = "usuarios.txt";

        public void Guardar(List<PerfilUsuario> usuarios)
        {
            using (StreamWriter escritor =
                new StreamWriter(ruta, false))
            {
                foreach (PerfilUsuario usuario in usuarios)
                {
                    escritor.WriteLine(
                        usuario.Nombre + "|" +
                        usuario.HighScore + "|" +
                        usuario.Saltos + "|" +
                        usuario.CarrilesPasados + "|" +
                        usuario.Muertes + "|" +
                        usuario.TiempoJugado.ToString(
                            CultureInfo.InvariantCulture)
                    );
                }
            }
        }

        public List<PerfilUsuario> Cargar()
        {
            List<PerfilUsuario> usuarios =
                new List<PerfilUsuario>();

            if (!File.Exists(ruta))
                return usuarios;

            foreach (string linea in File.ReadAllLines(ruta))
            {
                string[] datos = linea.Split('|');

                if (datos.Length != 6)
                    continue;

                try
                {
                    PerfilUsuario usuario =
                        new PerfilUsuario(datos[0]);

                    usuario.HighScore = int.Parse(datos[1]);
                    usuario.Saltos = int.Parse(datos[2]);
                    usuario.CarrilesPasados = int.Parse(datos[3]);
                    usuario.Muertes = int.Parse(datos[4]);

                    usuario.TiempoJugado = double.Parse(
                        datos[5],
                        CultureInfo.InvariantCulture
                    );

                    usuarios.Add(usuario);
                }
                catch (FormatException)
                {
                    continue;
                }
            }

            return usuarios;
        }
    }
}






