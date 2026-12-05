using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using MoreMountains.Feedbacks;

public class ClockHand : MonoBehaviour
{
    [SerializeField] private List<Hole> holes;
    private Hole _currentHole;
    private BoxCollider _collider;
    private Quaternion _nextRotation;

    [SerializeField] private float animationDuration;

    public MMF_Player ClockFeedback;

    private void Awake()
    {
        _collider = GetComponentInChildren<BoxCollider>();  
        // Debug.Log(_collider);
        // _collider.enabled = false;
    }

    void Start()
    {
        foreach (var hole in holes)
        {
            hole.SetIsMultiplier(false);
        }
        _currentHole = holes.First();
        _currentHole.SetIsMultiplier(true);

        Debug.Log(System.Environment.GetEnvironmentVariable("PATH"));
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    public void RotateHand()
    {
        StartCoroutine(AnimateClockHand());
        ClockFeedback.PlayFeedbacks();
    }
    
    private IEnumerator AnimateClockHand()
    {
        _collider.enabled = true;
        _currentHole.SetIsMultiplier(false);
        var nextHoleID = (_currentHole.GetHoleID() + 1) % holes.Count;
        _currentHole = holes.ElementAt(nextHoleID);
        var progress = 0f;
        var currentRotationY = transform.rotation.eulerAngles.y;
        _currentHole.SetIsMultiplier(false);
        // _collider.enabled = true;
        
        while (progress < 1)
        {
            var newRotationY = Mathf.Lerp(currentRotationY, currentRotationY+60, progress);
            var newRotation = Quaternion.Euler(transform.rotation.x, newRotationY, transform.rotation.z);
            transform.rotation = newRotation;
            progress += Time.fixedDeltaTime/animationDuration;
            yield return new WaitForFixedUpdate();
        }
        
        _currentHole.SetIsMultiplier(true);
        // _collider.enabled = false;
    }

    private void UpdateNextRotation()
    {
        var currentRotationY = transform.rotation.eulerAngles.y;

        var newRotationY = Mathf.Lerp(currentRotationY, currentRotationY+60, progress);
        var newRotation = Quaternion.Euler(transform.rotation.x, newRotationY, transform.rotation.z);
    }
    
}
