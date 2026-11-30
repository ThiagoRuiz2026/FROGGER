using System.Collections.Generic;

namespace ROGGER
{
    public class ColaAparicion
    {
        private Queue<int> cola;

        public ColaAparicion()
        {
            cola = new Queue<int>();
        }

        public void Agregar(int carril)
        {
            cola.Enqueue(carril);
        }

        public int ObtenerSiguiente()
        {
            if (cola.Count == 0)
                return -1;

            return cola.Dequeue();
        }

        public bool EstaVacia()
        {
            return cola.Count == 0;
        }

        public int Cantidad()
        {
            return cola.Count;
        }
    }
}

