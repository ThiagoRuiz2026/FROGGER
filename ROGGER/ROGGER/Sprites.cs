using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using ROGGER.Entidades;

namespace ROGGER;

public class Sprites
{
    public Texture2D Sapo1, Sapo2, Sapo3, Sapo4;
    public Texture2D Agua1, Agua2, Pasto, Ladrillo, Calle, Linea1, Linea2;
    public Texture2D AutoAmarillo, AutoAzul, AutoRojo, Camion, Colectivo;
    public Texture2D TroncoCorto, TroncoMediano, TroncoLargo;
    public Texture2D Tortuga, Tortuga2, Tortuga3, Cocodrilo;
    public Texture2D Nenufar, Nenufar2;
    public Texture2D RocaGrande, RocaPequena, Arbusto;
    public Texture2D FlorAmarilla, FlorBlanca, FlorRoja;

    public Texture2D BotonJugar, BotonLogro, BotonSalir;
    public Texture2D PantallaInicio;

    public Sprites(ContentManager content)
    {
        Sapo1 = content.Load<Texture2D>("Sapo1");
        Sapo2 = content.Load<Texture2D>("Sapo2");
        Sapo3 = content.Load<Texture2D>("Sapo3");
        Sapo4 = content.Load<Texture2D>("Sapo4");

        Agua1 = content.Load<Texture2D>("Agua1");
        Agua2 = content.Load<Texture2D>("Agua2");
        Pasto = content.Load<Texture2D>("Pasto");
        Ladrillo = content.Load<Texture2D>("Ladrillo");
        Calle = content.Load<Texture2D>("Calle");
        Linea1 = content.Load<Texture2D>("Linea1");
        Linea2 = content.Load<Texture2D>("Linea2");

        AutoAmarillo = content.Load<Texture2D>("Auto_amarillo");
        AutoAzul = content.Load<Texture2D>("Auto_azul");
        AutoRojo = content.Load<Texture2D>("Auto_rojo");
        Camion = content.Load<Texture2D>("Camion");
        Colectivo = content.Load<Texture2D>("Colectivo");

        TroncoCorto = content.Load<Texture2D>("Tronco_corto");
        TroncoMediano = content.Load<Texture2D>("Tronco_Mediano");
        TroncoLargo = content.Load<Texture2D>("Tronco_largo");

        Tortuga = content.Load<Texture2D>("Tortuga");
        Tortuga2 = content.Load<Texture2D>("Tortuga2");
        Tortuga3 = content.Load<Texture2D>("Tortuga3");
        Cocodrilo = content.Load<Texture2D>("Cocodrilo");

        Nenufar = content.Load<Texture2D>("Nenufar");
        Nenufar2 = content.Load<Texture2D>("Nenufar2");

        RocaGrande = content.Load<Texture2D>("Roca_grande");
        RocaPequena = content.Load<Texture2D>("Roca_pequeña");
        Arbusto = content.Load<Texture2D>("arbusto");

        FlorAmarilla = content.Load<Texture2D>("flores_amarilla");
        FlorBlanca = content.Load<Texture2D>("flores_blancas");
        FlorRoja = content.Load<Texture2D>("flores_roja");

        BotonJugar = content.Load<Texture2D>("boton_jugar");
        BotonLogro = content.Load<Texture2D>("boton_logro");
        BotonSalir = content.Load<Texture2D>("boton_salir");
        PantallaInicio = content.Load<Texture2D>("pantalla_inicio");
    }

    public Texture2D ObtenerSapo(Direccion direccion)
    {
        return direccion switch
        {
            Direccion.Abajo => Sapo1,
            Direccion.derecha => Sapo2,
            Direccion.Izquierda => Sapo3,
            Direccion.Arriba => Sapo4,
            _ => Sapo1
        };
    }

    public Texture2D ObtenerObjeto(TipoObjeto tipo)
    {
        return tipo switch
        {
            TipoObjeto.AutoAmarillo => AutoAmarillo,
            TipoObjeto.AutoAzul => AutoAzul,
            TipoObjeto.AutoRojo => AutoRojo,
            TipoObjeto.Camion => Camion,
            TipoObjeto.Colectivo => Colectivo,
            TipoObjeto.TroncoCorto => TroncoCorto,
            TipoObjeto.TroncoMediano => TroncoMediano,
            TipoObjeto.TroncoLargo => TroncoLargo,
            TipoObjeto.Tortuga => Tortuga,
            TipoObjeto.Cocodrilo => Cocodrilo,
            _ => Nenufar
        };
    }
}