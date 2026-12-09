using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Mkey{

public class PoolResultController : MonoBehaviour
{
    [SerializeField]
    private Text tNextValue;

    [SerializeField]
    private GameObject MyPrizeItemPrefab;

    [SerializeField]
    public SlotControls controls;

    // Start is called before the first frame update

    private bool isShow = false;
    public int offset = 0;

    private Transform tFutureResultContainer = null;
    private Transform tMyPrizeResultContainer = null;

    List<int> results = new List<int>();

    void Start()
    {
        OnShowNextValue();
    }

    // Update is called once per frame
    void Update()
    {
        if(tNextValue && controls) {
            tNextValue.text = (Global.Instance().GetNextReelResults() / 100.0).ToString("F2");
        }
            
    }

    public void OnShowNextValue() {

        if(isShow) {
            tNextValue.gameObject.SetActive(true);
        }
        else {
            tNextValue.gameObject.SetActive(false);
        }

        isShow = !isShow;
    }

    public void SetFutureResultContainer(Transform transform) {
        tFutureResultContainer = transform;
    }

    public void ShowNextAllResults () {
        results = Global.Instance().GetAllFutureResults();

        foreach (Transform child in tFutureResultContainer)
        {
            Destroy(child.gameObject);
        }

        for (int i = offset * 7 * 8; i < Math.Min((offset + 1) * 7 * 8, results.Count); i ++) {
            
            // Create a new GameObject
            GameObject textObject = new GameObject("TextObject");

            // Add a Text component
            Text textComponent = textObject.AddComponent<Text>();
            textComponent.text = "$" + (results[i] / 100.0).ToString("F2");
            textComponent.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            
            textComponent.fontSize = 60;

            textObject.transform.SetParent(tFutureResultContainer, false);

        }

    }

    public void OnClickNextButton(string dir) {
        if(dir == "next") {
            offset ++;
        } else {
            offset --; 
        }

        offset = Math.Min( offset, ((results.Count - 1) / (7 * 8)) );
        offset = Math.Max( 0, offset );

        ShowNextAllResults();
    }


    public void SetMyPrizeListContainer(Transform transform) {

        Dictionary<int, MyPrizeData> myPrize = Global.Instance().GetMyPrizeResults();

        tMyPrizeResultContainer = transform;

        foreach (var pair in myPrize)
        {
            MyPrizeData mpd = pair.Value as MyPrizeData;

            GameObject myPrizeItem = Instantiate(MyPrizeItemPrefab);
            myPrizeItem.GetComponent<MyPrizeItem>().SetData(mpd.index, mpd.count, mpd.used, mpd.value);

            myPrizeItem.transform.SetParent(tMyPrizeResultContainer, false);
        }
    }
}

}