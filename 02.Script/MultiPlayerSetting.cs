using Invector;
using Invector.vCharacterController;
using Invector.vCharacterController.vActions;
using Invector.vItemManager;
using Invector.vMelee;
using Invector.vShooter;
using Inventory.Scripts.Core.Items;
using Photon.Pun;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class MultiPlayerSetting : MonoBehaviour
{
    public PhotonView _photonView;

    [SerializeField]
    private InteractionController _interactionController;

    public vCollectableStandalone[] weaponCollectableStandalone;

    public GameObject InvectorComponents_UI;
    public GameObject InvectorComponents_AimCanvas;
    public GameObject InvectorComponents_vThirdPersonCamera;
    public GameObject InvectorComponents_ThrowManager;
    public GameObject InvectorComponents_vEffects;
    public GameObject InvectorComponents_TriggerHelper;
    public GameObject Inventory_ShooterMelee;

    public vThirdPersonController _vThirdPersonController;
    public vShooterMeleeInput _vShooterMeleeInput;
    public vShooterManager _vShooterManager;
    public vAmmoManager _vAmmoManager;
    public vHeadTrack _vHeadTrack;
    public vFootStep _vFootStep;
    public vWeaponHolderManager _vWeaponHolderManager;
    public vGenericAction _vGenericAction;
    public vLockOnShooter _vLockOnShooter;
    public vDrawHideShooterWeapons _vDrawHideShooterWeapons;
    public vMeleeManager _vMeleeManager;
    public vCollectShooterMeleeControl _vCollectShooterMeleeControl;

    public void Awake()
    {
        if (_photonView.IsMine)
        {
            _interactionController._mainMenucontainer = GameManager.Instance._containerHolders;
            _interactionController._mainMenuitemHolders = GameManager.Instance._itemHolders;
            GameManager.Instance._containerHolders = new ItemTable[3];
            GameManager.Instance._itemHolders = new ItemTable[7];

            UIManager.Instance.player = this.gameObject;

            _vThirdPersonController.enabled = true;
            _vShooterMeleeInput.enabled = true;
            _vShooterManager.enabled = true;
            _vAmmoManager.enabled = true;
            _vHeadTrack.enabled = true;
            _vFootStep.enabled = true;
            _vWeaponHolderManager.enabled = true;
            _vGenericAction.enabled = true;
            _vLockOnShooter.enabled = true;
            _vDrawHideShooterWeapons.enabled = true;
            _vMeleeManager.enabled = true;
            _vCollectShooterMeleeControl.enabled = true;

            InvectorComponents_UI.gameObject.SetActive(true);
            InvectorComponents_AimCanvas.SetActive(true);
            InvectorComponents_vThirdPersonCamera.SetActive(true);
            InvectorComponents_ThrowManager.SetActive(true);
            InvectorComponents_vEffects.SetActive(true);
            InvectorComponents_TriggerHelper.SetActive(true);
            
            if (Inventory_ShooterMelee is not null)
            {
                Inventory_ShooterMelee.SetActive(true);
            }
        }
    }
}
