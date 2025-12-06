using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine.Rendering.Universal;
using Invector.vCharacterController;

public class UIManager : MonoBehaviour
{
    // static instance
    private static UIManager instance;

    [Header("shooting guns UI")]
    [SerializeField] private Image crosshair;
    [SerializeField] private TMP_Text hpText;
    
    [Header("cursor UI")]
    private bool cursorInputForLook = true;
    private bool isMovingAllowed = true;
    
    [Header("InGame UI")]
    public TMP_Text inGameTimerText;
    public GameObject loadingPanel;
    public GameObject damagedPanel;
    public GameObject deathPanel;
    public Vignette vignette;

    public vShooterMeleeInput shooterMeleeInput;
    public GameObject player;

    public void show(string i)
    {
        hpText.text = i;
    }

    public static UIManager Instance
    {
        get
        {
            if (instance is null)
                instance = null;
            return instance;
        }
    }

    void Awake()
    {
        instance = this;

        //vignette.intensity.value = 1f;
    }

    private void Start()
    {
        // InteractionController�� ��������Ʈ�� UIManager�� SetCursorForUI�Լ��� ����
        InteractionController._toggleCursorDelegate = UIManager.Instance.SetCursorForUI;
        // 변수 초기화
        SetCursorForUI(false);
    }

    public void SetActiveCrosshair(bool state)
    {
        crosshair.enabled = state;
    }

    public bool GetCursorInput()
    {
        return cursorInputForLook;
    }

    public bool GetIsMovingAllowed()
    {
        return isMovingAllowed;
    }

    public void SetCursorForUI(bool state)
    {
        Cursor.lockState = state ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = state;
        cursorInputForLook = !state;
        isMovingAllowed = !state;

        player.GetComponent<Rigidbody>().constraints = state ? RigidbodyConstraints.FreezePosition : ~RigidbodyConstraints.FreezePosition;
        shooterMeleeInput.enabled = !state;
    }

    public void UpdateInGameTimerText(int _minutes, int _seconds)
    {
        inGameTimerText.text = string.Format("{0:00}:{1:00}", _minutes, _seconds);
    }
    
    // 게임 시작 전 호출되어 Loading Panel을 활성화하는 함수
    async void LoadingUI()
    {
        loadingPanel.SetActive(true);
        await Task.Delay(5000);
        loadingPanel.SetActive(false);
    }
    
    // 로딩이 끝난 후 호출되어 Vignette Intensity를 줄여주는 함수
    public void DecreaseVignetteIntensity()
    {
        if (vignette.intensity.value >= 0.15)
        {
            vignette.intensity.value -= Time.deltaTime;
        }
        else
        {
            vignette.intensity.value = 0.15f;
            inGameTimerText.gameObject.SetActive(true);
        }
    }
    
    // 총알에 맞으면 호출되어 Damaged Panel을 생성하는 함수
    public void DamagedUI()
    {
        Destroy(Instantiate(damagedPanel, this.transform.position, Quaternion.identity), 1.5f);
    }
    
    // 캐릭터가 죽으면 호출되어 Death Panel을 활성화하는 함수
    public void DeathUI()
    {
        deathPanel.SetActive(true);
    }
}