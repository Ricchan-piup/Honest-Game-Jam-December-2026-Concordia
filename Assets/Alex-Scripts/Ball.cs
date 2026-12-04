using System.Reflection;
using UnityEngine;

public class Ball : MonoBehaviour
{

    [SerializeField] Material[] materials;
    int ballNumber;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void init(int ballValue)
    {
        ballNumber = ballValue;

        Renderer objRenderer = GetComponent<Renderer>();
        if (objRenderer != null)
        {
            objRenderer.material = materials[ballNumber-1];
        }
    }

    public int getBallNumber(){return ballNumber;}

}    
