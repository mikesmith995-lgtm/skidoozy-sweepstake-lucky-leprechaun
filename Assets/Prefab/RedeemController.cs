using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Mkey
{
    public class RedeemController : PopUpsController
    {
        #region UI Components
        [SerializeField]
        private Text redeemAmount;
        [SerializeField]
        private Text winAmount;
        #endregion

        private SlotPlayer MPlayer { get { return SlotPlayer.Instance; } }


        #region UI values

        private long m_selectedValue = 0;
        public long SelectedValue{
            get {return m_selectedValue; }
            set{
                m_selectedValue = value;
                redeemAmount.text = "$" + m_selectedValue.ToString();
            }
        }

        public long m_winBalance = 0;
        public long WinBalance
        {
            get { return m_winBalance; }
            set
            {
                m_winBalance = value;
                winAmount.text = "YOUR WIN BALANCE: $" + (m_winBalance/1000.0).ToString("F2");
            }
        }

        #endregion

        // Start is called before the first frame update
        void Start()
        {
            WinBalance = MPlayer.Coins;
        }

        // Update is called once per frame
        void Update()
        {
            
        }

        public void ClickButton(string str_number) {
            if(str_number == "all") {
                SelectedValue = WinBalance;
                return ;
            }
            if(str_number == "clear") {
                SelectedValue = 0;
            }
            SelectedValue += int.Parse(str_number);
            SelectedValue = Math.Min(SelectedValue, WinBalance);
        }

        public void RedeemButtonClick()
        {
            //if success


            if (WinBalance < SelectedValue * 1000)
            {
                Debug.LogError("insuficient balance: " + WinBalance + "/" + SelectedValue);
                // show insuficient balance popup;
                return;
            }

            // After success
            WinBalance = WinBalance - SelectedValue * 1000;
        }

    }
}
