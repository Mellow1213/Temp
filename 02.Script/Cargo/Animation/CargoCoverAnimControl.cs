using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Photon.Pun;

public class CargoCoverAnimControl : MonoBehaviour
{
    [SerializeField] private Transform cover;
    private Vector3 originRotation = new Vector3(0, 0, -90);
    private Vector3 openRotation = new Vector3(-120, 0 ,-90);

    public void OpenCover()
    {
        cover.DOLocalRotate(openRotation, 1).SetEase(Ease.OutElastic);
    }
    
    public void CloseCover()
    {
        cover.DOLocalRotate(originRotation, 1).SetEase(Ease.InCirc);
    }
}
