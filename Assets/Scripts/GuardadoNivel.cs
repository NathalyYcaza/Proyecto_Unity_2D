using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// Guarda el nivel en disco y recupera la partida al entrar desde el menú. Autor: Codex.
[DefaultExecutionOrder(100)]
public class GuardadoNivel : MonoBehaviour
{
    private static string Ruta => Path.Combine(Application.persistentDataPath, "partida-plum.json");
    private static PartidaGuardada pendiente;
    private GameManager gestor;
    private ControlNivel control;
    private PlayerHealth jugador;
    private Transform[] objetos;
    private string[] claves;

    public static PartidaGuardada Leer()
    {
        try
        {
            if (!File.Exists(Ruta)) return null;
            var datos = JsonUtility.FromJson<PartidaGuardada>(File.ReadAllText(Ruta));
            if (datos == null || (datos.escena != "Mundo Nath" && datos.escena != "Mundo Juan") ||
                !Application.CanStreamedLevelBeLoaded(datos.escena) ||
                datos.vidas <= 0 || datos.vidas > 3 || datos.puntos < 0 || datos.monedas < 0 ||
                datos.recogidos == null || datos.recogidos.Any(string.IsNullOrEmpty) ||
                !(datos.posicion.sqrMagnitude < 100000000f)) return null;
            return datos;
        }
        catch (Exception error)
        {
            Debug.LogWarning("No se pudo leer la partida. " + error.Message);
            return null;
        }
    }

    public static void Reanudar(PartidaGuardada datos)
    {
        pendiente = datos;
        Time.timeScale = 1f;
        SceneManager.LoadScene(datos.escena);
    }

    private void Start()
    {
        gestor = GameManager.Instance;
        control = GetComponent<ControlNivel>();
        jugador = FindFirstObjectByType<PlayerHealth>();
        objetos = FindObjectsByType<Collectible>(FindObjectsSortMode.None).Select(m => m.transform)
            .Concat(FindObjectsByType<CorazonVida>(FindObjectsSortMode.None).Select(c => c.transform)).ToArray();

        // Varias monedas de Juan tienen el mismo nombre. Conservamos su posición inicial.
        claves = objetos.Select(o => FormattableString.Invariant(
            $"{o.name}:{o.position.x:R}:{o.position.y:R}:{o.position.z:R}")).ToArray();

        var datos = pendiente;
        pendiente = null;
        if (datos == null || datos.escena != gameObject.scene.name || jugador == null) return;

        jugador.GetComponent<Rigidbody2D>().position = datos.posicion;
        jugador.RestaurarVida(datos.vidas);
        gestor.RestaurarPuntaje(datos.puntos, datos.monedas);
        for (int i = 0; i < objetos.Length; i++)
        {
            if (datos.recogidos.Contains(claves[i]) ||
                (datos.recogidos.Contains(objetos[i].name) && objetos.Count(o => o.name == objetos[i].name) == 1))
                Destroy(objetos[i].gameObject);
        }
    }

    public void Guardar()
    {
        if (jugador == null || jugador.CurrentHealth <= 0 || control.VictoriaMostrada) return;
        var datos = new PartidaGuardada
        {
            escena = gameObject.scene.name,
            posicion = jugador.transform.position,
            vidas = jugador.CurrentHealth,
            puntos = gestor.Puntaje,
            monedas = gestor.CoinsCollected,
            recogidos = claves.Where((clave, i) => objetos[i] == null).ToArray()
        };
        try { File.WriteAllText(Ruta, JsonUtility.ToJson(datos)); }
        catch (Exception error) { Debug.LogWarning("No se pudo guardar. " + error.Message); }
    }

    private void OnApplicationQuit() => Guardar();
}
