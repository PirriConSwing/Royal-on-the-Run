using UnityEngine;
using Unity.Cinemachine;

public class Rock : MonoBehaviour
{
    CinemachineImpulseSource cinemachineImpulseSource;

    [SerializeField] ParticleSystem collisionParticleSystem;
    [SerializeField] AudioSource smashAudio;
    [SerializeField] float shakeModifier = 10f;

    [SerializeField] float collisionCooldownTime = 1f;
    float collisionTimer = 1f;

    private void Awake()
    {
        cinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
    }

    private void Update()
    {
        collisionTimer += Time.deltaTime;
        
    }

    private void OnCollisionEnter(Collision other)
    {
        if (collisionTimer < collisionCooldownTime) return;
                          
        FireImpulse();
        CollisionFX(other);
        collisionTimer = 0;
    }

    void FireImpulse()
    {
        float distance = Vector3.Distance(transform.position, Camera.main.transform.position);
        float shakeIntensity = (1f / distance) * shakeModifier;
        shakeIntensity = Mathf.Min(shakeIntensity, 1f);
        cinemachineImpulseSource.GenerateImpulse(shakeIntensity);
    }

    void CollisionFX(Collision other)
    {
        ContactPoint contactPoint = other.contacts[0];
        collisionParticleSystem.transform.position = contactPoint.point;
        collisionParticleSystem.Play();
        smashAudio.Play();

    }


}
