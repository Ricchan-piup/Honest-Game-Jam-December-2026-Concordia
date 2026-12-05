using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class ShopItem : MonoBehaviour
{
    [SerializeField] private GameObject placeableItemPreview;
    [SerializeField] private String itemName;
    [SerializeField] private float hoverScale;
    private Transform _meshTransform;
    private float _initialScale;
    

    [SerializeField] private UnityEvent<GameObject> onClick;

    public void Start()
    {
        _meshTransform = transform.parent.GetComponentInChildren<MeshRenderer>().transform;
        _initialScale = _meshTransform.localScale.x;
        Debug.Log(transform);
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
        Debug.Log(placeableItemPreview);
        onClick?.Invoke(placeableItemPreview);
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
}

