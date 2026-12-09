using UnityEngine;

namespace Mkey
{
    public class FbEvents : MonoBehaviour
    {
        #region temp vars
        private FBholder FB { get { return FBholder.Instance; } }
        private SlotPlayer MPlayer { get { return SlotPlayer.Instance; } }
        #endregion temp vars

        #region regular
        void Start()
        {
            FBholder.LoginEvent += LoginEventHandler;
            FBholder.LoadTextEvent += SetPlayerName;
            FBholder.LogoutEvent += SetDefName;
        }

        void OnDestroy()
        {
            FBholder.LoadTextEvent -= SetPlayerName;
            FBholder.LogoutEvent -= SetDefName;
            FBholder.LoginEvent -= LoginEventHandler;
        }
        #endregion regular

        public void SetPlayerName(bool logined, string firstName, string lastName)
        {
           
        }

        public void SetDefName()
        {
           
        }

        public void LoginEventHandler(bool logined, string result)
        {
            if (logined) AddFBCoins();
        }

        public void AddFBCoins()
        {
            if (MPlayer) MPlayer.AddFbCoins();
        }
    }
}