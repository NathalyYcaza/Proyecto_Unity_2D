using System;
using System.IO;
using System.Linq;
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
    [SerializeField] private string escenaMundoDos = "Mundo2";
    private GameManager gestor;
    private PlayerHealth jugador;
    private Transform[] objetos;
    private string[] nombres;
    private PartidaGuardada partida;
    private string Ruta => Path.Combine(Application.persistentDataPath, "partida-plum.json");

    private void Start()
    {
        gestor = GetComponent<GameManager>();
        mundoDos.interactable = Application.CanStreamedLevelBeLoaded(escenaMundoDos);
        if (mundoDos.interactable)
            mundoDos.GetComponentInChildren<TMP_Text>(true).text = "Mundo 2";
        jugador = FindFirstObjectByType<PlayerHealth>();
        objetos = FindObjectsByType<Collectible>(FindObjectsSortMode.None).Select(m => m.transform)
            .Concat(FindObjectsByType<CorazonVida>(FindObjectsSortMode.None).Select(c => c.transform)).ToArray();
        nombres = objetos.Select(o => o.name).ToArray();
        continuar.interactable = false;
        try
        {
            if (!File.Exists(Ruta)) return;
            partida = JsonUtility.FromJson<PartidaGuardada>(File.ReadAllText(Ruta));
            continuar.interactable = partida != null && jugador != null &&
                partida.escena == gameObject.scene.name && partida.vidas > 0 &&
                partida.vidas <= jugador.MaxHealth && partida.puntos >= 0 &&
                partida.monedas >= 0 && partida.recogidos != null &&
                partida.recogidos.All(nombre => nombres.Contains(nombre)) &&
                partida.posicion.sqrMagnitude < 100000000f;
        }
        catch (Exception error) { Debug.LogWarning("No se pudo leer la partida. " + error.Message); }
    }

    public void Guardar()
    {
        if (jugador == null || gestor == null || gestor.menuInicio == null ||
            gestor.menuInicio.activeSelf || jugador.CurrentHealth <= 0 ||
            (gestor.menuVictoria != null && gestor.menuVictoria.activeSelf)) return;
        var datos = new PartidaGuardada
        {
            escena = gameObject.scene.name, posicion = jugador.transform.position,
            vidas = jugador.CurrentHealth, puntos = gestor.Puntaje, monedas = gestor.CoinsCollected,
            recogidos = nombres.Where((nombre, i) => objetos[i] == null).ToArray()
        };
        try { File.WriteAllText(Ruta, JsonUtility.ToJson(datos)); }
        catch (Exception error) { Debug.LogWarning("No se pudo guardar. " + error.Message); }
    }

    private void OnApplicationQuit() => Guardar();

    public void CargarPartida()
    {
        if (!continuar.interactable || partida == null) return;
        jugador.GetComponent<Rigidbody2D>().position = partida.posicion;
        jugador.RestaurarVida(partida.vidas);
        gestor.RestaurarPuntaje(partida.puntos, partida.monedas);
        foreach (var objeto in objetos)
            if (objeto != null && partida.recogidos.Contains(objeto.name)) Destroy(objeto.gameObject);
        gestor.Jugar();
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
