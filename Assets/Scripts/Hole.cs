using System;
using UnityEngine;
using UnityEngine.Events;

public class Hole : MonoBehaviour
{
    [SerializeField] private ScoreManager.HoleType holeType;
    [SerializeField] private bool isMultiplier;
    [SerializeField] private UnityEvent<ScoringPuck, ScoreManager.HoleType, bool> onScore;

    [SerializeField] private int holeID;
    [SerializeField] private Material baseMaterial;
    [SerializeField] private Material multiplierMaterial;
    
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
            onScore?.Invoke(scoringPuck, holeType, isMultiplier);
            scoringPuck.Score(transform.position);
        }
    }

    public void SetIsMultiplier(bool isMultiplier)
    {
        var rd = GetComponent<Renderer>();

        if (isMultiplier)
        {
            rd.material = multiplierMaterial;
        }
        else
        {
            rd.material = baseMaterial;
        }
        
        this.isMultiplier = isMultiplier;
    }

    public int GetHoleID()
    {
        return holeID;
    }
    
    
}
