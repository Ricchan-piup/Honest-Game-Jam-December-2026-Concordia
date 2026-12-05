using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private CinemachineCamera tableCamera;
    [SerializeField] private CuePuck playerPuck;
    
    private PlayerState _currentState;
    
    private enum PlayerState
    {
        Playing,
        Shopping,
        PlacingItem
    }
    
    [SerializeField] private InputActionReference changeView;
    
    private void Update()
    {
        switch (_currentState)
        {
            case PlayerState.Playing:
            {
                playerPuck.HandleUpdate();
                if (changeView.action.ReadValue<Vector2>().y > 0.5f)
                {
                    _currentState = PlayerState.Shopping;
                    tableCamera.Priority = -1;
                }
                break;
            }
            case PlayerState.Shopping:
            {
                if (changeView.action.ReadValue<Vector2>().y < -0.5f)
                {
                    _currentState = PlayerState.Playing;
                    tableCamera.Priority = 1;
                }
                break;
            }
            case PlayerState.PlacingItem:
            {
                break;
            }
        }
    }
    
    
    private void FixedUpdate()
    {
        switch (_currentState)
        {
            case PlayerState.Playing:
            {
                playerPuck.HandleFixedUpdate();
                break;
            }
            case PlayerState.Shopping:
            {
                break;
            }
            case PlayerState.PlacingItem:
            {
                break;
            }
        }
    }
    
    
}
