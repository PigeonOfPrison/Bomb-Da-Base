//using System;
using System.Collections;
//using System.Numerics;
using Dolkara.Utilities;
using UnityEngine;

public class SimpleGroundEnemyAI : MonoBehaviour, IEnemy
{
    public static SimpleGroundEnemyAI instance;
    private int direction;
    private Vector3 startPos;
    private State currState;
    private int currHealth;
    private Rigidbody2D rb;
    private Animator animator;
    private float counter;
    //private AudioManager audiomanager;


    [Tooltip("Put negative value for stationary enemies and 0 for constantly patrolling ones"), SerializeField] private float idleTime = 2f;
    [SerializeField] private float stunDuration = 0.5f;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float movementSpeed = 4f;
    [SerializeField] private Vector2 groundCheckBoxSize = new(0.2f, 0.2f);
    [SerializeField] private Vector2 groundCastOffset = Vector2.zero;
    [SerializeField] private float groundCastDistance = 1f;
    [SerializeField] float wallCastDistance = 0.3f;
    [SerializeField] Vector2 wallCastOffset = Vector2.zero;
    [SerializeField] LayerMask whatIsGround = default;
    [SerializeField] LayerMask whatIsWall = default;

    [SerializeField] private string idleAnim = "idleAnim";
    [SerializeField] private string patrolAnim = "patrolAnim";
    [SerializeField] private string hitAnim = "hitAnim";
    [SerializeField] private string deathAnim = "deathAnim";

    private enum State
    {
        Idle,
        Patrol,
        Hit,
        Dead
    }

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
        
        animator = GetComponentInChildren<Animator>();
    }

    void Start ()
    {
        direction = 1;
        startPos = transform.position;
        currHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        UpdateState(idleTime == 0 ? State.Patrol : State.Idle);

        Debug.Log("SimpleGroundEnemyAi script starts");
    }

    void Update()
    {
        switch (currState)
        {
            case State.Idle:
                OnIdle();
                break;

            case State.Patrol:
                OnPatrol();
                break;

            case State.Hit:
                OnHit();
                break;

            case State.Dead:
                OnDeath();
                break;

            default:
                OnIdle();
                break;
        }
    }

    private Vector3 GetRoamingPos()
    {
        return startPos + UtilsClass.GetRandomDirectionX() * Random.Range(10f, 70f);
    }

    private void PlayAnimation()
    {
        string anim = currState switch
        {
            State.Idle => idleAnim,
            State.Patrol => patrolAnim,
            State.Hit => hitAnim,
            State.Dead => deathAnim,
            _ => idleAnim,
        };
        animator.Play(anim);
    }

    private void OnIdle()
    {
        counter -= Time.deltaTime;
        rb.linearVelocity = Vector2.zero;
        if (counter <= 0)
        {
            counter = 0;
            UpdateState(State.Patrol);
        }
            
    }

    private void OnPatrol()
    {
        if (IsCliff() || IsWallDetectedOnSide(direction))
        {
            if (idleTime > 0)
            {
                counter = idleTime;
                // this means that it will stop for idleTime seconds near the ends of the patrol area   
                UpdateState(State.Idle);
            }
            Flip();
            return;
        }

        rb.linearVelocity = new(movementSpeed * direction, 0);
    }

    private void OnHit()
    {
        // Damage logic to be implemented where the hit from player is registered...

        counter -= Time.deltaTime;
        if (counter <= 0)
        {
            counter = 0;
            UpdateState(State.Idle);
        }
    }

    private void OnDeath()
    {
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Color color = sr.color;

        float fadeTime = 1f;
        float elapsedTime = 0f;
        rb.linearVelocity = Vector2.zero;
        GetComponent<Collider2D>().enabled = false;

        while (elapsedTime < fadeTime)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeTime);
            sr.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }

        Destroy(gameObject);
    }

    private void UpdateState(State newState)
    {
        currState = newState;
        PlayAnimation();
    }

    public void TakeDamage(int damage)
    {
        currHealth -= damage;
        if (currHealth <= 0)
            UpdateState(State.Dead);
        else
        {
            counter = stunDuration;
            UpdateState(State.Hit);
        }


    }

    private void Flip()
    {
        direction *= -1;
        transform.rotation = Quaternion.Euler(0f, direction == 1 ? 180f : 0f, 0f);
    }

    // private IEnumerator BusyFor(float waitTime)
    // {
    //     rb.linearVelocityX = 0;
    //     yield return new WaitForSeconds(waitTime);
    // }

    private bool IsCliff() {
        Vector2 position = (Vector2) transform.position + new Vector2(groundCastOffset.x * direction , groundCastOffset.y);
        return !Physics2D.BoxCast(position, groundCheckBoxSize, 0f, Vector2.down, groundCastDistance, whatIsGround);
    }
    private bool IsWallDetectedOnSide(int dir)
    {
        Vector2 position = (Vector2)transform.position + new Vector2(wallCastOffset.x * dir, wallCastOffset.y);
        return Physics2D.Raycast(position, Vector2.right * dir, wallCastDistance, whatIsWall);
    } 


    void OnDrawGizmos()
    {
        int dir = direction == 0 ? 1 : direction;

        Gizmos.color = Color.white;
        Vector2 groundCheckPos = (Vector2)transform.position + new Vector2(groundCastOffset.x * dir, groundCastOffset.y);
        Gizmos.DrawWireCube(groundCheckPos, groundCheckBoxSize);

        Gizmos.color = Color.cyan;
        Vector2 groundCheckEnd = groundCheckPos + Vector2.down * groundCastDistance;
        Gizmos.DrawWireCube(groundCheckEnd, groundCheckBoxSize);

         Gizmos.color = Color.blue;
        Gizmos.DrawLine(groundCheckPos, groundCheckEnd);

        Gizmos.color = Color.red;
        Vector3 wallRayStart = transform.position;
        Vector3 wallRayEnd = wallRayStart + direction * wallCastDistance * Vector3.right;
        Gizmos.DrawLine(wallRayStart, wallRayEnd);
    }
}
