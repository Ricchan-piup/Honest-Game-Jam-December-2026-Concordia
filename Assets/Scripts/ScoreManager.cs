using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using Microsoft.Unity.VisualStudio.Editor;
using TMPro;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;
using Random = UnityEngine.Random;


public class ScoreManager : MonoBehaviour
{
    [SerializeField] private Canvas gameOverBackground;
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
    private float _gameOverTimer;
    private float _timeBeforeGameOver;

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
        gameOverBackground.gameObject.SetActive(false);
        _currentHand = new List<PuckData>(startingHand);
        _pucksOnTheTable = new List<PuckData>();
        // _discard = new List<PuckData>();
        ResetGame();
        StartCoroutine(InitializeRound());
        
        _timeBeforeGameOver = 1f;
        _gameOverTimer = 1f;
    }

    private IEnumerator InitializeRound()
    {
        for (int i=0; i<initialPuckNumberOnTheTable; i++)
        {
            DropPuck();
            yield return new WaitForSeconds(0.2f);
        }
    }

    public bool CheckGameOver()
    {
        Debug.Log(_pucksOnTheTable.Count);
        if (_gameOverTimer < 0f)
        {
            gameOverBackground.gameObject.SetActive(true);
            return true;
        }
        
        if (_pucksOnTheTable.Count == 0) _gameOverTimer -= Time.fixedDeltaTime;
        else
        {
            _gameOverTimer = _timeBeforeGameOver;
        }

        return false;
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
        removeFromHand.Invoke(currentPuck);
        _pucksOnTheTable.Add(currentPuck);
    }

    private void CapturePuck(PuckData puck)
    {
        _currentHand.Add(puck);
        _pucksOnTheTable.Remove(puck);
        goToHand.Invoke(puck);
    }

    private void ResetGame()
    {
        foreach (var puck in startingHand)
        {
            _currentHand.Add(puck);
        }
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
        _pucksOnTheTable.Remove(puck._puckValue);
        // _discard.Add(puckNumber);
        Debug.Log(type);
        
        int tempScore;
        
        if (puckNumber == 8)
        {
            //Add function to handle end of round/game here
            return;
        }

        if (type == HoleType.DropPucks)
        {
            if (isMultiplierHole) {
                tempScore = puckNumber * _handMultiplier;
            } else {
                tempScore = puckNumber;
            }
            _roundScore += tempScore;
            SetScore(_totalScore + tempScore);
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

        
        if (isMultiplierHole) {
            tempScore = puckNumber * _handMultiplier;
        } else {
            tempScore = puckNumber;
        }
        
        CapturePuck(puck._puckValue);
        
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
