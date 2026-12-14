using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Controla los botones del menú y el guardado local. Autoría del equipo con apoyo de Codex.
public class MenuPrincipal : MonoBehaviour
{
    [SerializeField] private Button continuar;
    [SerializeField] private GameObject creditos;
    [SerializeField] private TMP_Text etiquetaCreditos;
    [SerializeField] private GameObject[] ocultarEnCreditos;
    [SerializeField] private GameObject[] botonesInicio;
    [SerializeField] private GameObject[] botonesMundos;
    [SerializeField] private Button mundoDos;
    [SerializeField] private string escenaMundoDos = "Mundo Juan";
    private PartidaGuardada partida;

    private void Start()
    {
        mundoDos.interactable = Application.CanStreamedLevelBeLoaded(escenaMundoDos);
        partida = GuardadoNivel.Leer();
        continuar.interactable = partida != null;
    }

    public void CargarPartida()
    {
        if (partida == null) return;
        GuardadoNivel.Reanudar(partida);
    }

    public void MostrarCreditos()
    {
        bool mostrar = !creditos.activeSelf;
        foreach (var elemento in ocultarEnCreditos) elemento.SetActive(!mostrar);
        creditos.SetActive(mostrar);
        etiquetaCreditos.text = mostrar ? "Volver" : "Créditos";
    }

    public void MostrarMundos()
    {
        bool abrir = !botonesMundos[0].activeSelf;
        foreach (var boton in botonesInicio) boton.SetActive(!abrir);
        foreach (var boton in botonesMundos) boton.SetActive(abrir);
    }

    public void JugarMundoDos()
    {
        if (!mundoDos.interactable) return;
        GameManager.Instance.NuevaPartida();
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaMundoDos);
    }

    public void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
