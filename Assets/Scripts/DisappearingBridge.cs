using UnityEngine;
using System.Collections;

/// <summary>
/// Jembatan yang bisa menghilang saat dipicu oleh TrapTrigger.
/// Memiliki opsi untuk muncul kembali setelah beberapa detik.
/// </summary>
public class DisappearingBridge : MonoBehaviour
{
    [Header("Behavior")]
    [Tooltip("Apakah jembatan akan muncul kembali sendiri?")]
    public bool bridgeWillBack = true;

    [Tooltip("Waktu (detik) jembatan akan muncul kembali setelah menghilang")]
    public float reappearDelay = 3f;

    [Tooltip("Sembunyikan jembatan di awal game?")]
    public bool startHidden = false;

    private Renderer[] renderers;
    private Collider2D[] colliders;
    private bool isHidden = false;
    private bool isInitialized = false;

    void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (isInitialized) return;

        renderers = GetComponentsInChildren<Renderer>(true);
        colliders = GetComponentsInChildren<Collider2D>(true);
        isInitialized = true;
    }

    void Start()
    {
        Initialize();
        
        if (startHidden)
        {
            HideBridge();
        }
    }

    /// <summary>
    /// Dipanggil oleh TrapTrigger untuk menghilangkan jembatan.
    /// </summary>
    public void TriggerBridge()
    {
        if (isHidden) return;
        
        HideBridge();

        if (bridgeWillBack)
        {
            StartCoroutine(ReappearRoutine());
        }
    }

    private void HideBridge()
    {
        isHidden = true;
        SetVisibility(false);
    }

    private void ShowBridge()
    {
        isHidden = false;
        SetVisibility(true);
    }

    private void SetVisibility(bool visible)
    {
        if (renderers != null)
        {
            foreach (var r in renderers) if (r != null) r.enabled = visible;
        }

        if (colliders != null)
        {
            foreach (var c in colliders) if (c != null) c.enabled = visible;
        }
    }

    IEnumerator ReappearRoutine()
    {
        yield return new WaitForSeconds(reappearDelay);
        ShowBridge();
    }

    /// <summary>
    /// Reset jembatan saat player respawn
    /// </summary>
    public void ResetBridge()
    {
        StopAllCoroutines();
        
        if (startHidden)
        {
            HideBridge();
        }
        else
        {
            ShowBridge();
        }
    }
}
