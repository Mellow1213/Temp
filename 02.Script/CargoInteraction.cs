using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using StarterAssets;
using UnityEngine.InputSystem;

public class CargoInteraction : MonoBehaviour
{
    private InteractionController interactionController;
    private PhotonView photonView;
    [SerializeField] private CargoStack cargoStack;

    private LayerMask layerMask;
    void Start()
    {
        photonView = GetComponent<PhotonView>();
        interactionController = GetComponent<InteractionController>();

        if (cargoStack is null)
        {
            Debug.LogError("CargoInteraction.cs이 CargoStack 에서 초기화 되지 않음!");
        }
        
        layerMask = (-1) - (1 << LayerMask.NameToLayer("Player"));
    }

    public void OnInteraction(InputValue input)
    {
        RaycastCargo();
    }

    public void OnDrop(InputValue input)
    {
        cargoStack.UnloadCargo();
    }

    void RaycastCargo()
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3( Camera.main.pixelWidth / 2, Camera.main.pixelHeight / 2, 0));
        RaycastHit rayhit;
        if (Physics.Raycast(ray, out rayhit, Mathf.Infinity, layerMask))
        {
            if (rayhit.transform.CompareTag("Cargo"))
            {
                if(rayhit.transform.GetComponent<Cargo>().GetIsGrabbable())
                    cargoStack.LoadCargo(rayhit.transform.gameObject);
            }
        }
    }
}