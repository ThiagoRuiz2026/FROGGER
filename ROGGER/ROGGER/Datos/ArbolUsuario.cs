using System;
using System.Collections.Generic;

namespace ROGGER.Datos;

public class ArbolUsuario
{
    private NodoArbol raiz;

    public void Insertar(PerfilUsuario usuario)
    {
        raiz = InsertarRecursivo(raiz, usuario);
    }

    private NodoArbol InsertarRecursivo(
        NodoArbol actual,
        PerfilUsuario usuario)
    {
        if (actual == null)
            return new NodoArbol(usuario);

        int comparacion = string.Compare(
            usuario.Nombre,
            actual.Usuario.Nombre,
            StringComparison.OrdinalIgnoreCase);

        if (comparacion < 0)
            actual.Izquierda = InsertarRecursivo(
                actual.Izquierda, usuario);

        else if (comparacion > 0)
            actual.Derecha = InsertarRecursivo(
                actual.Derecha, usuario);

        else
            actual.Usuario = usuario;

        return actual;
    }

    public PerfilUsuario Buscar(string nombre)
    {
        return BuscarRecursivo(raiz, nombre);
    }

    private PerfilUsuario BuscarRecursivo(
        NodoArbol actual,
        string nombre)
    {
        if (actual == null)
            return null;

        int comparacion = string.Compare(
            nombre,
            actual.Usuario.Nombre,
            StringComparison.OrdinalIgnoreCase);

        if (comparacion == 0)
            return actual.Usuario;

        if (comparacion < 0)
            return BuscarRecursivo(actual.Izquierda, nombre);

        return BuscarRecursivo(actual.Derecha, nombre);
    }

    public List<PerfilUsuario> ObtenerOrdenados()
    {
        List<PerfilUsuario> resultado = new();

        RecorrerEnOrden(raiz, resultado);

        return resultado;
    }

    private void RecorrerEnOrden(
        NodoArbol actual,
        List<PerfilUsuario> resultado)
    {
        if (actual == null)
            return;

        RecorrerEnOrden(actual.Izquierda, resultado);

        resultado.Add(actual.Usuario);

        RecorrerEnOrden(actual.Derecha, resultado);
    }
}

