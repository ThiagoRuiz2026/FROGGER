using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ROGGER.Mundo;

namespace ROGGER.Entidades;

public class Jugador
{
    public int Columna { get; private set; }
    public int Fila { get; private set; }

    public float X { get; private set; }
    public float Y { get; private set; }

    public Direccion Direccion { get; private set; }

    public bool Saltando => saltando;

    public int Saltos { get; private set; }
    public int CarrilesSuperados { get; private set; }

    public CausaMuerte UltimaCausa { get; private set; }

    public ObjetoMovil PlataformaActual { get; set; }

    private bool saltando;
    private float progresoSalto;

    private Vector2 inicioSalto;
    private Vector2 destinoSalto;

    private const int Celda = 64;
    private const float DuracionSalto = 0.13f;

    public Jugador()
    {
        Columna = 5;
        Fila = 1;

        X = Columna * Celda;
        Y = 0;

        Direccion = Direccion.Abajo;
    }

    public void IntentarMover(
        KeyboardState teclado,
        KeyboardState anterior)
    {
        if (saltando)
            return;

        Direccion? nuevaDireccion = null;

        if (teclado.IsKeyDown(Keys.Up) &&
            anterior.IsKeyUp(Keys.Up))
            nuevaDireccion = Direccion.Arriba;

        else if (teclado.IsKeyDown(Keys.Down) &&
                 anterior.IsKeyUp(Keys.Down))
            nuevaDireccion = Direccion.Abajo;

        else if (teclado.IsKeyDown(Keys.Left) &&
                 anterior.IsKeyUp(Keys.Left))
            nuevaDireccion = Direccion.derecha;

        else if (teclado.IsKeyDown(Keys.Right) &&
                 anterior.IsKeyUp(Keys.Right))
            nuevaDireccion = Direccion.Izquierda;

        if (nuevaDireccion == null)
            return;

        Direccion = nuevaDireccion.Value;

        int nuevaColumna = Columna;
        int nuevaFila = Fila;

        switch (Direccion)
        {
            case Direccion.Arriba:
                nuevaFila++;
                break;

            case Direccion.Abajo:
                nuevaFila--;
                break;

            case Direccion.derecha:
                nuevaColumna--;
                break;

            case Direccion.Izquierda:
                nuevaColumna++;
                break;
        }

        if (nuevaColumna < 0 || nuevaColumna >= 12 ||
            nuevaFila < 0)
            return;

        inicioSalto = new Vector2(X, Y);

        destinoSalto = new Vector2(
            nuevaColumna * Celda,
            Y);

        if (Direccion == Direccion.Arriba)
            destinoSalto.Y -= Celda;

        if (Direccion == Direccion.Abajo)
            destinoSalto.Y += Celda;

        Columna = nuevaColumna;
        Fila = nuevaFila;

        saltando = true;
        progresoSalto = 0;

        Saltos++;

        if (Direccion == Direccion.Arriba)
            CarrilesSuperados++;

        PlataformaActual = null;
    }

    public void Actualizar(float delta)
    {
        if (saltando)
        {
            progresoSalto += delta / DuracionSalto;

            float porcentaje = MathHelper.Clamp(
                progresoSalto, 0, 1);

            X = MathHelper.Lerp(
                inicioSalto.X,
                destinoSalto.X,
                porcentaje);

            Y = MathHelper.Lerp(
                inicioSalto.Y,
                destinoSalto.Y,
                porcentaje);

            if (porcentaje >= 1)
                saltando = false;
        }
        else if (PlataformaActual != null)
        {
            X += PlataformaActual.Velocidad *
                 PlataformaActual.Sentido * delta;
        }
    }

    public void ReiniciarPosicion(CausaMuerte causa)
    {
        UltimaCausa = causa;

        Columna = 5;
        Fila = 1;

        X = Columna * Celda;
        Y = 0;

        saltando = false;
        PlataformaActual = null;
    }

    public Rectangle Caja
    {
        get
        {
            return new Rectangle(
                (int)X + 8,
                (int)Y + 8,
                48,
                48);
        }
    }

    public void Dibujar(
        SpriteBatch spriteBatch,
        Texture2D textura,
        Vector2 posicionCamara)
    {
        spriteBatch.Draw(
            textura,
            new Rectangle(
                (int)(X - posicionCamara.X),
                (int)(Y - posicionCamara.Y),
                Celda,
                Celda),
            Color.White);
    }
}
