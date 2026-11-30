namespace ROGGER
{
    public class NodoArbol
    {
        public PerfilUsuario Usuario { get; set; }
        public NodoArbol Izquierda { get; set; }
        public NodoArbol Derecha { get; set; }

        public NodoArbol(PerfilUsuario usuario)
        {
            Usuario = usuario;
            Izquierda = null;
            Derecha = null;
        }
    }
}
