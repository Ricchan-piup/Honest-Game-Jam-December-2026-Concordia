using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private CinemachineCamera tableCamera;
    [SerializeField] private CuePuck playerPuck;
    [SerializeField] private ClickObject playerShopCursor;
    
    private PlayerState _currentState;
    private PlaceableItem _currentItemToBePlaced;
    
    private enum PlayerState
    {
        Playing,
        Shopping,
        PlacingItem
    }
    
    [SerializeField] private InputActionReference changeView;

    private void Start()
    {
        tableCamera.Priority = 1;
    }

    private void Update()
    {
        switch (_currentState)
        {
            case PlayerState.Playing:
            {
                if (changeView.action.ReadValue<Vector2>().y > 0.5f)
                {
                    EnterState(PlayerState.Shopping);
                    break;
                }
                playerPuck.HandleUpdate();
                break;
            }
            case PlayerState.Shopping:
            {   
                if (changeView.action.ReadValue<Vector2>().y < -0.5f)
                {
                    EnterState(PlayerState.Playing);
                    break;
                }
                playerShopCursor.HandleUpdate();
                break;
            }
            case PlayerState.PlacingItem:
            {
                if (!_currentItemToBePlaced) EnterState(PlayerState.Shopping);
                _currentItemToBePlaced.HandleUpdate();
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
                playerShopCursor.HandleFixedUpdate();
                break;
            }
            case PlayerState.PlacingItem:
            {
                if (!_currentItemToBePlaced) EnterState(PlayerState.Shopping);
                _currentItemToBePlaced.HandleFixedUpdate();
                break;
            }
        }
    }

    public void StartPlacingItem()
    {
        _currentState = PlayerState.Playing;
        tableCamera.Priority = 1;
    }

    private void EnterState(PlayerState newState)
    {
        _currentState = newState;
        switch (newState) 
        {
            case PlayerState.Playing:
            {
                tableCamera.Priority = 1;
                break;
            }

            case PlayerState.Shopping:
            {
                tableCamera.Priority = -1;
                break;
            }
            
            case PlayerState.PlacingItem:
            {
                tableCamera.Priority = 1;
                break;
            }
        }
    }
    
    public void BuyItem(GameObject item)
    {
        _currentItemToBePlaced = Instantiate(item).GetComponent<PlaceableItem>();
        EnterState(PlayerState.PlacingItem);
    }
}
