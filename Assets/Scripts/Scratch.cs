using System;
using UnityEngine;
using UnityEngine.InputSystem;
using InputDevice = UnityEngine.XR.InputDevice;

public class Scratch : MonoBehaviour
{
    // Note: the default values for the forces are arbitrary, but they work well for now
    private Vector2 _startingPoint;
    private Vector2 _endPoint;
    private bool _drawLine;
    [SerializeField] private float cueLineScale = 0.005f;
    
    [SerializeField] private GameObject cueBall;
    [SerializeField] private float pichenoteForceMultiplier = 0.05f; 
    [SerializeField] private float pichenoteMaxForce = 300f;
    private Rigidbody _ballRigidBody;
    
    
    void Start()
    {
        _ballRigidBody = cueBall.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current == null)
        {
            Debug.Log("Your mouse doesn't work!");
        }
        
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            _drawLine = true;
            _startingPoint = Mouse.current.position.ReadValue();
        }
        else if (_drawLine && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            var direction2D =  _startingPoint - _endPoint;
            var forceDirection = new Vector3(direction2D.x, 0, direction2D.y);
            forceDirection = Vector3.ClampMagnitude(forceDirection, pichenoteMaxForce);
            
            _ballRigidBody.AddForce(forceDirection*pichenoteForceMultiplier, ForceMode.Impulse);
            _drawLine = false;
        }
        else if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            _drawLine = false;
        }
    }

    private void FixedUpdate()
    {
        if (!_drawLine) return;
        
        _endPoint = Mouse.current.position.ReadValue();
        var direction2D =  _startingPoint - _endPoint;
        var rayOrigin = cueBall.transform.position;
        var forceDirectionVector = new Vector3(direction2D.x, 0, direction2D.y);
        forceDirectionVector = Vector3.ClampMagnitude(forceDirectionVector, pichenoteMaxForce);
        
        //TODO: put beautiful UI here
        Debug.DrawRay(rayOrigin, forceDirectionVector*cueLineScale, Color.yellow);
    }
}
