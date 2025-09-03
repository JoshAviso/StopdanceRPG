using System;
using System.Collections;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Diagnostics;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    #region Input
    [Header("Input")]
    [SerializeReference] private InputActionReference _xMoveInput;
    [SerializeReference] private InputActionReference _zMoveInput;
    [SerializeReference] private InputActionReference _jumpInput;
    [SerializeReference] private InputActionReference _sprintInput;
    [SerializeReference] private InputActionReference _xLookInput;
    [SerializeReference] private InputActionReference _yLookInput;
    [SerializeReference] private InputActionReference _attackInput;
    [SerializeReference] private InputActionReference _skillInput;
    #endregion Input

    #region Movement Settings
    [Header("Movement Settings")]
    [SerializeField] private float _walkSpeed;
    [SerializeField] private float _airStrafeSpeed;
    [SerializeField] private float _sprintMult;
    [SerializeField] private float _fallForce;
    [SerializeField] private float _jumpForce;
    [SerializeField] private float _jumpTime;
    [SerializeField] private float _jumpCooldown;
    [SerializeField] private LayerMask _groundLayerMask;
    [SerializeField] private float _groundCheckDistance;
    #endregion Movement Settings

    #region Look Settings
    [Header("Look Settings")]
    [SerializeField] private float _xLookSpeed;
    [SerializeField] private float _bodyLookFollowSpeed;
    [SerializeField] private float _yLookSpeed;
    [SerializeField] private float _maxYLookAngle;
    #endregion Look Settings

    #region Combat Settings
    [Header("Combat Settings")]
    [SerializeField] private bool _toggleSkill;
    [SerializeField] private float _attackCooldown;
    [SerializeField] private float _attackHitboxTiming;
    [SerializeField] private float _timeSlowdownMult;
    #endregion Combat Settings

    void Update()
    {
        ReadInput();
        ProcessAttack(_attackPressed);
        ProcessSkill(_skillPressed);
        UpdateAnimator(new(_xMove, _zMove), _sprintPressed, _isJumping, _isGrounded);
        ProcessLook(new (_xLook, _yLook), Time.unscaledDeltaTime);
    }
    void FixedUpdate()
    {
        ProcessJump(_jumpPressed, Time.fixedDeltaTime);
        ProcessMove(new(_xMove, _zMove), _sprintPressed, Time.fixedDeltaTime);
        ProcessBodyLook(Time.fixedDeltaTime);
    }

    #region Action Processing

    #region Input Handling
    private float _xMove, _zMove, _xLook, _yLook;
    private bool _jumpPressed, _sprintPressed, _attackPressed, _skillPressed;
    private void ReadInput()
    {
        if (_xMoveInput) _xMove = _xMoveInput.action.ReadValue<float>();
        if (_zMoveInput) _zMove = _zMoveInput.action.ReadValue<float>();
        if (_jumpInput) _jumpPressed = _jumpInput.action.IsInProgress();
        if (_sprintInput) _sprintPressed = _sprintInput.action.IsInProgress();
        if (_xLookInput) _xLook = _xLookInput.action.ReadValue<float>();
        if (_yLookInput) _yLook = _yLookInput.action.ReadValue<float>();
        if (_attackInput) _attackPressed = _attackInput.action.IsInProgress();
        if (_skillInput) _skillPressed = _skillInput.action.IsInProgress();
    }
    private bool _isGrounded { get {
        Vector3 startPos = transform.position; startPos.y += 0.5f;
        return Physics.Raycast(new(startPos, Vector3.down), _groundCheckDistance + 0.5f, _groundLayerMask); } }
    #endregion Input Handling

    #region Move Processing
    private Rigidbody _rigidbody = null;
    private void ProcessMove(Vector2 move, bool sprintPressed, float deltaTime)
    {
        Vector3 moveDir = move.x * _cameraRig.transform.right + move.y * _cameraRig.transform.forward;
        moveDir.y = 0;
        moveDir.Normalize();

        float moveMult = deltaTime * _rigidbody.mass * (_isGrounded || _isJumping ? _walkSpeed : _airStrafeSpeed) * (sprintPressed && _canSprint ? _sprintMult : 1f);

        _rigidbody.linearVelocity = new(0, _rigidbody.linearVelocity.y, 0);
        _rigidbody.AddForce(moveDir * moveMult, ForceMode.Impulse);
    }
    private bool _canSprint { get { return true; } }
    #endregion Move Processing

    #region Jump Processing
    private float _endTimeOfJump = 0; private float _nextJumpEarliestTime = 0;
    private void ProcessJump(bool jumpPressed, float deltaTime)
    {
        // LogUtils.Log(this, $"Jump: {jumpPressed}, IsJumping: {_isJumping}, Grounded: {_isGrounded}, CanJump: {_canJump}, NextJumpEarliestTime: {_nextJumpEarliestTime}, EndTimeOfJump: {_endTimeOfJump}");

        if (!jumpPressed && _isJumping) CancelJump();
        if (!_isJumping) ApplyFallForce(deltaTime);
        if (jumpPressed && _canJump) DoJump(deltaTime);
    }
    private void DoJump(float deltaTime)
    {
        float jumpForce = deltaTime * _jumpForce * _rigidbody.mass;

        _rigidbody.linearVelocity = new(_rigidbody.linearVelocity.x, 0, _rigidbody.linearVelocity.z);
        _rigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

        // Logic for first jump (ie. leaving the ground)
        if (!_isJumping)
        {
            _endTimeOfJump = Time.time + _jumpTime;
            _nextJumpEarliestTime = _endTimeOfJump + _jumpCooldown;
        }
    }
    private void CancelJump()
    {
        _rigidbody.linearVelocity = new(_rigidbody.linearVelocity.x, 0, _rigidbody.linearVelocity.z);
        _endTimeOfJump = Time.time;
        _nextJumpEarliestTime = _endTimeOfJump + _jumpCooldown;
    }
    private void ApplyFallForce(float deltaTime)
    {
        float fallAmt = deltaTime * _rigidbody.mass * -_fallForce;
        _rigidbody.AddForce(fallAmt * Vector3.down, ForceMode.Impulse);
    }

    private bool _canJump { get { return _isJumping || (_isGrounded && Time.time > _nextJumpEarliestTime); } }
    private bool _isJumping { get { return Time.time <= _endTimeOfJump; } }
    #endregion Jump Processing

    #region Look Processing
    [SerializeField] private GameObject _cameraRig;
    private float _currentLookY = 0; private float _currentCamLookX = 0;
    private void ProcessLook(Vector2 look, float deltaTime)
    {
        float xLook = look.x * _xLookSpeed * deltaTime;
        float yLook = -look.y * _yLookSpeed * deltaTime;
        _currentLookY += yLook; _currentCamLookX += xLook;
        _currentLookY = Mathf.Clamp(_currentLookY, -_maxYLookAngle, _maxYLookAngle);
        if(_currentCamLookX > 180) _currentCamLookX = -180 + (_currentCamLookX % 180);
        if(_currentCamLookX < -180) _currentCamLookX = 180 + (_currentCamLookX % 180);

        if (_cameraRig)
        {
            _cameraRig.transform.localRotation = Quaternion.Euler(_currentLookY, _currentCamLookX - _currentBodyLookX, 0);
        }
    }
    private float _currentBodyLookX = 0;
    private void ProcessBodyLook(float deltaTime)
    {
        float delta = _bodyLookFollowSpeed * deltaTime;
        float angleDifference = Mathf.DeltaAngle(_currentBodyLookX, _currentCamLookX);

        if (Mathf.Abs(angleDifference) > 0.01f)
        {
            _currentBodyLookX = Mathf.MoveTowardsAngle(_currentBodyLookX, _currentCamLookX, delta);
        }

        transform.localRotation = Quaternion.Euler(0, _currentBodyLookX, 0);
    }
    #endregion Look Processing

    #region Attack Processing 
    [SerializeField] private GameObject _attackHitbox;
    private float _nextAttackEarliestTiming = 0;
    private void ProcessAttack(bool attackPressed)
    {
        if (!_canAttack) return;
        if (!attackPressed) return;
        _attackHitbox.SetActive(true);
        _nextAttackEarliestTiming = Time.time + _attackCooldown;
        StartCoroutine(DelayedDisableHitbox(_attackHitboxTiming));
    }
    private IEnumerator DelayedDisableHitbox(float delay) { yield return new WaitForSeconds(delay); _attackHitbox.SetActive(false); }
    private bool _canAttack { get { return _attackHitbox != null && Time.time >= _nextAttackEarliestTiming;}}
    #endregion Attack Processing

    #region Skill Processing
    [SerializeField] private GameObject _skillUI;
    private bool _skillMenuActive { get { return _skillUI && _skillUI.activeSelf; } }
    private void ProcessSkill(bool skillPressed)
    {
        if (!_skillUI) return;
        if (skillPressed)
        {
            if (_skillMenuActive) return;
            _skillUI.SetActive(true);
            GameUtils.SetTimescale(_timeSlowdownMult, 10f);
        }
        else
        {
            _skillUI.SetActive(false);
            GameUtils.SetTimescale(1.0f, 10f);
        }
    }
    #endregion Skill Processing

    #region Animation
    private Animator _animator = null;
    private void UpdateAnimator(Vector2 move, bool isRunning, bool isJumping, bool isGrounded)
    {
        // TODO : Fix calculation
        float bodyXMove = move.x; float bodyZMove = move.y;

        // Calc movement with respect to the body's orientation
        // float camXMove = Vector3.Dot(new(move.x, 0, 0), _cameraRig.transform.right);
        // float camZMove = Vector3.Dot(new(0, 0, move.y), _cameraRig.transform.forward);

        // float bodyXMove = Vector3.Dot(new(camXMove, 0, 0), transform.right);
        // float bodyZMove = Vector3.Dot(new(0, 0, camZMove), transform.forward);

        bool isAirborne = isJumping || !isGrounded;
        bool isWalking = !isRunning && !isJumping && !isAirborne && Mathf.Abs(move.sqrMagnitude) > 0;

        _animator.SetFloat("XMove", bodyXMove);
        _animator.SetFloat("ZMove", bodyZMove);
        _animator.SetBool("IsWalking", isWalking);
        _animator.SetBool("IsRunning", isRunning && !isAirborne);
        _animator.SetBool("IsJumping", isJumping);
        _animator.SetBool("IsAirborne", isAirborne);
    }
    #endregion Animation

    #endregion Action Processing

    #region Setup
    void Start()
    {
        SetControlling(true);

        _rigidbody = GetComponent<Rigidbody>();
        _animator = GetComponentInChildren<Animator>();

        if(_attackHitbox) _attackHitbox.SetActive(false);
        if(_skillUI) _skillUI.SetActive(false);
    }
    void OnEnable()
    {
        SetControlling(true);
    }
    void OnDisable()
    {
        SetControlling(false);
    }
    #endregion

    public void SetControlling(bool isControlling)
    {
        if (isControlling)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            _xMoveInput?.action.Enable();
            _zMoveInput?.action.Enable();
            _jumpInput?.action.Enable();
            _sprintInput?.action.Enable();
            _xLookInput?.action.Enable();
            _yLookInput?.action.Enable();
            _attackInput?.action.Enable();
            _skillInput?.action.Enable();
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            _xMoveInput?.action.Disable();
            _zMoveInput?.action.Disable();
            _jumpInput?.action.Disable();
            _sprintInput?.action.Disable();
            _xLookInput?.action.Disable();
            _yLookInput?.action.Disable();
            _attackInput?.action.Disable();
            _skillInput?.action.Disable();
        }
    }
}
