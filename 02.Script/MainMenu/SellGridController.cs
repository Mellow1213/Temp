using System;
using Inventory.Scripts.Core.Displays.Filler;
using Inventory.Scripts.Core.Helper;
using Inventory.Scripts.Core.Items;
using Inventory.Scripts.Core.Items.Grids;
using Inventory.Scripts.Core.ItemsMetadata;
using Inventory.Scripts.Core.ScriptableObjects;
using Inventory.Scripts.Core.ScriptableObjects.Configuration.Anchors;
using Inventory.Scripts.Core.ScriptableObjects.Items;
using TMPro;
using UnityEngine;

public class SellGridController : MonoBehaviour
{
    [Header("Inventory Supplier So")]
    [SerializeField]
    private InventorySupplierSo inventorySupplierSo;

    [Header("Environment Container Holder Settings")]
    [SerializeField]
    public ItemContainerDataSo itemContainerDataSo;

    [Header("Environment Container Holder Settings")]
    [SerializeField]
    public ItemContainerDataSo inventoryContainerDataSo;

    [Header("Displaying on...")]
    [SerializeField]
    private ContainerDisplayAnchorSo containerDisplayAnchorSo;

    [Header("Displaying on...")]
    [SerializeField]
    private ContainerDisplayAnchorSo inventoryDisplayAnchorSo;

    public Action<bool> OnChangeOpenState;

    // displayFiller for ScrollArea_Environment Component
    public DisplayFiller _displayFiller;

    private ItemTable _containerInventoryItem;
    private ItemTable _mainMenuInventoryItem;

    private ContainerMetadata containerMetadata;

    [SerializeField]
    private TMP_Text sellItemListText;

    public bool _isOpen = false;

    private string sellItemList;

    private int sellItemPrice = 0;

    private void OnEnable()
    {
        if (_mainMenuInventoryItem is null)
        {
            InitializeEnvironmentContainer();
        }

        if (GameManager.Instance.mainInventoryItemJSON is not null)
        {
            containerMetadata = (ContainerMetadata)_mainMenuInventoryItem.InventoryMetadata;
            inventorySupplierSo.ClearGridTables(containerMetadata.GridsInventory);

            foreach (string json in GameManager.Instance.mainInventoryItemJSON)
            {
                ItemTable itemTable = TreeSerialization.Instance.MakeTree(json);

                inventorySupplierSo.PlaceItem(new ItemDataSo(), containerMetadata.GridsInventory[0], itemTable.OnGridPositionX, itemTable.OnGridPositionY, itemTable);
            }
        }

        ShopController.Instance.GenerateAndInsertItems(_mainMenuInventoryItem);
    }

    private void OnDisable()
    {
        containerMetadata = (ContainerMetadata)_mainMenuInventoryItem.InventoryMetadata;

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

        if (!inventoryDisplayAnchorSo)
        {
            Debug.LogError(
                "Error configuring Environment Container Holder... Property ContainerDisplayAnchorSo has not being set."
                    .Configuration());
        }

        containerDisplayAnchorSo.OpenContainer(_containerInventoryItem);
        inventoryDisplayAnchorSo.OpenContainer(_mainMenuInventoryItem);

        OnChangeOpenState?.Invoke(_isOpen);
    }

    public void InitializeEnvironmentContainer()
    {
        _containerInventoryItem =
            inventorySupplierSo.InitializeEnvironmentContainer(itemContainerDataSo, transform);

        _mainMenuInventoryItem =
                inventorySupplierSo.InitializeEnvironmentContainer(inventoryContainerDataSo, transform);
    }

    public void SellItem()
    {
        sellItemListText.text = "↓ Selling Items ↓\n";
        sellItemList = "";

        ContainerMetadata containerMetadata = (ContainerMetadata)_containerInventoryItem.InventoryMetadata;

        GridTable gridTable = containerMetadata.GridsInventory[0];

        ItemTable[] itemTable = gridTable.GetAllItemsFromGrid();

        RecursionForSellItem(itemTable);

        sellItemListText.text += sellItemList;
        GameManager.Instance.money += sellItemPrice;

        ShopController.Instance.RefreshMoney();

        inventorySupplierSo.ClearGridTables(containerMetadata.GridsInventory);
    }

    public void RecursionForSellItem(ItemTable[] _allItemsFromGrid)
    {   // 매개변수로 받은 Grid 내의 모든 아이템 크기만큼 반복
        for (int i = 0; i < _allItemsFromGrid.Length; i++) //
        {
            sellItemPrice += _allItemsFromGrid[i].ItemDataSo.price;
            sellItemList += $"{_allItemsFromGrid[i].ItemDataSo.name}\n";

            if (_allItemsFromGrid[i].InventoryMetadata is ContainerMetadata _containerMetadata)
            {   // 만약 아이템이 컨테이너라면
                // 해당 컨테이너의 모든 Grid를 받아옴
                var gridsInventory = _containerMetadata.GridsInventory;

                for (int j = 0; j < gridsInventory.Count; j++)
                {   // Grid를 순회하면서
                    // 각 Grid에 있는 모든 아이템을 받아옴
                    ItemTable[] _allItemsFromNextGrid = gridsInventory[j].GetAllItemsFromGrid();

                    if (_allItemsFromNextGrid.Length > 0)
                    {   // GridTable에 아이템이 존재하는 경우
                        for (int k = 0; k < _allItemsFromNextGrid.Length; k++)
                        {   // 아이템의 갯수만큼 다시 진입함
                            RecursionForSellItem(_allItemsFromNextGrid);
                        }
                    }
                }
            }
        }
    }
}