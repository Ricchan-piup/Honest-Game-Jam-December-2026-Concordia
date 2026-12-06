using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class SelectHole : MonoBehaviour
{
    private Camera _playerCamera;
    private Hole _currentTarget;
    private LayerMask clickableItemLayer;
    private PlayerController _playerController;

    private void Start()
    {
        _playerCamera = Camera.main;
        _playerController = GetComponent<PlayerController>();
        clickableItemLayer = LayerMask.GetMask("Hole");
    }

    public void HandleUpdate()
    {
        if (_currentTarget && Mouse.current.leftButton.wasPressedThisFrame)
        {
            _currentTarget.OnClick();
            _playerController.EnterState(PlayerController.PlayerState.Shopping);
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
                _currentTarget = hitInfo.collider.GetComponent<Hole>();
                _currentTarget.OnHoverEnter();
            }
        }
    }
    
    
    
}