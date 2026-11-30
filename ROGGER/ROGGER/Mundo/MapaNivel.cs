using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ROGGER
{
    public class MapaNivel
    {
        public int[,] Matriz { get; private set; }

        public int Filas = 18;
        public int Columnas = 20;
        public int TamanoCasilla = 40;

        public MapaNivel()
        {
            Matriz = new int[Filas, Columnas];
            GenerarMapa();
        }

        public void GenerarMapa()
        {
            for (int fila = 0; fila < Filas; fila++)
            {
                for (int columna = 0; columna < Columnas; columna++)
                {
                    if (fila >= 5 && fila <= 9)
                        Matriz[fila, columna] = 1;
                    else if (fila >= 11 && fila <= 15)
                        Matriz[fila, columna] = 2;
                    else
                        Matriz[fila, columna] = 0;
                }
            }
        }

        public void Dibujar(SpriteBatch batch,
            Texture2D pasto, Texture2D calle, Texture2D agua)
        {
            for (int fila = 0; fila < Filas; fila++)
            {
                for (int columna = 0; columna < Columnas; columna++)
                {
                    Texture2D textura = pasto;

                    if (Matriz[fila, columna] == 1)
                        textura = calle;

                    if (Matriz[fila, columna] == 2)
                        textura = agua;

                    Rectangle destino = new Rectangle(
                        columna * TamanoCasilla,
                        fila * TamanoCasilla,
                        TamanoCasilla,
                        TamanoCasilla
                    );

                    batch.Draw(textura, destino, Color.White);
                }
            }
        }
    }
}
