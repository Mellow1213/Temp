using System;
using System.Collections.Generic;
using Inventory.Scripts.Core.Displays.Filler;
using Inventory.Scripts.Core.Helper;
using Inventory.Scripts.Core.Holders;
using Inventory.Scripts.Core.Items;
using Inventory.Scripts.Core.Items.Grids;
using Inventory.Scripts.Core.ItemsMetadata;
using Inventory.Scripts.Core.ScriptableObjects;
using Inventory.Scripts.Core.ScriptableObjects.Configuration.Anchors;
using Inventory.Scripts.Core.ScriptableObjects.Items;
using UnityEngine;

public class MainMenuInventoryContainer : MonoBehaviour
{
    [Header("Inventory Supplier So")]
    [SerializeField]
    private InventorySupplierSo inventorySupplierSo;

    [Header("Environment Container Holder Settings")]
    [SerializeField]
    public ItemContainerDataSo itemContainerDataSo;

    [Header("Environment Container Holder Settings")]
    [SerializeField]
    public ItemContainerDataSo CargoContainerDataSo;

    [Header("Displaying on...")]
    [SerializeField]
    private ContainerDisplayAnchorSo containerDisplayAnchorSo;

    public Action<bool> OnChangeOpenState;

    // displayFiller for ScrollArea_Environment Component
    public DisplayFiller _displayFiller;

    private ItemTable _containerInventoryItem;
    private ItemTable _containerInventoryCargo;

    // player conainer
    [Header("Container Holder")]
    [SerializeField] private ContainerHolder[] _containerHolders = new ContainerHolder[3];
    // [0] : 조끼 인벤토리    [1] : 가방 인벤토리   [2] : 지갑 인벤토리

    [Header("Item Holder")]
    [SerializeField] private ItemHolder[] _itemHolders = new ItemHolder[7];
    /* [0] : 헬멧 인벤토리        [1] : 주무기 인벤토리1    [2] : 주무기 인벤토리2  [3] : 보조무기 인벤토리  *
     * [4] : 근접무기 인벤토리    [5] : 투척무기 인벤토리1  [6] : 투척무기 인벤토리2                        */

    public bool _isOpen = false;

    private void OnEnable()
    {
        if (_containerInventoryItem is null)
        {
            InitializeEnvironmentContainer();
        }

        if (GameManager.Instance.mainInventoryItemJSON is not null)
        {
            ContainerMetadata containerMetadata = (ContainerMetadata)_containerInventoryItem.InventoryMetadata;
            inventorySupplierSo.ClearGridTables(containerMetadata.GridsInventory);

            foreach (string json in GameManager.Instance.mainInventoryItemJSON)
            {
                ItemTable itemTable = TreeSerialization.Instance.MakeTree(json);

                inventorySupplierSo.PlaceItem(new ItemDataSo(), containerMetadata.GridsInventory[0], itemTable.OnGridPositionX, itemTable.OnGridPositionY, itemTable);
            }
        }

        ShopController.Instance.GenerateAndInsertItems(_containerInventoryItem);
        ShopController.Instance.InsertCargo(_containerInventoryCargo);
    }

    private void OnDisable()
    {
        ContainerMetadata containerMetadata = (ContainerMetadata)_containerInventoryItem.InventoryMetadata;

        GridTable gridTable = containerMetadata.GridsInventory[0];

        ItemTable[] itemTable = gridTable.GetAllItemsFromGrid();

        GameManager.Instance.mainInventoryItemJSON = new string[itemTable.Length];

        for (int i = 0; i < itemTable.Length; i++)
        {
            GameManager.Instance.mainInventoryItemJSON[i] = TreeSerialization.Instance.MakeJSON(itemTable[i]);
        }
    }

    private void Start()
    {
        if (!containerDisplayAnchorSo)
        {
            Debug.LogError(
                "Error configuring Environment Container Holder... Property ContainerDisplayAnchorSo has not being set."
                    .Configuration());
        }

        containerDisplayAnchorSo.OpenContainer(_containerInventoryCargo);
        containerDisplayAnchorSo.OpenContainer(_containerInventoryItem);

        OnChangeOpenState?.Invoke(_isOpen);
    }

    public void InitializeEnvironmentContainer()
    {
        _containerInventoryCargo =
            inventorySupplierSo.InitializeEnvironmentContainer(CargoContainerDataSo, transform);

        _containerInventoryItem =
            inventorySupplierSo.InitializeEnvironmentContainer(itemContainerDataSo, transform);
    }

    public void MoveMainInventoryToGame()
    {
        for (int i = 0; i < _containerHolders.Length; i++)
        {
            if (_containerHolders[i].isEquipped)
            {
                GameManager.Instance._containerHolders[i] = _containerHolders[i].GetItemEquipped().ItemTable;
            }
        }

        // 플레이어가 장착하고 있는 아이템을 동기화하기 위해 playerEquipment 리스트에 추가
        for (int i = 0; i < _itemHolders.Length; i++)
        {
            if (_itemHolders[i].isEquipped)
            {
                GameManager.Instance._itemHolders[i] = _itemHolders[i].GetItemEquipped().ItemTable;
            }
        }
    }
}