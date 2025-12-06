using Inventory.Scripts.Core.ScriptableObjects.Datastores;
using UnityEngine;
using Photon.Pun;
using Inventory.Scripts.Core.ScriptableObjects.Items;

public class ItemSpawn : MonoBehaviour
{
    [SerializeField]
    private DatastoreItems datastoreItems;

    void Start()
    {
        ItemDataSo itemDataSo = datastoreItems.items[Random.Range(12, 65)];

        PhotonNetwork.Instantiate($"{itemDataSo.ItemDataTypeSo.name}/{itemDataSo.name}", this.transform.position, Quaternion.identity);
    }
}
