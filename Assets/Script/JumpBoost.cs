using UnityEngine;
using StarterAssets;

public class HighJumpPickup : MonoBehaviour
{
    public float newJumpHeight = 3f;
    public float duration = 10f;
    private ThirdPersonController player;
    private float oldHeight;
    void OnTriggerEnter(Collider other)
    {
        ThirdPersonController p = other.GetComponent<ThirdPersonController>();
        if (p == null)
            return;
        if (player == null)
        {
            player = p;
            oldHeight = player.JumpHeight;
        }
        player.JumpHeight = newJumpHeight;
        CancelInvoke(nameof(EndBoost));
        Invoke(nameof(EndBoost), duration);
    }
    void EndBoost()
    {
        player.JumpHeight = oldHeight;
    }
}


