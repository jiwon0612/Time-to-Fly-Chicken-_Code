using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIHealth : MonoBehaviour
{
    [SerializeField] private List<Sprite> hearts;

    [SerializeField] private Image hpInfo;

    public void SetHp(int num)
    {
        hpInfo.sprite = hearts[num];
    }
}
