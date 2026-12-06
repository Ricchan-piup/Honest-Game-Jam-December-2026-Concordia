using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class ShopItem : MonoBehaviour
{
    [SerializeField] private TextMeshPro priceLabel;
    [SerializeField] private TextMeshPro descLabel;
    public int price;
    public ShopItemType itemType;
    [SerializeField] private float hoverScale;
    [SerializeField] private String description;
    private Transform _meshTransform;
    private float _initialScale;

    
    public enum ShopItemType
    {
        Bumper,
        HoleUpgrade,
        HoleToken,
        HoleScore,
        HoleMultiplier,
        AddToken,
    };
    private UnityEvent<ShopItem> _onPurchase = new UnityEvent<ShopItem>();

    public void Start()
    {
        _meshTransform = transform.parent.GetComponentInChildren<MeshRenderer>().transform;
        _initialScale = _meshTransform.localScale.x;
        Debug.Log(transform);
        
        if (!Camera.main)
        {
            Debug.LogError("player has not loaded yet");
            return;
        }
        var playerController = Camera.main.GetComponent<PlayerController>();
        _onPurchase.AddListener(playerController.BuyItem);
    }
    
    public void OnHoverEnter()
    {
        StopAllCoroutines();
        StartCoroutine(HoverAnimation(_meshTransform.localScale.x, hoverScale));
    }

    public void OnHoverExit()
    {
        StopAllCoroutines();
        StartCoroutine(HoverAnimation(_meshTransform.localScale.x, _initialScale));
    }
    
    public void OnClick()
    {   
        _onPurchase?.Invoke(this);
    }

    private IEnumerator HoverAnimation(float initialScale, float targetScale)
    {
        var progress = 0f;
        while (progress < 1)
        {
            var newScale = Mathf.Lerp(initialScale, targetScale, progress);
            _meshTransform.localScale = new Vector3(newScale, newScale, newScale);
            progress += Time.deltaTime / 0.2f;
            yield return new WaitForFixedUpdate();
        }
        _meshTransform.localScale = new Vector3(targetScale, targetScale, targetScale);
    }

    public void IncreasePrice()
    {
        price += 5;
    }
}

