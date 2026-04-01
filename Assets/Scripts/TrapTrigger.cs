using UnityEngine;

/// <summary>
/// Trigger zone yang mengaktifkan berbagai jenis trap.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class TrapTrigger : MonoBehaviour
{
    [Header("Trap Type")]
    [Tooltip("Batu yang jatuh dari atas")]
    public FallingRock[] fallingRocks;
    
    [Tooltip("Obstacle yang naik dari bawah")]
    public RisingObstacle[] risingObstacles;
    
    [Tooltip("Obstacle yang bergerak horizontal")]
    public MovingObstacle[] movingObstacles;
    
    [Tooltip("Bola yang menggelinding")]
    public RollingBall[] rollingBalls;

    [Tooltip("Obstacle yang mengikuti waypoint")]
    public WaypointObstacle[] waypointObstacles;

    [Tooltip("Jembatan yang bisa menghilang")]
    public DisappearingBridge[] disappearingBridges;
    
    public enum TriggerAction { Activate, Deactivate }
    
    [Header("Action")]
    [Tooltip("Pilih Activate untuk menyalakan trap, Deactivate untuk mematikan/mengembalikan trap")]
    public TriggerAction action = TriggerAction.Activate;

    private bool hasTriggered = false;

    void Start()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (hasTriggered) return;
        
        hasTriggered = true;
        
        // Aktifkan batu jatuh
        if (fallingRocks != null)
        {
            foreach (FallingRock rock in fallingRocks)
            {
                if (rock != null) rock.StartFalling();
            }
        }
        
        // Aktifkan obstacle naik
        if (risingObstacles != null)
        {
            foreach (RisingObstacle obstacle in risingObstacles)
            {
                if (obstacle != null)
                {
                    if (action == TriggerAction.Activate)
                        obstacle.StartRising();
                    else
                        obstacle.StartLowering();
                }
            }
        }
        
        // Aktifkan obstacle bergerak horizontal
        if (movingObstacles != null)
        {
            foreach (MovingObstacle obstacle in movingObstacles)
            {
                if (obstacle != null) obstacle.StartMoving();
            }
        }
        
        // Aktifkan bola menggelinding
        if (rollingBalls != null)
        {
            foreach (RollingBall ball in rollingBalls)
            {
                if (ball != null) ball.StartRolling();
            }
        }
        
        // Aktifkan waypoint obstacle
        if (waypointObstacles != null)
        {
            foreach (WaypointObstacle obstacle in waypointObstacles)
            {
                if (obstacle != null) obstacle.StartMovement();
            }
        }

        // Aktifkan jembatan menghilang
        if (disappearingBridges != null)
        {
            foreach (DisappearingBridge bridge in disappearingBridges)
            {
                if (bridge != null) bridge.TriggerBridge();
            }
        }
    }

    public void ResetTrigger()
    {
        hasTriggered = false;
    }
}
