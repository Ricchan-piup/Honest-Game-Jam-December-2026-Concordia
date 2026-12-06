using System;
using System.Collections;
using GameAudioScriptingEssentials;
using UnityEngine;
using UnityEngine.Events;

public class Hole : MonoBehaviour
{
    [SerializeField] private ScoreManager.HoleType holeType;
    [SerializeField] private bool isMultiplier;
    [SerializeField] private UnityEvent<ScoringPuck, ScoreManager.HoleType, bool> onScore;

    [SerializeField] private int holeID;
    [SerializeField] private Material baseMaterial;
    [SerializeField] private Material multiplierMaterial;
    
    [SerializeField] private AudioClipRandomizer hitSound;
    [SerializeField] private AudioClipRandomizer multiplayerSound;

    private Transform _meshTransform;
    private float _hoverScale = 1.5f;
    private float _initialScale = 1f;
    
    private void Start()
    {
        Debug.Log(holeType);
        // _meshTransform = GetComponentInChildren<MeshRenderer>().transform;
    }

    private void OnTriggerEnter(Collider other)
    {   
        if (other.CompareTag("Player"))
        {
        }

        if (other.gameObject.CompareTag("ScoringPuck"))
        {
            var scoringPuck = other.GetComponentInParent<ScoringPuck>();
            onScore?.Invoke(scoringPuck, holeType, isMultiplier);
            scoringPuck.Score(transform.position);
            hitSound.PlaySFX();
        }
    }

    public void SetIsMultiplier(bool newIsMultiplier)
    {
        var rd = GetComponentInChildren<Renderer>();

        if (newIsMultiplier)
        {
            rd.material = multiplierMaterial;
            multiplayerSound.PlaySFX();
        }
        else
        {
            rd.material = baseMaterial;
        }
        
        this.isMultiplier = newIsMultiplier;
    }

    public int GetHoleID()
    {
        return holeID;
    }

    public void UpgradeHole()
    {
        Debug.Log("Hole was upgraded!");
    }
    
    
    public void OnHoverEnter()
    {
        StopAllCoroutines();
        StartCoroutine(HoverAnimation(_meshTransform.localScale.x, _hoverScale));
    }

    public void OnHoverExit()
    {
        StopAllCoroutines();
        StartCoroutine(HoverAnimation(_meshTransform.localScale.x, _initialScale));
    }
    
    public void OnClick()
    {   
        UpgradeHole();
        StartCoroutine(HoverAnimation(_meshTransform.localScale.x, _initialScale));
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
