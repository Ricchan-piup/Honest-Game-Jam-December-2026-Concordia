using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class ClickObject : MonoBehaviour
{
    private Camera _playerCamera;
    private Clickable _currentTarget;
    [SerializeField] private LayerMask clickableItemLayer;

    private void Start()
    {
        _playerCamera = Camera.main;
    }

    void Update()
    {
        if (_currentTarget && Mouse.current.leftButton.wasPressedThisFrame)
        {
            _currentTarget.OnClick();
        }
    }

    private void FixedUpdate()
    {
        var direction = _playerCamera.ScreenPointToRay(Mouse.current.position.ReadValue()).direction;
        if (!Physics.Raycast(transform.position, direction, out var hitInfo, 100f, clickableItemLayer))
        {
            if (_currentTarget)
            {
                _currentTarget.OnHoverExit();
                _currentTarget = null;
            }
        }
        else
        {
            if (!_currentTarget)
            {
                _currentTarget = hitInfo.collider.GetComponent<Clickable>();
                _currentTarget.OnHoverEnter();
            }
        }
        

    }
}
