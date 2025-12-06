    using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class Blast : MonoBehaviour
{
    public float power;
    public float upperPower;
    public float range;

    public float damage;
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
        Destroy(gameObject, 3f);
    }

    void BlastRigidbody()
    {
        
        colliders = Physics.OverlapSphere(transform.position, range);
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].gameObject.layer == layermask)
            {
                _rigidbody.AddExplosionForce(power, transform.position, range, upperPower);
                if(colliders[i].gameObject.CompareTag("Player"))
                    Damage(colliders[i].GetComponent<PlayerProperty>());
            }
        }
    }

    void Damage(PlayerProperty player)
    {
        player.TakeDamage(damage); 
    }
}
