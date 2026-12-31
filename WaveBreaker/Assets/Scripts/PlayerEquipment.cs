using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEquipment : MonoBehaviour
{
    [SerializeField] private WeaponTableSo weaponTableSo;
    [SerializeField] private BibleController bibleController;
    [SerializeField] private int startWeaponId = 1;

    // Key : 무기 ID
    // Value : 무기 Level
    private Dictionary<int, int> _weaponLevels = new();

    private void Start()
    {
        SetWeaponLevel(weaponTableSo.GetWeapon(startWeaponId), 0);
    }

    public List<WeaponData> GetWeaponsNonMaxLevel()
    {
        var result = new List<WeaponData>();
        foreach (var weaponData in weaponTableSo.WeaponDatabases)
        {
            if (GetNextLevel(weaponData) < weaponData.Levels.Count)
            {
                result.Add(weaponData);
            }
        }
        return result;
    }

    public int GetNextLevel(WeaponData weaponData)
    {
        if (_weaponLevels.TryGetValue(weaponData.WeaponID, out int level))
        {
            return level + 1;
        }

        return 0;
    }
    
    private void SetWeaponLevel(WeaponData weaponData, int level)
    {
        if (!_weaponLevels.TryAdd(weaponData.WeaponID, level))
        {
            Debug.Log("이미 존재하는 Key 잆니다. : " + weaponData.WeaponID);
            return;
        }

        switch (weaponData.WeaponType)
        {
            case WeaponType.Bible:
                bibleController.SetLevel(weaponData.Levels[level]);
                break;
        }
    }
}
