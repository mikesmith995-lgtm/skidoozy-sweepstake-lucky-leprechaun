using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Mkey 
{
    public class AddEntriesController : PopUpsController
    {
        #region UI Components
        [SerializeField]
        private Text entriesAmount;

        [SerializeField]
        private Text bankAmount;

        [SerializeField]
        private Text winAmount;

        [SerializeField]
        private List<Toggle> toggles;
        // Start is called before the first frame update
        #endregion

        private SlotPlayer MPlayer { get { return SlotPlayer.Instance; } }


        #region UI values
        private long m_selectedValue = 0;
        public long SelectedValue
        {
            get { return m_selectedValue; }
            set
            {
                m_selectedValue = value;
                entriesAmount.text = "$" + m_selectedValue.ToString();
            }
        }

        public long m_bankBalance = 0;
        public long BankBalance {
            get { return m_bankBalance; }
            set {
                m_bankBalance = value;
                bankAmount.text = "BANK BALANCE: $" + m_bankBalance.ToString();
            }
        }

        public long m_winBalance = 0;
        public long WinBalance
        {
            get { return m_winBalance; }
            set
            {
                m_winBalance = value;
                winAmount.text = "WIN BALANCE: $" + (m_winBalance/1000.0).ToString("F2");
            }
        }

        public string m_addFrom = "bank";
        public string AddFrom {
            get { return m_addFrom; }
            set { m_addFrom = value; }
        }
        #endregion

        void Start()
        {
            WinBalance = MPlayer.Coins;
            BankBalance = 10000;
        }

        // Update is called once per frame
        void Update()
        {
            
        }

        public void ClickButton(string str_number)
        {
            if (str_number == "all")
            {
                SelectedValue = AddFrom=="bank" ? BankBalance : WinBalance;
                return;
            }
            if (str_number == "clear")
            {
                SelectedValue = 0;
                return;
            }
            SelectedValue += int.Parse(str_number);
            SelectedValue = Math.Min(SelectedValue, MPlayer.Coins);
        }

        public void AddEntriesButtonClick() {
            
            Debug.LogError("Add Entries From" + AddFrom);

            // Check Toogle Status;
            if(AddFrom == "bank") {
                if(BankBalance < SelectedValue) {

                    Debug.LogError("insuficient balance: " + BankBalance + "/" + SelectedValue);
                    // show insuficient balance popup;
                    return;
                }

                // After success
                UpdateBalances(BankBalance - SelectedValue, WinBalance);
            } else {
                if (WinBalance < SelectedValue * 1000)
                {
                    Debug.LogError("insuficient balance: " + WinBalance + "/" + SelectedValue);
                    // show insuficient balance popup;
                    return;
                }

                // After success
                UpdateBalances(BankBalance, WinBalance - SelectedValue * 1000);
                // Increase Entries value
                MPlayer.AddEntries(SelectedValue * 100);
            }

            //if success
            
        }

        public void BuyCouponFromWin() {

        }

        public void BuyAdditionalCouponPoints() {

        }

        public void UpdateBalances(long bankBalance, long winBalance) {
            
            BankBalance = bankBalance;
            WinBalance = winBalance;
        }

        public void ChangeToggleStatus(bool isOn) {

            Debug.LogError(isOn);

            if (isOn)
            {
                foreach (Toggle toggle in toggles)
                {
                    Debug.LogError(toggle.name + " : " + toggle.isOn);
                    if (toggle.isOn)
                    {
                        AddFrom = toggle.name;
                        break;
                    }
                }
            }
            
        }
    }
}