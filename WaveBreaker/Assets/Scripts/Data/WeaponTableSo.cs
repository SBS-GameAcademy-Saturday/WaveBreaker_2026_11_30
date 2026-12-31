using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Data/Weapon")]
public class WeaponTableSo : ScriptableObject
{
    public List<WeaponData> WeaponDatabases;

    public WeaponData GetWeapon(int id)
    {
        foreach (var weaponData in WeaponDatabases)
        {
            if (weaponData.WeaponID == id)
            {
                return weaponData;
            }
        }

        return null;
    }
    
#if UNITY_EDITOR
    [ContextMenu("성경 데이터 채우기")]
    private void FillBible()
    {
        var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bible.prefab");

        WeaponDatabases = new List<WeaponData>
        {
            new WeaponData
            {
                WeaponID = 1,
                WeaponType = WeaponType.Bible,
                WeaponName = "성경",
                WeaponDesc = "주위를 돌며 닿은 적을 공격합니다",
                WeaponGradeType = WeaponGradeType.Normal,
                WeaponPrefab = prefab,
                WeaponIcon = prefab.GetComponent<SpriteRenderer>().sprite,
                Levels = new List<WeaponLevelData>
                {
                    new() { EffectDesc = "성경이 주위를 돕니다", Count = 1, Damage = 10},
                    new() { EffectDesc = "성경 +1개", Count = 2, Damage = 10 },
                    new() { EffectDesc = "공격력 +10", Count = 2, Damage = 20},
                    new() { EffectDesc = "성경 +1개", Count = 3, Damage = 20 },
                    new() { EffectDesc = "공격력 +10", Count = 3, Damage = 30 },
                    new() { EffectDesc = "성경 +1개", Count = 4, Damage = 30 },
                    new() { EffectDesc = "공격력 +10", Count = 4, Damage = 40 },
                    new() { EffectDesc = "성경 +1개, 공격력 +10", Count = 5, Damage = 50 },
                }
            }
        };

        UnityEditor.EditorUtility.SetDirty(this);
        UnityEditor.AssetDatabase.SaveAssets();
    }
#endif
}

[Serializable]
public class WeaponData
{
    public int WeaponID;
    public WeaponType WeaponType;
    public string WeaponName;
    public string WeaponDesc;
    public WeaponGradeType WeaponGradeType;
    
    public GameObject WeaponPrefab;
    public Sprite WeaponIcon;

    // 0번 Index 가 0레벨
    public List<WeaponLevelData> Levels;
}

[Serializable]
public class WeaponLevelData
{
    public string EffectDesc;
    public int Count;
    public int Damage;
}

public enum WeaponGradeType
{
    Normal,
    Rare,
    Epic,
    Legendary
}

public enum WeaponType
{
    Bible
}
