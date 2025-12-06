using System;
using System.Collections;
using System.Collections.Generic;
using ExitGames.Client.Photon.StructWrapping;
using UnityEngine;
using Photon.Pun;
using Unity.VisualScripting;

public class DeliveryPoint : MonoBehaviour
{
    [SerializeField] private int index;
    [SerializeField] private List<Cargo> deliveryWaitingCargoes = new();

    [SerializeField] private Vector3 boxSize = new Vector3(3, 5, 5); // OverlapBox의 크기 설정
    [SerializeField] private GameObject playerCheckCollider;
    [SerializeField] private float cargoCheckInterval;
    [SerializeField] private float cargoCheckTimer = 0;

    private LayerMask layerMask;
    private PhotonView photonView;

    void Start()
    {
        photonView = GetComponent<PhotonView>();
        layerMask = 1 << LayerMask.NameToLayer("DeliveryCheck");
    }


    ///////////////////////////////////////////////////////////////////
    ///////// 플레이어의 내부 존재 여부와 Cargo 검사 시작 여부 결정 //////////
    //////////////////////////////////////////////////////////////////

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            cargoCheckTimer += Time.deltaTime;
            if (cargoCheckTimer >= cargoCheckInterval)
            {
                cargoCheckTimer = 0;
                CheckForCargoes();
            }
        }

        if (other.CompareTag("Cargo"))
        {
            other.GetComponentInParent<Cargo>().isChecking = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            cargoCheckTimer = 0;
            CheckForCargoes();
            //ProcessAllDeliveries();
        }
        else if (other.CompareTag("Cargo"))
        {
            RemoveCargoList(other.GetComponentInParent<Cargo>());
            other.GetComponentInParent<Cargo>().isChecking = false;
        }
    }

    ///////////////////////////////////////////////////////////////////
    /////// 제출해야하는 화물을 검사하고 제출 완료를 위한 리스트에 등록 ////////
    /////////////////////////////////////////////////////////////////

    void CheckForCargoes()
    {
        Collider[] hitColliders = Physics.OverlapBox(transform.position, boxSize / 2, Quaternion.identity, layerMask);

        // 현재 영역 안에 있는 모든 화물을 찾아서 currentCargoesInArea 리스트에 추가
        foreach (var hitCollider in hitColliders)
        {
            ProcessCargoes(hitCollider);
        }
    }

    void ProcessCargoes(Collider hitCollider)
    {
        // 프리팹 설계 상 Cargo 컴포넌트는 Parent가 갖고 있습니다.
        Cargo cargo = hitCollider.GetComponentInParent<Cargo>();

        // 화물의 목적지 인덱스가 현재 화물을 검사하는 배달 포인트와 다르면 처리 X
        if (!cargo.MatchDestination(index))
        {
            FeedbackToWrongCargo(cargo);
            return; // cargo와 배송지의 Index가 불일치하면 리스트 작업을 하지 않습니다.
        }

        if (cargo.GetIsGrabbable())
        {
            Debug.Log(cargo.transform.name);
            AddCargoList(cargo);
        }
        else
        {
            RemoveCargoList(cargo);
        }
    }

    void AddCargoList(Cargo cargo)
    {
        Debug.Log(cargo.transform.name);
        // 이미 제출 리스트에 들어가 있는 상태가 아닌, 처음 등록되어야 하는 화물인 경우
        if (!deliveryWaitingCargoes.Contains(cargo))
        {
            Debug.Log("맞는 화물 발견!");
            deliveryWaitingCargoes.Add(cargo);
        }
    }

    void RemoveCargoList(Cargo cargo)
    {
        // 이미 제출 리스트에서 제거된 경우가 아닌, 조건에 맞지 않아서 삭제하는 연산을 처음 수행해줘야 하는 경우
        if (deliveryWaitingCargoes.Contains(cargo))
        {
            Debug.Log("맞는 화물 제거!");
            deliveryWaitingCargoes.Remove(cargo);
        }
    }

    void FeedbackToWrongCargo(Cargo cargo)
    {
        Debug.Log(cargo.transform.name + "은(는) " + index + "번 배달 장소와 목적지가 맞지 않습니다");
        // Implement something
    }

    ///////////////////////////////////////////////////////////////////
    //////// 리스트에 존재하는 화물을 처리하고 플레이어에게 보상 지급 /////////
    ////////////////////////////////////////////////////////////////

    public void ProcessAllDeliveries()
    {
        foreach (Cargo cargo in new List<Cargo>(deliveryWaitingCargoes))
        {
            deliveryWaitingCargoes.Remove(cargo);
            DeliveryFinish(cargo);
        }
    }

    void DeliveryFinish(Cargo cargo)
    {
        if (PhotonNetwork.LocalPlayer.ActorNumber == cargo.lastHandlePlayerID)
        {
            Debug.Log("배달 완료 = " + cargo.GetCargoName());
            Debug.Log("배달 보수 = " + cargo.GetValue());
            if(PhotonView.Get(cargo) is not null)
                PhotonNetwork.Destroy(PhotonView.Get(cargo));
            GameObject.Find("UI Manager").GetComponent<UIManager>().show(cargo.GetCargoName() + " / " + cargo.GetValue());
        }
    }


    ////////////////////////////////////////////////////////////////////
    ///////////////////// Scene 탭에서의 Visualize /////////////////////
    /////////////////////////////////////////////////////////////////

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red; // 빨간색으로 설정
        Gizmos.DrawWireCube(transform.position, boxSize); // 현재 오브젝트 위치에 boxSize 크기의 와이어프레임 박스를 그립니다.
    }

    private void OnValidate()
    {
        playerCheckCollider.transform.localScale = boxSize;
    }
}