using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "TPS/Gun")]
public class GunInfo : ScriptableObject
{
    public string gunName;
    public float damage;
    public GameObject bullet;
}