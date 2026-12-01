using Microsoft.Xna.Framework.Content;

namespace ROGGER.Mundo;

public class GestorRecursos
{
    public Sprites Sprites { get; private set; }

    public GestorRecursos(ContentManager contenido)
    {
        Sprites = new Sprites(contenido);
    }
}