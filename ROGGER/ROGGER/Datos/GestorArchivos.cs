using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ROGGER.Datos;

public class GestorArchivos
{
    private readonly string carpeta =
        Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Usuarios");

    private string RutaArchivo =>
        Path.Combine(carpeta, "usuarios.json");

    public GestorArchivos()
    {
        Directory.CreateDirectory(carpeta);
    }

    public List<PerfilUsuario> CargarUsuarios()
    {
        if (!File.Exists(RutaArchivo))
            return new List<PerfilUsuario>();

        try
        {
            string contenido = File.ReadAllText(RutaArchivo);

            return JsonSerializer.Deserialize<List<PerfilUsuario>>(
                contenido) ?? new List<PerfilUsuario>();
        }
        catch
        {
            return new List<PerfilUsuario>();
        }
    }

    public void GuardarUsuarios(List<PerfilUsuario> usuarios)
    {
        Ordenamiento.Insercion(usuarios);

        string json = JsonSerializer.Serialize(
            usuarios,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(RutaArchivo, json);

        string rutaTxt =
            Path.Combine(carpeta, "usuarios.txt");

        using StreamWriter escritor = new(rutaTxt);

        foreach (PerfilUsuario usuario in usuarios)
        {
            escritor.WriteLine(
                $"{usuario.Nombre};" +
                $"{usuario.HighScore};" +
                $"{usuario.MejorDistancia};" +
                $"{usuario.TotalSaltos};" +
                $"{usuario.TotalCarriles};" +
                $"{usuario.TotalMuertes};" +
                $"{usuario.PartidasJugadas};" +
                $"{usuario.TiempoJugadoSegundos}");
        }
    }
}

