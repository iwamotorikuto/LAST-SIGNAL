using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WeaponUI : MonoBehaviour
{
    [SerializeField] private WeaponManager weaponManager;

    [SerializeField] private RectTransform pistolArea;
    [SerializeField] private RectTransform knifeArea;
  
    [SerializeField] private Vector2 selectedPos;
    [SerializeField] private Vector2 unselectedPos;
    private Vector2 pistolDefaultPos;
    private Vector2 knifeDefaultPos;
    private void Start()
    {
        pistolDefaultPos = pistolArea.anchoredPosition;
        knifeDefaultPos = knifeArea.anchoredPosition;
    }
    private void Update()
    {
        if (weaponManager.CurrentWeapon ==
            WeaponManager.WeaponType.Pistol)
        {
            pistolArea.anchoredPosition = pistolDefaultPos;
            knifeArea.anchoredPosition = knifeDefaultPos;
        }
        else if (weaponManager.CurrentWeapon ==
                 WeaponManager.WeaponType.Knife)
        {
            pistolArea.anchoredPosition = knifeDefaultPos;
            knifeArea.anchoredPosition = pistolDefaultPos;
        }
    }
  
}