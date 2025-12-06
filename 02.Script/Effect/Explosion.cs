using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class Explosion : MonoBehaviour
{
    public float power;
    public float upperPower;
    public float range;
    [SerializeField] private float rangeLow;

    public float damage;
    [Range(0.0f, 1.0f)] [SerializeField] private float damageLossPercent;
    Collider[] colliders;

    public LayerMask layermask;
    
    private Rigidbody _rigidbody;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    void Start()
    {
        BlastRigidbody();
        // PlayOneShot Blast Sound
        Destroy(gameObject, 3f);
    }

    void BlastRigidbody()
    {
        colliders = Physics.OverlapSphere(transform.position, rangeLow);

        foreach (var obj in colliders)
        {
            if (obj.CompareTag("Player") || obj.CompareTag("Cargo"))
            {
                float distance = Vector3.Distance(transform.position, obj.transform.position);
                float applyDamage = distance > range && distance <= rangeLow ? damage * damageLossPercent : damage;

                if (obj.gameObject.CompareTag("Player"))
                {
                    Damage(obj.GetComponent<PlayerProperty>(), applyDamage);
                }
                else if (obj.gameObject.CompareTag("Cargo"))
                {
                    obj.GetComponentInParent<Cargo>().TakeDamage(Vector3.up, applyDamage);
                }
            }
        }
    }

    void TargetToDamage(string tag)
    {
    }

    void Damage(PlayerProperty player, float damage)
    {
        if (PhotonNetwork.IsMasterClient)
            player.TakeDamage(damage);
    }
}