using JetBrains.Annotations;
using System.Collections;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Player : MonoBehaviour
{
    // TODO 2: Deal with the bug that causes the player to dashtowards the wall while wall sliding. 

    public static Player instance;
    public IInputManager inputManager;
    public CharacterStats stats;

    //[HideInInspector] public bool willDoubleJump;
    [SerializeField] public ParticleSystem dust;
    [SerializeField] public ParticleSystem land;
   
    public int facingDirection { get; private set; }
    public int OldFacingDirection { get; private set; }
    public int moveDirection { get; private set; }

    
    [HideInInspector] public int dashDirection = 1;
    private bool topLedgeRayDetected;
    private bool bottomLedgeRayDetected;

    [Header(" Rays Info ")]
    private Vector3 topRayStartPosition;
    private Vector3 topRayDestination;
    private Vector3 bottomRayStartPosition;
    private Vector3 bottomRayDestination;


    Rect rect = new(0, 0, 300, 100);
    Vector3 offset = new(0f, 0f, 0.5f);
    public bool isBusy { get; private set; }

    [HideInInspector] private bool movementOverride = true;
    [HideInInspector] private bool dashOverride = true;
    [HideInInspector] private bool jumpOverride = true;
    [HideInInspector] private bool doubleJumpOverride = true;
    [HideInInspector] private bool ledgeRaysEnabledOverride = true;


    #region [--- Components ---]
    public Animator animator { get; private set; }
    public Rigidbody2D rb { get; private set; }
    private PlayerStateMachine stateMachine;

    #endregion

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);

    }

    private void Start()
    {
        if (stats == null)
        {
            Debug.LogError($"Characterstats not assigned to {gameObject.name}!");
            return;
        }

        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        inputManager = GetComponent<IInputManager>();

        stateMachine = new PlayerStateMachine();
        stateMachine.Initialize();

        facingDirection = 1;
        OldFacingDirection = facingDirection;
    }

    private void Update()
    {
        stateMachine.currentState.Update();
    }

    public void SetVelocity(float vX, float vY)
    {
        rb.linearVelocity = new Vector2(vX, vY);
    }


    private void OnMovePerformed()
    {
        if (stats.canMove)
        {
            SetXDirection();
            SetFacingDirection();
            Flip();
        }
    }

    private void OnMoveCanceled()
    {
        moveDirection = 0;
    }

    private void OnJumpCut()
    {
        if (stats.canJumpCut && rb.linearVelocity.y > 0)
        {  
            SetVelocity(rb.linearVelocity.x, rb.linearVelocity.y * stats.jumpCutMultiplier);
        }
            
    }

    public void Flip()
    {
        if (OldFacingDirection != facingDirection)
            transform.rotation = Quaternion.Euler(0f, facingDirection > 0 ? 0f : 180f, 0f);
            //transform.Rotate(0f, 180f, 0);

        OldFacingDirection = facingDirection;
        dashDirection = facingDirection == 0 ? 1 : facingDirection;
    }

    private void SetXDirection()
    {
        // Get's the direction of movement
        // -1 = left && 1 == right && 0 == no Movement
        moveDirection = (int)PlayerInputManager.Instance.moveVector.x;
    }
    private void SetFacingDirection()
    {
        if (moveDirection != 0)
            facingDirection = moveDirection;
    }

    public void SetFacingDirection(int direction)
    {
        if (direction != 0)
            facingDirection = direction;
    }


    #region Triggers / Events
    public void EnableMovement() => movementOverride = true;
    public void DisableMovement() => movementOverride = false;
    public void EnableDash() => dashOverride = true;
    public void DisableDash() => dashOverride = false;
    public void EnableDoubleJump() => doubleJumpOverride = true;
    public void DisableDoubleJump() => doubleJumpOverride = false;

    public bool canMove => stats.canMove && movementOverride;
    public bool canJump => stats.canJump && jumpOverride;
    public bool canDash => stats.canDash && dashOverride;
    public bool canDoubleJump => stats.canDoubleJump && doubleJumpOverride;

    public void EnableGravity()
    {
        rb.gravityScale = 4f;
    }

    public void DisableGravity()
    {
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;
    }

    public void EnableLedgeRays() => ledgeRaysEnabledOverride = true;
    public void DisableLedgeRays() => ledgeRaysEnabledOverride = false;

    public bool ledgeRaysEnabled => stats.ledgeRaysEnabled && ledgeRaysEnabledOverride;

    public void AnimationTrigger() => stateMachine.currentState.AnimationFinishTrigger();
    #endregion

    #region Initalization

    private void OnEnable()
    {
        PlayerInputManager.movePerformed += OnMovePerformed;
        PlayerInputManager.moveCanceled += OnMoveCanceled;
        PlayerInputManager.jumpCanceled += OnJumpCut;

    }

    private void OnDisable()
    {
        PlayerInputManager.movePerformed -= OnMovePerformed;
        PlayerInputManager.moveCanceled -= OnMoveCanceled;
        PlayerInputManager.jumpCanceled -= OnJumpCut;
    }

    #endregion

    #region Checks & Gizmos
    public bool DetectLedges() 
    {
        if(ledgeRaysEnabled)
        {
            TopRayDetection();
            BottomRayDetection();
            return !topLedgeRayDetected && bottomLedgeRayDetected;
        }
        return false;


    }
    public bool IsGrounded() => Physics2D.BoxCast(transform.position, stats.groundCheckBoxSize, 0, -transform.up, stats.groundCastDistance, stats.whatIsGround); // GroundCheck
    //public bool IsWallDetected() => Physics2D.Raycast(transform.position, Vector2.right * facingDirection, wallCastDistance, whatIsWall);
    // IsWallDetectedOnSide() is now being used.
    public bool IsWallDetectedOnSide(int direction) => Physics2D.Raycast(transform.position, Vector2.right * direction, stats.wallCastDistance, stats.whatIsWall);


    public bool IsLedgeDetected() => DetectLedges();
    private void TopRayDetection()
    {
        float xStart = transform.position.x + stats.ledgeRaysPositionOffset.x;
        float yStart = transform.position.y + stats.ledgeRaysPositionOffset.y + stats.ledgeRaysSpacing / 2;

        topRayStartPosition = new Vector3(xStart,yStart);
        topRayDestination = new Vector3(xStart + stats.ledgeRaysDistance * facingDirection, yStart);

        topLedgeRayDetected = RayCastDetectWall(topRayStartPosition, stats.ledgeRaysDistance);
    }
    private void BottomRayDetection()
    {
        float xStart = transform.position.x + stats.ledgeRaysPositionOffset.x;
        float yStart = transform.position.y + stats.ledgeRaysPositionOffset.y - stats.ledgeRaysSpacing / 2;

        bottomRayStartPosition = new Vector2(xStart,yStart);
        bottomRayDestination = new Vector3(xStart + stats.ledgeRaysDistance * facingDirection, yStart);

        bottomLedgeRayDetected = RayCastDetectWall(bottomRayStartPosition, stats.ledgeRaysDistance);
    }

    private bool RayCastDetectWall(Vector2 startPosition, float distance)
    {
        Vector3 start = new Vector3(startPosition.x ,startPosition.y, 0);
        return Physics2D.Raycast(start, Vector2.right * facingDirection, distance, stats.whatIsWall);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position - transform.up * stats.groundCastDistance, stats.groundCheckBoxSize); // GroundCheck
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x + stats.wallCastDistance * facingDirection, transform.position.y)); // WallCheck

        // Ledge Detection
        if (ledgeRaysEnabled)
        {
            Gizmos.color = topLedgeRayDetected ? Color.green : Color.grey;
            Gizmos.DrawLine(topRayStartPosition, topRayDestination);
            Gizmos.color = bottomLedgeRayDetected ? Color.green : Color.grey;
            Gizmos.DrawLine(bottomRayStartPosition, bottomRayDestination);
        }

    }


    #endregion

    void OnGUI()
    {
        Vector3 point = Camera.main.WorldToScreenPoint(transform.position + offset);
        rect.x = point.x;
        rect.y = Screen.height - point.y - rect.height; // bottom left corner set to the 3D point
        GUI.Label(rect, stateMachine.currentState.ToString()); // display its name, or other string
    }
}