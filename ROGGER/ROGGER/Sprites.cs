using Microsoft.Xna.Framework.Graphics;

namespace ROGGER
{
    public class Sprites
    {
        public Texture2D Sapo;
        public Texture2D Pasto;
        public Texture2D Calle;
        public Texture2D Agua;

        public Texture2D AutoAmarillo;
        public Texture2D AutoAzul;
        public Texture2D AutoRojo;

        public Texture2D Camion;
        public Texture2D Colectivo;

        public Texture2D TroncoCorto;
        public Texture2D TroncoMediano;
        public Texture2D TroncoLargo;

        public Texture2D Tortuga;
        public Texture2D Cocodrilo;

        public void Cargar(GestorRecursos recursos)
        {
            Sapo = recursos.Obtener("Sapo1");
            Pasto = recursos.Obtener("Pasto");
            Calle = recursos.Obtener("Calle");
            Agua = recursos.Obtener("Agua1");

            AutoAmarillo = recursos.Obtener("Auto_amarillo");
            AutoAzul = recursos.Obtener("Auto_azul");
            AutoRojo = recursos.Obtener("Auto_rojo");

            Camion = recursos.Obtener("Camion");
            Colectivo = recursos.Obtener("Colectivo");

            TroncoCorto = recursos.Obtener("Tronco_corto");
            TroncoMediano = recursos.Obtener("Tronco_Mediano");
            TroncoLargo = recursos.Obtener("Tronco_largo");

            Tortuga = recursos.Obtener("Tortuga");
            Cocodrilo = recursos.Obtener("Cocodrilo");
        }
    }
}
