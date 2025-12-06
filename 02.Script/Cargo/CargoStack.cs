using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ExitGames.Client.Photon.StructWrapping;
using UnityEngine;
using Photon.Pun;
using Inventory.Scripts.Options;

public class CargoStack : MonoBehaviour
{
    [SerializeField] private List<GameObject> cargoList;
    [SerializeField] private GameObject cargoAnchor;

    // Photon Initialize
    private PhotonView photonView;

    void Start()
    {
        photonView = GetComponent<PhotonView>();

        DropManager._dropCargoDelegate = UnloadCargo;
        InteractionController._dropAllCargoDelegate = UnloadAllCargo;
    }

    public void LoadCargo(GameObject targetCargo)
    {
        photonView.RPC("AddCargoList", RpcTarget.AllBufferedViaServer, targetCargo.GetComponent<PhotonView>().ViewID, PhotonNetwork.LocalPlayer.ActorNumber);
    }

    public void UnloadCargo()
    {
        if (cargoList.Count > 0)
            photonView.RPC("RemoveCargoList", RpcTarget.AllBufferedViaServer);
        else
            Debug.Log("보관함에 박스가 없음!");
    }

    public void UnloadCargo(int targetArray)
    {
        int index = cargoList.Count - targetArray;
        Debug.Log("실행 = " + cargoList.Count + "개의 코드에서 " + targetArray + "개 까지 빼기 위해 " + index + "만큼 UnloadCargo 실행");
        for(int i=0; i<index; i++)
            UnloadCargo();
    }
    
    public void UnloadAllCargo()
    {
        int cargoCount = cargoList.Count;

        while (cargoCount-- >= 0)
        {
            photonView.RPC("RemoveCargoList", RpcTarget.AllBufferedViaServer);
        }
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            UnloadCargo(5);
        }
    }

    private void AddAnchorHeight(float y)
    {
        var position = cargoAnchor.transform.position;
        position = new Vector3(position.x, position.y + y, position.z);
        cargoAnchor.transform.position = position;
    }

    [PunRPC]
    private void AddCargoList(int newBoxID, int id)
    {
        PhotonView targetView = PhotonView.Find(newBoxID); // Ray로 감지한 Cargo(Object)의 ViewID를 기반으로 오브젝트의 정보 검색
        GameObject newBox = targetView.gameObject;
        Cargo cargo = newBox.GetComponent<Cargo>();

        cargo.lastHandlePlayerID = id;
        newBox.transform.SetParent(this.transform);
        cargo.FixOnCargoStack(true);
        newBox.transform.localPosition = cargoAnchor.transform.localPosition;
        newBox.transform.localRotation = cargoAnchor.transform.localRotation;
        newBox.transform.localScale = Vector3.one;
        newBox.GetComponent<PhotonTransformView>().enabled = false;
        AddAnchorHeight(cargo.cargoData.cargoHeight);

        cargoList.Add(newBox);
        cargo.stackIndex = cargoList.Count-1;
    }

    [PunRPC]
    private void RemoveCargoList()
    {
        int deleteElement = cargoList.Count - 1;
        Debug.Log(deleteElement);
        GameObject deleteBox = cargoList[deleteElement];
        Cargo cargo = deleteBox.GetComponent<Cargo>();

        AddAnchorHeight(-1 * cargo.cargoData.cargoHeight);
        var pos = deleteBox.transform.localPosition;
        pos = new Vector3(pos.x, pos.y, pos.z + 2);

        deleteBox.GetComponent<PhotonTransformView>().enabled = true;
        deleteBox.transform.localPosition = pos;
        deleteBox.transform.parent = null;
        cargo.FixOnCargoStack(false);

        cargoList.Remove(cargoList[deleteElement]);
        Debug.Log(cargo.stackIndex);
        cargo.stackIndex = -1;
    }
}