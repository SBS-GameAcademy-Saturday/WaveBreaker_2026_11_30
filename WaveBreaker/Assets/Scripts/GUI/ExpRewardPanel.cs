using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ExpRewardPanel : MonoBehaviour
{
    [SerializeField] private WeaponTableSo weaponTableSo;
    [SerializeField] private List<WeaponRewardCard> WeaponRewardCards;

    private PlayerEquipment _playerEquipment;

    public void Open()
    {
        _playerEquipment = LevelManager.Instance.player
            .GetComponent<PlayerEquipment>();

        // 최대 레벨이 아닌 무기들을 가져온다.
        var weapons = _playerEquipment.GetWeaponsNonMaxLevel();

        // 고를 무기가 없으면 닫는다
        if (weapons.Count <= 0)
        {
            Close();
            return;
        }

        foreach (var rewardCard in WeaponRewardCards)
        {
            if (weapons.Count == 0)
            {
                rewardCard.gameObject.SetActive(false);
                continue;
            }

            // 랜덤으로 하나 뽑고 목록에서 제거한다. (중복 방지)
            int index = Random.Range(0, weapons.Count);
            var weapon = weapons[index];
            weapons.RemoveAt(index);

            rewardCard.gameObject.SetActive(false);
            rewardCard.SetData(weapon, _playerEquipment.GetNextLevel(weapon), OnClick);
        }
    }

    private void OnClick(WeaponData weaponData)
    {
    }

    public void Close()
    {
        GUIManager.Instance.Hide<ExpRewardPanel>();
    }

    private void OnEnable()
    {
        InGameTimeManager.StopGame(gameObject);
    }

    private void OnDisable()
    {
        InGameTimeManager.ResumeGame(gameObject);
    }
}