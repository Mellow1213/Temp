using System.Collections;
using UnityEngine;
using DG.Tweening;
using Photon.Pun;
using Hashtable = ExitGames.Client.Photon.Hashtable;

public class DeliveryPointDoor : MonoBehaviourPunCallbacks
{
    [SerializeField] private Transform doorTransform;
    [SerializeField] private Vector3 open;
    [SerializeField] private float duration = 3f;
    private DeliveryPoint deliveryPoint;
    private Tween currentTween;

    private bool isDoorOpen;

    void Start()
    {
        deliveryPoint = GetComponent<DeliveryPoint>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha4))
            UpdateDoorState(true);
        if (Input.GetKeyDown(KeyCode.Alpha5))
            UpdateDoorState(false);
    }

    public void UpdateDoorState(bool state)
    {
        Hashtable props = new Hashtable
        {
            { "DoorOpen", state }
        };
        PhotonNetwork.CurrentRoom.SetCustomProperties(props);
    }

    // UpdateDoorState가 호출되지 않은 Other Local에서도 같은 함수가 실행됨을 보장하기 위한 콜백 함수
    public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
    {
        if (propertiesThatChanged.ContainsKey("DoorOpen"))
        {
            bool state = (bool)propertiesThatChanged["DoorOpen"];
            if (state != isDoorOpen) // 상태가 현재와 다르면
            {
                if (state)
                {
                    OpenDoor();
                }
                else
                {
                    CloseDoor();
                }
            }
        }
    }

    private void OpenDoor()
    {
        if (!currentTween.IsActive())
        {
            currentTween = DOTween.To(() => doorTransform.localRotation, x => doorTransform.localRotation = x, open, duration)
                .OnStart(() => isDoorOpen = true); // 혹시 모를 통신 이슈를 대비하기 위해 애니메이션과 로직을 결합
        }
    }

    private void CloseDoor()
    {
        currentTween = DOTween.To(() => doorTransform.localRotation, x => doorTransform.localRotation = x, Vector3.zero, duration)
            .OnComplete(() => { isDoorOpen = false; deliveryPoint.ProcessAllDeliveries(); }); // 혹시 모를 통신 이슈를 대비하기 위해 애니메이션과 로직을 결합
    }
}