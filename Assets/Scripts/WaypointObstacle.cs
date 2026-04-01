using UnityEngine;

/// <summary>
/// Script ini memungkinkan objek (misal obstacle atau platform) untuk bergerak
/// ke sejumlah titik berurutan (contoh: Y=1, lalu Y=5, lalu Y=2) yang bisa
/// diatur semuanya melalui dari Inspector.
/// </summary>
public class WaypointObstacle : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 5f;
    
    [Tooltip("Jika dicentang, angka titik tujuan dihitung dari posisi awal benda. Jika dimatikan, benda akan menggunakan koordinat X,Y,Z Dunia mutlak.")]
    public bool isLocalPosition = true;
    
    [Tooltip("Daftar titik yang akan dituju kemana benda ini bergerak. Misalnya:\n- Element 0: Y = 1\n- Element 1: Y = 5\n- Element 2: Y = 2")]
    public Vector3[] waypoints;

    [Tooltip("Waktu berhenti atau delay saat sampai di tiap titik (dalam detik)")]
    public float delayAtWaypoint = 0.5f;

    [Header("Looping")]
    [Tooltip("Centang agar gerak terus-menerus mengikuti rute.")]
    public bool loop = true;
    
    [Tooltip("Jika loop menyala, centang agar jalurnya bolak-balik (0 -> 1 -> 2 -> 1 -> 0). Jika dimatikan, sesudah detik ke-2 akan langsung lompat arah ke awal.")]
    public bool pingPong = true;

    [Header("Activation & Damage")]
    [Tooltip("Centang jika baru mau bergerak ketika di-trigger script lain")]
    public bool requireTrigger = false;
    
    [Tooltip("Centang agar bisa mematikan/kill player jika saling bersentuhan")]
    public bool canKillPlayer = true;

    private Vector3 startPos;
    private int currentIndex = 0;
    private bool isMoving = false;
    private bool movingForward = true;
    private bool isWaiting = false;

    void Start()
    {
        startPos = transform.position;
        
        // Mematikan gravitasi fisik agar gerak objek via posisi sesuai keinginan
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0;
        }

        if (!requireTrigger && waypoints.Length > 0)
        {
            isMoving = true;
        }
    }

    public void StartMovement()
    {
        if (waypoints.Length > 0 && !isMoving)
        {
            isMoving = true;
        }
    }

    void Update()
    {
        if (!isMoving || isWaiting || waypoints.Length == 0) return;

        Vector3 targetPos = waypoints[currentIndex];
        if (isLocalPosition)
        {
            targetPos += startPos; // Jika lokal, tambahkan ke posisi mula-mula
        }

        // Bergerak ke target pelan-pelan
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        // Jika sampai ke titik tujuan
        if (Vector3.Distance(transform.position, targetPos) < 0.01f)
        {
            if (delayAtWaypoint > 0)
            {
                isWaiting = true;
                Invoke(nameof(NextWaypoint), delayAtWaypoint);
            }
            else
            {
                NextWaypoint();
            }
        }
    }

    void NextWaypoint()
    {
        isWaiting = false;

        if (movingForward)
        {
            currentIndex++;
            if (currentIndex >= waypoints.Length)
            {
                if (loop)
                {
                    if (pingPong) // balik arah
                    {
                        movingForward = false;
                        currentIndex = waypoints.Length - 2;
                        if (currentIndex < 0) currentIndex = 0;
                    }
                    else // ulang kembali jadi maju dari 0
                    {
                        currentIndex = 0;
                    }
                }
                else // Berhenti bergerak jika tidak looping
                {
                    isMoving = false; 
                    currentIndex = waypoints.Length - 1;
                }
            }
        }
        else // jika sedang perjalanan mundur (ping pong)
        {
            currentIndex--;
            if (currentIndex < 0)
            {
                movingForward = true;
                currentIndex = 1;
                if (waypoints.Length <= 1) currentIndex = 0;
            }
        }
    }

    // Fungsi membunuh player yang tersentuh
    void OnCollisionEnter2D(Collision2D collision)
    {
        HandlePlayerCollision(collision.collider);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        HandlePlayerCollision(other);
    }

    void HandlePlayerCollision(Collider2D other)
    {
        if (!canKillPlayer) return;
        
        if (other.CompareTag("Player"))
        {
            PlayerDeath death = other.GetComponent<PlayerDeath>();
            if (death != null)
            {
                death.Die();
            }
        }
    }
}
