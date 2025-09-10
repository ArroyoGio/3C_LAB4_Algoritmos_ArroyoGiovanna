using UnityEngine;

public interface IMostrable
{
    void MostrarInfo();
}
public class Entidad : IMostrable
{
    public string Nombre { get; private set; }
    // una tuplita para las posiciones xd
    public (int x, int y) Posicion { get; private set; }

    public Entidad(string nombre, int x, int y)
    {
        Nombre = nombre;
        Posicion = (x, y);
    }

    public void Mover(int dx, int dy)
    {
        Posicion = (Posicion.x + dx, Posicion.y + dy);
    }

    public void MostrarInfo()
    {
        Debug.Log($"Entidad: {Nombre} en la posicion {Posicion.x},{Posicion.y}");
    }
}
