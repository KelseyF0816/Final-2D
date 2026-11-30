using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _jump = 8f;

    private Rigidbody2D _body;
    private Collider2D _bodyCollider;
    private Animator _animator;
    private SpriteRenderer _sprite;
    private readonly RaycastHit2D[] _groundHits = new RaycastHit2D[8];

    private float _moveDirection;
    private bool _jumpRequested;
    private bool _facingLeft;
    private bool _isGrounded;

    private static readonly int Moving = Animator.StringToHash("Moving");
    private static readonly int Grounded = Animator.StringToHash("Grounded");
    private static readonly int KickTrigger = Animator.StringToHash("Kick");

    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _bodyCollider = GetComponent<Collider2D>();
        _animator = GetComponent<Animator>();
        _sprite = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        _moveDirection = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            _moveDirection -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            _moveDirection += 1f;

        bool kicking = _animator.GetCurrentAnimatorStateInfo(0).IsName("Kick");
        if (!kicking && _moveDirection != 0f)
        {
            _facingLeft = _moveDirection < 0f;
            _sprite.flipX = _facingLeft;
        }

        _isGrounded = CheckGround();
        if (_isGrounded && (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)))
            _jumpRequested = true;

        _animator.SetBool(Moving, _moveDirection != 0f);
        _animator.SetBool(Grounded, _isGrounded && !_jumpRequested);

        if (!kicking && Input.GetKeyDown(KeyCode.Space))
            Kick();
    }

    private void FixedUpdate()
    {
        Vector2 velocity = _body.linearVelocity;
        velocity.x = _moveDirection * _speed;
        if (_jumpRequested && CheckGround())
            velocity.y = _jump;
        _jumpRequested = false;
        _body.linearVelocity = velocity;
    }

    private bool CheckGround()
    {
        if (_bodyCollider == null || _body.linearVelocity.y > 0.1f)
            return false;

        var filter = new ContactFilter2D { useTriggers = false };
        int count = _bodyCollider.Cast(Vector2.down, filter, _groundHits, 0.06f);
        for (int i = 0; i < count; i++)
        {
            RaycastHit2D hit = _groundHits[i];
            if (hit.normal.y > 0.55f && hit.collider.CompareTag("Ground"))
                return true;
        }
        return false;
    }

    private void Kick()
    {
        _animator.SetTrigger(KickTrigger);
    }

    // Called by the Kick clip when the foot is extended.
    private void EnableKickHitbox()
    {
        if (!isActiveAndEnabled)
            return;

        GameObject hitbox = _facingLeft ? _kickLeft : _kickRight;
        if (hitbox != null)
            hitbox.SetActive(true);
    }

    private void OnDisable()
    {
        _moveDirection = 0f;
        _jumpRequested = false;
        if (_body != null)
            _body.linearVelocity = new Vector2(0f, _body.linearVelocity.y);
        if (_kickLeft != null)
            _kickLeft.SetActive(false);
        if (_kickRight != null)
            _kickRight.SetActive(false);
    }
}
