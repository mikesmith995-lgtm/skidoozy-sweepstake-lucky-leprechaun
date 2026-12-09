using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mkey;
using System;
using UnityEngine.Events;

namespace Mkey
{


    public class ChestOpenCreator : MonoBehaviour
    {
        [SerializeField]
        private MiniGameController miniGamePrefab;

        [SerializeField]
        private MiniGameController miniGame;

        [SerializeField]
        private EaseAnim ease = EaseAnim.EaseOutBack;
        [SerializeField]
        private bool autoClose = false;
        [SerializeField]
        private float autoCloseTime = 5f;

        #region temp vars
        private bool closeInProcess = false;
        private bool createInProcess = false;
        private Vector3 sourceScale = Vector3.one;
        #endregion temp vars

        #region properties
        public MiniGameController MiniGame { get { return miniGame; } }
        private SlotPlayer MPlayer { get { return SlotPlayer.Instance; } }
        private GuiController MGui { get { return GuiController.Instance; } }
        #endregion properties

        #region events
        public Action<int, bool> SpinResultEvent;
        public Action<MiniGameController> CreateEvent;
        public Action CloseEvent;
        #endregion events

        public void Create(bool autoStart)
        {
            Debug.LogError("Auto start detect");
            if (autoStart) CreateAutoStart();
            else Create(5);
        }

        internal void CreateAutoStart()
        {
            if (!miniGamePrefab) return;
            if (miniGame) return;
            if (closeInProcess || createInProcess) return;
            createInProcess = true;

            miniGame = Instantiate(miniGamePrefab);
            sourceScale = miniGame.transform.localScale;
            miniGame.transform.localScale = Vector3.zero;
            miniGame.gameObject.SetActive(true);
        }

        public void Create(int count)
        {
            if (!miniGamePrefab) return;
            if (miniGame) return;
            if (closeInProcess || createInProcess) return;
            createInProcess = true;

            miniGame = Instantiate(miniGamePrefab);
            sourceScale = miniGame.transform.localScale;
            miniGame.transform.localScale = Vector3.zero;
            miniGame.gameObject.SetActive(true);

            SimpleTween.Value(gameObject, 0, sourceScale.x, 0.5f)
                .SetOnUpdate((float val) =>
                {
                    if (miniGame) miniGame.transform.localScale = new Vector3(val, val, val);
                })
                .AddCompleteCallBack(() =>
                {
                    createInProcess = false;
                    // CreateEvent?.Invoke(miniGame);
                })
                .SetEase(ease);

            miniGame.setShotCount(count);
            miniGame.SetWinValue(Global.Instance().GetCurrentReelResults());
            miniGame.makeTins();
        }

        internal void Close(float delay, Action completeCallBack)
        {
            if (closeInProcess || createInProcess) return;

            if (miniGame)
            {
                closeInProcess = true;
                SimpleTween.Value(gameObject, 1, 0, 0.25f)
                   .SetOnUpdate((float val) =>
                   {
                       if (miniGame) miniGame.transform.localScale = new Vector3(val, val, val);

                   })
                   .AddCompleteCallBack(() =>
                   {
                       if (miniGame)
                       {
                           MiniGameController fW = miniGame;
                           miniGame = null;
                           Destroy(fW.gameObject);
                       }
                       closeInProcess = false;
                       CloseEvent?.Invoke();
                       completeCallBack?.Invoke();
                   })
                   .SetDelay(delay);
            }
            else
            {
                completeCallBack?.Invoke();
            }
        }

        public void Close()
        {
            Close(autoCloseTime, null);
        }

        public void ForceClose()
        {
            Close(0, null);
        }

    }

}