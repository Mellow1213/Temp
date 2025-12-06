using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Fragile
{
    Normal, // 평범한 화물.
    Bomb, // 화기에 가까이 하면 안됨. 터지거나 불 붙을 위험 있음. 놓고 총으로 쏘거나 던지면 폭발함.
    Balloon, // 시밤쾅~~
    Toxic, // 일정 시간 이상 지니고 있으면 주변에 데미지를 입힘.
    
    /*
    Pizza, // 세로로 배달하면 안됨. 맛있음.
    Handle, // 조심해서 다뤄야 함. 내구도가 낮음.
    Water, // 습기에 닿으면 안됨. 물이나 증기에 닿을 시 빠르게 내구도 감소
    Ice, // 온도가 낮아지면 안됨. 왜??
    Fire, // 온도가 높아지면 안됨. 왜??2
    Breakable, // 던지거나 충격을 받는 즉시 깨짐. 
    Decay, // 빨리 배달하지 않으면 썩어버림.
    Animal, // 놔두면 자기 혼자 조금씩 움직이거나 튀어오름.
    */
}

[CreateAssetMenu(fileName = "Cargo Data", menuName = "Scriptable Object/Cargo Data", order = int.MaxValue)]
public class CargoData : ScriptableObject
{
    public Fragile currentProperty; // cargo의 성격
    public float cargoHeight;       // cargo의 높이. cargo 적재 알고리즘에서 로직 상 필요.
    public float destroyTime; // cargo가 파괴되는 시간
    public GameObject model;
}
