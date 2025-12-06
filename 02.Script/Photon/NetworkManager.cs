using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using System.Threading.Tasks;
using Unity.VisualScripting;

// MainScene에서 Photon Network가 동작하는 스크립트
// PhotonNetwork. 어쩌구 코드들만 남아있을 것
public class NetworkManager : MonoBehaviourPunCallbacks
{
    private static NetworkManager instance = null;
    public PhotonView PV;

    public float matchingTime;
    private int min, sec;
    public bool isFirstConnected;
    public bool isLoadOnNow = true;

    public static NetworkManager Instance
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
        instance = this;
    }

    private void Start()
    {
        if (!PhotonNetwork.IsConnected)
        {
            MainGUIManager.Instance.ControlAllPanels(true, false, false);
            isFirstConnected = true;
        }
    }

    void Update()
    {
        // Debug.Log(SceneLoader.Instance.nowScene.name);
        // if (SceneLoader.Instance.nowScene.name != "StartScene") return;
        // MainGUIManager.Instance.UpdatePhotonStatusText(PhotonNetwork.NetworkClientState.ToString());
        MainGUIManager.Instance.UpdateLobbyInfoText(PhotonNetwork.LocalPlayer.NickName, (PhotonNetwork.CountOfPlayers - PhotonNetwork.CountOfPlayersInRooms), PhotonNetwork.CountOfPlayers);

        if (PhotonNetwork.InRoom)
        {
            // 매칭 대기 시간이 모두 지나면 게임 시작
            if (matchingTime <= 0)
            {
                MainGUIManager.Instance.roomPanel.SetActive(false);
                SceneLoader.Instance.LoadGameScene();
                matchingTime = 10.0f;
            }
            // 방에 인원이 가득 차면 게임 시작
            if (PhotonNetwork.CurrentRoom.PlayerCount == PhotonNetwork.CurrentRoom.MaxPlayers)
            {
                MainGUIManager.Instance.roomPanel.SetActive(false);
                SceneLoader.Instance.LoadGameScene();
                matchingTime = 10.0f;
            }

            CalcMatchingTime();
        }
    }

    private void CalcMatchingTime()
    {
        if (PhotonNetwork.InRoom && matchingTime > 0)
        {
            matchingTime = matchingTime >= 0 ? matchingTime - Time.deltaTime : 0;
            // 남은 시간을 분과 초로 변환
            min = Mathf.FloorToInt(matchingTime / 60f);
            sec = Mathf.FloorToInt(matchingTime % 60f);

            // UI에 표시
            MainGUIManager.Instance.UpdateTimerText(min, sec);
        }
    }

    #region 포톤서버연결, 로비연결
    public void Connect() => PhotonNetwork.ConnectUsingSettings();

    public override void OnConnectedToMaster()
    {
        PhotonNetwork.LocalPlayer.NickName = PhotonNetwork.LocalPlayer.NickName == null
            ? MainGUIManager.Instance.nickNameInput.text
            : PhotonNetwork.LocalPlayer.NickName;
        PhotonNetwork.JoinLobby();
        PhotonNetwork.AutomaticallySyncScene = true;
    }

    public override void OnJoinedLobby()
    {
        PhotonNetwork.LocalPlayer.NickName = MainGUIManager.Instance.nickNameInput.text;
        if (isFirstConnected)
        {
            MainGUIManager.Instance.ControlAllPanels(false, true, false);
            isFirstConnected = !isFirstConnected;
        }
    }

    public void Disconnect() => PhotonNetwork.Disconnect();

    public override void OnDisconnected(DisconnectCause cause) => MainGUIManager.Instance.ControlAllPanels(true, false, false);

    #endregion

    #region 방
    private void CreateRoom() => PhotonNetwork.CreateRoom("Room" + Random.Range(0, 100), new RoomOptions { MaxPlayers = 4 });

    public void JoinRandomRoom() => PhotonNetwork.JoinRandomRoom();

    public void LeaveRoom()
    {
        switch (SceneLoader.Instance.nowScene.name)
        {
            case "StartScene":
                PhotonNetwork.LeaveRoom();
                break;
            case "GameScene":
                PhotonNetwork.LeaveRoom();
                LeaveGameAsync();
                break;
            case "Map0":
                PhotonNetwork.LeaveRoom();
                LeaveGameAsync();
                break;
            case "UrbanDistrict_01_P":
                PhotonNetwork.LeaveRoom();
                LeaveGameAsync();
                break;
        }
    }

    async void LeaveGameAsync()
    {
        // await WaitToLeaveGameAsync();
        await Task.Delay(3000);
        SceneLoader.Instance.LoadMainScene();
    }

    public void CloseRoom()
    {
        PhotonNetwork.CurrentRoom.IsOpen = false;
        PhotonNetwork.CurrentRoom.IsVisible = false;
        // PhotonNetwork.CloseConnection(PhotonNetwork.LocalPlayer);
    }

    public override void OnJoinedRoom()
    {
        MainGUIManager.Instance.RoomRenewal(PhotonNetwork.CurrentRoom.PlayerCount, PhotonNetwork.CurrentRoom.MaxPlayers);
        PV.RPC("ResetMatchingTimeRPC", RpcTarget.All);
    }

    public override void OnCreateRoomFailed(short returnCode, string message) => CreateRoom();

    public override void OnJoinRandomFailed(short returnCode, string message) => CreateRoom();

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        MainGUIManager.Instance.RoomRenewal(PhotonNetwork.CurrentRoom.PlayerCount, PhotonNetwork.CurrentRoom.MaxPlayers);
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        MainGUIManager.Instance.RoomRenewal(PhotonNetwork.CurrentRoom.PlayerCount, PhotonNetwork.CurrentRoom.MaxPlayers);
    }

    [PunRPC]
    private void ResetMatchingTimeRPC()
    {
        matchingTime = 5.0f;
    }

    #endregion

    // GameManager에서 스폰 포인트 인덱스 배열을 받음
    public void SendSpawnPointIndex(int[] spawnPointIndex)
    {
        PV.RPC("SyncSpawnPointsArray", RpcTarget.AllBufferedViaServer, spawnPointIndex);
    }

    // 재배열한 스폰 포인트 배열을 동기화
    [PunRPC]
    public void SyncSpawnPointsArray(int[] spawnPointIndex)
    {
        SceneLoader.Instance.spawnPointIndex = spawnPointIndex;
    }
}
