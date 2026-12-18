using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace ROGGER.Datos;

public class PantallaInicio
{
    private Texture2D fondo;
    private Texture2D botonJugar;
    private Texture2D botonLogro;
    private Texture2D botonSalir;
    private SpriteFont fuente;

    private MouseState mouseAnterior;
    private KeyboardState tecladoAnterior;

    private EstadoPantalla estado = EstadoPantalla.Menu;

    private Rectangle areaJugar;
    private Rectangle areaLogros;
    private Rectangle areaSalir;

    private string nombreIngresado = "";

    public string NombreIngresado => nombreIngresado.Trim();

    public bool IniciarPartida { get; private set; }
    public bool SalirDelJuego { get; private set; }

    public enum EstadoPantalla
    {
        Menu,
        Logros
    }

    public void Cargar(ContentManager content)
    {
        fondo = content.Load<Texture2D>("pantalla_inicio");
        botonJugar = content.Load<Texture2D>("boton_jugar");
        botonLogro = content.Load<Texture2D>("boton_logro");
        botonSalir = content.Load<Texture2D>("boton_salir");

        fuente = content.Load<SpriteFont>("Fuente");

        areaJugar = new Rectangle(100, 390, 568, 110);
        areaLogros = new Rectangle(100, 510, 568, 110);
        areaSalir = new Rectangle(100, 630, 568, 110);
    }

    public void Actualizar(MouseState mouse, KeyboardState teclado)
    {
        IniciarPartida = false;
        SalirDelJuego = false;

        bool clic =
            mouse.LeftButton == ButtonState.Pressed &&
            mouseAnterior.LeftButton == ButtonState.Released;

        Point posicionMouse = mouse.Position;

        if (teclado.IsKeyDown(Keys.Escape) &&
            tecladoAnterior.IsKeyUp(Keys.Escape))
        {
            estado = EstadoPantalla.Menu;
        }

        if (estado == EstadoPantalla.Menu)
        {
            ActualizarNombre(teclado);

            if (teclado.IsKeyDown(Keys.Enter) &&
                tecladoAnterior.IsKeyUp(Keys.Enter) &&
                NombreIngresado.Length > 0)
            {
                IniciarPartida = true;
            }

            if (clic)
            {
                if (areaJugar.Contains(posicionMouse))
                {
                    if (NombreIngresado.Length > 0)
                        IniciarPartida = true;
                }
                else if (areaLogros.Contains(posicionMouse))
                {
                    estado = EstadoPantalla.Logros;
                }
                else if (areaSalir.Contains(posicionMouse))
                {
                    SalirDelJuego = true;
                }
            }
        }

        mouseAnterior = mouse;
        tecladoAnterior = teclado;
    }

    private void ActualizarNombre(KeyboardState teclado)
    {
        bool shift =
            teclado.IsKeyDown(Keys.LeftShift) ||
            teclado.IsKeyDown(Keys.RightShift);

        if (teclado.IsKeyDown(Keys.Back) &&
            tecladoAnterior.IsKeyUp(Keys.Back))
        {
            if (nombreIngresado.Length > 0)
            {
                nombreIngresado = nombreIngresado.Substring(
                    0, nombreIngresado.Length - 1);
            }

            return;
        }

        foreach (Keys tecla in teclado.GetPressedKeys())
        {
            if (tecladoAnterior.IsKeyDown(tecla))
                continue;

            char caracter = ObtenerCaracter(tecla, shift);

            if (caracter != '\0' &&
                nombreIngresado.Length < 20)
            {
                nombreIngresado += caracter;
            }
        }
    }

    private char ObtenerCaracter(Keys tecla, bool shift)
    {
        if (tecla >= Keys.A && tecla <= Keys.Z)
        {
            char letra = (char)('A' + ((int)tecla - (int)Keys.A));

            return shift
                ? letra
                : char.ToLower(letra);
        }

        if (tecla >= Keys.D0 && tecla <= Keys.D9)
        {
            return (char)('0' + ((int)tecla - (int)Keys.D0));
        }

        if (tecla >= Keys.NumPad0 && tecla <= Keys.NumPad9)
        {
            return (char)('0' + ((int)tecla - (int)Keys.NumPad0));
        }

        if (tecla == Keys.Space)
            return ' ';

        return '\0';
    }

    public void Dibujar(
        SpriteBatch spriteBatch,
        PerfilUsuario usuario,
        string nombre)
    {
        spriteBatch.Draw(
            fondo,
            new Rectangle(0, 0, 768, 768),
            Color.White);

        if (estado == EstadoPantalla.Menu)
        {
            spriteBatch.DrawString(
                fuente,
                "Nombre de usuario:",
                new Vector2(100, 325),
                Color.White);

            spriteBatch.DrawString(
                fuente,
                nombre,
                new Vector2(360, 325),
                Color.LightGreen);

            spriteBatch.Draw(
                botonJugar,
                areaJugar,
                Color.White);

            spriteBatch.Draw(
                botonLogro,
                areaLogros,
                Color.White);

            spriteBatch.Draw(
                botonSalir,
                areaSalir,
                Color.White);
        }
        else
        {
            int record = usuario?.HighScore ?? 0;
            int distancia = usuario?.MejorDistancia ?? 0;
            int muertes = usuario?.TotalMuertes ?? 0;
            int saltos = usuario?.TotalSaltos ?? 0;
            int carriles = usuario?.TotalCarriles ?? 0;
            int partidas = usuario?.PartidasJugadas ?? 0;

            double tiempo = usuario?.TiempoJugadoSegundos ?? 0;

            spriteBatch.DrawString(
                fuente,
                "LOGROS DEL JUGADOR",
                new Vector2(100, 250),
                Color.LightGreen);

            spriteBatch.DrawString(
                fuente,
                $"Record: {record} puntos",
                new Vector2(100, 310),
                Color.White);

            spriteBatch.DrawString(
                fuente,
                $"Mejor distancia: {distancia} metros",
                new Vector2(100, 360),
                Color.White);

            spriteBatch.DrawString(
                fuente,
                $"Saltos realizados: {saltos}",
                new Vector2(100, 410),
                Color.White);

            spriteBatch.DrawString(
                fuente,
                $"Carriles superados: {carriles}",
                new Vector2(100, 460),
                Color.White);

            spriteBatch.DrawString(
                fuente,
                $"Muertes: {muertes}",
                new Vector2(100, 510),
                Color.White);

            spriteBatch.DrawString(
                fuente,
                $"Partidas jugadas: {partidas}",
                new Vector2(100, 560),
                Color.White);

            spriteBatch.DrawString(
                fuente,
                $"Tiempo jugado: {TimeSpan.FromSeconds(tiempo):hh\\:mm\\:ss}",
                new Vector2(100, 610),
                Color.White);

            spriteBatch.DrawString(
                fuente,
                "ESC para volver",
                new Vector2(100, 680),
                Color.LightGreen);
        }
    }
}

