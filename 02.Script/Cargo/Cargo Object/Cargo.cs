using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using Photon.Pun;
using Inventory.Scripts.Core.ScriptableObjects.Items;

public class Cargo : MonoBehaviour
{
    public enum CargoState
    {
        free,
        fix,
        broken,
    }

    public CargoState cargoState;
    
    public CargoData cargoData;
    protected PhotonView photonview;

    [SerializeField] private int id;
    public int stackIndex;
    public int lastHandlePlayerID
    {
        get => id;  
        set => id = value;
    }

    [SerializeField] private string cargoName;
    [SerializeField] private float value;
    [SerializeField] private float weight;
    [SerializeField] private float durability;
    [SerializeField] private int deliveryDestination;

    [SerializeField] private CargoCoverAnimControl anim;

    public ItemDataSo cargoDataSo;

    private bool isBroken = false;
    private bool isGrabbable;
    public bool isChecking;
    protected float destroyTime;

    //private MeshRenderer _renderer;
    protected Rigidbody _rigidbody;

    protected delegate void BrokeDelegate();

    protected BrokeDelegate brokeDelegate;

    public string GetCargoName() { return cargoName; }
    public float GetValue() { return value; }
    
    public void SetData(string name, float value, float weight, float durability, int array, ItemDataSo cargoDataSo)
    {
        cargoName = name;
        this.value = value;
        this.weight = weight;
        this.durability = durability;
        this.deliveryDestination = array;
        this.cargoDataSo = cargoDataSo;
        destroyTime = cargoData.destroyTime;
    }
    
    public bool MatchDestination(int deliveryPointIndex)
    {
        return deliveryDestination == deliveryPointIndex;
    }

    protected virtual void Start()
    {
        photonview = GetComponent<PhotonView>();
        brokeDelegate = Broke;
        InitBaseField();
        InitCargoModel();
        anim = GetComponentInChildren<CargoCoverAnimControl>();
    }

    // Initialize parent cargo script's field
    void InitBaseField()
    {
        _rigidbody = GetComponent<Rigidbody>();
        FixOnCargoStack(false);
        isGrabbable = true;
    }

    // Initialize child cargo modeling
    void InitCargoModel()
    {
        Transform T = transform;
        GameObject modeling = Instantiate(cargoData.model, T.position, T.localRotation);
        modeling.transform.SetParent(transform);
        //_renderer = transform.GetChild(0).GetComponent<MeshRenderer>();
    }

    public bool GetIsGrabbable()
    {
        // 먼저 isGrabbable과 !isBroken 조건을 확인
        if (!isGrabbable || isBroken)
        {
            return false;
        }

        // 그 다음 특정 구역 내의 로직을 평가
        if (isChecking)
        {
            // 특정 구역 내에 있고 로컬 플레이어의 ActorNumber와 일치하는 경우에만 true 반환
            return PhotonNetwork.LocalPlayer.ActorNumber == id;
        }

        // 특정 구역 밖에 있을 경우는 항상 잡을 수 있음
        return true;
    }

    public void FixOnCargoStack(bool state)
    {
        isGrabbable = !state;
        _rigidbody.constraints = state ? RigidbodyConstraints.FreezeAll : RigidbodyConstraints.None;
    }

    public void TakeDamage(Vector3 hitDirection, float damage)
    {
        photonview.RPC("TakeDamageRPC", RpcTarget.All, hitDirection, damage);
    }
    
    [PunRPC] 
    public void TakeDamageRPC(Vector3 hitDirection, float damage)
    {
        if (durability > 0)
        {
            durability -= damage;
            if (durability <= 0 && !isBroken)
            {
                isBroken = true;
                brokeDelegate();
                _rigidbody.AddForce(hitDirection.normalized * 5000); // Customize the force as needed
            }
        }
    }
    
    protected void Broke()
    {
        value = 0;
        anim.OpenCover();
        CargoStack cargoStack = GetComponentInParent<CargoStack>();
        if(cargoStack is not null && photonview.IsMine)
            cargoStack.UnloadCargo(stackIndex);
        StartCoroutine(Collapse());;
        isGrabbable = false;
    }

    private IEnumerator Collapse()
    {
        yield return new WaitForSeconds(destroyTime);
        if(photonview.IsMine)
            PhotonNetwork.Destroy(gameObject);
    }
}