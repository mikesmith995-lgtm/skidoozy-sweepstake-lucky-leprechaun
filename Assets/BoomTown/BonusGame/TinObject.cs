using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TinObject : MonoBehaviour
{
    public Action<TinObject> OnTinShotEvent; // spin result event <coins, isBigWin>


    private int m_prize;
    public int PrizeValue
    {
        get
        {
            return m_prize;
        }
        set
        {
            m_prize = value;
            if (m_prize >= 0)
                StartCoroutine(HidePrizeText());
        }
    }

    private int pillIndex = 0;
    public int PillIndex
    {
        get { return pillIndex; }
        set { pillIndex = value; }
    }

    // Start is called before the first frame update
    void Start()
    {
        PrizeValue = -1;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SetPrize(int value)
    {
        PrizeValue = value;
    }

    private void OnMouseDown()
    {
        if (OnTinShotEvent != null)
        {
            OnTinShotEvent?.Invoke(this);
        }
    }

    public void HideSprite()
    {
        gameObject.GetComponent<SpriteRenderer>().enabled = false;
    }

    public void ShowSprite()
    {
        gameObject.GetComponent<SpriteRenderer>().enabled = true;
    }

    IEnumerator HidePrizeText()
    {
        yield return new WaitForSeconds(1.5f);

        float alpha = 1;
        while (alpha > 0)
        {
            alpha -= 0.05f;
            yield return new WaitForSeconds(0.01f);
            // tPrize.color = new Color(0.32f, 0.24f, 0, alpha);
        }
        PrizeValue = -1;
    }

}
