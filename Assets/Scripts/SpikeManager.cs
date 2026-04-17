using UnityEngine;

public class SpikeManager : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerManager player = other.GetComponentInParent<PlayerManager>();
            player.Die();
        }
    }
}
