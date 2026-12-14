using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Salida del nivel de Juan: deja pasar al recoger suficientes monedas y muestra la victoria. Autor: Juan
public class MetaNivel : MonoBehaviour
{
    [SerializeField] private string siguienteEscena = "MenuPrincipal";
    [SerializeField] private int monedasNecesarias = 60;
    [SerializeField] private TMP_Text aviso;

    private int monedasIniciales;

    private void Start()
    {
        monedasIniciales = ContarMonedas();
    }

    private int ContarMonedas()
    {
        return FindObjectsByType<Collectible>(FindObjectsSortMode.None).Length;
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.GetComponentInParent<PlayerHealth>() == null)
            return;

        int recogidas = monedasIniciales - ContarMonedas();
        if (recogidas < monedasNecesarias)
        {
            if (aviso != null)
                aviso.text = "Necesitas " + monedasNecesarias + " monedas. Llevas " + recogidas;
            return;
        }

        if (GameManager.Instance != null && GameManager.Instance.menuVictoria != null)
            GameManager.Instance.Victoria();
        else
            SceneManager.LoadScene(siguienteEscena);
    }
}
