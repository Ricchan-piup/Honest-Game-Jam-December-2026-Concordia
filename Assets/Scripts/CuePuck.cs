using System;
using UnityEngine;
using UnityEngine.InputSystem;
using InputDevice = UnityEngine.XR.InputDevice;

public class CuePuck : MonoBehaviour
{
    // Note: the default values for the forces are arbitrary, but they work well for now
    private Vector2 _startingPoint;
    private Vector2 _endPoint;
    private bool _drawLine;
    [SerializeField] private float cueLineScale = 0.005f;
    
    [SerializeField] private float pichenoteForceMultiplier = 0.05f; 
    [SerializeField] private float pichenoteMaxForce = 300f;
    private Rigidbody _rb;
    private float _puckVelocityMagnitude;
    private bool _pichenoteReady = true;
    
    // Events
    public event Action OnHoleOverLap;
    
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current == null)
        {
            Debug.Log("Your mouse doesn't work!");
        }
        
        if (!_pichenoteReady) return;
        
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            _drawLine = true;
            _startingPoint = Mouse.current.position.ReadValue();
        }
        else if (_drawLine && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            Pichetone();
        }
        else if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            _drawLine = false;
        }
    }
    
    private void FixedUpdate()
    {
        if (!_pichenoteReady)
        {
            // can't check for 0 value because it's a float
            if (_rb.linearVelocity.magnitude < 0.0001f)
            {
                _pichenoteReady = true;
                Debug.Log("Puck stopped moving!");
            }
        }
        // check if the puck can be pichenoted again
        if (_pichenoteReady && _rb.linearVelocity.magnitude > 0.0001f)
        {
            _pichenoteReady = false;
            Debug.Log("Puck Started moving!");
        }
        
        if (!_drawLine) return;
        DrawCueLine();
    }

    private void DrawCueLine()
    {
        _endPoint = Mouse.current.position.ReadValue();
        var direction2D =  _startingPoint - _endPoint;
        var rayOrigin = transform.position;
        var forceDirectionVector = new Vector3(direction2D.x, 0, direction2D.y);
        forceDirectionVector = Vector3.ClampMagnitude(forceDirectionVector, pichenoteMaxForce);
        
        //TODO: put beautiful UI here
        Debug.DrawRay(rayOrigin, forceDirectionVector*cueLineScale, Color.yellow);
    }

    private void Pichetone()
    {
        var direction2D =  _startingPoint - _endPoint;
        var forceDirection = new Vector3(direction2D.x, 0, direction2D.y);
        forceDirection = Vector3.ClampMagnitude(forceDirection, pichenoteMaxForce);
            
        _rb.AddForce(forceDirection*pichenoteForceMultiplier, ForceMode.Impulse);
        _drawLine = false;
        _pichenoteReady = false;
    }
}
