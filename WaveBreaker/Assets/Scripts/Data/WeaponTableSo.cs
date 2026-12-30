using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Data/Weapon")]
public class WeaponTableSo : ScriptableObject
{
    public List<WeaponData> WeaponDatabases;
}

[Serializable]
public class WeaponData
{
    public int WeaponID;
    public string WeaponName;
    public string WeaponEffectDesc;
    public WeaponGradeType WeaponGradeType;
    
    public GameObject WeaponPrefab;
    public Sprite WeaponIcon;
}

public enum WeaponGradeType
{
    Normal,
    Rare,
    Epic,
    Legendary
}
