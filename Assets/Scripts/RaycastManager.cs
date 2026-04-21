using System.Collections;
using UnityEngine;

public class RaycastManager : MonoBehaviour
{
    [Header("Raycast Settings")]
    public float rayDistance = 5f; 
    public LayerMask hitLayers;    

    [Header("Raycast Position")]
    public float yOffset = 1f; 

    [Header("Visuals")]
    public LineRenderer lineRenderer;
    public float laserDuration = 0.1f; // How long the laser stays visible

    void Start()
    {
        // Auto-fetch LineRenderer if not assigned in Inspector
        if (lineRenderer == null)
        {
            lineRenderer = GetComponent<LineRenderer>();
        }

        // Setup line points and hide it initially
        if (lineRenderer != null)
        {
            lineRenderer.positionCount = 2; 
            lineRenderer.enabled = false; 
        }
    }

    void Update()
    {
        // Check for 'Q' key press
        if (Input.GetKeyDown(KeyCode.Q))
        {
            FireLaser();
        }
    }

    private void FireLaser()
    {
        // Calculate direction based on inverted localScale
        float facingX = Mathf.Sign(-1 * transform.localScale.x);
        Vector2 direction = new Vector2(facingX, 0);

        // Apply Y offset to start position
        Vector2 startPosition = new Vector2(transform.position.x, transform.position.y + yOffset);

        // Fire Raycast
        RaycastHit2D hit = Physics2D.Raycast(startPosition, direction, rayDistance, hitLayers);

        // Enable and set the starting point of the visible line
        if (lineRenderer != null)
        {
            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, startPosition);
        }

        if (hit.collider != null)
        {
            // Scene view debug
            Debug.DrawRay(startPosition, direction * hit.distance, Color.red, laserDuration);
            Debug.Log("Hit object: " + hit.collider.gameObject.name);

            // Game view visible line updating
            if (lineRenderer != null)
            {
                lineRenderer.SetPosition(1, hit.point);
                lineRenderer.startColor = Color.red;
                lineRenderer.endColor = Color.red;
            }

            // Enemy kill logic
            if (hit.collider.gameObject.CompareTag("Enemy"))
            {
                EnemyAI enemyAI = hit.collider.gameObject.GetComponent<EnemyAI>();
                if (enemyAI != null)
                {
                    enemyAI.Die();
                }
            }
        }
        else
        {
            // Scene view debug
            Debug.DrawRay(startPosition, direction * rayDistance, Color.green, laserDuration);

            // Game view visible line updating
            if (lineRenderer != null)
            {
                lineRenderer.SetPosition(1, startPosition + (direction * rayDistance));
                lineRenderer.startColor = Color.green;
                lineRenderer.endColor = Color.green;
            }
        }

        // Start countdown to hide the laser
        StartCoroutine(TurnOffLaser());
    }

    private IEnumerator TurnOffLaser()
    {
        // Wait for a fraction of a second
        yield return new WaitForSeconds(laserDuration);
        
        // Hide the laser line
        if (lineRenderer != null)
        {
            lineRenderer.enabled = false;
        }
    }
}