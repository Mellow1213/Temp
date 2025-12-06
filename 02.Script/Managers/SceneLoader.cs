using UnityEngine;
using Photon.Pun;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// 씬 이동 관련 내용을 담는 스크립트
// 메인 화면 <-> 게임에 필요한 기능 위주로 구현
public class SceneLoader : MonoBehaviour
{
    private static SceneLoader instance = null;

    [SerializeField] private MainMenuInventoryContainer _mainMenuInventoryContainer;

    public bool isPlayerSpawned;

    public int[] spawnPointIndex;

    public Transform[] spawnPoints;

    public Scene nowScene { get; private set; }

    public static SceneLoader Instance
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

    void Awake()
    {
        //Screen.SetResolution(960, 540, false);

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

    void Start()
    {

    }

    void Update()
    {
        nowScene = SceneManager.GetActiveScene();

        if (!nowScene.name.Equals("UrbanDistrict_01_P"))
        {
            isPlayerSpawned = false;
        }

        if (nowScene.name != "StartScene" && !isPlayerSpawned)
        {
            // "Spawn Points" 오브젝트를 찾아옴
            GameObject spawnPointsObject = GameObject.Find("SpawnPoints");

            // "Spawn Points" 오브젝트가 존재한다면
            if (spawnPointsObject is not null)
            {
                // "Spawn Points" 오브젝트의 자식들을 모두 가져와서 배열에 넣음
                List<Transform> spawnPointList = new List<Transform>(spawnPointsObject.GetComponentsInChildren<Transform>());
                spawnPointList.RemoveAt(0);

                // 배열의 첫 번째 요소는 부모 자신이므로 제거
                spawnPoints = spawnPointList.ToArray();
            }

            PlayerSpawn();
            isPlayerSpawned = true;
        }
    }

    public async void LoadGameScene()
    {
        _mainMenuInventoryContainer.MoveMainInventoryToGame(); // 맵 이동 전 메인 메뉴 인벤토리의 장착한 아이템을 GameManager에 백업
        // 맵으로 이동 코드 - 로컬에서 자신에 환경에 맞게 활성화
        // PhotonNetwork.LoadLevel("Playground"); // 맵으로 이동 (준호)

        if (PhotonNetwork.IsMasterClient)
        {
            ShuffleSpawnPointsArray();

            //GameManager.Instance.PlayerSpawnSequence();
        }

        await Task.Delay(1000);

        PhotonNetwork.LoadLevel("UrbanDistrict_01_P"); // 맵으로 이동 (세진)
    }

    public void LoadMainScene()
    {
        SceneManager.LoadScene("StartScene");
    }

    // 스폰 포인트 배열을 랜덤하게 재배열하는 함수
    private void ShuffleSpawnPointsArray()
    {
        var rnd = new System.Random();

        HashSet<int> set = new HashSet<int>();

        while (set.Count != 4)
        {
            set.Add(rnd.Next(0, 4));
        }

        // 스폰 포인트 배열을 모두에게 동기화
        NetworkManager.Instance.SendSpawnPointIndex(set.ToArray());
    }

    // 플레이어 스폰하는 함수 
    private void PlayerSpawn()
    {
        // Photon Network를 사용하여 각 플레이어에게 고유한 시작 위치 부여
        int playerIndex = PhotonNetwork.LocalPlayer.ActorNumber - 1; // Photon Network에서 플레이어의 고유 인덱스를 가져옴

        if (playerIndex >= 0 && playerIndex < spawnPoints.Length)
        {
            Transform selectedSpawnPoint = spawnPoints[spawnPointIndex[playerIndex]];
            PhotonNetwork.Instantiate("vShooterController_SK_SOF_A_No_Inven", selectedSpawnPoint.position, Quaternion.identity);
        }
    }
}