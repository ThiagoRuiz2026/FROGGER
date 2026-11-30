namespace ROGGER
{
    public class Dificultad
    {
        public int Seccion { get; private set; }

        public float Multiplicador
        {
            get
            {
                return 1f + (Seccion - 1) * 0.5f;
            }
        }

        public Dificultad()
        {
            Seccion = 1;
        }

        public void Aumentar()
        {
            Seccion++;
        }

        public float ObtenerVelocidad(float velocidadBase)
        {
            return velocidadBase * Multiplicador;
        }
    }
}

