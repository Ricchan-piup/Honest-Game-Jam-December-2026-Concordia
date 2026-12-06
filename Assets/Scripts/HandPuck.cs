using UnityEngine;
using System.Collections;

public class HandPuck : MonoBehaviour
{
    [SerializeField] Material[] materials;
    private int _puckNumber;
    public PuckData _puckData;

    public void Init(PuckData puckData)
    {
        _puckData = puckData;
        Renderer objRenderer = GetComponentInChildren<Renderer>();
        if (puckData.puckMat < 1 || puckData.puckMat > materials.Length - 1)
        {
            Debug.LogError("Invalid ball value: " + puckData.puckMat);
            objRenderer.material = materials[0]; // Default to the first material if the value is out of range
        }
        

    }
    public IEnumerator AddPuckAnimation(Vector3 targetPosition)
    {
        var startScale = transform.localScale;
        var progress = 0f;
        while (progress < 1)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, progress);
            progress += Time.fixedDeltaTime/0.5f;
            yield return new WaitForFixedUpdate();
        }
    }

    public IEnumerator RemovePuckAnimation()
    {
        Debug.Log("Removing puck: " + _puckData.puckValue);
        var startScale = transform.localScale;
        var targetPosition = transform.position + new Vector3(0, 0.1f, 0);
        var progress = 0f;
        while (progress < 1)
        {
            //transform.position = Vector3.Lerp(transform.position, targetPosition, progress);
            transform.localScale = startScale * Mathf.Sqrt(1 - progress);
            progress += Time.fixedDeltaTime/0.5f;
            yield return new WaitForFixedUpdate();
        }
        Destroy(gameObject);
    }

    public IEnumerator PuckGoDownAnimation(Vector3 targetPosition)
    {
        Debug.Log("Puck going down: " + _puckData.puckValue);
        yield return new WaitForSeconds(0.5f);
        var startScale = transform.localScale;
        var progress = 0f;
        while (progress < 1)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, progress);
            progress += Time.fixedDeltaTime/0.5f;
            yield return new WaitForFixedUpdate();
        }
    }
}
