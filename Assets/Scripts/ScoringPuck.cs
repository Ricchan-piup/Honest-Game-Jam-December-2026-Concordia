using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class ScoringPuck : MonoBehaviour
{
    private float _animationDuration = 0.5f;
    private Rigidbody _rb;
    public event Action OnScore;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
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
        OnScore?.Invoke();
        Destroy(gameObject);
    }
}
