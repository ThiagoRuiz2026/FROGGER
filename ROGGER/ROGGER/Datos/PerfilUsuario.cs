namespace ROGGER.Datos;

public class PerfilUsuario
{
    public string Nombre { get; set; } = "";

    public int HighScore { get; set; }
    public int MejorDistancia { get; set; }

    public int TotalSaltos { get; set; }
    public int TotalCarriles { get; set; }
    public int TotalMuertes { get; set; }

    public int PartidasJugadas { get; set; }

    public double TiempoJugadoSegundos { get; set; }
}

