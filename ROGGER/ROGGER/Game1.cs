using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ROGGER.BaseDatos;
using ROGGER.Datos;
using ROGGER.Entidades;
using ROGGER.Mundo;

namespace ROGGER;

public class Game1 : Game
{
    private readonly GraphicsDeviceManager graphics;
    private SpriteBatch spriteBatch;

    private GestorRecursos recursos;
    private readonly MapaNivel mapa = new();
    private readonly Camara camara = new();
    private readonly Dificultad dificultad = new();
    private readonly GestorColisiones colisiones = new();
    private readonly ColaAparicion cola = new();

    private readonly Jugador jugador = new();

    private readonly GestorArchivos archivos = new();
    private readonly ArbolUsuario arbol = new();
    private readonly GestorBaseDatos gestorBD = new();

    private readonly PantallaInicio pantallaInicio = new();

    private List<PerfilUsuario> usuarios = new();
    private PerfilUsuario usuarioActual;

    private KeyboardState tecladoAnterior;

    private int ultimaFilaGenerada = -1;
    private int distanciaMaxima;
    private int puntaje;
    private int muertes;

    private int saltosIniciales;
    private int carrilesIniciales;

    private double tiempoJugado;

    private bool datosGuardados;
    private bool partidaIniciada;

    private readonly Random random = new();

    private const int Celda = 64;
    private const int Columnas = 12;
    private const int AnchoMundo = Celda * Columnas;

    public Game1()
    {
        graphics = new GraphicsDeviceManager(this);

        graphics.PreferredBackBufferWidth = 768;
        graphics.PreferredBackBufferHeight = 768;

        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.Title = "ROGGER";
    }

    protected override void Initialize()
    {
        CargarUsuarios();

        base.Initialize();
    }

