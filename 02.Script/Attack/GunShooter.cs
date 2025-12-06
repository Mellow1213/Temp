using Cinemachine;
using UnityEngine;
using Photon.Pun;
using StarterAssets;
using UnityEngine.InputSystem;

public class GunShooter : MonoBehaviour
{
    public enum AimState
    {
        Idle,
        Aim,
    }

    public AimState aimState { get; private set; }


    // Current Weapon's Property Class Ref
    private GunProperty _gunProperty;
    private GameObject currentGun;
    public GameObject gun;
    public Transform gunPivot;
    private Transform leftHandIKPivot;
    private Transform muzzle;

    // Character's Component
    private Animator _anim;
    private StarterAssetsInputs _input;
    private Transform playerSpine;
    private PhotonView PV;
    private ThirdPersonController _thirdPersonController;
    private Camera _camera;

    private bool fAim = true;


    // Animator Parameters
    private static readonly int _animIDAim = Animator.StringToHash("Aim");

    // Current CinemachineCamera
    [SerializeField] private CinemachineVirtualCamera aimCam;

    // Aim Component
    [SerializeField] private LayerMask aimColliderLayerMask;
    [SerializeField] private GameObject Test;
    private Transform debugTransform;
    private Vector3 test;

    void Start()
    {
        _input = GetComponent<StarterAssetsInputs>();
        _anim = GetComponent<Animator>();
        PV = GetComponent<PhotonView>();
        _thirdPersonController = GetComponent<ThirdPersonController>();

        _camera = Camera.main;
        currentGun = Instantiate(gun, gunPivot.transform.position, gunPivot.transform.rotation);
        currentGun.transform.parent = gunPivot;
        _gunProperty = currentGun.GetComponent<GunProperty>();
        leftHandIKPivot = _gunProperty.leftIKPivot.transform;
        muzzle = _gunProperty.muzzle.transform;

        debugTransform = Instantiate(Test, _camera.transform.forward * 100, _camera.transform.rotation)
            .transform;

        //playerSpine = _anim.GetBoneTransform(HumanBodyBones.Spine);
    }


    private void Update()
    {
        Aim();
        // Faim();

        if (_input.shoot)
        {
            TestShoot();
            // Shoot();
        }

        DebugRayPoint();
    }

    private void LateUpdate()
    {
        //playerSpine.LookAt(Test.transform);
    }

    void Aim()
    {
        // 에임 입력 감지
        if (_input.aim && aimState == AimState.Idle)
        {
            aimState = AimState.Aim;
            aimCam.gameObject.SetActive(true);
            _anim.SetBool(_animIDAim, true);
            UIManager.Instance.SetActiveCrosshair(true);
            _thirdPersonController.SetRotateOnMove(false);
        }
        else if (!_input.aim && aimState == AimState.Aim)
        {
            aimState = AimState.Idle;
            aimCam.gameObject.SetActive(false);
            _anim.SetBool(_animIDAim, false);
            UIManager.Instance.SetActiveCrosshair(false);
            _thirdPersonController.SetRotateOnMove(true);
        }
    }

    void Faim()
    {
        if (_input.faim && fAim)
        {
            Debug.Log("1인칭 조준");
            fAim = !fAim;
            // _input.faim = false;
        }
        else
        {
            Debug.Log("1인칭 조준 해제");
        }
        
    }
    
    void DebugRayPoint()
    {
        Vector3 screenCenterPoint = new Vector3(_camera.pixelWidth / 2f, _camera.pixelHeight / 2f);
        Ray ray = _camera.ScreenPointToRay(screenCenterPoint);
        Debug.DrawRay(muzzle.position, ray.direction * 100, Color.green);

        if (Physics.Raycast(ray, out RaycastHit hit, 999f, aimColliderLayerMask))
        {
            Debug.DrawRay(muzzle.transform.position, hit.point, Color.red);
            debugTransform.position = hit.point;
            test = hit.point;
        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction * 999f, Color.yellow);
        }
    }

    void Shoot()
    {
        _input.shoot = false;
        // 발사 메커니즘
        RaycastHit hit;
        Debug.DrawRay(muzzle.position, muzzle.transform.forward * 10, Color.cyan);
        if (Physics.Raycast(muzzle.transform.position, muzzle.transform.forward, out hit, 10f))
        {
            hit.collider.gameObject.GetComponent<PlayerProperty>()?.TakeDamage(_gunProperty.guninfo.damage);
            PV.RPC("RPC_Shoot", RpcTarget.All, hit.point, hit.normal);
        }
    }

    void TestShoot()
    {
        _input.shoot = false;
        Vector3 screenCenterPoint = new Vector3(_camera.pixelWidth / 2f, _camera.pixelHeight / 2f);
        Ray ray = _camera.ScreenPointToRay(screenCenterPoint);
        
        
        // 발사 메커니즘
        RaycastHit hit;
        Debug.DrawRay(muzzle.position, ray.direction * 100, Color.cyan);
        if (Physics.Raycast(muzzle.position, ray.direction, out hit, 100f))
        {
            if (hit.collider.gameObject.CompareTag("Cargo"))
            {
                hit.collider.gameObject.GetComponent<Cargo>();
            }
            hit.collider.gameObject.GetComponent<PlayerProperty>()?.TakeDamage(_gunProperty.guninfo.damage);
            PV.RPC("RPC_Shoot", RpcTarget.All, hit.point, hit.normal);
        }
    }

    [PunRPC]
    void RPC_Shoot(Vector3 hitPosition, Vector3 hitNormal)
    {
        GameObject bulletImpactObj = Instantiate(_gunProperty.guninfo.bullet, hitPosition + hitNormal * 0.001f,
            Quaternion.LookRotation(hitNormal, Vector3.up) * _gunProperty.guninfo.bullet.transform.rotation);
        Destroy(bulletImpactObj, 10f);
    }

    private void OnAnimatorIK(int layerIndex)
    {
        if (aimState == AimState.Aim)
        {
            _anim.SetIKPositionWeight(AvatarIKGoal.LeftHand, 1);
            _anim.SetIKRotationWeight(AvatarIKGoal.LeftHand, 1);

            _anim.SetIKPosition(AvatarIKGoal.LeftHand, leftHandIKPivot.position);
            _anim.SetIKRotation(AvatarIKGoal.LeftHand, leftHandIKPivot.rotation);
        }
        else
        {
            _anim.SetIKPositionWeight(AvatarIKGoal.LeftHand, 0);
            _anim.SetIKRotationWeight(AvatarIKGoal.LeftHand, 0);
        }
    }
}