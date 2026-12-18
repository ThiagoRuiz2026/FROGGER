using MySql.Data.MySqlClient;

namespace ROGGER.BaseDatos;

public static class ConexionBD
{
    private const string
        CadenaConexion = "Server=Localhost;" +
        "Port=3306;" +
        "Database=frogger_db;" +
        "Uid=root;" +
        "pwd=;" +
        "SslMode=None;";

    public static MySqlConnection
        ObtenerConexion()
    {
        return new MySqlConnection(CadenaConexion);
    }
}
