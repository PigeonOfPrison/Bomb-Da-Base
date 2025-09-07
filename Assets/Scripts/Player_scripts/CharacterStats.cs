using System;
using UnityEditor.EditorTools;
using UnityEngine;

// TODO : Add an array for attack recoils on hit for melee;
// TODO : Add an array for inertion time, since all atack movements take different amounts of time
// (less time for quick attacks, more time for heavies)

[CreateAssetMenu(fileName = "CharacterStats", menuName = "Character/Stats")]
public class CharacterStats : ScriptableObject
{
    #region Movement
    [Header(" Movement ")]
    [SerializeField] private float _moveSpeed = 8f;
    [SerializeField] private float _airMoveSpeed = 8f;
    [SerializeField] private float _fallSpeedMultiplier = 1;
    [Tooltip("Minimum value from which the horizontal input starts getting read"), Range(0.1f, 0.9f)]
    [SerializeField] private float _horizontalDeadZoneThreshold = 0.1f;
    [Tooltip("Minimum value from which the vertical input starts getting read. Also effects velocity due to gravity"), Range(0.1f, 0.9f)]
    [SerializeField] private float _verticalDeadZoneThreshold = 0.2f;
    [SerializeField] private bool _canMove = true;

    public float moveSpeed => _moveSpeed;
    public float airMoveSpeed => _airMoveSpeed;
    public float fallSpeedMultiplier => _fallSpeedMultiplier;
    public float xThreshold => _horizontalDeadZoneThreshold;
    public float yThreshold => _verticalDeadZoneThreshold;
    public bool canMove => _canMove;
    #endregion


    //public int moveDirection { get; private set; }
    //[SerializeField] private float _maxFallSpeed = 50; public float maxFallSpeed { get => _maxFallSpeed; }
    // To be implemented...
    #region Jumps
    [Header("Jumps")]
    [SerializeField] private float _jumpForce = 15;
    [SerializeField] private bool _canJump = true;
    [Tooltip("Reduces the velocity in y axis to this percentage of the current velocity")]
    [SerializeField] float _jumpCutMultiplier = 0.6f;
    [SerializeField] private bool _canJumpCut = false;
    [SerializeField] private float _doubleJumpForce = 15;
    [SerializeField] public bool _canDoubleJump; public bool canDoubleJump { get => _canDoubleJump; set => _canDoubleJump = value; }
    [HideInInspector] public bool willDoubleJump;
    [SerializeField] private float _wallJumpForce = 5f;
    [Tooltip("Duration for which the horizontal movement is locked for after wall jump. Kepp 0 if not using physics movements")]
    [SerializeField] private float _wallJumpLock = 0;

    public float jumpForce => _jumpForce;
    public bool canJump => _canJump;
    public float jumpCutMultiplier => _jumpCutMultiplier;
    public bool canJumpCut => _canJumpCut;
    public float doubleJumpForce => _doubleJumpForce;
    public float wallJumpForce => _wallJumpForce;
    public float wallJumpLock => _wallJumpLock;
    #endregion



    #region 
    [Header("Crouch")]
    [SerializeField] float _crouchMoveSpeed = 4f;
    [Tooltip("Disable's this collider when crouching to reduce height.")]
    [SerializeField] Collider2D _onCrouchDisableCollider;
    [SerializeField] private Vector2 _ceilCheckBoxSize = new(0.05f, 0.02f);
    [SerializeField] private float _ceilCastDistance = 0.5f;
    [SerializeField] private LayerMask _whatIsCeil = default;
    [SerializeField] bool _canCrouch = false;

    public float crouchMoveSpeed => _crouchMoveSpeed;
    public Collider2D onCrouchDisableCollider => onCrouchDisableCollider;
    public Vector2 ceilCheckBoxSize => _ceilCheckBoxSize;
    public float ceilCastDistance => _ceilCastDistance;
    public LayerMask whatIsCeil => _whatIsCeil;
    public bool canCrouch => _canCrouch;
    #endregion


    #region WallSlide
    [Header("Wall Slide")]
    [SerializeField] public float _wallSlideSpeed = 2f;
    [SerializeField] public bool _canWallSlide;

    public float wallSlideSpeed { get => _wallSlideSpeed; }
    public bool canWallSlide { get => _canWallSlide; }
    #endregion


    #region Dash
    [Header(" Dash ")]
    [Tooltip("Speed while Dashing. Won't add up with the movement speed")]
    [SerializeField] private float _dashSpeed = 25;
    [SerializeField] private float _dashDuration = 0.15f;
    [SerializeField] private float _dashCooldown = 1;
    [SerializeField] private bool _canDash = true;

    public float dashSpeed { get => _dashSpeed; private set => _dashSpeed = value; }
    public float dashDuration { get => _dashDuration; private set => _dashDuration = value; }
    public float dashCooldown { get => _dashCooldown; private set => _dashCooldown = value; }
    public bool canDash { get => _canDash; private set => _canDash = value; }
    #endregion


