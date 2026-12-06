using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.Events;
using Random = UnityEngine.Random;


public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TextMeshPro uiText;
    [SerializeField] private GameObject puckPrefab;
    [SerializeField] private Vector3 spawnPosition = new Vector3 (0f, 1f, 0f);
    [SerializeField] private int initialPuckNumberOnTheTable;
    [SerializeField] private ClockHand clockHand;
    
    [SerializeField] private UnityEvent<PuckData> goToHand;
    [SerializeField] private UnityEvent<PuckData> removeFromHand;
    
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
    
    [SerializeField] private List<PuckData> startingHand;
    private List<PuckData> _currentHand;
    private List<PuckData> _pucksOnTheTable;
    // private List<PuckData> _discard;

    void Start()
    {
        _pucksOnTheTable = new List<PuckData>();
        // _discard = new List<PuckData>();
        ResetGame();
        StartCoroutine(InitializeRound());
    }

    private IEnumerator InitializeRound()
    {
        Debug.Log(startingHand.Count);
        Debug.Log(_currentHand.Count);
        yield return new WaitForSeconds(initialPuckNumberOnTheTable * 0.1f + 0.5f);
        for (int i=0; i<initialPuckNumberOnTheTable; i++)
        {
            DropPuck();
            yield return new WaitForSeconds(1f);
        }
    }
    
    private IEnumerator StartHand()
    {
        for (int i = 0; i < startingHand.Count; i++)
        {
            CreateHandPuck(startingHand[i]);
            yield return new WaitForSeconds(0.1f);
        }
    }
    private void DropPuck()
    {
        Debug.Log("currentHand.Count: " + _currentHand.Count);
        // add logic for when no pucks left in the hand
        if (_currentHand.Count == 0)
        {
            Debug.Log("No pucks left in the hand to drop.");
            return;
        }
        var puckIndex = Random.Range(0, _currentHand.Count);
        var currentPuck = _currentHand[puckIndex];
        ScoringPuck newPuck = Instantiate(puckPrefab, spawnPosition, Quaternion.identity).GetComponent<ScoringPuck>();
        // Debug.Log(newPuck.GetComponent<ScoringPuck>());
        newPuck.Init(currentPuck);
        _currentHand.Remove(currentPuck);
        removeFromHand.Invoke(currentPuck);
        _pucksOnTheTable.Add(currentPuck);
    }

    private void CapturePuck(PuckData puck)
    {
        _currentHand.Add(puck);
        _pucksOnTheTable.Remove(puck);
        goToHand.Invoke(puck);
    }

    private void CreateHandPuck(PuckData puck)
    {
        _currentHand.Add(puck);
        goToHand.Invoke(puck);
    }

    private void ResetGame()
    {
        _currentHand = new List<PuckData>();
        StartCoroutine(StartHand());
        
        _totalScore = 0;
        ResetRound();
        UpdateScore();
    }

    private void ResetRound()
    {
        _roundScore = 0;
        _scratches = 0;
        _handMultiplier = 2;
        // foreach (var puck in _discard)
        // {
        //     _currentHand.Add(puck);
        //     _discard.Remove(puck);
        // }
    }

    public void ScorePoints(ScoringPuck puck, HoleType type, bool isMultiplierHole)
    {
        int puckNumber = puck.GetPuckValue();
        // _pucksOnTheTable.Remove(puckNumber);
        // _discard.Add(puckNumber);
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
            clockHand.RotateHand();
            Debug.Log("handMultiplier");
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
        
        //CapturePuck(puck._puckValue);
        
        _roundScore += tempScore;
        SetScore(_totalScore + tempScore);
    }

    void UpdateScore()
    {
        uiText.text = _totalScore.ToString();
    }

    public void SetScore(int newScore)
    {
        _totalScore = newScore;
        UpdateScore();
    }

    public int GetScore()
    {
        return _totalScore;
    }
}
