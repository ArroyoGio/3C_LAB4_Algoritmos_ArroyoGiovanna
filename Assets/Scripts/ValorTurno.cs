using System.Collections.Generic;
using UnityEngine;

public class ValorTurno : IMostrable
{
    public int NumeroTurno { get; private set; }
    public List<Entidad> Entidades { get; private set; }

    public ValorTurno(int numero, List<Entidad> entidades)
    {
        NumeroTurno = numero;
        //Aqqui clono entidades para no perder datos
        Entidades = new List<Entidad>();
        foreach (var e in entidades)
            Entidades.Add(new Entidad(e.Nombre, e.Posicion.x, e.Posicion.y));
    }

    public void MostrarInfo()
    {
        Debug.Log($"Turno {NumeroTurno}");
        foreach (var e in Entidades)
        {
            e.MostrarInfo();
        }
    }
}
