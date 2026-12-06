using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;

public class HandManager : MonoBehaviour
{
    [SerializeField] private GameObject handPuckPrefab;
    
    [SerializeField] private float baseXPosition = -0.418f;
    [SerializeField] private float baseYPosition = 0.14f;
    [SerializeField] private float finalYPosition = 0.04f;
    [SerializeField] private float baseZPosition = -11.21f;
    [SerializeField] private float handPuckSpacing = 0.08f;
    
    private List<HandPuck> handPucks = new List<HandPuck>();

    void Start()
    {

    }
    
    //this needs to be called every time a puck is added to the hand
    public void SpawnHandPuck(PuckData puckMat)
    {
        Vector3 position1 = new Vector3(baseXPosition + handPucks.Count * handPuckSpacing, baseYPosition, baseZPosition);
        Vector3 position2 = new Vector3(baseXPosition + handPucks.Count * handPuckSpacing, finalYPosition, baseZPosition);
        Quaternion spawnRot = Quaternion.Euler(90, 90, 0);
        HandPuck newPuck = Instantiate(handPuckPrefab, position1, spawnRot).GetComponent<HandPuck>();
        newPuck.Init(puckMat);
        newPuck.StartCoroutine(newPuck.AddPuckAnimation(position2));
        handPucks.Add(newPuck);
    }

    //this needs to be called every time a puck is removed from the hand
    public void RemoveHandPuck(PuckData puckMat)
    {
        HandPuck puckToRemove;
        for (int i = 0; i < handPucks.Count; i++)
        {
            if (handPucks[i]._puckData == puckMat)
            {
                puckToRemove = handPucks[i];
                puckToRemove.StartCoroutine(puckToRemove.RemovePuckAnimation());
                handPucks.RemoveAt(i);
                for (int j = i; j < handPucks.Count; j++)
                {
                    Vector3 newPosition = new Vector3(baseXPosition + j * handPuckSpacing, finalYPosition, baseZPosition);
                    handPucks[j].StartCoroutine(handPucks[j].PuckGoDownAnimation(newPosition));
                }
                break;
            }
        }
    }

    
}

