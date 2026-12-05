using System.Collections;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [SerializeField] public float xRotation = 50.0f;
    [SerializeField] public float animationDuration = 0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AnimateClockHand();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private IEnumerator AnimateClockHand()
    {
        var progress = 0f;
        var currentRotationX = transform.rotation.eulerAngles.x;
        
        while (progress < 1)
        {
            var newRotationX = Mathf.Lerp(currentRotationX, 0, progress);
            var newRotation = Quaternion.Euler(transform.rotation.x, newRotationX, transform.rotation.z);
            transform.rotation = newRotation;
            progress += Time.fixedDeltaTime/animationDuration;
            yield return new WaitForFixedUpdate();
        }
        

    }
}
