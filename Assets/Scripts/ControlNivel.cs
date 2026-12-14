using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Menús de cada escena (inicio, pausa, game over y victoria); el estado global lo lleva el GameManager. Autor: Nath y Juan
public class ControlNivel : MonoBehaviour
{
    public static ControlNivel Instance;
    public GameObject gameOverPanel;
    public GameObject menuInicio;
    public GameObject menuPausa;
    public TextMeshProUGUI ScoreText;
    public AudioSource audioSource;
    public AudioClip gameOverSound;
    public GameObject menuVictoria;
    public TextMeshProUGUI puntajeFinal;
    public AudioClip victoriaSound;

    public bool VictoriaMostrada => menuVictoria != null && menuVictoria.activeSelf;

    void Awake()
    {
        Instance = this;
        Time.timeScale = menuInicio != null ? 0f : 1f;
        if (menuPausa != null) menuPausa.SetActive(false);
        if (menuInicio != null)
        {
            menuInicio.SetActive(true);
            menuInicio.transform.SetAsLastSibling();
        }
        if (menuInicio == null)
        {
            GameManager.Instance.GuardarInicioNivel();
            if (GetComponent<GameHud>() == null) gameObject.AddComponent<GameHud>();
            gameObject.AddComponent<GuardadoNivel>();
        }

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (menuVictoria != null)
            menuVictoria.SetActive(false);
    }
    public void Victoria()
    {
        if (menuVictoria == null || menuVictoria.activeSelf)
            return;

        menuVictoria.SetActive(true);
        menuVictoria.transform.SetAsLastSibling();

        if (puntajeFinal != null)
            puntajeFinal.text = "Puntaje final: " + GameManager.Instance.Puntaje;

        if (audioSource != null && victoriaSound != null)
            audioSource.PlayOneShot(victoriaSound, 3f);

        Time.timeScale = 0f;
    }
    public void Jugar()
    {
    GameManager.Instance.NuevaPartida();
    Time.timeScale = 1f;
    SceneManager.LoadScene("Mundo Nath");
    }
    public void GameOver()
    {
        if (gameOverPanel == null)
        {
            Debug.LogError("Asigna Game Over Panel en el Inspector del ControlNivel.", this);
            return;
        }

        gameOverPanel.transform.SetAsLastSibling();
        gameOverPanel.SetActive(true);

        if (audioSource != null && gameOverSound != null)
            audioSource.PlayOneShot(gameOverSound, 3f);

        Time.timeScale = 0f; //Pausa el juego
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");
    }

    public void SiguienteMundo()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Mundo Juan");
    }

    public void RestartGame()
    {
        GameManager.Instance.VolverAlInicioNivel();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
    public void Pausar()
{
    if (menuPausa == null) return;
    GetComponent<GuardadoNivel>()?.Guardar();
    menuPausa.SetActive(true);
    menuPausa.transform.SetAsLastSibling();
    Time.timeScale = 0f;
}

public void Continuar()
{
    if (menuPausa != null) menuPausa.SetActive(false);
    Time.timeScale = 1f;
}
    void Update()
{
    if (Input.GetKeyDown(KeyCode.Escape))
    {
        if (menuVictoria != null && menuVictoria.activeSelf)
            return;
        if ((menuInicio != null && menuInicio.activeSelf) || (gameOverPanel != null && gameOverPanel.activeSelf))
            return;

        if (menuPausa != null && menuPausa.activeSelf)
            Continuar();
        else
            Pausar();
    }

}
}
