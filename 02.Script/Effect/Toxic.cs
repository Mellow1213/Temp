using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using UnityEngine.VFX;

public class Toxic : MonoBehaviour
{
    private VisualEffect toxicVFX;
    private PhotonView photonView;

    [SerializeField] private float burstDelay;
    [SerializeField] private int burstTime;

    private float returnDelay = 0.2f;
    private float burstParticleAmount = 8000000;
    private float normalParticleAmout = 0;

    private const string lifeTimeProperty = "LifeTime";

    void Start()
    {
        photonView = GetComponent<PhotonView>();
        toxicVFX = GetComponent<VisualEffect>();

        StartCoroutine(Irrediate());
    }


    private IEnumerator Irrediate()
    {
        toxicVFX.SetFloat(lifeTimeProperty, burstParticleAmount);
        for (int i = 0; i < burstTime; i++)
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, 4);
            foreach (var obj in colliders)
            {
                if (obj.CompareTag("Player"))
                {
                    if(obj.GetComponent<PhotonView>().IsMine)
                        obj.GetComponent<PlayerProperty>().Toxic();
                }
            }

            yield return new WaitForSeconds(returnDelay);
            toxicVFX.SetFloat(lifeTimeProperty, normalParticleAmout);
            yield return new WaitForSeconds(burstDelay);
            toxicVFX.SetFloat(lifeTimeProperty, burstParticleAmount);
        }

        toxicVFX.SetFloat(lifeTimeProperty, 0);
    }
}