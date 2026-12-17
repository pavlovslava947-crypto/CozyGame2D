using UnityEngine;
using UnityEngine.InputSystem;

public class DragDropSystem : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private Collider2D _col;
    [SerializeField] private float _speed = 1f;
    [SerializeField] private InputAction _action;
    [SerializeField] private LayerMask _ignoreWhileDragging;

    private bool _doMove;
    private Camera _cam;
    private LayerMask _defaultExcludeLayers;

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

    private void OnPerformed(InputAction.CallbackContext context)
    {
        Vector2 targetWorldPoint = GetWorldMousePoint();

        if (_col.OverlapPoint(targetWorldPoint))
        {
            _doMove = true;
            _col.excludeLayers = _ignoreWhileDragging;
        }

    }

    private void OnCancel(InputAction.CallbackContext context)
    {
        _doMove = false;
        _col.excludeLayers = _defaultExcludeLayers;
    }

    private Vector2 GetWorldMousePoint()
    {
        Vector2 screenPos = Pointer.current.position.ReadValue();
        return _cam.ScreenToWorldPoint(new Vector2(screenPos.x, screenPos.y));
    }
}