    private void CargarUsuarios()
    {
        List<PerfilUsuario> usuariosLocales =
            archivos.CargarUsuarios();

        try
        {
            usuarios = gestorBD.ObtenerUsuarios();

            foreach (PerfilUsuario local in usuariosLocales)
            {
                bool existe = usuarios.Exists(
                    u => string.Equals(
                        u.Nombre,
                        local.Nombre,
                        StringComparison.OrdinalIgnoreCase));

                if (!existe)
                    usuarios.Add(local);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(
                "No se pudo conectar con MySQL: " + ex.Message);

            usuarios = usuariosLocales;
        }

        Ordenamiento.Insercion(usuarios);

        foreach (PerfilUsuario usuario in usuarios)
            arbol.Insertar(usuario);
    }

    protected override void LoadContent()
    {
        spriteBatch = new SpriteBatch(GraphicsDevice);

        recursos = new GestorRecursos(Content);

        pantallaInicio.Cargar(Content);
    }

    protected override void Update(GameTime gameTime)
    {
        KeyboardState teclado = Keyboard.GetState();

        if (!partidaIniciada)
        {
            pantallaInicio.Actualizar(
                Mouse.GetState(),
                teclado);

            if (pantallaInicio.SalirDelJuego)
            {
                Exit();
                return;
            }

            if (pantallaInicio.IniciarPartida)
            {
                IniciarNuevaPartida(
                    pantallaInicio.NombreIngresado);

                tecladoAnterior = teclado;

                base.Update(gameTime);
                return;
            }

            tecladoAnterior = teclado;

            base.Update(gameTime);
            return;
        }

        if (teclado.IsKeyDown(Keys.Escape))
        {
            GuardarDatos();
            partidaIniciada = false;

            base.Update(gameTime);
            return;
        }

        float delta =
            (float)gameTime.ElapsedGameTime.TotalSeconds;

        tiempoJugado += delta;

        jugador.IntentarMover(teclado, tecladoAnterior);
        jugador.Actualizar(delta);

        int filaJugador = jugador.Fila;

        GenerarFilasHasta(filaJugador + 28);

        mapa.EliminarFilasAnteriores(
            Math.Max(0, filaJugador - 18));

        foreach (Carril carril in mapa.Carriles)
        {
            foreach (ObjetoMovil objeto in carril.Objetos)
                objeto.Actualizar(delta, AnchoMundo);
        }

        camara.Seguir(jugador.Y);

        Carril carrilActual =
            mapa.ObtenerCarril(filaJugador);

        if (!jugador.Saltando)
        {
            CausaMuerte causa = colisiones.Comprobar(
                jugador,
                carrilActual);

            if (causa != CausaMuerte.Ninguna)
            {
                muertes++;
                jugador.ReiniciarPosicion(causa);
            }
        }

        distanciaMaxima = Math.Max(
            distanciaMaxima,
            jugador.Fila);

        puntaje = distanciaMaxima * 10 +
                  jugador.Saltos * 2;

        tecladoAnterior = teclado;

        base.Update(gameTime);
    }

    private void IniciarNuevaPartida(string nombre)
    {
        nombre = nombre.Trim();

        if (string.IsNullOrWhiteSpace(nombre))
            return;

        usuarioActual = arbol.Buscar(nombre);

        if (usuarioActual == null)
        {
            usuarioActual = Busqueda.Binaria(
                usuarios,
                nombre);
        }

        if (usuarioActual == null)
        {
            usuarioActual = new PerfilUsuario
            {
                Nombre = nombre
            };

            usuarios.Add(usuarioActual);
            Ordenamiento.Insercion(usuarios);
            arbol.Insertar(usuarioActual);
        }

        // Registrar el usuario en MySQL, sea nuevo o existente.
        try
        {
            gestorBD.CrearUsuario(nombre);

            Debug.WriteLine(
                "Usuario registrado correctamente en MySQL.");
        }
        catch (Exception ex)
        {
            Debug.WriteLine(
                "ERROR AL REGISTRAR USUARIO: " + ex.Message);
        }

        jugador.ReiniciarPosicion(CausaMuerte.Ninguna);

        distanciaMaxima = jugador.Fila;
        puntaje = 0;
        muertes = 0;
        tiempoJugado = 0;

        saltosIniciales = jugador.Saltos;
        carrilesIniciales = jugador.CarrilesSuperados;

        datosGuardados = false;
        partidaIniciada = true;

        GenerarFilasHasta(30);
    }

    private void GenerarFilasHasta(int filaObjetivo)
    {
        while (ultimaFilaGenerada < filaObjetivo)
        {
            ultimaFilaGenerada++;
            cola.Agregar(ultimaFilaGenerada);
        }

        while (cola.IntentarObtener(out int fila))
        {
            Carril nuevoCarril = CrearCarril(fila);
            mapa.AgregarCarril(nuevoCarril);
        }
    }

    private Carril CrearCarril(int fila)
    {
        TipoCarril tipo;

        if (fila <= 2)
        {
            tipo = TipoCarril.Pasto;
        }
        else
        {
            int eleccion = random.Next(100);

            if (eleccion < 34)
                tipo = TipoCarril.Pasto;
            else if (eleccion < 61)
                tipo = TipoCarril.Calle;
            else if (eleccion < 91)
                tipo = TipoCarril.Agua;
            else
                tipo = TipoCarril.Ladrillo;
        }

        Carril carril = new(fila, tipo);

        if (tipo == TipoCarril.Calle)
            CrearVehiculos(carril, fila);

        if (tipo == TipoCarril.Agua)
            CrearPlataformas(carril, fila);

        return carril;
    }

    private void CrearVehiculos(Carril carril, int fila)
    {
        int sentido = fila % 2 == 0 ? 1 : -1;

        float multiplicador =
            dificultad.ObtenerMultiplicador(distanciaMaxima);

        float velocidad =
            random.Next(90, 145) * multiplicador;

        TipoObjeto[] vehiculos =
        {
            TipoObjeto.AutoAmarillo,
            TipoObjeto.AutoAzul,
            TipoObjeto.AutoRojo,
            TipoObjeto.Camion,
            TipoObjeto.Colectivo
        };

        for (int i = 0; i < 2; i++)
        {
            TipoObjeto tipo =
                vehiculos[random.Next(vehiculos.Length)];

            int ancho = tipo switch
            {
                TipoObjeto.Camion => 160,
                TipoObjeto.Colectivo => 190,
                _ => 110
            };

            float x = i == 0 ? -ancho : 450;

            carril.Objetos.Add(
                new Vehiculo(
                    tipo,
                    x,
                    ObtenerYFila(fila),
                    ancho,
                    Celda,
                    velocidad,
                    sentido));
        }
    }

    private void CrearPlataformas(Carril carril, int fila)
    {
        int sentido = fila % 2 == 0 ? 1 : -1;

        float multiplicador =
            dificultad.ObtenerMultiplicador(distanciaMaxima);

        float velocidad =
            random.Next(45, 75) * multiplicador;

        int eleccion = random.Next(5);

        if (eleccion == 0)
        {
            carril.Objetos.Add(new Tronco(
                TipoObjeto.TroncoCorto, -120,
                ObtenerYFila(fila), 130, velocidad, sentido));

            carril.Objetos.Add(new Tronco(
                TipoObjeto.TroncoCorto, 400,
                ObtenerYFila(fila), 130, velocidad, sentido));
        }
        else if (eleccion == 1)
        {
            carril.Objetos.Add(new Tronco(
                TipoObjeto.TroncoMediano, -180,
                ObtenerYFila(fila), 210, velocidad, sentido));
        }
        else if (eleccion == 2)
        {
            carril.Objetos.Add(new Tronco(
                TipoObjeto.TroncoLargo, -250,
                ObtenerYFila(fila), 300, velocidad, sentido));
        }
        else if (eleccion == 3)
        {
            for (int i = 0; i < 3; i++)
            {
                carril.Objetos.Add(new Tortuga(
                    i * 100,
                    ObtenerYFila(fila),
                    velocidad,
                    sentido));
            }
        }
        else
        {
            carril.Objetos.Add(new Cocodrilo(
                -180,
                ObtenerYFila(fila),
                220,
                velocidad,
                sentido));
        }

        if (fila % 5 == 0)
        {
            carril.Objetos.Add(new Tronco(
                TipoObjeto.Nenufar,
                random.Next(0, 650),
                ObtenerYFila(fila),
                Celda,
                velocidad,
                sentido));
        }
    }

    private float ObtenerYFila(int fila)
    {
        return -(fila - 1) * Celda;
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.DarkGreen);

        spriteBatch.Begin(
            samplerState: SamplerState.PointClamp);

        if (!partidaIniciada)
        {
            PerfilUsuario perfilMostrar =
                arbol.Buscar(pantallaInicio.NombreIngresado)
                ?? usuarioActual;

            pantallaInicio.Dibujar(
                spriteBatch,
                perfilMostrar,
                pantallaInicio.NombreIngresado);
        }
        else
        {
            DibujarMundo();

            jugador.Dibujar(
                spriteBatch,
                recursos.Sprites.ObtenerSapo(jugador.Direccion),
                camara.Posicion);
        }

        spriteBatch.End();

        base.Draw(gameTime);
    }

