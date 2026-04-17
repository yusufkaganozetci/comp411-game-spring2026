using UnityEngine;
using System.Collections;

public class PlayerManager : MonoBehaviour {

    [SerializeField] float      m_speed = 4.0f;
    [SerializeField] float      m_jumpForce = 7.5f;

    [SerializeField] private Vector3 startPosition;
    
    private AudioManager audioManager;
    [SerializeField] private AudioClip deathClip;
    
    [SerializeField] private ParticleSystem landInEffect;
    
    [SerializeField] private ParticleSystem deathEffect1;
    [SerializeField] private ParticleSystem deathEffect2;

    private Animator            m_animator;
    private Rigidbody2D         m_body2d;
    private Sensor_Bandit       m_groundSensor;
    private bool                m_grounded = false;
    private bool                m_combatIdle = false;
    private bool                m_isDead = false;


    // Use this for initialization
    void Start () {
        m_animator = GetComponent<Animator>();
        m_body2d = GetComponent<Rigidbody2D>();
        audioManager = FindAnyObjectByType(typeof(AudioManager)) as AudioManager;
        m_groundSensor = transform.Find("GroundSensor").GetComponent<Sensor_Bandit>();
    }
	
	// Update is called once per frame
	void Update () {
        if (m_isDead)
        {
            return;
        }
        
        //Check if character just landed on the ground
        if (!m_grounded && m_groundSensor.State()) {
            m_grounded = true;
            
            ParticleSystem dustEffect = Instantiate(landInEffect, m_groundSensor.transform.position, Quaternion.identity);
    
            dustEffect.Play();
    
            Destroy(dustEffect.gameObject, 2f);
            m_animator.SetBool("Grounded", m_grounded);
        }

        //Check if character just started falling
        if(m_grounded && !m_groundSensor.State()) {
            m_grounded = false;
            m_animator.SetBool("Grounded", m_grounded);
        }

        // -- Handle input and movement --
        float inputX = Input.GetAxis("Horizontal");
        
        Swap(inputX);
        Move(inputX);

        //Set AirSpeed in animator
        m_animator.SetFloat("AirSpeed", m_body2d.linearVelocity.y);

        // -- Handle Animations --
        //Death
        if (Input.GetKeyDown("e")) {
            if(!m_isDead)
                m_animator.SetTrigger("Death");
            else
                m_animator.SetTrigger("Recover");

            m_isDead = !m_isDead;
        }
            
        //Hurt
        else if (Input.GetKeyDown("q"))
            m_animator.SetTrigger("Hurt");

        //Attack
        else if(Input.GetMouseButtonDown(0)) {
            m_animator.SetTrigger("Attack");
        }

        //Change between idle and combat idle
        else if (Input.GetKeyDown("f"))
            m_combatIdle = !m_combatIdle;

        //Jump
        else if (Input.GetKeyDown("space") && m_grounded) {
            m_animator.SetTrigger("Jump");
            m_grounded = false;
            m_animator.SetBool("Grounded", m_grounded);
            m_body2d.linearVelocity = new Vector2(m_body2d.linearVelocity.x, m_jumpForce);
            m_groundSensor.Disable(0.2f);
        }

        //Run
        else if (Mathf.Abs(inputX) > Mathf.Epsilon)
            m_animator.SetInteger("AnimState", 2);

        //Combat Idle
        else if (m_combatIdle)
            m_animator.SetInteger("AnimState", 1);

        //Idle
        else
            m_animator.SetInteger("AnimState", 0);
    }

    private void Swap(float inputX)
    {
        Vector3 currentScale = transform.localScale;
        // Swap direction of sprite depending on walk direction
        if (inputX > 0)
        {
            currentScale.x = -1.5f;
        }
            
        else if (inputX < 0)
        {
            currentScale.x = 1.5f;
        }
           
        transform.localScale = currentScale;
    }

    private void Move(float inputX)
    {
        // Move
        m_body2d.linearVelocity = new Vector2(inputX * m_speed, m_body2d.linearVelocity.y);
    }

    public void Die()
    {
        if (m_isDead) return;
        StartCoroutine(DieAndRecoverCoroutine());
        
    } 

    private void ResetPlayer()
    {
        this.transform.position = startPosition;
        this.transform.rotation = Quaternion.identity;
    }

    private IEnumerator DieAndRecoverCoroutine()
    {
        audioManager.PlaySFX(deathClip);
        
        Vector3 delta = new Vector3(2f, 2f, 0f);
        ParticleSystem deathEffect1Act = Instantiate(deathEffect1, transform.position + delta, Quaternion.identity);
    
        deathEffect1Act.Play();
    
        Destroy(deathEffect1Act.gameObject, 2f);
        ParticleSystem deathEffect2Act = Instantiate(deathEffect2, transform.position, Quaternion.identity);
    
        deathEffect2Act.Play();
    
        Destroy(deathEffect2Act.gameObject, 2f);
        m_isDead = true;
        m_body2d.linearVelocity = Vector2.zero;
        m_animator.SetTrigger("Death");
        yield return new WaitForSeconds(2f);
        ResetPlayer();
        m_animator.SetTrigger("Recover");
        yield return new WaitForSeconds(1f);
        ResetPlayer();
        m_isDead = false;
    }
}
