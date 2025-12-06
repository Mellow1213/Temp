using Inventory.Scripts.Core.ScriptableObjects.Items;
using Inventory.Scripts.Core.ScriptableObjects;
using UnityEngine;
using Inventory.Scripts.Core.ItemsMetadata;
using Inventory.Scripts.Core.ScriptableObjects.Datastores;
using Inventory.Scripts.Core.Items;
using System.Collections.Generic;
using UnityEngine.UI;
using Random = UnityEngine.Random;
using System;

public class ShopController : MonoBehaviour
{
    private static ShopController instance = null;

    [Header("Datasource Items")]
    [SerializeField]
    private DatastoreItems datastoreItems;
    [SerializeField] 
    private DatastoreItems cargoItemDataStore;

    [SerializeField] private InventorySupplierSo _inventorySupplierSo;  // inventory supplier scriptable object
    [SerializeField] private InventorySo _playerInventorySo;            // player inventory scriptable object

    [Header("Reference")][SerializeField] private InventorySupplierSo inventorySupplierSo;

    [SerializeField] private Text moneyText;


    public List<ItemDataSo> purchasedItems;
    public List<ItemDataSo> acceptedCargo;

    public Fragile fixFragile;

    [SerializeField] private Item[] cargoItems;

    public static ShopController Instance
    {
        get
        {
            if (instance is null)
            {
                return null;
            }

            return instance;
        }
    }

    private void Awake()
    {
        purchasedItems = new List<ItemDataSo>();
        
        instance = this;
    }

    private void Start()
    {
        GenerateCargo();
    }

    public void BuyItem(Item item)
    {
        if (GameManager.Instance.money - item.GetItemDataSo().price >= 0)
        {
            purchasedItems.Add(item.GetItemDataSo());
            GameManager.Instance.money -= item.GetItemDataSo().price;
            RefreshMoney();
        }
    }

    public void ReceiveCargo(Item item)
    {
        ItemDataSo cargoDataSo = item.GetItemDataSo();

        acceptedCargo.Add(cargoDataSo);
    }

    public void RefreshMoney()
    {
        moneyText.text = GameManager.Instance.money.ToString();
    }

    public void GenerateAndInsertItems(ItemTable _containerInventoryItem)
    {
        if (purchasedItems.Count == 0)
        {
            return;
        }

        var itemTable = _containerInventoryItem;

        if (itemTable.InventoryMetadata is not ContainerMetadata containerMetadata) return;

        var grids = containerMetadata.GridsInventory;

        foreach (var itemDataSo in purchasedItems)
        {
            inventorySupplierSo.FindPlaceForItemInGrids(itemDataSo, grids);
        }

        purchasedItems.Clear();
    }

    public void GenerateCargo()
    {
        for (int i = 0; i < 5; i++)
        {
            Fragile fragile = GetRandomFragile();

            float value = GetRandomValue();
            float weight = Random.Range(10.0f, 15.0f);
            float durabilty = Random.Range(2.0f, 4.0f);
            int destination = 0;
            int cargoDataSoID = Convert.ToInt32(fragile);

            ItemDataSo cargoDataSo = cargoItemDataStore.GetItemFromID(cargoDataSoID);

            cargoItems[i].SetItemDataSo(cargoDataSo);
        }
    }

    public void InsertCargo(ItemTable _containerInventoryCargo)
    {
        if (acceptedCargo.Count == 0)
        {
            return;
        }

        var itemTable = _containerInventoryCargo;

        if (itemTable.InventoryMetadata is not ContainerMetadata containerMetadata) return;

        var grids = containerMetadata.GridsInventory;

        for (int i = 0; i < acceptedCargo.Count; i++)
        {
            inventorySupplierSo.FindPlaceForItemInGrids(acceptedCargo[i], grids);
        }

        acceptedCargo.Clear();
    }

    Fragile GetRandomFragile()
    {
        int fragileLength = System.Enum.GetValues(typeof(Fragile)).Length;
        return (Fragile)Random.Range(0, fragileLength);
    }

    float GetRandomValue()
    {
        return Random.Range(90.0f, 110.0f);
    }
}
