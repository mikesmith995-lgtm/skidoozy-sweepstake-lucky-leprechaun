using System;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class SpriteClickHandler : MonoBehaviour
{
    [SerializeField]
    private GameObject couponPopup;

    void Start() {

    }

    private void OnMouseDown()
    {
        couponPopup.SetActive(true);
        Debug.LogError(gameObject.name);
    }


    public void Coupon1ButtonClick() {

    }

    public void Coupon2ButtonClick()
    {

    }

    public void Coupon3ButtonClick()
    {

    }

    public void LogoButtonClick()
    {

    }

}