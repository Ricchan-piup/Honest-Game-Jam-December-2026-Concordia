using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlaceableItem : MonoBehaviour
{
    private Camera _playerCamera;
    private LayerMask _tableSurfaceLayer;
    [SerializeField] private GameObject itemToBeSpawned;
    void Start()
    {
        _playerCamera = Camera.main;
        _tableSurfaceLayer = LayerMask.GetMask("TableSurface");
    }

    // Update is called once per frame
    public void HandleUpdate()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Instantiate(itemToBeSpawned, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }

    public void HandleFixedUpdate()
    {
        var direction = _playerCamera.ScreenPointToRay(Mouse.current.position.ReadValue()).direction*10000f;
        
        Debug.DrawRay(_playerCamera.transform.position, direction);
        
        if (!Physics.Raycast(_playerCamera.transform.position, direction, out var hitInfo, 10000f, _tableSurfaceLayer))
        {
            Debug.Log("Not hitting!");
            return;
        }
        transform.position = hitInfo.point;
    }
}