    #region Buffer Times
    [Header(" Buffer Time")]
    [Tooltip("Jump Buffer allows the user to jump slightly before landing. ")]
    [SerializeField] private float _jumpBuffer = 0.2f;
    private float _jumpBufferCounter;
    [Tooltip("Allows the user to perform jump for a small duration after they have left the platform")]
    [SerializeField] private float _coyoteTime = 0.2f;

    public float jumpBuffer { get => _jumpBuffer; }
    public float jumpBufferCounter { get => _jumpBufferCounter; set => _jumpBufferCounter = value; }
    public float coyoteTime { get => _coyoteTime; }
    #endregion


    #region Physics
    [Header("Movement Physics (Currently Unimplemented)")]
    [Tooltip("This will cap at the player movement speed filled above")]
    [SerializeField] private float _acceleration = 50f;
    [SerializeField] private float _deceleration = 60f;

    [SerializeField] private float _velocityPower = 1;
    [SerializeField] private bool _canApplyPhysicsMovements = false;

    public float acceleration { get => _acceleration; }
    public float deceleration { get => _deceleration; }
    public float velocityPower { get => _velocityPower; }
    public bool canApplyPhysicsMovements { get => _canApplyPhysicsMovements; }
    #endregion


    #region Collisions
    [Header(" Ground Collision ")]
    [SerializeField] private LayerMask _whatIsGround;
    [SerializeField] private Vector2 _groundCheckBoxSize = new(0.05f, 0.02f);
    [SerializeField] private float _groundCastDistance = 0.5f;

    public LayerMask whatIsGround => _whatIsGround;
    public Vector2 groundCheckBoxSize => _groundCheckBoxSize;
    public float groundCastDistance => _groundCastDistance;


    [Header(" Wall Collision ")]
    [SerializeField] private LayerMask _whatIsWall;
    [SerializeField] private float _wallCastDistance = 0.3f;

    public LayerMask whatIsWall { get => _whatIsWall; }
    public float wallCastDistance { get => _wallCastDistance; }


    [Header(" Ledge Rays Parameters ")]
    [Tooltip("Use Gizmos for More Details")]
    [SerializeField] private float _ledgeRaysDistance = 0.4f;
    [SerializeField] private float _ledgeRaysSpacing = 0.05f;
    [SerializeField] private Vector3 _ledgeRaysPositionOffset = new(0.1f, 0.5f, 0);
    [Tooltip("Enabling this will allow for lege grabbing and hanging")]
    [SerializeField] private bool _ledgeRaysEnabled = true;

    public float ledgeRaysDistance => _ledgeRaysDistance;
    public float ledgeRaysSpacing => _ledgeRaysSpacing;
    public Vector3 ledgeRaysPositionOffset => _ledgeRaysPositionOffset;
    public bool ledgeRaysEnabled => _ledgeRaysEnabled;
    #endregion


    #region Attacks
    [Header(" Attack Settings ")]
    [Tooltip("The attack damage and the amount of character displacement while attacking. Negative for recoil movement. Fill one for each combo attack in order")]
    [SerializeField] private AttackData[] _attacks = new AttackData[3];
    [SerializeField] private float _comboWindow = 0.2f;
    [Tooltip("The short interval in which the player moves while attacking")]
    [SerializeField] private float _inertionTime = 0.1f;
    [SerializeField] private bool _canAttack = false;

    public float comboWindow => _comboWindow;
    public float inertionTime => _inertionTime;
    public AttackData[] attacks => _attacks;
    public bool canAttack => _canAttack;
    #endregion


    #region Animations
    [Tooltip("The name of the animations you are using")]
    [Header("Animations")]
    public string idleAnim = "player_idle";
    public string moveAnim = "player_running";
    public string jumpAnim = "player_jumping";
    public string fallAnim = "player_falling";
    public string wallSlideAnim = "player_wallSliding";
    [Tooltip("will use normal jumping animation by default")]
    public string wallJumpAnim = "player_wallJumping";
    [Tooltip("will use normal jumping animation by default")]
    public string doubleJumpAnim = "player_doubleJumping";
    public string hit = "player_hit";
    public string dashAnim = "player_dashing";
    //[Tooltip("Name you attack animations as follows : player_attack_0 and so on. Attacks animation will be shown according to the order given above in attack details")]
    //public string attackAnim;
    // [SerializeField] private int _number_of_attacks; public int number_of_attacks { get => _number_of_attacks; }
    #endregion


    #region Particle Effects (Optional)
    [Header("Particle Effects (Optional)")]
    [SerializeField] public ParticleSystem _dust;
    [SerializeField] public ParticleSystem land;

    //public ParticleSystem dust => _dust;
    #endregion
}


[Serializable]
public class AttackData
{
    [Tooltip("Damage dealt by this attack")]
    public float damage = 10f;
    public float displacement = 0f;
    public float duration = 0.2f;
    public float recoveryTime = 0.1f;
    public String animationName = "player_attack";
}