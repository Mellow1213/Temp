using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[System.Serializable]
public class CargoDataList
{
    public List<CargoData> cargoDatas;
}

public class CargoSet : MonoBehaviour
{
    private int startMoney = 10000;
    private float averageWeight = 6;
    private float averageDamage = 25;
    
    [SerializeField]
    private List<CargoDataList> cargoDatas;

    public CargoData CargoData(Fragile fragile, int num)
    {
        return cargoDatas[(int)fragile].cargoDatas[num];
    }
    
    public float Value(Fragile fragile)
    {
        float value = fragile switch
        {
            Fragile.Normal => Random.Range(startMoney*0.1f, startMoney*0.2f),
            Fragile.Bomb => Random.Range(startMoney*0.2f, startMoney*0.5f),
            Fragile.Balloon => Random.Range(startMoney*0.2f, startMoney*0.3f),
            Fragile.Toxic => Random.Range(startMoney*0.3f, startMoney*0.4f),
            _ => startMoney*0.1f
        };

        return (float)Math.Round(value, 2);
    }
    
    public float Weight(Fragile fragile)
    {
        float value = fragile switch
        {
            Fragile.Normal => Random.Range(averageWeight*0.9f, averageWeight*1.1f),
            Fragile.Bomb => Random.Range(averageWeight*0.5f,averageWeight*0.7f),
            Fragile.Balloon => Random.Range(averageWeight*0.7f,averageWeight*0.9f),
            Fragile.Toxic => Random.Range(averageWeight*0.6f,averageWeight*0.9f),
            _ => averageWeight
        };

        return (float)Math.Round(value, 2);
    }
    
    public float Durability(Fragile fragile)
    {
        float value = fragile switch
        {
            Fragile.Normal => Random.Range(averageDamage*0.9f, averageDamage*1.1f),
            Fragile.Bomb => Random.Range(averageDamage*0.5f,averageDamage*0.7f),
            Fragile.Balloon => Random.Range(averageDamage*0.7f,averageDamage*0.9f),
            Fragile.Toxic => Random.Range(averageDamage*0.6f,averageDamage*0.9f),
            _ => averageDamage
        };
        
        return (float)Math.Round(value, 2);
    }
}
