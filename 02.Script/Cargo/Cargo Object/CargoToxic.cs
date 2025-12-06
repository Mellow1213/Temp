using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class CargoToxic : Cargo
{
    [SerializeField] private GameObject toxicParticle;
    protected override void Start()
    {
        base.Start();
        brokeDelegate += Toxic;
        toxicParticle = Resources.Load<GameObject>("Toxic");
    }

    private void Toxic()
    {
        if (photonview.IsMine)
        {
            GameObject toxic = PhotonNetwork.Instantiate(toxicParticle.name, transform.position, Quaternion.identity);
            toxic.transform.SetParent(transform);
        }
    }
}
