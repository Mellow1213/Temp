using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class CargoBalloon : Cargo
{
    [SerializeField] private GameObject balloon;
    private float power = 500f;

    protected override void Start()
    {
        base.Start();
        base.brokeDelegate += Explode;
        balloon = Resources.Load<GameObject>("Balloon");
    }

    private void Explode()
    {
        if (base.photonview.IsMine)
        {
            base._rigidbody.AddForce(Vector3.up * power);
            Invoke(nameof(Inst), 0.2f);
        }
    }

    void Inst()
    {
        GameObject bal = PhotonNetwork.Instantiate(balloon.name, transform.position, Quaternion.identity);
    }
}