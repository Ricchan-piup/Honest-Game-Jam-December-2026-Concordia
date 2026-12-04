using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using Random = UnityEngine.Random;

public class ScoringPuck : MonoBehaviour
{
    [SerializeField] Material[] materials;
    [SerializeField] private float initialForceMultiplier;
    
    private int _puckNumber;
    
    private float _animationDuration = 0.5f;
    private Rigidbody _rb;
    
    public void Init(int ballValue)
    {
        
        _puckNumber = ballValue;
        Renderer objRenderer = GetComponent<Renderer>();
        if (objRenderer != null)
        {
            objRenderer.material = materials[_puckNumber-1];
        }
        
        _rb = GetComponent<Rigidbody>();
        var theta = Random.Range(0f, 2*Mathf.PI);
        var randomForce = new Vector3(Mathf.Cos(theta), 0, Mathf.Sin(theta));
        _rb.AddForce(randomForce*initialForceMultiplier, ForceMode.Impulse);
    }

    private void Start()
    {

    }

    public void Score(Vector3 holePosition)
    {
        // increase point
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
    
    public int GetPuckNumber(){return _puckNumber;}
}
