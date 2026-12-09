using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Mkey
{


    public class MaxSpinButtonBehavior : MonoBehaviour
    {
        private Button maxSpinButton;
        private SceneButton sceneSpinButton;
        // Start is called before the first frame update
        void Start()
        {
            maxSpinButton = GetComponent<Button>();
            sceneSpinButton = GetComponent<SceneButton>();
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void SetInteractable(bool interactable)
        {
            // if (Global.Instance().IsPreview % 2 == 1) interactable = false;
            // else interactable = true;

            if (maxSpinButton) maxSpinButton.interactable = interactable;
            if (sceneSpinButton) sceneSpinButton.interactable = interactable;
        }
    }

}