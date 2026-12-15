using TMPro;
using UnityEngine;

// Escena final: muestra el resumen de la partida leído del GameManager y deja volver al menú. Autor: Juan Araujo.
public class EscenaFinal : MonoBehaviour
{
    [SerializeField] private TMP_Text textoPuntaje;
    [SerializeField] private TMP_Text textoMonedas;
    [SerializeField] private TMP_Text textoTiempo;

    private void Start()
    {
        GameManager gestor = GameManager.Instance;
        int segundos = Mathf.FloorToInt(gestor.TiempoJugado);

        textoPuntaje.text = "Puntaje: " + gestor.Puntaje;
        textoMonedas.text = "Monedas: " + gestor.CoinsCollected;
        textoTiempo.text = "Tiempo: " + (segundos / 60) + ":" + (segundos % 60).ToString("00");
    }

    public void VolverAlMenu()
    {
        TransicionEscena.Cargar("MenuPrincipal");
    }
}
