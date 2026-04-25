using Pathfinding;
using System.Collections;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private ParticleSystem deathEffect1;
    [SerializeField] private ParticleSystem deathEffect2;
    [SerializeField] private AudioClip deathClip;
    private AudioManager audioManager;
    
    [Header("Pathfinding")]
    public Transform target;
    public float activateDistance = 50f;
    public float pathUpdateSeconds = 0.5f;

    [Header("Physics")]
    public float speed = 200f;
    public float jumpForce = 100f;
    public float nextWaypointDistance = 3f;
    public float jumpNodeHeightRequirement = 0.5f; 

    [Header("Raycast Detection")]
    public LayerMask groundLayer; 
    public float wallCheckDistance = 0.5f; 
    public float gapCheckDistance = 1f;

    [Header("Custom Behavior")]
    public bool followEnabled = true;
    public bool jumpEnabled = true;
    public bool directionLookEnabled = true;

    [Header("Debug")]
    public bool showDebugLogs = false; 

    private Path path;
    private int currentWaypoint = 0;
    
    [HideInInspector] public bool isGrounded;
    [HideInInspector] public bool isJumping;
    [HideInInspector] public bool isInAir;
    
    Seeker seeker;
    Rigidbody2D rb;
    Collider2D col;
    Animator m_animator; 
    
    private Sensor_Bandit m_groundSensor;
    private bool m_isDead = false;
    private bool isOnCoolDown;

    public void Start()
    {
        audioManager = FindAnyObjectByType(typeof(AudioManager)) as AudioManager;
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        m_animator = GetComponent<Animator>(); 

        // --- DYNAMIC TARGET ASSIGNMENT ---
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                target = playerObj.transform;
            }
            else
            {
                Debug.LogWarning("Player not found! Ensure your player object has the 'Player' tag.");
            }
        }
        
        if (transform.Find("GroundSensor") != null)
        {
            m_groundSensor = transform.Find("GroundSensor").GetComponent<Sensor_Bandit>();
        }
        else
        {
            Debug.LogError("GroundSensor not found under Enemy object!");
        }
        
        isJumping = false;
        isInAir = false;
        isOnCoolDown = false; 
        m_isDead = false;

        InvokeRepeating("UpdatePath", 0f, pathUpdateSeconds);
    }

    private void FixedUpdate()
    {
        if (m_isDead) return; 

        if (TargetInDistance() && followEnabled)
        {
            PathFollow();
        }
    }

    private void Update()
    {
        if (m_isDead) return; 

        if (m_groundSensor != null)
        {
            if (!isGrounded && m_groundSensor.State()) 
            {
                isGrounded = true;
                isInAir = false;
                isJumping = false;
            }
            if (isGrounded && !m_groundSensor.State()) 
            {
                isGrounded = false;
                isInAir = true;
            }
        }

        HandleAnimations();
    }

    private void UpdatePath()
    {
        // Added target == null check to prevent errors if player is destroyed
        if (m_isDead || target == null) return;

        if (followEnabled && TargetInDistance() && seeker.IsDone())
        {
            seeker.StartPath(rb.position, target.position, OnPathComplete);
        }
    }

    private void PathFollow()
    {
        if (path == null || currentWaypoint >= path.vectorPath.Count) return;

        Vector2 direction = ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;
        Vector2 force = direction * speed;

        float centerY = col.bounds.center.y; 
        float bottomY = col.bounds.min.y; 
        float facingDirection = transform.localScale.x > 0 ? -1f : 1f; 
        if (!directionLookEnabled) facingDirection = rb.linearVelocity.x >= 0 ? 1f : -1f;
        float edgeX = facingDirection > 0 ? col.bounds.max.x : col.bounds.min.x; 

        Vector2 wallSensorStart = new Vector2(edgeX + (facingDirection * 0.05f), centerY);
        RaycastHit2D wallHit = Physics2D.Raycast(wallSensorStart, new Vector2(facingDirection, 0), wallCheckDistance, groundLayer);
        bool isWallAhead = wallHit.collider != null;

        Vector2 gapSensorStart = new Vector2(edgeX + (facingDirection * gapCheckDistance), bottomY + 0.1f);
        bool isGapAhead = !Physics2D.Raycast(gapSensorStart, Vector2.down, 1f, groundLayer);

        bool isVelocityStable = Mathf.Abs(rb.linearVelocity.y) < 0.05f;

        if (jumpEnabled && isGrounded && isVelocityStable && !isOnCoolDown)
        {
            float heightDifference = path.vectorPath[currentWaypoint].y - rb.position.y;
            bool pathRequiresJump = heightDifference > jumpNodeHeightRequirement;

            if (pathRequiresJump || isWallAhead || isGapAhead)
            {
                isJumping = true;
                isGrounded = false; 
                
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                if (m_animator != null) m_animator.SetTrigger("Jump");

                if (m_groundSensor != null) m_groundSensor.Disable(0.2f);

                StartCoroutine(JumpCoolDown());
            }
        }

        rb.linearVelocity = new Vector2(force.x, rb.linearVelocity.y);

        float distance = Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]);
        if (distance < nextWaypointDistance)
        {
            currentWaypoint++;
        }

        if (directionLookEnabled)
        {
            if (rb.linearVelocity.x > 0.05f)
            {
                transform.localScale = new Vector3(-1f * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else if (rb.linearVelocity.x < -0.05f)
            {
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
        }
    }

    private void HandleAnimations()
    {
        if (m_animator == null) return; 

        m_animator.SetBool("Grounded", isGrounded);
        m_animator.SetFloat("AirSpeed", rb.linearVelocity.y);

        if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
        {
            m_animator.SetInteger("AnimState", 2);
        }
        else
        {
            m_animator.SetInteger("AnimState", 0);
        }
    }

    public void Die()
    {
        if (m_isDead) return;

        m_isDead = true;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f; 
        
        audioManager.PlaySFX(deathClip);
                
        Vector3 delta = new Vector3(2f, 2f, 0f);
        ParticleSystem deathEffect1Act = Instantiate(deathEffect1, transform.position + delta, Quaternion.identity);
    
        deathEffect1Act.Play();
    
        Destroy(deathEffect1Act.gameObject, 2f);
        ParticleSystem deathEffect2Act = Instantiate(deathEffect2, transform.position, Quaternion.identity);
    
        deathEffect2Act.Play();
    
        Destroy(deathEffect2Act.gameObject, 2f);
        
        if (m_animator != null) m_animator.SetTrigger("Death");

        if (EnemySpawnManager.Instance != null)
        {
            EnemySpawnManager.Instance.OnEnemyDeath();
        }

        Destroy(gameObject, 0.5f);
    }

    private bool TargetInDistance()
    {
        // Added target == null check
        if (target == null) return false;
        
        return Vector2.Distance(transform.position, target.transform.position) < activateDistance;
    }

    private void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWaypoint = 0;
        }
    }

    IEnumerator JumpCoolDown()
    {
        isOnCoolDown = true; 
        yield return new WaitForSeconds(1f);
        isOnCoolDown = false;
    }
}