using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class HandManager : MonoBehaviour
{
    [SerializeField] private GameObject handPuckPrefab;
    
    [SerializeField] private float baseXPosition = -1.97f;
    [SerializeField] private float baseYPosition = 0.14f;
    [SerializeField] private float finalYPosition = 0.04f;
    [SerializeField] private float baseZPosition = -10.07f;
    [SerializeField] private float handPuckSpacing = 0.08f;
    
    private List<HandPuck> handPucks = new List<HandPuck>();

    void Start()
    {
        StartCoroutine(TestHandPuckSequence());
    }

    private IEnumerator TestHandPuckSequence()
    {
        SpawnHandPuck(1);
        yield return new WaitForSeconds(0.5f);
        SpawnHandPuck(1);
        yield return new WaitForSeconds(0.5f);
        SpawnHandPuck(3);
        yield return new WaitForSeconds(0.5f);
        SpawnHandPuck(3);
        yield return new WaitForSeconds(0.5f);
        SpawnHandPuck(2);
        yield return new WaitForSeconds(0.5f);
        SpawnHandPuck(3);
        yield return new WaitForSeconds(0.5f);
        SpawnHandPuck(1);
        yield return new WaitForSeconds(0.5f);
        SpawnHandPuck(3);
        yield return new WaitForSeconds(1f);
        RemoveHandPuck(1); //for some reason, the pucks spawned after are being lifted up when the puck disapears
    }

    //this needs to be called every time a puck is added to the hand
    void SpawnHandPuck(int puckValue)
    {
        Vector3 position1 = new Vector3(baseXPosition, baseYPosition, baseZPosition + handPucks.Count * handPuckSpacing);
        Vector3 position2 = new Vector3(baseXPosition, finalYPosition, baseZPosition + handPucks.Count * handPuckSpacing);
        Quaternion spawnRot = Quaternion.Euler(90, 0, 0);
        HandPuck newPuck = Instantiate(handPuckPrefab, position1, spawnRot).GetComponent<HandPuck>();
        newPuck.Init(puckValue);
        newPuck.StartCoroutine(newPuck.AddPuckAnimation(position2));
        handPucks.Add(newPuck);
    }

    //this needs to be called every time a puck is removed from the hand
    void RemoveHandPuck(int index)
    {
        if (index >= 0 && index < handPucks.Count)
        {
            HandPuck puckToRemove = handPucks[index];
            handPucks.RemoveAt(index);

            //removes the puck from the hand
            puckToRemove.StartCoroutine(puckToRemove.RemovePuckAnimation());
            for (int i = index; i < handPucks.Count; i++)
            {
                //sets new position for the pucks that are still in the hand
                Vector3 newPosition = new Vector3(baseXPosition, finalYPosition, baseZPosition + i * handPuckSpacing);
                handPucks[i].StartCoroutine(handPucks[i].PuckGoDownAnimation(newPosition));
            }
        }
        else
        {
            Debug.LogWarning("Index out of range when trying to remove hand puck.");
        }
    }

    
}

