using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Interfaz fija a la pantalla, independiente del movimiento de la camara.
public class GameHud : MonoBehaviour
{
    private ControlNivel manager;
    private GameManager gestor;
    private PlayerHealth health;
    private GameObject canvasObject;
    private TextMeshProUGUI lives;
    private TextMeshProUGUI coins;

    // El HUD se entera de los cambios de monedas por el evento del GameManager.
    private void OnEnable()
    {
        gestor = GameManager.Instance;
        gestor.OnPuntajeCambiado += ActualizarMonedas;
    }

    private void OnDisable()
    {
        if (gestor != null)
            gestor.OnPuntajeCambiado -= ActualizarMonedas;
    }

    private void ActualizarMonedas()
    {
        if (coins != null) coins.text = "×" + gestor.CoinsCollected.ToString("D2");
    }

    private void Start()
    {
        manager = GetComponent<ControlNivel>();
        health = GameObject.Find("Player").GetComponent<PlayerHealth>();
        canvasObject = new GameObject("HUD Vida y Monedas", typeof(Canvas), typeof(CanvasScaler));
        canvasObject.transform.SetParent(transform, false);
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(960, 540);
        scaler.matchWidthOrHeight = 0.5f;
        lives = Card("Vida", 16, true);
        coins = Card("Monedas", 82, false);
        if (manager.ScoreText != null)
        {
            manager.ScoreText.gameObject.SetActive(false);
            Transform oldHud = manager.ScoreText.transform.parent.Find("HUD");
            if (oldHud != null) oldHud.gameObject.SetActive(false);
        }
        foreach (HealthDisplay display in FindObjectsByType<HealthDisplay>(FindObjectsSortMode.None))
            display.HideLegacyDisplay();
        ActualizarMonedas();
    }

    private TextMeshProUGUI Card(string name, float y, bool heart)
    {
        GameObject card = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(HudShape));
        card.transform.SetParent(canvasObject.transform, false);
        RectTransform rect = card.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(16, -y);
        rect.sizeDelta = new Vector2(165, 56);
        HudShape background = card.GetComponent<HudShape>();
        background.color = new Color32(76, 76, 69, 140);
        background.raycastTarget = false;
        GameObject icon = new GameObject("Icono", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        icon.transform.SetParent(card.transform, false);
        RectTransform iconRect = icon.GetComponent<RectTransform>();
        iconRect.anchorMin = iconRect.anchorMax = new Vector2(0, .5f);
        iconRect.anchoredPosition = new Vector2(36, 0);
        iconRect.sizeDelta = new Vector2(46, 44);
        Image shape = icon.GetComponent<Image>();
        var tile = Resources.Load<UnityEngine.Tilemaps.Tile>(heart ? "Hud/Heart" : "Hud/Coin");
        if (tile != null) shape.sprite = tile.sprite;
        shape.preserveAspect = true;
        shape.raycastTarget = false;
        GameObject label = new GameObject("Cantidad", typeof(RectTransform), typeof(TextMeshProUGUI));
        label.transform.SetParent(card.transform, false);
        RectTransform labelRect = label.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(74, 0);
        labelRect.offsetMax = new Vector2(-6, 0);
        TextMeshProUGUI text = label.GetComponent<TextMeshProUGUI>();
        text.font = TMP_Settings.defaultFontAsset;
        text.fontSize = 27;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.fontMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, 0f);
        text.raycastTarget = false;
        return text;
    }

    private void LateUpdate()
    {
        if (canvasObject == null || manager == null) return;
        bool visible = !(manager.menuInicio != null && manager.menuInicio.activeSelf)
            && !(manager.gameOverPanel != null && manager.gameOverPanel.activeSelf)
            && !(manager.menuVictoria != null && manager.menuVictoria.activeSelf)
            && !(manager.menuPausa != null && manager.menuPausa.activeSelf);
        canvasObject.SetActive(visible);
        if (health != null) lives.text = "×" + health.CurrentHealth.ToString("D2");
    }
}

// Formas vectoriales: no dependen de que la fuente tenga simbolos de corazon o moneda.
public class HudShape : MaskableGraphic
{
    public int kind;
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Rect r = rectTransform.rect;
        if (kind == 0)
        {
            Vector2 center = r.center;
            mesh.AddVert(center, color, Vector2.zero);
            int count = 0;
            for (int corner = 0; corner < 4; corner++)
            {
                float start = corner * 90f;
                Vector2 c = new Vector2(corner == 0 || corner == 3 ? r.xMax - 16 : r.xMin + 16,
                    corner < 2 ? r.yMax - 16 : r.yMin + 16);
                for (int step = 0; step <= 8; step++)
                {
                    float a = (start + step * 90f / 8) * Mathf.Deg2Rad;
                    mesh.AddVert(c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 16, color, Vector2.zero);
                    count++;
                }
            }
            for (int i = 1; i <= count; i++) mesh.AddTriangle(0, i, i == count ? 1 : i + 1);
        }
        else if (kind == 1)
        {
            Vector2 previous = Heart(0, r);
            for (int i = 1; i <= 48; i++)
            {
                Vector2 next = Heart(i * Mathf.PI * 2 / 48, r);
                Line(mesh, previous, next, 1.8f);
                previous = next;
            }
        }
        else
        {
            Circle(mesh, r.center + new Vector2(-3, 3), 7, 0, 360);
            Circle(mesh, r.center + new Vector2(3, -3), 7, 210, 490);
            Line(mesh, r.center + new Vector2(-3, 0), r.center + new Vector2(-3, 6), 1.8f);
        }
    }
    private Vector2 Heart(float t, Rect r)
    {
        float x = 16 * Mathf.Pow(Mathf.Sin(t), 3);
        float y = 13 * Mathf.Cos(t) - 5 * Mathf.Cos(2*t) - 2 * Mathf.Cos(3*t) - Mathf.Cos(4*t);
        return r.center + new Vector2(x * r.width / 36, (y + 2) * r.height / 34);
    }
    private void Circle(VertexHelper mesh, Vector2 center, float radius, float start, float end)
    {
        Vector2 previous = center + new Vector2(Mathf.Cos(start*Mathf.Deg2Rad), Mathf.Sin(start*Mathf.Deg2Rad))*radius;
        for (int i = 1; i <= 32; i++)
        {
            float a = Mathf.Lerp(start, end, i/32f)*Mathf.Deg2Rad;
            Vector2 next = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a))*radius;
            Line(mesh, previous, next, 1.8f);
            previous = next;
        }
    }
    private void Line(VertexHelper mesh, Vector2 a, Vector2 b, float width)
    {
        Vector2 d = (b-a).normalized;
        Vector2 n = new Vector2(-d.y, d.x)*width*.5f;
        int index = mesh.currentVertCount;
        mesh.AddVert(a-n, color, Vector2.zero); mesh.AddVert(a+n, color, Vector2.zero);
        mesh.AddVert(b+n, color, Vector2.zero); mesh.AddVert(b-n, color, Vector2.zero);
        mesh.AddTriangle(index,index+1,index+2); mesh.AddTriangle(index,index+2,index+3);
    }
}
