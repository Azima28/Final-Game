using UnityEngine;

/// <summary>
/// Koin sederhana yang hilang saat disentuh player.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Coin : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Collider2D col;
    private bool hasCollected = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasCollected) return;

        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    void Collect()
    {
        hasCollected = true;
        
        // Sembunyikan koin agar tidak bisa diambil lagi
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        col.enabled = false;
        
        // Set mati agar benar-benar tidak terlihat dan tidak berinteraksi
        gameObject.SetActive(false);
        
        Debug.Log("Koin diambil!");
    }

    /// <summary>
    /// Dipanggil oleh PlayerDeath saat respawn agar koin muncul kembali.
    /// </summary>
    public void ResetCoin()
    {
        hasCollected = false;
        gameObject.SetActive(true);
        
        if (spriteRenderer != null) spriteRenderer.enabled = true;
        if (col != null) col.enabled = true;
    }
}
