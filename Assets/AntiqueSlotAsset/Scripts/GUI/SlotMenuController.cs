using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Mkey
{
    public class SlotMenuController : MonoBehaviour
    {
        [Space(16, order = 0)]
        [SerializeField]
        private SlotController slot;
        [SerializeField]
        private GameObject SoundSlider;
        public int lobbySceneIndex = 1;
        public bool ControlActivity { get; private set; }

        #region temp vars
        private Button[] buttons;
        private SlotPlayer MPlayer { get { return SlotPlayer.Instance; } }
        private GuiController MGui { get { return GuiController.Instance; } }
        #endregion temp vars

        #region regular
        void Start()
        {
            buttons = GetComponentsInChildren<Button>();
        }
        #endregion regular

        /// <summary>
        /// Set all buttons interactble = activity
        /// </summary>
        /// <param name="activity"></param>
        public void SetControlActivity(bool activity)
        {
            ControlActivity = activity;
            if (buttons == null) return;
            foreach (Button b in buttons)
            {
                if (b) b.interactable = activity;
                if (b.gameObject.name == "On") b.interactable = true;
                if (b.gameObject.name == "Sound_Btn") b.interactable = true;
            }
        }

        #region header menu
        public void Lobby_Click()
        {
            SceneLoader.Instance.LoadScene(lobbySceneIndex);
        }

        public void MusicButtonClick()
        {
            if (SoundSlider.active) SoundSlider.SetActive(false);
            else SoundSlider.SetActive(true);
        }
        #endregion header menu

        public void Quit()
        {
#if !UNITY_IOS && !UNITY_WEBGL
            Application.Quit();
#endif
        }

        private string GetMoneyName(int count)
        {
            if (count > 1) return "coins";
            else return "coin";
        }
    }
}