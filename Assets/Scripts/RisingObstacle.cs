using UnityEngine;

/// <summary>
/// Obstacle yang muncul dari bawah ke atas.
/// Bisa naik-turun terus menerus (loop) atau sekali saja.
/// </summary>
public class RisingObstacle : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Jarak naik dari posisi awal")]
    public float riseHeight = 2f;
    
    [Tooltip("Kecepatan naik/turun")]
    public float speed = 8f;
    
    [Header("Activation")]
    [Tooltip("Centang jika butuh trigger dulu untuk bergerak")]
    public bool requireTrigger = true;
    
    [Header("Loop Mode")]
    [Tooltip("Centang untuk naik-turun terus menerus")]
    public bool loopMode = false;
    
    [Tooltip("Delay saat di atas (detik)")]
    public float delayAtTop = 0.5f;
    
    [Tooltip("Delay saat di bawah (detik)")]
    public float delayAtBottom = 0.5f;

    [Header("Return Custom Height")]
    [Tooltip("Centang (ON) jika ingin saat turun baliknya ke ketinggian custom, BUKAN ke posisi paling awal.")]
    public bool returnToCustomHeight = false;
    
    [Tooltip("Jarak dari posisi awal untuk lokasi kembalinya (berlaku jika Return To Custom Height = ON)")]
    public float customReturnHeight = 1f;
    
    [Header("Triggered Mode (Non-Loop)")]
    [Tooltip("Centang agar obstacle DIAM SELAMANYA di tujuan (tidak pernah kembali)")]
    public bool stayForever = false;
    
    [Tooltip("Delay sebelum turun (hanya berlaku jika stayForever = false)")]
    public float stayDuration = 0f;
    
    [Header("Physics")]
    [Tooltip("Centang agar tidak menggelinding/jatuh")]
    public bool stayInPlace = true;
    
    [Header("Visibility")]
    [Tooltip("Sembunyikan sebelum aktif (hanya jika require trigger)")]
    public bool hideBeforeTrigger = true;
    
    [Header("Damage")]
    public bool canKillPlayer = true;
    
    [Tooltip("Centang untuk damage terus menerus (bahkan saat diam)")]
    public bool alwaysDamage = false;
    
    private Vector3 startPosition;
    private Vector3 targetPosition;
    private Vector3 returnPosition;
    private Renderer[] renderers;
    private Collider2D[] colliders;
    private Rigidbody2D rb;
    private bool isActive = false;
    private bool movingUp = true;
    private bool isWaiting = false;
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
        rb = GetComponent<Rigidbody2D>();
        
        startPosition = transform.position;
        targetPosition = startPosition + new Vector3(0, riseHeight, 0);
        returnPosition = returnToCustomHeight ? startPosition + new Vector3(0, customReturnHeight, 0) : startPosition;
        
        // Setup Rigidbody
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0;
            if (stayInPlace) rb.freezeRotation = true;
        }

        isInitialized = true;
    }


    void Start()
    {
        Initialize();
        
        // Jika TIDAK butuh trigger, langsung aktif
        if (!requireTrigger)
        {
            isActive = true;
            SetVisibility(true);
        }
        else
        {
            // Butuh trigger - sembunyikan jika opsi aktif
            if (hideBeforeTrigger)
            {
                SetVisibility(false);
            }
        }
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


    /// <summary>
    /// Mulai bergerak (dipanggil oleh TrapTrigger)
    /// </summary>
    public void StartRising()
    {
        if (isActive && movingUp) return;
        
        isActive = true;
        movingUp = true;
        
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0;
            rb.velocity = Vector2.zero;
        }
        
        SetVisibility(true);
    }


    void Update()
    {
        if (!isActive || isWaiting) return;
        
        if (loopMode)
        {
            UpdateLoopMode();
        }
        else
        {
            UpdateTriggeredMode();
        }
    }

    void UpdateLoopMode()
    {
        Vector3 target = movingUp ? targetPosition : returnPosition;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        
        if (Vector3.Distance(transform.position, target) < 0.01f)
        {
            isWaiting = true;
            float delay = movingUp ? delayAtTop : delayAtBottom;
            movingUp = !movingUp;
            Invoke(nameof(EndWait), delay);
        }
    }

    void UpdateTriggeredMode()
    {
        if (!movingUp) return;
        
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        
        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            movingUp = false;
            
            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Kinematic;
                rb.velocity = Vector2.zero;
            }
            
            // Jika tidak disuruh diam selamanya, baru mulai turun
            if (!stayForever && stayDuration >= 0)
            {
                Invoke(nameof(StartLowering), stayDuration);
            }
        }
    }

    void EndWait()
    {
        isWaiting = false;
    }

    /// <summary>
    /// Mulai turun ke posisi semula (bisa dipanggil oleh TrapTrigger)
    /// </summary>
    public void StartLowering()
    {
        CancelInvoke(nameof(StartLowering)); // Batalkan antrian turun otomatis jika ada
        StartCoroutine(LowerDown());
    }

    System.Collections.IEnumerator LowerDown()
    {
        while (Vector3.Distance(transform.position, returnPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, returnPosition, speed * Time.deltaTime);
            yield return null;
        }
        
        transform.position = returnPosition;
        
        if (!loopMode)
        {
            isActive = false;
            if (hideBeforeTrigger && requireTrigger)
            {
                SetVisibility(false);
            }
        }

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        HandlePlayerCollision(collision.collider);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        HandlePlayerCollision(collision.collider);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        HandlePlayerCollision(other);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        HandlePlayerCollision(other);
    }

    void HandlePlayerCollision(Collider2D other)
    {
        if (!canKillPlayer) return;
        
        // Hanya cegah damage jika rintangan sedang disembunyikan (Hide Before Trigger)
        if (requireTrigger && hideBeforeTrigger && !isActive) return;
        
        if (other.CompareTag("Player"))
        {
            PlayerDeath death = other.GetComponent<PlayerDeath>();
            if (death != null)
            {
                death.Die();
            }
        }
    }

    /// <summary>
    /// Reset ke posisi awal
    /// </summary>
    public void ResetObstacle()
    {
        Initialize(); // Pastikan data terisi jika dipanggil sebelum Start
        
        CancelInvoke();
        StopAllCoroutines();
        
        isWaiting = false;
        movingUp = true;
        transform.position = startPosition;
        transform.rotation = Quaternion.identity;
        
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0;
            rb.gravityScale = 0;
        }
        
        // Reset berdasarkan apakah butuh trigger
        if (!requireTrigger)
        {
            isActive = true;
            SetVisibility(true);
        }
        else
        {
            isActive = false;
            if (hideBeforeTrigger)
            {
                SetVisibility(false);
            }
            else
            {
                SetVisibility(true);
            }
        }
    }

}
