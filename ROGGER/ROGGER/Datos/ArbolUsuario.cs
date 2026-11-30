using System;
using System.Collections.Generic;

namespace ROGGER
{
    public class ArbolUsuario
    {
        public NodoArbol Raiz { get; private set; }

        public void Insertar(PerfilUsuario usuario)
        {
            Raiz = InsertarRecursivo(Raiz, usuario);
        }

        private NodoArbol InsertarRecursivo(
            NodoArbol actual, PerfilUsuario usuario)
        {
            if (actual == null)
                return new NodoArbol(usuario);

            int resultado = string.Compare(
                usuario.Nombre,
                actual.Usuario.Nombre,
                StringComparison.OrdinalIgnoreCase
            );

            if (resultado < 0)
                actual.Izquierda =
                    InsertarRecursivo(actual.Izquierda, usuario);

            else if (resultado > 0)
                actual.Derecha =
                    InsertarRecursivo(actual.Derecha, usuario);

            return actual;
        }

        public PerfilUsuario Buscar(string nombre)
        {
            return BuscarRecursivo(Raiz, nombre);
        }

        private PerfilUsuario BuscarRecursivo(
            NodoArbol actual, string nombre)
        {
            if (actual == null)
                return null;

            int resultado = string.Compare(
                nombre,
                actual.Usuario.Nombre,
                StringComparison.OrdinalIgnoreCase
            );

            if (resultado == 0)
                return actual.Usuario;

            if (resultado < 0)
                return BuscarRecursivo(actual.Izquierda, nombre);

            return BuscarRecursivo(actual.Derecha, nombre);
        }

        public List<PerfilUsuario> ObtenerOrdenados()
        {
            List<PerfilUsuario> lista =
                new List<PerfilUsuario>();

            Recorrer(Raiz, lista);

            return lista;
        }

        private void Recorrer(
            NodoArbol actual, List<PerfilUsuario> lista)
        {
            if (actual == null)
                return;

            Recorrer(actual.Izquierda, lista);
            lista.Add(actual.Usuario);
            Recorrer(actual.Derecha, lista);
        }
    }
}