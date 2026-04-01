using UnityEngine;

public class GravityTrigger : MonoBehaviour
{
    [Tooltip("Pilih opsi jika ini toggle atau menyetel gravitasi balik")]
    public bool isToggle = false;

    [Tooltip("Jika Toggle tidak aktif, centang untuk membuat player kebalik. Matikan untuk mengembalikan player ke normal.")]
    public bool setInverted = true;

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasTriggered) return;

        if (collision.CompareTag("Player"))
        {
            PlayerMovement player = collision.GetComponent<PlayerMovement>();
            if (player != null)
            {
                hasTriggered = true;
                if (isToggle)
                {
                    player.SetGravityInverted(!player.isGravityInverted);
                }
                else
                {
                    player.SetGravityInverted(setInverted);
                }
            }
        }
    }

    public void ResetTrigger()
    {
        hasTriggered = false;
    }
}
