using UnityEngine;

public class SpikeManager : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Player hit
        if (other.CompareTag("Player"))
        {
            PlayerManager player = other.GetComponentInParent<PlayerManager>();
            if (player != null) player.Die();
        }
        // Enemy hit
        else if (other.CompareTag("Enemy"))
        {
            EnemyAI enemy = other.GetComponentInParent<EnemyAI>();
            if (enemy != null) enemy.Die();
        }
    }
}