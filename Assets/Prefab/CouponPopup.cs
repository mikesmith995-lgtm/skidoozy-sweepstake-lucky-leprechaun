using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CouponPopup : MonoBehaviour
{
    #region GameObjects
    [SerializeField]
    private Text tQuentity;
    [SerializeField]
    private Text tCouponCode;
    [SerializeField]
    private Text tCategoryName;
    [SerializeField]
    private Text tCompanyName;
    [SerializeField]
    private Text tPointRequired;
    [SerializeField]
    private Text tAvailableCoupons;
    [SerializeField]
    private Text tDescription;

    #endregion

    #region GameObjects Status Values
    private int m_quentity = 0;
    public int Quentity {
        get{
            return m_quentity;
        }
        set{
            m_quentity = value;
            tQuentity.text = m_quentity.ToString();
        }
    }

    private int m_pointRequired = 0;
    public int PointRequired {
        get { return m_pointRequired; }
        set {
            m_pointRequired = value;
            tPointRequired.text = m_pointRequired.ToString();
        }
    }

    private int m_availableCoupons = 0;
    public int AvailableCoupons
    {
        get { return m_availableCoupons; }
        set
        {
            m_availableCoupons = value;
            tAvailableCoupons.text = m_availableCoupons.ToString();
        }
    }
    #endregion

    // Start is called before the first frame update
    void Start()
    {
        AvailableCoupons = 10;
        PointRequired = 3;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddQuentity(string value) {
        Quentity += int.Parse(value);
        
        Quentity = Math.Max(0, Quentity);
        Quentity = Math.Min(Quentity, AvailableCoupons / PointRequired);
    }

    public void setCouponData(string _CouponCode, string _CategoryName, string _CompanyName, int _PointRequired, int _AvailableCoupons, string _Description) {
        
        tCouponCode.text = _CouponCode.ToString();
        tCategoryName.text = _CategoryName.ToString();
        tCompanyName.text = _CompanyName.ToString();
        tDescription.text = _Description.ToString();

        PointRequired = _PointRequired;
        AvailableCoupons = _AvailableCoupons;
    }

    public void OnClickBuyButton() {
        if(PointRequired * Quentity < AvailableCoupons) {
            Debug.LogError("Insufficient balance!");

            //show popup modal;
            return;
        }
    }
}
