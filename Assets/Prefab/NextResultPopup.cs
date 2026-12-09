using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NextResultPopup : MonoBehaviour
{
    [SerializeField]
    private Text tResults;
    // Start is called before the first frame update
    void Start()
    {
        SetResults(new List<int> {1, 2, 3, 4, 5, 6, 7, 8, 9, 10});
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetResults(List<int> results) {

        string text = "";
        
        for (int i = 0; i < results.Count; i ++) {
            text += (i+1) + ":    $" + results[i]  + "\n";
        }

        tResults.text = text;
    }


}
