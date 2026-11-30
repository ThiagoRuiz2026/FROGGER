using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace ROGGER
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        private GestorRecursos recursos;
        private Sprites sprites;

        private Jugador jugador;
        private MapaNivel mapa;

        private List<Carril> carriles;

        private GestorColisiones colisiones;
        private Dificultad dificultad;

        private GestorArchivos archivos;
        private ArbolUsuario arbol;
        private PerfilUsuario perfil;

        private Ordenamiento ordenamiento;
        private Busqueda busqueda;

        private Texture2D pixel;

        private Random random;

        private int puntaje;
        private int mejorPuntaje;

        private double tiempoJugado;

        private bool juegoPausado;
        private bool resultadoGuardado;

        private KeyboardState tecladoAnterior;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);

            Content.RootDirectory = "Content";

            graphics.PreferredBackBufferWidth = 800;
            graphics.PreferredBackBufferHeight = 720;

            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            mapa = new MapaNivel();

            carriles = new List<Carril>();

            colisiones = new GestorColisiones();

            dificultad = new Dificultad();

            archivos = new GestorArchivos();

            arbol = new ArbolUsuario();

            ordenamiento = new Ordenamiento();

            busqueda = new Busqueda();

            random = new Random();

            List<PerfilUsuario> usuarios = archivos.Cargar();

            foreach (PerfilUsuario usuario in usuarios)
                arbol.Insertar(usuario);

            perfil = arbol.Buscar("Jugador");

            if (perfil == null)
                perfil = new PerfilUsuario("Jugador");

            mejorPuntaje = perfil.HighScore;

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            recursos = new GestorRecursos();

            recursos.Cargar(Content);

            sprites = new Sprites();

            sprites.Cargar(recursos);

            jugador = new Jugador(sprites.Sapo);

            pixel = new Texture2D(GraphicsDevice, 1, 1);

            pixel.SetData(new[] { Color.White });

            CrearEscenario();
        }

        private void CrearEscenario()
        {
            carriles.Clear();

            for (int fila = 5; fila <= 9; fila++)
            {
                Carril carril = new Carril(
                    TipoCarril.Carretera,
                    new Rectangle(0, fila * 40, 800, 40)
                );

                carriles.Add(carril);
            }

            for (int fila = 11; fila <= 15; fila++)
            {
                Carril carril = new Carril(
                    TipoCarril.Agua,
                    new Rectangle(0, fila * 40, 800, 40)
                );

                carriles.Add(carril);
            }

            CrearObjetos();
        }

        private void CrearObjetos()
        {
            foreach (Carril carril in carriles)
            {
                int direccion = random.Next(0, 2) == 0 ? -1 : 1;

                float velocidadBase = random.Next(70, 130);

                float velocidad =
                    dificultad.ObtenerVelocidad(velocidadBase);

                for (int i = 0; i < 3; i++)
                {
                    int x = i * 300;

                    Rectangle area = new Rectangle(
                        x,
                        carril.Area.Y,
                        90,
                        36
                    );

                    ObjetoMovil objeto;

                    if (carril.Tipo == TipoCarril.Carretera)
                    {
                        Texture2D textura = ObtenerVehiculo();

                        objeto = new Vehiculo(
                            textura,
                            area,
                            velocidad,
                            direccion
                        );
                    }
                    else
                    {
                        Texture2D textura = sprites.TroncoLargo;

                        objeto = new Tronco(
                            textura,
                            area,
                            velocidad * 0.7f,
                            direccion
                        );
                    }

                    carril.AgregarObjeto(objeto);
                }
            }
        }

        private Texture2D ObtenerVehiculo()
        {
            int tipo = random.Next(0, 5);

            switch (tipo)
            {
                case 0:
                    return sprites.AutoAmarillo;

                case 1:
                    return sprites.AutoAzul;

                case 2:
                    return sprites.AutoRojo;

                case 3:
                    return sprites.Camion;

                default:
                    return sprites.Colectivo;
            }
        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState teclado = Keyboard.GetState();

            if (teclado.IsKeyDown(Keys.Escape))
                Exit();

            if (teclado.IsKeyDown(Keys.P) &&
                tecladoAnterior.IsKeyUp(Keys.P))
            {
                juegoPausado = !juegoPausado;
            }

            if (juegoPausado)
            {
                tecladoAnterior = teclado;
                base.Update(gameTime);
                return;
            }

            tiempoJugado +=
                gameTime.ElapsedGameTime.TotalSeconds;

            jugador.Actualizar();

            foreach (Carril carril in carriles)
                carril.Actualizar(gameTime);

            ComprobarLimites();

            ComprobarCarretera();

            ComprobarAgua(gameTime);

            ComprobarProgreso();

            puntaje = dificultad.Seccion * 100
                + jugador.CarrilesPasados * 10;

            if (puntaje > mejorPuntaje)
                mejorPuntaje = puntaje;

            tecladoAnterior = teclado;

            base.Update(gameTime);
        }

        private void ComprobarLimites()
        {
            if (jugador.Area.X < 0 ||
                jugador.Area.Right > 800 ||
                jugador.Area.Y < 0 ||
                jugador.Area.Bottom > 720)
            {
                PerderVida();
            }
        }

        private void ComprobarCarretera()
        {
            int fila = jugador.Area.Y / 40;

            foreach (Carril carril in carriles)
            {
                if (carril.Tipo != TipoCarril.Carretera)
                    continue;

                if (fila != carril.Area.Y / 40)
                    continue;

                if (colisiones.HayColision(
                    jugador.Area, carril.Objetos))
                {
                    PerderVida();
                    return;
                }
            }
        }

        private void ComprobarAgua(GameTime gameTime)
        {
            int fila = jugador.Area.Y / 40;

            foreach (Carril carril in carriles)
            {
                if (carril.Tipo != TipoCarril.Agua)
                    continue;

                if (fila != carril.Area.Y / 40)
                    continue;

                bool apoyado = false;

                foreach (ObjetoMovil objeto in carril.Objetos)
                {
                    if (jugador.Area.Intersects(objeto.Area))
                    {
                        apoyado = true;

                        float segundos = (float)
                            gameTime.ElapsedGameTime.TotalSeconds;

                        int movimiento = (int)(
                            objeto.Velocidad *
                            objeto.Direccion *
                            segundos
                        );

                        jugador.Area = new Rectangle(
                            jugador.Area.X + movimiento,
                            jugador.Area.Y,
                            jugador.Area.Width,
                            jugador.Area.Height
                        );

                        break;
                    }
                }

                if (!apoyado)
                {
                    PerderVida();
                    return;
                }
            }
        }

        private void ComprobarProgreso()
        {
            if (jugador.Area.Y <= 160)
            {
                dificultad.Aumentar();

                jugador.CarrilesPasados += 5;

                jugador.ReiniciarPosicion();

                CrearEscenario();
            }
        }

        private void PerderVida()
        {
            jugador.Muertes++;

            jugador.ReiniciarPosicion();

            // La partida continúa.
            // No se pierde la sección ni la dificultad.
        }

        private void GuardarResultado()
        {
            if (resultadoGuardado)
                return;

            resultadoGuardado = true;

            perfil.Saltos += jugador.Saltos;
            perfil.CarrilesPasados += jugador.CarrilesPasados;
            perfil.Muertes += jugador.Muertes;

            perfil.TiempoJugado += tiempoJugado;

            perfil.ActualizarPuntaje(puntaje);

            List<PerfilUsuario> usuarios = archivos.Cargar();

            ordenamiento.OrdenarPorInsercion(usuarios);

            int posicion = busqueda.BusquedaBinaria(
                usuarios,
                perfil.Nombre
            );

            if (posicion >= 0)
            {
                PerfilUsuario anterior = usuarios[posicion];

                anterior.HighScore = Math.Max(
                    anterior.HighScore,
                    perfil.HighScore
                );

                anterior.Saltos = perfil.Saltos;
                anterior.CarrilesPasados = perfil.CarrilesPasados;
                anterior.Muertes = perfil.Muertes;
                anterior.TiempoJugado = perfil.TiempoJugado;
            }
            else
            {
                usuarios.Add(perfil);
            }

            ordenamiento.OrdenarPorInsercion(usuarios);

            archivos.Guardar(usuarios);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            spriteBatch.Begin();

            mapa.Dibujar(
                spriteBatch,
                sprites.Pasto,
                sprites.Calle,
                sprites.Agua
            );

            foreach (Carril carril in carriles)
                carril.Dibujar(spriteBatch);

            jugador.Dibujar(spriteBatch);

            DibujarInterfaz();

            spriteBatch.End();

            base.Draw(gameTime);
        }

        private void DibujarInterfaz()
        {
            // Indicador de sección.
            spriteBatch.Draw(
                pixel,
                new Rectangle(
                    10,
                    10,
                    dificultad.Seccion * 10,
                    12
                ),
                Color.LimeGreen
            );

            // Indicador de puntaje.
            spriteBatch.Draw(
                pixel,
                new Rectangle(
                    10,
                    30,
                    Math.Min(puntaje, 700),
                    8
                ),
                Color.Gold
            );

            // Indicador de pausa.
            if (juegoPausado)
            {
                spriteBatch.Draw(
                    pixel,
                    new Rectangle(200, 250, 400, 150),
                    Color.DarkSlateGray
                );
            }
        }

        protected override void OnExiting(
            object sender,
            ExitingEventArgs args)
        {
            GuardarResultado();

            base.OnExiting(sender, args);
        }
    }
}

