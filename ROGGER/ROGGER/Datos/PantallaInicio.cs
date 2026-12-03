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
    private EstadoPantalla estado = EstadoPantalla.Menu;

    private Rectangle areaJugar;
    private Rectangle areaLogros;
    private Rectangle areaSalir;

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

        if (teclado.IsKeyDown(Keys.Escape))
        {
            estado = EstadoPantalla.Menu;
        }

        if (estado == EstadoPantalla.Menu && clic)
        {
            if (areaJugar.Contains(posicionMouse))
            {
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

        mouseAnterior = mouse;
    }

    public void Dibujar(
        SpriteBatch spriteBatch,
        int record,
        int muertes)
    {
        if (estado == EstadoPantalla.Menu)
        {
            spriteBatch.Draw(
                fondo,
                new Rectangle(0, 0, 768, 768),
                Color.White);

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
            spriteBatch.Draw(
                fondo,
                new Rectangle(0, 0, 768, 768),
                Color.White);

            spriteBatch.DrawString(
                fuente,
                $"Record= {record} metros",
                new Vector2(100, 330),
                Color.White);

            spriteBatch.DrawString(
                fuente,
                $"Muertes= {muertes}",
                new Vector2(100, 410),
                Color.White);

            spriteBatch.DrawString(
                fuente,
                "ESC para volver",
                new Vector2(100, 600),
                Color.LightGreen);
        }
    }
}