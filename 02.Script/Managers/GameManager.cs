using Inventory.Scripts.Core.Holders;
using Inventory.Scripts.Core.Items;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using System.Threading.Tasks;
using Inventory.Scripts.Core.ScriptableObjects.Configuration.Anchors;
using Inventory.Scripts.Core.ItemsMetadata;
using System.Collections.Generic;
using System.Linq;

public class GameManager : MonoBehaviourPunCallbacks
{
    private static GameManager instance = null;
    public PhotonView PV;

    // player conainer itemTable
    public ItemTable[] _containerHolders = new ItemTable[3];
    // [0] : 조끼 인벤토리    [1] : 가방 인벤토리   [2] : 지갑 인벤토리

    public ItemTable[] _itemHolders = new ItemTable[7];
    /* [0] : 헬멧 인벤토리        [1] : 주무기 인벤토리1    [2] : 주무기 인벤토리2  [3] : 보조무기 인벤토리  *
     * [4] : 근접무기 인벤토리    [5] : 투척무기 인벤토리1  [6] : 투척무기 인벤토리2                        */

    public string[] mainInventoryItemJSON;

    public int money = 100000;
    public Transform[] spawnPoints;
    public int[] spawnPointIndex;
    public int spawnPointCount = 0;

    public float inGameTime;
    private int min, sec;
    public bool isGameOver, isSpawnPointShuffled, isPlayerSpawned;

    public static GameManager Instance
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
        if (instance is null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {

    }

    private void Update()
    {
        /*
        // 게임 > 스타트때 사용
        inGameTime = 5f;
        isGameOver = false;
        isPlayerSpawned = false;
        */
        if (!SceneLoader.Instance.nowScene.name.Equals("UrbanDistrict_01_P"))
        {
            inGameTime = 900f;
            isGameOver = false;
        }

        if (SceneLoader.Instance.nowScene.name.Equals("UrbanDistrict_01_P"))
        {
            inGameTime = inGameTime >= 0 ? inGameTime - Time.deltaTime : 0;

            // ------- 타이머 동작 ----------------------
            if (isPlayerSpawned)
            {
                // 남은 시간을 분과 초로 변환
                min = Mathf.FloorToInt(inGameTime / 60f);
                sec = Mathf.FloorToInt(inGameTime % 60f);
                // UI로 표시
                UIManager.Instance.UpdateInGameTimerText(min, sec);
            }

            // 인게임 시간이 다 지나면 방을 닫고 전원 로비로 복귀
            if (inGameTime <= 0 && !isGameOver)
            {
                isGameOver = !isGameOver;
                isPlayerSpawned = !isPlayerSpawned;

                UIManager.Instance.SetCursorForUI(true);
                SceneLoader.Instance.isPlayerSpawned = false;
                NetworkManager.Instance.LeaveRoom();
            }
        }
    }

    public void PlayerSpawnSequence()
    {
        Debug.Log(PhotonNetwork.NetworkClientState.ToString());
        // ---------- 스폰 포인트 동기화 -------------
        // 내가 마스터 클라이언트이고, 스폰 포인트가 셔플되지 않았다면
        if (PhotonNetwork.IsMasterClient && !isSpawnPointShuffled)
        {
            // ----- 방을 닫음 (중도 난입 불가) --------
            NetworkManager.Instance.CloseRoom();
        }
    }
}