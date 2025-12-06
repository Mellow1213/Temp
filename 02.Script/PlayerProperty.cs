using System;
using System.Collections;
using Photon.Pun;
using UnityEngine;

[DisallowMultipleComponent]
public class PlayerProperty : MonoBehaviour
{
    // Player's Max-value presets
    private const float maxHP = 100f;

    public float maxStamina = 100f;
    public float staminaRegeneration = 10f;
    public float maxWeight = 100f;

    // Player's propertiy fields
    [SerializeField] private float currentHP;
    [SerializeField] private float currentStamina;
    private float currentWeight;

    private PhotonView PV;

    // Check Player's State is Dead or Alive
    public bool isDead { get; private set; } = false;


    void Start()
    {
        currentHP = maxHP;
        currentStamina = maxStamina;
        currentWeight = 0;
        PV = GetComponent<PhotonView>();
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            Debug.Log(currentHP);
        }
    }

    public void TakeDamage(float damage)
    {
        PV.RPC("RPC_TakeDamage", RpcTarget.AllBufferedViaServer, damage);
    }

    [PunRPC]
    void RPC_TakeDamage(float damage)
    {
        currentHP -= damage;

        if (currentHP <= 0)
        {
            PV.RPC("RPC_Dead", RpcTarget.AllBufferedViaServer);
        }
    }

    [PunRPC]
    void RPC_Dead()
    {
        isDead = true;
    }

    public void Heal(float amount)
    {
        currentHP = Math.Min(currentHP + amount, maxHP);
    }

    public void Toxic()
    {
        PV.RPC("RPC_Toxic", RpcTarget.AllBuffered);
    }

    [PunRPC]
    void RPC_Toxic()
    {
        if (PV.IsMine)
        {
            currentHP -= 1;
            if (currentHP <= 0)
            {
                PV.RPC("RPC_Dead", RpcTarget.AllBufferedViaServer);
            }
        }
    }
}
