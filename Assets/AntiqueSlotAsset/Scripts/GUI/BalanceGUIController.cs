using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Mkey
{
	public class BalanceGUIController : MonoBehaviour
	{
        [SerializeField]
        private Text balanceAmountText;

        [SerializeField]
        private Text entriesAmountText;

        #region temp vars
        private TweenLongValue balanceTween;
        private SlotPlayer MPlayer { get { return SlotPlayer.Instance; } }
        private GuiController MGui { get { return GuiController.Instance; } }
        private string coinsFormat = "0,0";
        #endregion temp vars

        #region Object Instance Variables
        private long m_balanceAmount = 0;
        public long BalanceAmount {
            get { return m_balanceAmount; }
            set { 
                m_balanceAmount = value;

                if(balanceAmountText)
                    balanceAmountText.text = "$" + (m_balanceAmount/1000.0).ToString("F2");
            }
        }
        #endregion

        #region regular
        private IEnumerator Start()
        {
            while (!MPlayer)
            {
                yield return new WaitForEndOfFrame();
            }

            // set player event handlers
            MPlayer.ChangeCoinsEvent += ChangeBalanceHandler;
            MPlayer.LoadCoinsEvent += LoadBalanceHandler;

            MPlayer.LoadEntriesEvent += ChangeEntriesHandler;
            MPlayer.ChangeEntriesEvent += LoadEntriesHandler;

            if (balanceAmountText) balanceTween = new TweenLongValue(balanceAmountText.gameObject, MPlayer.Coins, 1, 3, true, (b) => { if (this && balanceAmountText) BalanceAmount = (b > 0) ? b : 0; });
            Refresh();
        }

        private void OnDestroy()
        {
            if (MPlayer)
            {
                // remove player event handlers
                MPlayer.ChangeCoinsEvent -= ChangeBalanceHandler;
                MPlayer.LoadCoinsEvent -= LoadBalanceHandler;

                MPlayer.LoadEntriesEvent -= ChangeEntriesHandler;
                MPlayer.ChangeEntriesEvent -= LoadEntriesHandler;
            }
        }
        #endregion regular

        /// <summary>
        /// Refresh gui balance
        /// </summary>
        private void Refresh()
        {
            if (balanceAmountText && MPlayer) {
                BalanceAmount = (MPlayer.Coins > 0) ? MPlayer.Coins : 0;
                //balanceAmountText.text = (MPlayer.Coins > 0) ? MPlayer.Coins.ToString(coinsFormat) : "0";
            }
            if (entriesAmountText && MPlayer) entriesAmountText.text = (MPlayer.Entries > 0) ? MPlayer.Entries.ToString(coinsFormat) : "0";
        }

        #region coin eventhandlers
        private void ChangeBalanceHandler(long newBalance)
        {
//            Debug.LogError(balanceTween);
//            Debug.LogError(newBalance);
            if (balanceTween != null) balanceTween.Tween(newBalance, 100);
            else
            {
                BalanceAmount = (newBalance > 0) ? newBalance : 0;
                //if (balanceAmountText) balanceAmountText.text = (newBalance > 0) ? newBalance.ToString(coinsFormat) : "0";
            }
        }

        private void LoadBalanceHandler(long newBalance)
        {
            BalanceAmount = (newBalance > 0) ? newBalance : 0;

            //if (balanceAmountText) balanceAmountText.text = (newBalance > 0) ? newBalance.ToString(coinsFormat) : "0";
        }
        #endregion eventhandlers

        #region entries eventhandlers
        private void ChangeEntriesHandler(long newEntries)
        {
           Debug.LogError(newEntries);
            if (entriesAmountText) entriesAmountText.text = (newEntries > 0) ? newEntries.ToString(coinsFormat) : "0";
           
        }

        private void LoadEntriesHandler(long newEntries)
        {
//            Debug.LogError(newEntries);
            if (entriesAmountText) entriesAmountText.text = (newEntries > 0) ? newEntries.ToString(coinsFormat) : "0";
        }
        #endregion
    }
}
