using System;
using MySql.Data.MySqlClient;

namespace ROGGER.BaseDatos;

public class GestorBaseDatos
{
    public void GuardarUsuario(string nombre, int puntaje, int distancia)
    {
        using var conexion = ConexionBD.ObtenerConexion();
        conexion.Open();

        string sql = @"
            INSERT INTO usuario (nombre, highscore, mejor_distancia)
            VALUES (@nombre, @puntaje, @distancia)
            ON DUPLICATE KEY UPDATE
            highscore = GREATEST(highscore, @puntaje),
            mejor_distancia = GREATEST(mejor_distancia, @distancia);";

        using var comando = new MySqlCommand(sql, conexion);

        comando.Parameters.AddWithValue("@nombre", nombre);
        comando.Parameters.AddWithValue("@puntaje", puntaje);
        comando.Parameters.AddWithValue("@distancia", distancia);

        comando.ExecuteNonQuery();
    }

    public void GuardarPartida(
        string nombre, int puntaje, int tiempo,
        int carriles, int saltos, int muertes)
    {
        using var conexion = ConexionBD.ObtenerConexion();
        conexion.Open();

        string sql = @"
            INSERT INTO usuario (nombre)
            VALUES (@nombre)
            ON DUPLICATE KEY UPDATE id_usuario = LAST_INSERT_ID(id_usuario);

            INSERT INTO partida
            (puntaje, tiempo_jugado, cant_carriles, cant_saltos,
             muertes, id_usuario, id_mapa)
            VALUES
            (@puntaje, @tiempo, @carriles, @saltos, @muertes,
             LAST_INSERT_ID(), (SELECT id_mapa FROM mapa LIMIT 1));";

        using var comando = new MySqlCommand(sql, conexion);

        comando.Parameters.AddWithValue("@nombre", nombre);
        comando.Parameters.AddWithValue("@puntaje", puntaje);
        comando.Parameters.AddWithValue("@tiempo", tiempo);
        comando.Parameters.AddWithValue("@carriles", carriles);
        comando.Parameters.AddWithValue("@saltos", saltos);
        comando.Parameters.AddWithValue("@muertes", muertes);

        comando.ExecuteNonQuery();
    }
}

