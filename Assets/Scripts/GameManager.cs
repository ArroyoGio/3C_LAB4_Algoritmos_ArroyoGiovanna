using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private ListaTurnos historial = new ListaTurnos();
    private List<Entidad> entidades = new List<Entidad>();
    private int contadorTurnos = 0;

    private void Start()
    {
        //entidades iniciales
        entidades.Add(new Entidad("Jugador", 0, 0));
        entidades.Add(new Entidad("Enemigo", 2, 2));

        //guarda primer turno
        NuevoTurno();
    }

    public void NuevoTurno()
    {
        contadorTurnos++;
        ValorTurno turno = new ValorTurno(contadorTurnos, entidades);
        historial.Agregar(turno);
        Debug.Log("Se creo el turno " + contadorTurnos);
        historial.MostrarTurnoActual();
    }

    public void TurnoAnterior()
    {
        historial.MoverAnterior();
    }

    public void TurnoSiguiente()
    {
        historial.MoverSiguiente();
    }

    public void MoverJugador()
    {
        entidades[0].Mover(1, 0);
        Debug.Log("Jugador se movió");
        NuevoTurno();
    }

    public void MoverEnemigo()
    {
        entidades[1].Mover(-1, 0);
        Debug.Log("Enemigo se movió");
        NuevoTurno();
    }

}
