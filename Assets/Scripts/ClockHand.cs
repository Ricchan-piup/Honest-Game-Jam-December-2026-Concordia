using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameAudioScriptingEssentials;
using Unity.VisualScripting;
using UnityEngine;
using MoreMountains.Feedbacks;

public class ClockHand : MonoBehaviour
{
    [SerializeField] private List<Hole> holes;
    private Hole _currentHole;
    private BoxCollider _collider;
    private float _targetRotationY;

    [SerializeField] private float animationDuration;
    
    [SerializeField] private AudioClipRandomizer movementSound;

    public MMF_Player ClockFeedback;

    private void Awake()
    {
        _collider = GetComponentInChildren<BoxCollider>();  
        // Debug.Log(_collider);
        // _collider.enabled = false;
    }

    void Start()
    {
        _targetRotationY = transform.rotation.eulerAngles.y;
        
        foreach (var hole in holes)
        {
            hole.SetIsMultiplier(false);
        }
        _currentHole = holes.First();
        _currentHole.SetIsMultiplier(true);

        Debug.Log(System.Environment.GetEnvironmentVariable("PATH"));
    }

    public void RotateHand()
    {
        StartCoroutine(AnimateClockHand());
        ClockFeedback.PlayFeedbacks();
        movementSound.PlaySFX();
    }
    
    private IEnumerator AnimateClockHand()
    {
        _collider.enabled = true;
        _currentHole.SetIsMultiplier(false);
        var nextHoleID = (_currentHole.GetHoleID() + 1) % holes.Count;
        _currentHole = holes.ElementAt(nextHoleID);
        var progress = 0f;
        
        var startRotationY = _targetRotationY;
        _targetRotationY += 60;
        var currentTargetRotationY = _targetRotationY;
        
        // wait until the clock reached the position it should start rotating at
        while(Mathf.Abs(transform.rotation.eulerAngles.y - startRotationY%360) > 0.1f)
        {
            Debug.Log(transform.rotation.eulerAngles.y - startRotationY%360);
            yield return new WaitForFixedUpdate();
        }
        
        while (progress < 1)
        {
            var currentY = transform.rotation.eulerAngles.y;
            // if multiple instances of this coroutine are running at once, busy wait until the first that started finishes
            var newRotationY = Mathf.Lerp(startRotationY, currentTargetRotationY, progress);
            var newRotation = Quaternion.Euler(transform.rotation.x, newRotationY, transform.rotation.z);
            transform.rotation = newRotation;
            progress += Time.fixedDeltaTime/animationDuration;
            yield return new WaitForFixedUpdate();
        }
        
        // set the rotation to the final position to make sure the next coroutine can start
        var angles = transform.rotation.eulerAngles;
        transform.rotation = Quaternion.Euler(angles.x, currentTargetRotationY, angles.z);
        _targetRotationY %= 360;

        // only set the current hole multiplier if the clock reached it
        if (Mathf.Abs(transform.eulerAngles.y - _targetRotationY) < 0.1f) 
            _currentHole.SetIsMultiplier(true);
        // _collider.enabled = false;
    }
}
