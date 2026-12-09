using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Mkey
{
    public class PreviewButtonBehavior : MonoBehaviour
    {
        [SerializeField]
        private SpinButtonBehavior spinButton;
        // Start is called before the first frame update
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            
        }

        public void OnPreviewButtonClick() {
            
            Global.Instance().IsPreview = Global.Instance().IsPreview + 1;
            // Debug.LogError(Global.Instance().IsPreview);

            if(Global.Instance().IsPreview > 0) {
                spinButton.GetComponent<Button>().interactable = true;
                spinButton.OnPointerUp(null);
            }

            if(Global.Instance().IsPreview % 2 == 1) {
                spinButton.GetComponent<Button>().interactable = false;
            } else {
                spinButton.GetComponent<Button>().interactable = true;
            }
        }

        public void OnMaxBetButtonClick() {
            spinButton.OnPointerUp(null);
        }
    }
}