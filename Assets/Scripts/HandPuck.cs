using UnityEngine;
using System.Collections;

public class HandPuck : MonoBehaviour
{
    [SerializeField] Material[] materials;
    private int _puckNumber;

    public void Init(int ballValue)
    {
        _puckNumber = ballValue;
        Renderer objRenderer = GetComponentInChildren<Renderer>();
        objRenderer.material = materials[ballValue-1];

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
        var startScale = transform.localScale;
        var targetPosition = transform.position + new Vector3(0, 0.1f, 0);
        var progress = 0f;
        while (progress < 1)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, progress);
            transform.localScale = startScale * Mathf.Sqrt(1 - progress);
            progress += Time.fixedDeltaTime/0.5f;
            yield return new WaitForFixedUpdate();
        }
        Destroy(gameObject);
    }

    public IEnumerator PuckGoDownAnimation(Vector3 targetPosition)
    {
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