    private void DibujarMundo()
    {
        foreach (Carril carril in mapa.Carriles.OrderBy(c => c.Fila))
        {
            float y = ObtenerYFila(carril.Fila) -
                      camara.Posicion.Y;

            Texture2D terreno =
                ObtenerTexturaTerreno(carril, y);

            spriteBatch.Draw(
                terreno,
                new Rectangle(0, (int)y, AnchoMundo, Celda),
                Color.White);

            if (carril.Tipo == TipoCarril.Calle)
                DibujarLineasCalle(y);

            if (carril.Tipo == TipoCarril.Pasto)
                DibujarDecoracion(carril, y);

            if (carril.Tipo == TipoCarril.Agua)
                DibujarNenufares(carril, y);

            foreach (ObjetoMovil objeto in carril.Objetos)
            {
                Texture2D textura =
                    ObtenerTexturaObjeto(objeto);

                objeto.Dibujar(
                    spriteBatch,
                    textura,
                    camara.Posicion);
            }
        }
    }

    private Texture2D ObtenerTexturaTerreno(
        Carril carril,
        float y)
    {
        return carril.Tipo switch
        {
            TipoCarril.Agua =>
                carril.Fila % 2 == 0
                    ? recursos.Sprites.Agua1
                    : recursos.Sprites.Agua2,

            TipoCarril.Calle => recursos.Sprites.Calle,
            TipoCarril.Ladrillo => recursos.Sprites.Ladrillo,
            _ => recursos.Sprites.Pasto
        };
    }

