using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Clickable : MonoBehaviour
{
    [SerializeField] private String itemName;
    [SerializeField] private float hoverScale;
    private Transform _meshTransform;
    private float _initialScale;

    public void Start()
    {
        _meshTransform = transform.parent.GetComponentInChildren<MeshRenderer>().transform;
        _initialScale = _meshTransform.localScale.x;
        Debug.Log(transform);
    }
    
    public void OnHoverEnter()
    {
        Debug.Log("Hover enter " + itemName);
        StopAllCoroutines();
        StartCoroutine(HoverAnimation(_meshTransform.localScale.x, hoverScale));
    }

    public void OnHoverExit()
    {
        Debug.Log("Hover exit " + itemName);
        StopAllCoroutines();
        StartCoroutine(HoverAnimation(_meshTransform.localScale.x, _initialScale));
    }
    
    public void OnClick()
    {
        Debug.Log("Item clicked " + itemName);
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

