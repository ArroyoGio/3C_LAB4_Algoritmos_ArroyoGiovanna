using UnityEngine;

public class ListaDoble<T>
{
    protected Nodo<T> primero;
    protected Nodo<T> ultimo;

    public virtual void Agregar(T dato)
    {
        Nodo<T> nuevo = new Nodo<T>(dato);

        //Lista vacia
        if (primero == null)
        {
            primero = ultimo;
            ultimo = nuevo;
        }
        else
        {
            ultimo.Siguiente = nuevo;
            nuevo.Anterior = ultimo;
            ultimo = nuevo;
        }
    }
}
