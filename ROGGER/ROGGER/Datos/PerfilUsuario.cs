namespace ROGGER
{
    public class PerfilUsuario
    {
        public string Nombre { get; set; }
        public int HighScore { get; set; }
        public int Saltos { get; set; }
        public int CarrilesPasados { get; set; }
        public int Muertes { get; set; }
        public double TiempoJugado { get; set; }

        public PerfilUsuario(string nombre)
        {
            Nombre = nombre;
            HighScore = 0;
            Saltos = 0;
            CarrilesPasados = 0;
            Muertes = 0;
            TiempoJugado = 0;
        }

        public void ActualizarPuntaje(int puntaje)
        {
            if (puntaje > HighScore)
                HighScore = puntaje;
        }
    }
}
