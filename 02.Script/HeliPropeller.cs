using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Photon.Pun;

public class HeliPropeller : MonoBehaviour
{
    public enum SpinMode
    {
        Stop,
        Ready,
        Launch,
    };

    private SpinMode spinMode = SpinMode.Stop;
    private PhotonView photonView;

    [SerializeField] private Transform propeller;
    [SerializeField] private float maxSpinSpeed;
    [SerializeField] private float accelerationTime;
    [SerializeField] [Range(0f, 1f)] private float attenuationPercent = 0.4f;

    private bool isSpin = false;
    private float spinSpeed = 0;
    private Tween spinTween;

    void DebugInput()
    {
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            SetSpinMode(SpinMode.Stop);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            SetSpinMode(SpinMode.Ready);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            SetSpinMode(SpinMode.Launch);
        }
    }

    void Start()
    {
        photonView = GetComponent<PhotonView>();
    }

    void Update()
    {
        DebugInput();
        Spin();
    }

    void Spin()
    {
        if (isSpin)
        {
            propeller.Rotate(Vector3.back, Time.deltaTime * spinSpeed);
        }
    }

    public void SetSpinMode(SpinMode spinMode)
    {
        photonView.RPC(nameof(SetSpinModeRPC), RpcTarget.All, spinMode);
    }

    [PunRPC]
    void SetSpinModeRPC(SpinMode spinMode)
    {
        ClearTween(spinTween);

        float speed = spinMode switch
        {
            SpinMode.Launch => maxSpinSpeed,
            SpinMode.Ready => maxSpinSpeed * attenuationPercent,
            SpinMode.Stop => 0
        };
        
        spinTween = DOTween.To(() => spinSpeed, target => spinSpeed = target, speed, accelerationTime)
            .OnStart(() =>
            {
                if (spinMode != SpinMode.Stop)
                    isSpin = true;
            }).OnComplete(() =>
            {
                if (spinMode == SpinMode.Stop)
                    isSpin = false;
            });
    }

    void ClearTween(Tween currentTween)
    {
        if (currentTween != null && currentTween.IsActive())
        {
            currentTween.Kill();
        }
    }
}