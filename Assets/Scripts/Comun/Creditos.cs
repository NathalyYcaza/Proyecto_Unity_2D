using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Desplaza los créditos y anima al personaje mientras el menú está en pausa. Autor: Codex.
public class Creditos : MonoBehaviour
{
    [SerializeField] private Sprite[] pasos;
    [SerializeField] private AudioClip musica;
    [SerializeField, Min(1)] private float velocidad = 34f;

    private RectTransform ventana;
    private TextMeshProUGUI texto;
    private Image personaje;
    private AudioSource sonido;
    private float tiempo;

    private void Awake()
    {
        var titulo = GetComponent<TextMeshProUGUI>();
        string contenido = titulo.text;
        titulo.text = "<color=#41243B>Créditos</color>";

        var moneda = Resources.Load<UnityEngine.Tilemaps.Tile>("Hud/Coin");
        if (moneda != null)
        {
            for (int lado = -1; lado <= 1; lado += 2)
            {
                var icono = new GameObject("Moneda", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                icono.rectTransform.SetParent(transform, false);
                icono.rectTransform.sizeDelta = new Vector2(26f, 26f);
                icono.rectTransform.anchoredPosition = new Vector2(lado * 103f, 0f);
                icono.sprite = moneda.sprite;
                icono.raycastTarget = false;
            }
        }

        var panel = new GameObject("Ventana de creditos", typeof(RectTransform), typeof(RectMask2D));
        ventana = panel.GetComponent<RectTransform>();
        ventana.SetParent(transform, false);
        ventana.anchorMin = ventana.anchorMax = new Vector2(0.5f, 0f);
        ventana.pivot = new Vector2(0.5f, 1f);
        ventana.sizeDelta = new Vector2(530f, 192f);
        ventana.anchoredPosition = new Vector2(0f, -6f);

        texto = new GameObject("Equipo", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        texto.rectTransform.SetParent(ventana, false);
        texto.rectTransform.anchorMin = texto.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        texto.rectTransform.pivot = new Vector2(0.5f, 1f);
        texto.rectTransform.sizeDelta = new Vector2(530f, 0f);
        texto.font = titulo.font;
        texto.fontSize = 18f;
        texto.color = new Color32(65, 36, 59, 255);
        texto.alignment = TextAlignmentOptions.Top;
        texto.raycastTarget = false;
        texto.text = contenido;
        texto.rectTransform.sizeDelta = new Vector2(530f, texto.preferredHeight);

        personaje = new GameObject("Corredor", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        personaje.rectTransform.SetParent(transform, false);
        personaje.rectTransform.sizeDelta = new Vector2(46f, 46f);
        personaje.preserveAspect = true;
        personaje.raycastTarget = false;

        sonido = gameObject.AddComponent<AudioSource>();
        sonido.playOnAwake = false;
        sonido.clip = musica;
        sonido.volume = 0.2f;
        sonido.loop = true;
    }

    private void OnEnable()
    {
        tiempo = 0f;
        texto.rectTransform.anchoredPosition = Vector2.zero;
        if (musica != null) sonido.Play();
        AnimarPersonaje();
    }

    private void Update()
    {
        tiempo += Time.unscaledDeltaTime;
        float recorrido = Mathf.Max(0f, texto.rectTransform.rect.height - ventana.rect.height + 8f);
        float avance = Mathf.Clamp((tiempo - 2f) * velocidad, 0f, recorrido);
        texto.rectTransform.anchoredPosition = Vector2.up * avance;
        AnimarPersonaje();
    }

    private void AnimarPersonaje()
    {
        if (pasos == null || pasos.Length == 0) return;
        personaje.sprite = pasos[(int)(tiempo * 8) % pasos.Length];
        float x = Mathf.PingPong(tiempo * 80f, 340f) - 170f;
        personaje.rectTransform.anchoredPosition = new Vector2(x, -244f);
        personaje.rectTransform.localScale = new Vector3(Mathf.Repeat(tiempo * 80f, 680f) < 340f ? 1 : -1, 1, 1);
    }
}
