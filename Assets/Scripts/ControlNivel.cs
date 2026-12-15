using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Gestiona los menús, la pausa y los cambios de nivel. Autores: Nathaly Ycaza y Juan Araujo.
public class ControlNivel : MonoBehaviour
{
    public static ControlNivel Instance { get; private set; }
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject menuInicio;
    [SerializeField] private GameObject menuPausa;
    [SerializeField] private TextMeshProUGUI ScoreText;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private GameObject menuVictoria;
    [SerializeField] private TextMeshProUGUI puntajeFinal;
    [SerializeField] private AudioClip victoriaSound;

    public bool VictoriaMostrada => menuVictoria != null && menuVictoria.activeSelf;

    public bool HudVisible =>
        !(menuInicio != null && menuInicio.activeSelf) &&
        !(gameOverPanel != null && gameOverPanel.activeSelf) &&
        !VictoriaMostrada &&
        !(menuPausa != null && menuPausa.activeSelf);

    private void OcultarHudAnterior()
    {
        if (ScoreText == null) return;
        ScoreText.gameObject.SetActive(false);
        Transform anterior = ScoreText.transform.parent.Find("HUD");
        if (anterior != null) anterior.gameObject.SetActive(false);
    }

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
            OcultarHudAnterior();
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
        TransicionEscena.Cargar("Mundo Nath", GameManager.Instance.NuevaPartida);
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
        TransicionEscena.Cargar("MenuPrincipal");
    }

    public void SiguienteMundo()
    {
        TransicionEscena.Cargar("Mundo Juan");
    }

    public void RestartGame()
    {
        TransicionEscena.Cargar(SceneManager.GetActiveScene().name, GameManager.Instance.VolverAlInicioNivel);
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
    if (!TransicionEscena.EnCurso && Input.GetKeyDown(KeyCode.Escape))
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
