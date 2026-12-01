using System.Collections.Generic;
using ROGGER.Entidades;
namespace ROGGER.Mundo;
public class Carril
{
    public int Fila { get; set; }
    public TipoCarril Tipo { get; set; }
    public List<ObjetoMovil> Objetos { get; } = new();
    public Carril(int fila, TipoCarril tipo)
    {
        Fila = fila;
        Tipo = tipo;
    }
}