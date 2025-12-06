using System;
using UnityEngine;
using Photon.Pun;
using Random = UnityEngine.Random;
using Inventory.Scripts.Core.ScriptableObjects.Items;
using Inventory.Scripts.Core.ScriptableObjects.Datastores;

[RequireComponent(typeof(CargoSet), typeof(PhotonView))]
public class CargoCreator : MonoBehaviour
{
    public Transform cargoSpawnTransform;
    [SerializeField] private GameObject cargoTemplete;

    [SerializeField] private DatastoreItems cargoItemDataStore;

    private PhotonView photonView;

    public Fragile fixFragile;
    public bool useRandomCargoFragile;
    [SerializeField] private int allDeliveryPointNum;

    void Awake()
    {
        photonView = GetComponent<PhotonView>();
    }

    public void Update()
    {
        // Temp function to test SpawnCargo
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            CommandGenerateCargo();
            Debug.LogWarning("Cargo Creator에 Legacy 코드 존재!! 의도한 메시지가 아니라면 Refactor 필요");
        }
    }

    public void CommandGenerateCargo()
    {
        GenerateCargo(Fragile.Normal);
        // Implement something that Check or Process logic while cargoes are Generating...
    }
    
    private void GenerateCargo(Fragile commandFragile)
    {
        GameObject spawnCargo = PhotonNetwork.Instantiate(cargoTemplete.name, cargoSpawnTransform.position,
            cargoSpawnTransform.rotation);
        
        Fragile fragile = useRandomCargoFragile ? GetRandomFragile() : commandFragile;

        CargoSet cargoSet = GetComponent<CargoSet>();
        
        float value = cargoSet.Value(fragile);
        float weight = cargoSet.Weight(fragile);
        float durabilty = cargoSet.Durability(fragile);
        int destination = RandomDestination();
        int num = Random.Range(0, 2);
        // local에서 모든 랜덤 값을 정하고 RPC로 호출해야 모든 local의 화물이 같은 값을 가지도록 보장할 수 있음!!
        photonView.RPC(nameof(CargoFieldSet), RpcTarget.AllBuffered, spawnCargo.GetComponent<PhotonView>().ViewID,
            (int)fragile, value, weight, durabilty, destination, num);
    }

    int RandomDestination()
    {
        return Random.Range(0, allDeliveryPointNum);
    }

    void AddFragileComponent(ref GameObject cargoObject, Fragile fragile)
    {
        Type componentType = fragile switch
        {
            Fragile.Normal => typeof(Cargo),
            Fragile.Bomb => typeof(CargoBlast),
            Fragile.Balloon => typeof(CargoBalloon),
            Fragile.Toxic => typeof(CargoToxic),
            _ => typeof(Cargo)
        };
        
        cargoObject.AddComponent(componentType);
    }
    
    [PunRPC]
    void CargoFieldSet(int viewID, Fragile fragile, float value, float weight, float durability, int destination, int num)
    {
        PhotonView spawnCargo = PhotonView.Find(viewID);
        GameObject spawnCargoObject = spawnCargo.gameObject;

        AddFragileComponent(ref spawnCargoObject, fragile);
        Cargo cargo = spawnCargoObject.GetComponent<Cargo>();
        ItemDataSo carogDataSo = cargoItemDataStore.GetItemFromID((int)fragile);

        CargoSet cargoSet = GetComponent<CargoSet>();
        cargo.cargoData = cargoSet.CargoData(fragile, num);
        cargo.SetData("test", value, weight, durability, destination, carogDataSo);
    }

    Fragile GetRandomFragile()
    {
        int fragileLength = System.Enum.GetValues(typeof(Fragile)).Length;
        return (Fragile)Random.Range(0, fragileLength);
    }
}