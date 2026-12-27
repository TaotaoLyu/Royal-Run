using Unity.Cinemachine;
using UnityEngine;

public class Rock : MonoBehaviour
{
    [SerializeField] ParticleSystem collisionParticleSystem;
    [SerializeField] AudioSource boulderSmashAudioSource;
    [SerializeField] float shakeModifer=10f;
    [SerializeField] CinemachineImpulseSource cinemachineImpulseSource;
    [SerializeField] float collisionCoolDown=1f;
    float coolDownTimer=0f;
    void Update()
    {
        coolDownTimer+=Time.deltaTime;
    }
    void OnCollisionEnter(Collision collision)
    {
        if(coolDownTimer<collisionCoolDown) return;
        FireImpulse();
        CollisionFX(collision);
        coolDownTimer=0;

    }


    void FireImpulse()
    {
        float distance = Vector3.Distance(transform.position, Camera.main.transform.position);
        float shakeIntensity = (1f / distance) * shakeModifer;
        shakeIntensity = Mathf.Min(shakeIntensity, 1f);

        cinemachineImpulseSource.GenerateImpulse(shakeIntensity);
    }

    void CollisionFX(Collision collision)
    {
        ContactPoint contactPoint=collision.GetContact(0);
        collisionParticleSystem.transform.position=contactPoint.point;
        collisionParticleSystem.Play();
        boulderSmashAudioSource.Play();

    }
}
