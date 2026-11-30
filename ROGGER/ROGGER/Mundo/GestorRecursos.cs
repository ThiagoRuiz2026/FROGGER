using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace ROGGER
{
    public class GestorRecursos
    {
        private Dictionary<string, Texture2D> texturas;

        public GestorRecursos()
        {
            texturas = new Dictionary<string, Texture2D>();
        }

        public void Cargar(ContentManager contenido)
        {
            string[] nombres =
            {
                "Pasto",
                "Calle",
                "Agua1",
                "Agua2",
                "Sapo1",
                "Sapo2",
                "Sapo3",
                "Sapo4",
                "Auto_amarillo",
                "Auto_azul",
                "Auto_rojo",
                "Camion",
                "Colectivo",
                "Tronco_corto",
                "Tronco_largo",
                "Tronco_Mediano",
                "Tortuga",
                "Tortuga2",
                "Tortuga3",
                "Cocodrilo",
                "Roca_grande",
                "Roca_pequeña",
                "arbusto",
                "flores_amarilla",
                "flores_blancas",
                "flores_roja",
                "Nenufar",
                "Nenufar2",
                "Ladrillo",
                "Linea1",
                "Linea2"
            };

            foreach (string nombre in nombres)
            {
                texturas[nombre] =
                    contenido.Load<Texture2D>(nombre);
            }
        }

        public Texture2D Obtener(string nombre)
        {
            if (texturas.ContainsKey(nombre))
                return texturas[nombre];

            return null;
        }
    }
}

