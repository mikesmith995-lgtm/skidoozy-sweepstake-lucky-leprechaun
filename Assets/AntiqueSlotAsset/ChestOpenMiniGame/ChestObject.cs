using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChestObject : MonoBehaviour
{
    [SerializeField]
    private TextMesh tPrize;
    [SerializeField]
    private Sprite openChestSprite;
    private int m_prize;
    public bool isOpened = false;

    public Action<ChestObject> OnChestOpenEvent; // spin result event <coins, isBigWin>

    public int PrizeValue
    {
        get
        {
            return m_prize;
        }
        set
        {
            m_prize = value;
            tPrize.text = m_prize < 0 ? "" : "$" + (m_prize / 100.0).ToString("F2");
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        isOpened = false;
        PrizeValue = -1;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SetOpen(bool isOpen)
    {
        isOpened = true;
        gameObject.GetComponent<SpriteRenderer>().sprite = openChestSprite;
    }

    public void SetPrize(int value)
    {
        PrizeValue = value;
    }

    public void SetFreeSpin()
    {
        tPrize.text = "FREE\nSPIN";
    }

    private void OnMouseDown()
    {

        if (!isOpened)
        {
            SetOpen(true);
            OnChestOpenEvent?.Invoke(this);
        }

    }

}
