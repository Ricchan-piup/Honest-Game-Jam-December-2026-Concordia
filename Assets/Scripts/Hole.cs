using System;
using UnityEngine;
using UnityEngine.Events;

public class Hole : MonoBehaviour
{
    [SerializeField] private ScoreManager.HoleType holeType;
    [SerializeField] private bool isMultiplicator;
    
    [SerializeField] private UnityEvent<ScoringPuck, ScoreManager.HoleType, bool> onScore;

    private void Start()
    {
        Debug.Log(holeType);
    }

    private void OnTriggerEnter(Collider other)
    {   
        if (other.CompareTag("Player"))
        {
        }

        if (other.gameObject.CompareTag("ScoringPuck"))
        {
            var scoringPuck = other.GetComponentInParent<ScoringPuck>();
            onScore?.Invoke(scoringPuck, holeType, isMultiplicator);
            scoringPuck.Score(transform.position);
        }
    }
    
    
}
