using System;
using System.Collections;
using System.Collections.Generic;
using GameAudioScriptingEssentials;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using Random = UnityEngine.Random;

public class ScoringPuck : MonoBehaviour
{
    [SerializeField] Material[] materials;
    [SerializeField] private float initialForceMultiplier;
    [SerializeField] AudioClipRandomizer hitSound;
    
    public PuckData _puckValue;
    
    private float _animationDuration = 0.5f;
    private Rigidbody _rb;
    private SphereCollider _collider;
    private TextMeshPro _text;
    
    public void Init(PuckData puckValue)
    {
        
        _puckValue = puckValue;
        Renderer objRenderer = GetComponent<Renderer>();
        if (objRenderer != null)
        {
            objRenderer.material = materials[_puckValue.puckMat];
        }
        _rb = GetComponent<Rigidbody>();
        var theta = Random.Range(0f, 2*Mathf.PI);
        var randomForce = new Vector3(Mathf.Cos(theta), 0, Mathf.Sin(theta));
        _rb.AddForce(randomForce*initialForceMultiplier, ForceMode.Impulse);

        _text = GetComponentInChildren<TextMeshPro>();
        _text.SetText(_puckValue.puckValue.ToString());

        _collider = GetComponentInChildren<SphereCollider>();
        StartCoroutine(SetUpConstraints());
    }

    private void Start()
    {

    }

    public void Score(Vector3 holePosition)
    {
        // increase point
        _collider.enabled = false;
        StartCoroutine(ScoreAnimation(holePosition));
        // spawn new puck with game manager
    }

    /**
     * Temporary Animation
     */ 
    private IEnumerator ScoreAnimation(Vector3 holePosition)
    {
        var startScale = transform.localScale;
        var progress = 0f;
        while (progress < 1)
        {
            // eventually add a lerp to handle how fast it disappears
            transform.position = Vector3.Lerp(transform.position, holePosition, progress);
            transform.localScale = startScale * Mathf.Sqrt(1 - progress);
            progress += Time.fixedDeltaTime/_animationDuration;
            yield return new WaitForFixedUpdate();
        }
        // play vfx or something
        Destroy(gameObject);
    }
    
    private void OnTriggerEnter(Collider other)
    {
        // Debug.Log(other.tag);
        if (other.CompareTag("ClockHand"))
        {
            IncrementPuckValue();
        }
    }
    
    private void OnCollisionEnter(Collision other)
    {
        if(hitSound != null)
        {
            hitSound.PlaySFX();
        }
    }
    
    public int GetPuckValue(){return _puckValue.puckValue;}

    public void SetPuckValue(int newValue)
    {
        _puckValue.puckValue = newValue;
    }

    public void IncrementPuckValue()
    {
        SetPuckValue(++_puckValue.puckValue);
        _text.SetText(_puckValue.puckValue.ToString());
    }

    private IEnumerator SetUpConstraints()
    {
        // busy wait until the puck is grounded
        while (transform.position.y > -0.125)
        {
            yield return new WaitForSeconds(0.1f);
        }
        yield return new WaitForSeconds(0.1f);
        _rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;
    }
}
