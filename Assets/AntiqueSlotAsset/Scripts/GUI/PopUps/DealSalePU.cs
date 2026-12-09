using System;
using UnityEngine;
using UnityEngine.UI;

namespace Mkey
{
    public class DealSalePU : PopUpsController
    {
        [SerializeField]
        private Button thingBuyButton;
        [SerializeField]
        private Text dealTimeText;

        private DealSaleController DSC{ get { return DealSaleController.Instance; } }

        public override void RefreshWindow()
        {
            DSC.WorkingDealTickRestDaysHourMinSecEvent += WorkingDealTickRestDaysHourMinSecHandler;
            DSC.WorkingDealTimePassedEvent += WorkingDealTimePassedHandler;
            DSC.WorkingDealStartEvent += WorkingDealStartHandler;
            DSC.PausedDealStartEvent += PausedDealStartHandler;
            base.RefreshWindow();
        }

        private void OnDestroy()
        {
            if (DSC)
            {
                DSC.WorkingDealTickRestDaysHourMinSecEvent -= WorkingDealTickRestDaysHourMinSecHandler;
                DSC.WorkingDealTimePassedEvent -= WorkingDealTimePassedHandler;
                DSC.WorkingDealStartEvent -= WorkingDealStartHandler;
                DSC.PausedDealStartEvent -= PausedDealStartHandler;
            }
        }

        #region event handlers
        private void DealSaleStartHandler()
        {
            if (thingBuyButton) thingBuyButton.enabled = true;
        }

        private void WorkingDealTickRestDaysHourMinSecHandler(int d, int h, int m, float s)
        {
            if (dealTimeText) dealTimeText.text = String.Format("{0:00}:{1:00}:{2:00}", h, m, s);
        }

        private void WorkingDealTimePassedHandler(double initTime, double realyTime)
        {
            if (thingBuyButton) thingBuyButton.gameObject.SetActive(false);
            if (dealTimeText) dealTimeText.text = String.Format("{0:00}:{1:00}:{2:00}", 0, 0, 0);
        }

        private void WorkingDealStartHandler()
        {
            if (thingBuyButton) thingBuyButton.gameObject.SetActive(true);
        }

        private void PausedDealStartHandler()
        {
            if (thingBuyButton) thingBuyButton.gameObject.SetActive(false);
            if (dealTimeText) dealTimeText.text = String.Format("{0:00}:{1:00}:{2:00}", 0, 0, 0);
        }
        #endregion event handlers
    }
}