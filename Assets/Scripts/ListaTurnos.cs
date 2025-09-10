using UnityEngine;

public class ListaTurnos : ListaDoble<ValorTurno>
{
    //apuntara al turno actual
    private Nodo<ValorTurno> peak;

    public override void Agregar(ValorTurno dato)
    {
        //si no esta en el ultimo, fue
        if (peak != null && peak != null)
        {
            peak.Siguiente = null;
            ultimo = peak;
        }

        Nodo<ValorTurno> nuevo = new Nodo<ValorTurno>(dato);

        if (primero == null)
        {
            primero = ultimo = peak = nuevo;
        }
        else
        {
            ultimo.Siguiente = nuevo;
            nuevo.Anterior = ultimo;
            ultimo = nuevo;
            peak = nuevo; //apunto al nodo
        }
    }

    public void MoverAnterior()
    {
        if (peak?.Anterior != null)
        {
            peak = peak.Anterior;
            peak.Dato.MostrarInfo();
        }
        else
        {
            Debug.Log("No hay turno anterior");
        }
    }

    public void MoverSiguiente()
    {
        if (peak?.Siguiente != null)
        {
            peak = peak.Siguiente;
            peak.Dato.MostrarInfo();
        }
        else
        {
            Debug.Log("No hay turno siguiente.");
        }
    }

    public void MostrarTurnoActual()
    {
        if (peak != null)
        {
            peak.Dato.MostrarInfo();
        }
        else
        {
            Debug.Log("No hay turnos registrados.");
        }
    }
}
