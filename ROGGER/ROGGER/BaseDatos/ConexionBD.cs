using MySql.Data.MySqlClient;

namespace ROGGER.BaseDatos;

public static class ConexionBD
{
    private const string
        CadenaConexion = "Server=localhost;" +
        "Port=3306;" +
        "DataBAse=frogger_db;" +
        "Uid=root;" +
        "Pwd;" +
        "SslMode=None;";

public static MySqlConnection ObtenerConexion()
    {
        return new
            MySqlConnection(CadenaConexion);

    }
}
