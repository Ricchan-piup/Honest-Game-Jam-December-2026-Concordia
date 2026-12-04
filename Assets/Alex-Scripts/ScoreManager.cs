using UnityEngine;
using random;
using System.Numerics;
using System.Runtime.Serialization;
using System.Security.Principal;
using System.Reflection.Metadata;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] GameObject ballPrefab;
    [SerializeField] Vector3 spawnPosition = new Vector3 (0f, 1f, 0f);
    int scratches;
    int roundScore;
    int totalScore;
    int handMultiplier; //changes every time the hand moves forward

    private const int[] startingHand = [1,1,1,1,1,1,1,1,1,2,2,3];
    private const int baseScore = 5;
    public enum holeType{
        moveHands,
        dropBalls,
        placeCue
    }

    private List<int> currentHand;
    private List<int> ballsOnTheTable;
    private List<int> discard;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetGame();
    }

    void InitializeRound(int ballsOnTable)
    {
        for (int i=0; i<ballsOnTable; i++)
        {
            dropBall();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void dropBall()
    {
        // add logic for when no balls left in the hand
        Random random = new Random();
        ballIndex = random.Next(currentHand.Count);
        currentBall = currentHand[ballIndex];
        GameObject newBall = Instantiate(ballPrefab, spawnPosition, Quaternion.identity);
        newBall.init(currentBall);
        currentHand.Remove(currentBall);
        ballsOnTheTable.Add(currentBall);
    }

    void ResetGame()
    {
        foreach (var ball in startingHand)
        {
            currentHand.Add(ball);
        }
        totalScore = 0;
        ResetRound();

    }

    void ResetRound()
    {
        roundScore = 0;
        scratches = 0;
        handMultiplier = 2;
        foreach (var ball in discard)
        {
            currentHand.Add(ball);
            discard.Remove(ball);
        }
    }

    public void ScorePoints(Gameobject ball, Boolean isMultiplierHole, int holeType)
    {
        int ballNumber = ball.getBallNumber();
        ballsOnTheTable.Remove(ballNumber);
        discard.Add(ballNumber);

        if (ballNumber == 8)
        {
            //Add function to handle end of round/game here
            return;
        }

        if (holeType = dropBall)
        {
            dropBall();
            return; //dropping a ball does not score points
        }

        if (holeType = moveHands)
        {
            handMultiplier += 1;
            //Add function to handle moving hands here
        }

        if (holeType = placeCue)
        {
            //Add function to handle placing cue here
        }

        int tempScore;
        if (isMultiplierHole){
            tempScore = ballNumber * handMultiplier;
        } else {
            tempScore = ballNumber;
        }

        totalScore += tempScore;
        roundScore += tempScore;
    }
    
}
