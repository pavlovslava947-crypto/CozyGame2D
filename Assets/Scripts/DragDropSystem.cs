using UnityEngine;
using UnityEngine.InputSystem;

public class DragDropSystem : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private Collider2D _col;
    [SerializeField] private float _speed = 1f;
    [SerializeField] private float _lerpSpeed = 2f;
    [SerializeField] private InputAction _action;
    [SerializeField] private LayerMask _ignoreWhileDragging;
    [SerializeField] private float _soundCooldown = 0.15f;
    [SerializeField] private float _minImpactForce = 1.5f;
    [SerializeField] private float _maxImpactForce = 10f;
    private float _lastSoundTime;
    private bool _doMove;
    private Camera _cam;
    private LayerMask _defaultExcludeLayers;
    private bool _isDragging;
    private Vector2 _dragScale = new Vector2(2.32f, 2.4409f);
    private Vector2 _dropScale = new Vector2(3.32f, 3.4409f);

    private void Awake()
    {
        _cam = Camera.main;
        _defaultExcludeLayers = _col.excludeLayers;
    }

    private void OnEnable()
    {
        _action.Enable();
        _action.performed += OnPerformed;
        _action.canceled += OnCancel;
    }
    private void OnDisable()
    {
        _action.Disable();
        _action.performed -= OnPerformed;
        _action.canceled -= OnCancel;
    }

    private void FixedUpdate()
    {
        if (!_doMove) return;

        Vector2 targetWorldPoint = GetWorldMousePoint();

        Vector2 dir = targetWorldPoint - _rb.position;

        _rb.linearVelocity = dir * _speed;
    }

    private void Update()
    {
        Vector2 targetScale = _isDragging ? _dragScale : _dropScale;

        transform.localScale = Vector2.Lerp(transform.localScale, targetScale, _lerpSpeed * Time.deltaTime);
    }

    private void OnPerformed(InputAction.CallbackContext context)
    {
        Vector2 targetWorldPoint = GetWorldMousePoint();

        if (_col.OverlapPoint(targetWorldPoint))
        {
            _doMove = true;
            _isDragging = true;
            _col.excludeLayers = _ignoreWhileDragging;
        }
    }

    private void OnCancel(InputAction.CallbackContext context)
    {
        _doMove = false;
        _isDragging = false;
        _col.excludeLayers = _defaultExcludeLayers;
    }

    private Vector2 GetWorldMousePoint()
    {
        Vector2 screenPos = Pointer.current.position.ReadValue();
        return _cam.ScreenToWorldPoint(new Vector2(screenPos.x, screenPos.y));
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (Time.time - _lastSoundTime < _soundCooldown) return;

        float impactForce = collision.relativeVelocity.magnitude;
        if (impactForce < _minImpactForce) return;

        _lastSoundTime = Time.time;

        AudioController.Instance.RandomPitch(0.85f, 1.15f);
        AudioController.Instance.PlaySound("Стекло");
    }
}