    private Texture2D ObtenerTexturaObjeto(ObjetoMovil objeto)
    {
        if (objeto is Vehiculo vehiculo)
            return recursos.Sprites.ObtenerObjeto(vehiculo.Tipo);

        if (objeto is Tronco tronco)
        {
            if (tronco.Tipo == TipoObjeto.Nenufar)
                return recursos.Sprites.Nenufar;

            return recursos.Sprites.ObtenerObjeto(tronco.Tipo);
        }

        if (objeto is Tortuga tortuga)
        {
            return tortuga.EstadoVisual switch
            {
                0 => recursos.Sprites.Tortuga,
                1 => recursos.Sprites.Tortuga2,
                _ => recursos.Sprites.Tortuga3
            };
        }

        if (objeto is Cocodrilo)
            return recursos.Sprites.Cocodrilo;

        return recursos.Sprites.Nenufar;
    }

    private void DibujarLineasCalle(float y)
    {
        Texture2D linea = recursos.Sprites.Linea1;

        for (int x = 0; x < AnchoMundo; x += 128)
        {
            spriteBatch.Draw(
                linea,
                new Rectangle(x, (int)y + 30, 64, 6),
                Color.White);
        }
    }

    private void DibujarDecoracion(Carril carril, float y)
    {
        for (int columna = 0; columna < Columnas; columna++)
        {
            int semilla = Math.Abs(
                (carril.Fila * 17 + columna * 31) % 100);

            if (semilla > 17)
                continue;

            Texture2D textura = semilla switch
            {
                < 4 => recursos.Sprites.RocaGrande,
                < 8 => recursos.Sprites.RocaPequena,
                < 11 => recursos.Sprites.Arbusto,
                < 13 => recursos.Sprites.FlorAmarilla,
                < 15 => recursos.Sprites.FlorBlanca,
                _ => recursos.Sprites.FlorRoja
            };

            spriteBatch.Draw(
                textura,
                new Rectangle(
                    columna * Celda,
                    (int)y,
                    Celda,
                    Celda),
                Color.White);
        }
    }

    private void DibujarNenufares(Carril carril, float y)
    {
        if (carril.Fila % 3 != 0)
            return;

        int columna =
            Math.Abs(carril.Fila * 7) % Columnas;

        spriteBatch.Draw(
            recursos.Sprites.Nenufar2,
            new Rectangle(
                columna * Celda,
                (int)y,
                Celda,
                Celda),
            Color.White);
    }

    private void GuardarDatos()
    {
        if (datosGuardados ||
            usuarioActual == null ||
            !partidaIniciada)
            return;

        datosGuardados = true;

        int saltosPartida =
            jugador.Saltos - saltosIniciales;

        int carrilesPartida =
            jugador.CarrilesSuperados - carrilesIniciales;

        int distanciaPartida =
            Math.Max(0, distanciaMaxima - 1);

        usuarioActual.HighScore = Math.Max(
            usuarioActual.HighScore,
            puntaje);

        usuarioActual.MejorDistancia = Math.Max(
            usuarioActual.MejorDistancia,
            distanciaPartida);

        usuarioActual.TotalSaltos += saltosPartida;
        usuarioActual.TotalCarriles += carrilesPartida;
        usuarioActual.TotalMuertes += muertes;
        usuarioActual.PartidasJugadas++;

        usuarioActual.TiempoJugadoSegundos += tiempoJugado;

        archivos.GuardarUsuarios(usuarios);

        try
        {
            gestorBD.GuardarPartida(
                usuarioActual,
                puntaje,
                (int)Math.Round(tiempoJugado),
                carrilesPartida,
                saltosPartida,
                muertes);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(
                "Error al guardar en MySQL: " + ex.Message);
        }
    }

    protected override void OnExiting(
        object sender,
        Microsoft.Xna.Framework.ExitingEventArgs args)
    {
        GuardarDatos();

        base.OnExiting(sender, args);
    }
}

