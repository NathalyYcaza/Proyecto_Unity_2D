using UnityEngine;
using UnityEngine.Tilemaps;

// Actualiza los corazones del mapa cuando cambia la vida del jugador. Autora: Nathaly Ycaza.
public class HealthDisplay : MonoBehaviour
{
    public void HideLegacyDisplay()
    {
        enabled = false;
        if (heartTilemap != null && heartCells != null)
            foreach (Vector3Int cell in heartCells) heartTilemap.SetTile(cell, null);
    }
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Tilemap heartTilemap;
    [SerializeField] private TileBase fullHeart;
    [SerializeField] private TileBase emptyHeart;
    [SerializeField] private Vector3Int[] heartCells;

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.HealthChanged += RefreshHearts;
    }

    private void Start()
    {
        RefreshHearts();
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.HealthChanged -= RefreshHearts;
    }

    private void RefreshHearts()
    {
        if (playerHealth == null || heartTilemap == null || heartCells == null)
            return;

        for (int i = 0; i < heartCells.Length; i++)
            heartTilemap.SetTile(heartCells[i], i < playerHealth.CurrentHealth ? fullHeart : emptyHeart);
    }
}
