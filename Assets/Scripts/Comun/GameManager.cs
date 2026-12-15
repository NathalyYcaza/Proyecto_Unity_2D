using System;
using UnityEngine;

// Estado global de la partida (puntaje, monedas y tiempo) que sobrevive a los cambios de escena. Autor: Juan Araujo.
public class GameManager : MonoBehaviour
{
    private static GameManager instancia;

    private int puntaje;
    private int monedas;
    private float tiempoJugado;

    // Valores al entrar al nivel, para que reiniciarlo no deje sumar las mismas monedas dos veces.
    private int puntajeAlEntrar;
    private int monedasAlEntrar;

    public event Action OnPuntajeCambiado;

    // Se crea solo la primera vez que alguien lo necesita y ya no se destruye al cambiar de escena.
    public static GameManager Instance
    {
        get
        {
            if (instancia == null)
            {
                instancia = new GameObject("GameManager").AddComponent<GameManager>();
                DontDestroyOnLoad(instancia.gameObject);
            }
            return instancia;
        }
    }

    public int Puntaje => puntaje;
    public int CoinsCollected => monedas;
    public float TiempoJugado => tiempoJugado;

    private void Update()
    {
        // En pausa, victoria o game over el tiempo está detenido, así que no se cuenta.
        tiempoJugado += Time.deltaTime;
    }

    public void AddScore(int puntos)
    {
        puntaje += Mathf.Max(0, puntos);
        monedas++;
        OnPuntajeCambiado?.Invoke();
    }

    public void NuevaPartida()
    {
        puntaje = 0;
        monedas = 0;
        tiempoJugado = 0f;
        GuardarInicioNivel();
        OnPuntajeCambiado?.Invoke();
    }

    public void GuardarInicioNivel()
    {
        puntajeAlEntrar = puntaje;
        monedasAlEntrar = monedas;
    }

    public void VolverAlInicioNivel()
    {
        puntaje = puntajeAlEntrar;
        monedas = monedasAlEntrar;
        OnPuntajeCambiado?.Invoke();
    }

    public void RestaurarPuntaje(int puntos, int monedasGuardadas)
    {
        puntaje = Mathf.Max(0, puntos);
        monedas = Mathf.Max(0, monedasGuardadas);
        GuardarInicioNivel();
        OnPuntajeCambiado?.Invoke();
    }
}
