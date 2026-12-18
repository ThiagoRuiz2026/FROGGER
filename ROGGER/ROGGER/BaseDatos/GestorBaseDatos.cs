using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using ROGGER.Datos;

namespace ROGGER.BaseDatos;

public class GestorBaseDatos
{
    public List<PerfilUsuario> ObtenerUsuarios()
    {
        List<PerfilUsuario> usuarios = new();

        using var conexion = ConexionBD.ObtenerConexion();
        conexion.Open();

        string sql = @"
            SELECT nombre, highscore, mejor_distancia,
                   total_saltos, total_carriles, total_muertes,
                   partidas_jugadas, tiempo_jugado_segundos
            FROM usuario;";

        using var comando = new MySqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        while (lector.Read())
        {
            PerfilUsuario usuario = new()
            {
                Nombre = lector.GetString("nombre"),
                HighScore = lector.GetInt32("highscore"),
                MejorDistancia = lector.GetInt32("mejor_distancia"),
                TotalSaltos = lector.GetInt32("total_saltos"),
                TotalCarriles = lector.GetInt32("total_carriles"),
                TotalMuertes = lector.GetInt32("total_muertes"),
                PartidasJugadas = lector.GetInt32("partidas_jugadas"),
                TiempoJugadoSegundos =
                    lector.GetDouble("tiempo_jugado_segundos")
            };

            usuarios.Add(usuario);
        }

        return usuarios;
    }

    public void GuardarUsuario(PerfilUsuario usuario)
    {
        using var conexion = ConexionBD.ObtenerConexion();
        conexion.Open();

        string sql = @"
            INSERT INTO usuario
            (nombre, highscore, mejor_distancia, total_saltos,
             total_carriles, total_muertes, partidas_jugadas,
             tiempo_jugado_segundos)
            VALUES
            (@nombre, @highscore, @distancia, @saltos,
             @carriles, @muertes, @partidas, @tiempo)
            ON DUPLICATE KEY UPDATE
                highscore = GREATEST(highscore, @highscore),
                mejor_distancia = GREATEST(mejor_distancia, @distancia),
                total_saltos = @saltos,
                total_carriles = @carriles,
                total_muertes = @muertes,
                partidas_jugadas = @partidas,
                tiempo_jugado_segundos = @tiempo;";

        using var comando = new MySqlCommand(sql, conexion);

        comando.Parameters.AddWithValue("@nombre", usuario.Nombre);
        comando.Parameters.AddWithValue("@highscore", usuario.HighScore);
        comando.Parameters.AddWithValue("@distancia", usuario.MejorDistancia);
        comando.Parameters.AddWithValue("@saltos", usuario.TotalSaltos);
        comando.Parameters.AddWithValue("@carriles", usuario.TotalCarriles);
        comando.Parameters.AddWithValue("@muertes", usuario.TotalMuertes);
        comando.Parameters.AddWithValue("@partidas", usuario.PartidasJugadas);
        comando.Parameters.AddWithValue("@tiempo", usuario.TiempoJugadoSegundos);

        comando.ExecuteNonQuery();
    }

    public void GuardarPartida(
        PerfilUsuario usuario,
        int puntaje,
        int tiempo,
        int carriles,
        int saltos,
        int muertes)
    {
        using var conexion = ConexionBD.ObtenerConexion();
        conexion.Open();

        using var transaccion = conexion.BeginTransaction();

        try
        {
            string registrarUsuario = @"
                INSERT INTO usuario (nombre)
                VALUES (@nombre)
                ON DUPLICATE KEY UPDATE id_usuario = id_usuario;";

            using (var comando = new MySqlCommand(
                registrarUsuario, conexion, transaccion))
            {
                comando.Parameters.AddWithValue("@nombre", usuario.Nombre);
                comando.ExecuteNonQuery();
            }

            int idUsuario;

            string buscarUsuario =
                "SELECT id_usuario FROM usuario WHERE nombre = @nombre;";

            using (var comando = new MySqlCommand(
                buscarUsuario, conexion, transaccion))
            {
                comando.Parameters.AddWithValue("@nombre", usuario.Nombre);
                idUsuario = Convert.ToInt32(comando.ExecuteScalar());
            }

            string actualizarUsuario = @"
                UPDATE usuario SET
                    highscore = GREATEST(highscore, @highscore),
                    mejor_distancia = GREATEST(mejor_distancia, @distancia),
                    total_saltos = @saltosTotal,
                    total_carriles = @carrilesTotal,
                    total_muertes = @muertesTotal,
                    partidas_jugadas = @partidas,
                    tiempo_jugado_segundos = @tiempoTotal
                WHERE id_usuario = @idUsuario;";

            using (var comando = new MySqlCommand(
                actualizarUsuario, conexion, transaccion))
            {
                comando.Parameters.AddWithValue("@highscore", usuario.HighScore);
                comando.Parameters.AddWithValue("@distancia", usuario.MejorDistancia);
                comando.Parameters.AddWithValue("@saltosTotal", usuario.TotalSaltos);
                comando.Parameters.AddWithValue("@carrilesTotal", usuario.TotalCarriles);
                comando.Parameters.AddWithValue("@muertesTotal", usuario.TotalMuertes);
                comando.Parameters.AddWithValue("@partidas", usuario.PartidasJugadas);
                comando.Parameters.AddWithValue("@tiempoTotal", usuario.TiempoJugadoSegundos);
                comando.Parameters.AddWithValue("@idUsuario", idUsuario);

                comando.ExecuteNonQuery();
            }

            string insertarPartida = @"
                INSERT INTO partida
                (puntaje, tiempo_jugado, cant_carriles,
                 cant_saltos, muertes, id_usuario, id_mapa)
                VALUES
                (@puntaje, @tiempo, @carriles,
                 @saltos, @muertes, @idUsuario,
                 (SELECT id_mapa FROM mapa LIMIT 1));";

            using (var comando = new MySqlCommand(
                insertarPartida, conexion, transaccion))
            {
                comando.Parameters.AddWithValue("@puntaje", puntaje);
                comando.Parameters.AddWithValue("@tiempo", tiempo);
                comando.Parameters.AddWithValue("@carriles", carriles);
                comando.Parameters.AddWithValue("@saltos", saltos);
                comando.Parameters.AddWithValue("@muertes", muertes);
                comando.Parameters.AddWithValue("@idUsuario", idUsuario);

                comando.ExecuteNonQuery();
            }

            transaccion.Commit();
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }
    public void CrearUsuario(string nombre)
    {
        using var conexion = ConexionBD.ObtenerConexion();
        conexion.Open();

        string sql = @"
        INSERT INTO usuario (nombre)
        VALUES (@nombre)
        ON DUPLICATE KEY UPDATE nombre = VALUES(nombre);";

        using var comando = new MySqlCommand(sql, conexion);

        comando.Parameters.AddWithValue("@nombre", nombre);

        comando.ExecuteNonQuery();
    }

}

