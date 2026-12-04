using System;
using UnityEngine;

public class Hole : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {   
        if (other.CompareTag("Player"))
        {
        }

        if (other.gameObject.CompareTag("ScoringPuck"))
        {
            other.GetComponentInParent<ScoringPuck>().Score(transform.position);
        }
    }
}
