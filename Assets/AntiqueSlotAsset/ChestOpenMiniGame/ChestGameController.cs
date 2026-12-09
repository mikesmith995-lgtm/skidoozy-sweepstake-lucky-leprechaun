using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Mkey;
using System;
using UnityEngine.Events;

public class ChestGameController : MonoBehaviour
{

    [SerializeField]
    private GameObject chestPrefab;
    [SerializeField]
    private Transform chestGrid;
    [SerializeField]
    private TextMesh tCurrentChestCount;
    [SerializeField]
    private GameObject backButton;

    private GuiController MGUI { get { return GuiController.Instance; } }
    private SlotPlayer MPlayer { get { return SlotPlayer.Instance; } }

    private int m_currentChestCount = 0;
    public int CurrentChestCount
    {
        get { return m_currentChestCount; }
        set
        {
            m_currentChestCount = value;
            tCurrentChestCount.text = m_currentChestCount.ToString();
        }
    }
    private int winValue = 0;
    private int prizeValue = 0;
    private List<ChestObject> ChestObjects = new();

    private void Start()
    {
        prizeValue = 0;
        backButton.SetActive(false);
    }

    public void SetWinValue(int value)
    {
        winValue = value;
    }

    public void setChestCount(int count)
    {
        CurrentChestCount = count;
    }

    public void makeChests()
    {

        for (int i = 0; i < 15; i++)
        {
            GameObject chestObject = Instantiate(chestPrefab, chestGrid);
            chestObject.GetComponent<ChestObject>().OnChestOpenEvent += OnChestOpenEventHandler;

            ChestObjects.Add(chestObject.GetComponent<ChestObject>());
        }
    }


    public void OnChestOpenEventHandler(ChestObject openedChest)
    {
        int rns = UnityEngine.Random.Range(0, winValue - prizeValue);
        if(CurrentChestCount == 1) rns = winValue - prizeValue;
        prizeValue += rns;
        openedChest.PrizeValue = rns;
        CurrentChestCount--;

        if (CurrentChestCount == 0)
        {
            foreach (ChestObject item in ChestObjects)
            {
                if (!item.isOpened)
                {
                    item.transform.GetChild(0).GetComponent<TextMesh>().color = new Color (0.9f, 0.9f, 0.9f, 1f);
                    
                    // item.GetComponent<SpriteRenderer>().color = new Color(0.1f, 0.1f, 0.1f, 1f);

                    if (UnityEngine.Random.Range(0, 10) < 4)
                    {
                        int rand = UnityEngine.Random.Range(1, winValue);
                        item.PrizeValue = rand;
                    }
                    else if (UnityEngine.Random.Range(0, 10) < 7)
                    {
                        int rand = UnityEngine.Random.Range(1, 200) * 10;
                        item.PrizeValue = rand;
                    }
                    else
                    {
                        item.SetFreeSpin();
                    }


                    item.SetOpen(true);
                }

            }

            //MGUI.ShowMessage(BigWinPrefab, "WIN", "$" + (winCoins/1000.0).ToString("F2"), 3f, null);
            // MGUI.ShowMessage(null, "WIN", "$" + (winValue).ToString("F2"), 3f, null);
            MGUI.ShowBonusWinMessage("BONUS GAME WIN", "$"+(winValue/100.0).ToString("F2"), 3f, null);
            
            
            MPlayer.SetWinCoinsCount(winValue * 10);
            MPlayer.AddCoins(winValue * 10);

            backButton.SetActive(true);
        }
    }

    public bool isExist()
    {
        return CurrentChestCount > 0;
    }

    public void CloseThisWindow() {
        Destroy(gameObject);
    }

}
