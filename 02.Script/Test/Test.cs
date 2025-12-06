using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class Test : MonoBehaviour
{
    private PhotonView photonView;
    public float damage_temp;
    public CargoStack cargoStack;
    int layer;

    private InteractionController interactionController;

    void Start()
    {
        photonView = GetComponent<PhotonView>();
        photonView = GetComponent<PhotonView>();
        layer = (-1) - (1 << LayerMask.NameToLayer("Player"));

        interactionController = GetComponent<InteractionController>();
    }

    void Update()
    {

        Fire();
        if (photonView.IsMine)
        {
            if (Input.GetKeyDown(KeyCode.K))
            {
                UIManager.Instance.SetCursorForUI(true);
            }

            if (Input.GetKeyDown(KeyCode.L))
            {
                UIManager.Instance.SetCursorForUI(false);
            }
        }
    }
    
    void Fire()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            Ray ray = Camera.main.ScreenPointToRay(new Vector3( Camera.main.pixelWidth / 2, Camera.main.pixelHeight / 2, 0));

            RaycastHit rayhit;
            if (Physics.Raycast(ray, out rayhit, Mathf.Infinity, layer))
            {
                Vector3 hitDirection = ray.direction.normalized;
                Cargo cargo = rayhit.transform.GetComponent<Cargo>();
                if (cargo != null)
                {
                    // 데미지와 총알이 날아온 방향을 전달하여 화물이 물리적 반응을 할 수 있도록 함
                    cargo.TakeDamage(hitDirection, damage_temp);
                }
            }
        }
        
    }
}
