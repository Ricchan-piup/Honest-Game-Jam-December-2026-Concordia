using System;
using GameAudioScriptingEssentials;
using UnityEngine;

public class BumperPhysics : MonoBehaviour
{
    [SerializeField] private float explosionForce;
    [SerializeField] private float explosionRadius;
    [SerializeField] private AudioClipRandomizer hitSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("ScoringPuck") || collision.collider.CompareTag("Player"))
        {
           var rb = collision.collider.gameObject.GetComponentInParent<Rigidbody>();
           rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);
           hitSound.PlaySFX();
        }
    }
}
