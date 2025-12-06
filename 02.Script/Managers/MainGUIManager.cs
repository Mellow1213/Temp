using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Threading.Tasks;

// MainScene에서 GUI와 상호작용할 때, 불리는 기능만 있는 스크립트
public class MainGUIManager : MonoBehaviour
{
    private static MainGUIManager instance = null;

    [Header("LoginPanel")]
    public GameObject loginPanel;
    public InputField nickNameInput;

    [Header("LobbyPanel")]
    public GameObject lobbyPanel;
    public TMP_Text userNameText;
    public TMP_Text lobbyInfoText;
    
    public int purcIndex;
    public GameObject[] shopReactions;
    public TMP_Text[] purchaseText;
    
    [Header("RoomPanel")]
    public GameObject roomPanel;
    public TMP_Text roomInfoText;
    public TMP_Text timerText;

    [Header("ETC")]
    public TMP_Text statusText;
    
    public static MainGUIManager Instance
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
        Screen.SetResolution(960, 540, false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        instance = this;
    }
    
    void Start()
    {
       
    }
    
    void Update()
    {
        
    }
    
    public void ControlAllPanels(bool isLoginPanel, bool isLobbyPanel, bool isRoomPanel)
    {
        loginPanel.SetActive(isLoginPanel);
        lobbyPanel.SetActive(isLobbyPanel);
        roomPanel.SetActive(isRoomPanel);
    }
    
    #region 텍스트를 업데이트 하는 함수들 모음
    // PhotonNetwork 상태를 디버깅하기 위해 필요한 텍스트를 업데이트 하는 함수
    // public void UpdatePhotonStatusText(string _statusText)
    // {
    //     statusText.text = _statusText;
    // }

    // 로비에 들어간 이후, 로비 인원 수 정보를 업데이트 하는 함수
    public void UpdateLobbyInfoText(string _nickname, int _lobbyPlayersCount, int _allPlayersCount)
    {
        userNameText.text = _nickname;
        // userNameText.text = nickNameInput.text;
        lobbyInfoText.text =  _lobbyPlayersCount + " in Lobby / " + _allPlayersCount + " Connected";
    }
    
    // 방에 들어가면 타이머 텍스트를 업데이트 하는 함수
    public void UpdateTimerText(int _minutes, int _seconds)
    {
        timerText.text = string.Format("{0:00}:{1:00}", _minutes, _seconds);
    }
    
    // 방에 들어가면 방의 인원수를 업데이트 하는 함수
    public void RoomRenewal(int _roomPlayerCount, int _maxPlayerCount)
    {
        roomInfoText.text = _roomPlayerCount + " / " + _maxPlayerCount;
    }
    
    #endregion
    
    #region 버튼에 연결할 함수들 모음
    public void ConnectGame()
    {
        NetworkManager.Instance.Connect();
    }
    
    public void EnterRoom()
    {
        NetworkManager.Instance.JoinRandomRoom();
        roomPanel.SetActive(true);
    }
    
    public void LeaveRoom()
    {
        NetworkManager.Instance.LeaveRoom();
        roomPanel.SetActive(false);
    }
    
    public void QuitGame()
    {
        NetworkManager.Instance.Disconnect();
    }

    public async void ReactionPurchaseItem(string _itemName)
    {
        if (purcIndex > 2) purcIndex = 0;
        purchaseText[purcIndex].text = "Received " + _itemName;
        shopReactions[purcIndex].SetActive(true);
        var prevIndex = purcIndex;
        purcIndex++;
        await Task.Delay(1000);
        shopReactions[prevIndex].SetActive(false);
    }
    
    public async void ReactionSellItem()
    {
        shopReactions[3].SetActive(true);
        await Task.Delay(1000);
        shopReactions[3].SetActive(false);
    }
    
    #endregion
    
    // #region 채팅
    // public void Send()
    // {
    //     PV.RPC("ChatRPC", RpcTarget.All, PhotonNetwork.NickName + " : " + ChatInput.text);
    //     ChatInput.text = "";
    // }
    //
    // [PunRPC] // RPC는 플레이어가 속해있는 방 모든 인원에게 전달한다
    // void ChatRPC(string msg)
    // {
    //     bool isInput = false;
    //     for (int i = 0; i < ChatText.Length; i++)
    //     {
    //         if (ChatText[i].text == "")
    //         {
    //             isInput = true;
    //             ChatText[i].text = msg;
    //             break;
    //         }
    //     }
    //     if (!isInput) // 꽉차면 한칸씩 위로 올림
    //     {
    //         for (int i = 1; i < ChatText.Length; i++) ChatText[i - 1].text = ChatText[i].text;
    //         ChatText[ChatText.Length - 1].text = msg;
    //     }
    // }
    // #endregion
}
