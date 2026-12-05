using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class ClickObject : MonoBehaviour
{
    private Camera _playerCamera;
    private ShopItem _currentTarget;
    [SerializeField] private LayerMask clickableItemLayer;

    private void Start()
    {
        _playerCamera = Camera.main;
    }

    public void HandleUpdate()
    {
        if (_currentTarget && Mouse.current.leftButton.wasPressedThisFrame)
        {
            _currentTarget.OnClick();
        }
    }

    public void HandleFixedUpdate()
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
                _currentTarget = hitInfo.collider.GetComponent<ShopItem>();
                _currentTarget.OnHoverEnter();
            }
        }
        

    }
    
}
