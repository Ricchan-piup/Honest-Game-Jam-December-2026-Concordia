using System;
using UnityEngine;
using UnityEngine.InputSystem;
using InputDevice = UnityEngine.XR.InputDevice;

public class CuePuck : MonoBehaviour
{
    // Note: the default values for the forces are arbitrary, but they work well for now
    [Header("Visual Cue settings")]
    [SerializeField] private GameObject visualCuePrefab;
    [SerializeField, Range(0f, 0.2f)] private float visualCueWidth = 0.2f;
    [SerializeField] private float cueLineScale = 0.0005f;
    private GameObject _visualCueInstance;
    private Vector2 _startingPoint;
    private Vector2 _endPoint;
    private bool _drawLine;
    
    [Header("Pichenote Settings")]
    [SerializeField] private float pichenoteForceMultiplier = 0.05f; 
    [SerializeField] private float pichenoteMaxForce = 300f;
    private Rigidbody _rb;
    private float _puckVelocityMagnitude;
    private bool _pichenoteReady = true;
    
    // Events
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
            //TODO: put beautiful UI here
            if (_visualCueInstance) return;
            _visualCueInstance = Instantiate(visualCuePrefab, transform.position, Quaternion.identity);
        }
        else if (_drawLine && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            Pichetone();
            Destroy(_visualCueInstance);
        }
        else if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            _drawLine = false;
            Destroy(_visualCueInstance);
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
        var directionScreenSpace2D =  _startingPoint - _endPoint;
        var forceDirectionVector = new Vector3(directionScreenSpace2D.x, 0, directionScreenSpace2D.y);
        forceDirectionVector = Vector3.ClampMagnitude(forceDirectionVector, pichenoteMaxForce);
        
        if (!_visualCueInstance) return;
        _visualCueInstance.transform.SetPositionAndRotation(transform.position, Quaternion.LookRotation(forceDirectionVector));
        _visualCueInstance.transform.localScale = new Vector3(visualCueWidth, 1f,
            forceDirectionVector.magnitude * cueLineScale);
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
