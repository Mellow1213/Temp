using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class CargoBlast : Cargo
{
    [SerializeField] private GameObject blastParticle;

    protected override void Start()
    {
        base.Start();
        blastParticle = Resources.Load<GameObject>("Explosion");
        base.brokeDelegate += Bomb;
    }

    private void Bomb()
    {
        Instantiate(blastParticle, transform.position, Quaternion.identity);
    }
}