using UnityEngine;

/// <summary>
/// Koin Matematika Advanced: AxB+C
/// Teleport, Slow Motion, dan Deaktivasi Obstacle.
/// </summary>
public class AdvancedMathCoin : MonoBehaviour
{
    [Header("Teleport")]
    public Transform teleportDestination;

    [Header("Math Settings")]
    public int minNum = 2;
    public int maxNum = 10;

    [Header("Slow Motion")]
    [Tooltip("Gravitasi saat sedang menjawab (0.1 = sangat lambat)")]
    public float slowFallGravity = 0.2f;
    [Tooltip("Kecepatan jalan saat sedang menjawab (Set ke 0 agar player tidak bisa gerak kiri-kanan)")]
    public float slowMoveSpeed = 0f;

    [Header("Reward: Deactivate Obstacles")]
    public MovingObstacle[] movingObstacles;
    public RisingObstacle[] risingObstacles;

    private SpriteRenderer spriteRenderer;
    private Collider2D col;
    private bool hasTriggered = false;

    // Cache original player values
    private float originalGravity;
    private float originalSpeed;
    private Rigidbody2D playerRb;
    private PlayerMovement playerMove;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;

        // Bikin manager otomatis kalau belum ada di scene
        if (MathTrapManager.Instance == null)
        {
            GameObject manager = new GameObject("MathTrapManager");
            manager.AddComponent<MathTrapManager>();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered) return;

        if (other.CompareTag("Player"))
        {
            PlayerDeath pd = other.GetComponent<PlayerDeath>();
            playerMove = other.GetComponent<PlayerMovement>();
            playerRb = other.GetComponent<Rigidbody2D>();

            if (pd != null && playerMove != null && playerRb != null)
            {
                TriggerCoin(pd);
            }
        }
    }

    void TriggerCoin(PlayerDeath player)
    {
        hasTriggered = true;
        
        // 1. Teleport
        if (teleportDestination != null)
        {
            player.transform.position = teleportDestination.position;
        }

        // 2. Slow Motion
        originalGravity = playerRb.gravityScale;
        originalSpeed = playerMove.speed;
        
        playerRb.gravityScale = slowFallGravity;
        playerMove.speed = slowMoveSpeed;
        playerMove.inputEnabled = false;

        // 3. Sembunyikan Koin
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        if (col != null) col.enabled = false;

        // 4. Generate Soal AxB+C
        int a = Random.Range(minNum, maxNum);
        int b = Random.Range(minNum, maxNum);
        int c = Random.Range(minNum, maxNum);
        int answer = (a * b) + c;
        string questionStr = $"{a} x {b} + {c} = ?";

        // 5. Tampilkan UI (tanpa Pause penuh agar slow motion bekerja, tanpa Timer)
        MathTrapManager.Instance.ShowCustomQuestion(answer, questionStr, player, false, false, (success) => {
            Resolve(success);
        });
    }

    void Resolve(bool success)
    {
        // Kembalikan status player
        if (playerRb != null) playerRb.gravityScale = originalGravity;
        if (playerMove != null) 
        {
            playerMove.speed = originalSpeed;
            playerMove.inputEnabled = true;
        }

        if (success)
        {
            // Menang: Matikan obstacle target
            DeactivateObstacles();
            gameObject.SetActive(false); // Koin hilang permanen di level ini
            Debug.Log("Combo Math Berhasil! Obstacle dinonaktifkan.");
        }
        else
        {
            // Kalah: Biarkan PlayerDeath mengurus kematian (sudah dipanggil di MathTrapManager)
        }
    }

    void DeactivateObstacles()
    {
        if (movingObstacles != null)
        {
            foreach (var obstacle in movingObstacles)
            {
                if (obstacle != null) obstacle.ResetObstacle();
            }
        }

        if (risingObstacles != null)
        {
            foreach (var obstacle in risingObstacles)
            {
                if (obstacle != null) obstacle.ResetObstacle();
            }
        }
    }

    /// <summary>
    /// Reset saat player mati
    /// </summary>
    public void ResetCoin()
    {
        hasTriggered = false;
        gameObject.SetActive(true);
        if (spriteRenderer != null) spriteRenderer.enabled = true;
        if (col != null) col.enabled = true;
    }
}
