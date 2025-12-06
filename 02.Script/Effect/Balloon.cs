using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class Balloon : MonoBehaviour
{
    [SerializeField] private float blastTime;
    [SerializeField] private float destoryTime;
    private float timer = 0;

    private void Update()
    {
        if (timer <= destoryTime)
        {
            timer += Time.deltaTime;
            if (timer <= blastTime)
            {
                transform.localScale += new Vector3(1f, 1f, 1f) * Time.deltaTime;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
}