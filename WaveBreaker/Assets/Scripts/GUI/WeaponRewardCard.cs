using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeaponRewardCard : MonoBehaviour
{
    [SerializeField] private ColorDataSo colorDataSo;
    [SerializeField] private Image roofBg;
    [SerializeField] private Image roofLine;
    [SerializeField] private Image roofLight;
    [SerializeField] private Image labelBg;
    [SerializeField] private Image stageFrameDeco;
    [SerializeField] private Image stageFrameBorder;

    [SerializeField] private TextMeshProUGUI modeText;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descText;

    [SerializeField] private Image iconImage;
    [SerializeField] private List<Image> starIcons;

    [SerializeField] private Sprite activeStarIcon;
    [SerializeField] private Sprite inactiveStarIcon;

    public void SetData(WeaponData weaponData, int nextLevel, Action<WeaponData> onClick)
    {
        nameText.text = weaponData.WeaponName;
        descText.text = weaponData.WeaponDesc;
        iconImage.sprite = weaponData.WeaponIcon;
    }
    
    public void SetStageData(StageData stageData)
    {
        nameText.text = stageData.StageName;
        descText.text = stageData.StageDescription;
        iconImage.sprite = stageData.StageIcon;

        for (int i = 0; i < starIcons.Count; i++)
        {
            if (i < stageData.StageLevel)
                starIcons[i].sprite = activeStarIcon;
            else
                starIcons[i].sprite = inactiveStarIcon;
        }

        modeText.text = stageData.StageMode switch
        {
            StageMode.Easy => "쉬움",
            StageMode.Normal => "보통",
            _ => "어려움"
        };

        SetModeColor(colorDataSo.GetModeColor(stageData.StageMode));
    }

    private void SetModeColor(StageModeColorTable color)
    {
        roofBg.color = color.RoofBg;
        roofLine.color = color.RoofLine;
        roofLight.color = color.RoofLight;

        labelBg.color = color.LabelBgColor;
        modeText.color = color.LabelTextColor;

        stageFrameDeco.color = color.StageFrameDecoColor;
        stageFrameBorder.color = color.StageFrameBorderColor;
    }
}