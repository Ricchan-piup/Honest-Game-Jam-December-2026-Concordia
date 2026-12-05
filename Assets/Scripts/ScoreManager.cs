using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private GameObject puckPrefab;
    [SerializeField] private Vector3 spawnPosition = new Vector3 (0f, 1f, 0f);
    [SerializeField] private int initialPuckNumberOnTheTable;
    private int _scratches;
    private int _roundScore;
    private int _totalScore;
    private int _handMultiplier; //changes every time the hand moves forward

    private const int BaseScore = 5;
    public enum HoleType {
        MoveHands,
        DropPucks,
        PlaceCue
    }
    
    [SerializeField] private List<int> startingHand;
    private List<int> _currentHand;
    private List<int> _pucksOnTheTable;
    private List<int> _discard;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _currentHand = new List<int>(startingHand);
        _pucksOnTheTable = new List<int>();
        _discard = new List<int>();
        ResetGame();
        StartCoroutine(InitializeRound());
    }

    private IEnumerator InitializeRound()
    {
        for (int i=0; i<initialPuckNumberOnTheTable; i++)
        {
            DropPuck();
            yield return new WaitForSeconds(0.2f);
        }
    }
    
    private void DropPuck()
    {
        // add logic for when no pucks left in the hand
        var puckIndex = Random.Range(0, _currentHand.Count);
        var currentPuck = _currentHand[puckIndex];
        ScoringPuck newPuck = Instantiate(puckPrefab, spawnPosition, Quaternion.identity).GetComponent<ScoringPuck>();
        // Debug.Log(newPuck.GetComponent<ScoringPuck>());
        newPuck.Init(currentPuck);
        _currentHand.Remove(currentPuck);
        _pucksOnTheTable.Add(currentPuck);
    }

    private void ResetGame()
    {
        foreach (var puck in startingHand)
        {
            _currentHand.Add(puck);
        }
        _totalScore = 0;
        ResetRound();
    }

    private void ResetRound()
    {
        _roundScore = 0;
        _scratches = 0;
        _handMultiplier = 2;
        foreach (var puck in _discard)
        {
            _currentHand.Add(puck);
            _discard.Remove(puck);
        }
    }

    public void ScorePoints(ScoringPuck puck, HoleType type, bool isMultiplierHole)
    {
        int puckNumber = puck.GetPuckNumber();
        _pucksOnTheTable.Remove(puckNumber);
        _discard.Add(puckNumber);
        Debug.Log(type);

        if (puckNumber == 8)
        {
            //Add function to handle end of round/game here
            return;
        }

        if (type == HoleType.DropPucks)
        {
            DropPuck();
            Debug.Log("handMultiplier");
            return; //dropping a puck does not score points
        }

        if (type == HoleType.MoveHands)
        {
            _handMultiplier += 1;
            Debug.Log("handMultiplier");
            //Add function to handle moving hands here
        }

        if (type == HoleType.PlaceCue)
        {
            //Add function to handle placing cue here
            Debug.Log("PlaceCue");
        }

        int tempScore;
        if (isMultiplierHole) {
            tempScore = puckNumber * _handMultiplier;
        } else {
            tempScore = puckNumber;
        }

        _totalScore += tempScore;
        _roundScore += tempScore;
    }
    
}
