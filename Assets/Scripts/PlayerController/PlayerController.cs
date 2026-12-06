using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private CinemachineCamera tableCamera;
    [SerializeField] private CuePuck playerPuck;
    private ClickObject _playerShopCursor;
    private SelectHole _holeSelector;
    
    private PlayerState _currentState;

    [SerializeField] private GameObject bumperPrefab;
    private PlaceableItem _itemToBePlacedInstance;
    
    public enum PlayerState
    {
        Playing,
        Shopping,
        PlacingItem,
        ChoosingHole,
        GameOver
    }
    
    [SerializeField] private InputActionReference changeView;
    [SerializeField] private InputActionReference restartGame;

    private void Start()
    {
        tableCamera.Priority = 1;
        _playerShopCursor = GetComponent<ClickObject>();
        _holeSelector = GetComponent<SelectHole>();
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
                _playerShopCursor.HandleUpdate();
                break;
            }
            case PlayerState.PlacingItem:
            {
                if (!_itemToBePlacedInstance) EnterState(PlayerState.Shopping);
                _itemToBePlacedInstance.HandleUpdate();
                break;
            }
            case PlayerState.ChoosingHole:
            {
                _holeSelector.HandleUpdate();
                break;
            }
            case PlayerState.GameOver:
            {
                if (restartGame.action.WasPressedThisFrame())
                {
                    string currentSceneName = SceneManager.GetActiveScene().name;
                    SceneManager.LoadScene(currentSceneName);
                }
                break;
            }
        }
    }
    
    
    private void FixedUpdate()
    {
        if (scoreManager.CheckGameOver()) EnterState(PlayerState.GameOver);
        
        switch (_currentState)
        {
            case PlayerState.Playing:
            {
                playerPuck.HandleFixedUpdate();
                break;
            }
            case PlayerState.Shopping:
            {
                _playerShopCursor.HandleFixedUpdate();
                break;
            }
            case PlayerState.PlacingItem:
            {
                if (!_itemToBePlacedInstance) EnterState(PlayerState.Shopping);
                _itemToBePlacedInstance.HandleFixedUpdate();
                break;
            }
            case PlayerState.ChoosingHole:
            {
                _holeSelector.HandleFixedUpdate();
                break;
            }
            case PlayerState.GameOver:
            {
                break;
            }
        }
    }

    public void StartPlacingItem()
    {
        _currentState = PlayerState.Playing;
        tableCamera.Priority = 1;
    }

    public void EnterState(PlayerState newState)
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

            case PlayerState.ChoosingHole:
            {
                tableCamera.Priority = 1;
                break;
            }
            case PlayerState.GameOver:
            {
                break;
            }
        }
    }
    
    public void BuyItem(ShopItem shopItem)
    {
        if (shopItem.price > scoreManager.GetScore()) return;
        
        scoreManager.SetScore(scoreManager.GetScore() - shopItem.price);
        shopItem.IncreasePrice();
        switch (shopItem.itemType)
        {
            case ShopItem.ShopItemType.Bumper :
            {
                _itemToBePlacedInstance = Instantiate(bumperPrefab).GetComponent<PlaceableItem>();
                EnterState(PlayerState.PlacingItem);
                break;
            }

            case ShopItem.ShopItemType.HoleUpgrade:
            {
                EnterState(PlayerState.ChoosingHole);
                break;
            }
        }
    }
}
