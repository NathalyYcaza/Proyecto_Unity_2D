using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Oscurece la pantalla antes de cambiar de escena y revela el destino. Autor: Codex.
public static class TransicionEscena
{
    private const float Duracion = 0.3f;
    private static Image cortina;
    public static bool EnCurso => cortina != null;

    public static void Cargar(string escena, Action preparar = null)
    {
        if (EnCurso) return;
        if (!Application.CanStreamedLevelBeLoaded(escena))
        {
            Debug.LogError("Escena no disponible: " + escena);
            return;
        }

        GameManager.Instance.StartCoroutine(Cambiar(escena, preparar));
    }

    private static IEnumerator Cambiar(string escena, Action preparar)
    {
        var fondo = new GameObject("Transicion", typeof(Canvas), typeof(GraphicRaycaster));
        UnityEngine.Object.DontDestroyOnLoad(fondo);
        Canvas canvas = fondo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;

        cortina = new GameObject("Fundido", typeof(Image)).GetComponent<Image>();
        RectTransform rect = cortina.rectTransform;
        rect.SetParent(fondo.transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        cortina.color = Color.clear;

        Time.timeScale = 0f;
        yield return Fundir(0f, 1f);
        preparar?.Invoke();
        Time.timeScale = 1f;
        SceneManager.LoadScene(escena);
        yield return null;
        yield return Fundir(1f, 0f);
        UnityEngine.Object.Destroy(fondo);
        cortina = null;
    }

    private static IEnumerator Fundir(float inicio, float fin)
    {
        // El fundido debe avanzar incluso con el juego en pausa.
        float tiempo = 0f;
        while (tiempo < Duracion)
        {
            yield return null;
            tiempo += Time.unscaledDeltaTime;
            cortina.color = new Color(0f, 0f, 0f, Mathf.SmoothStep(inicio, fin, tiempo / Duracion));
        }
    }
}
