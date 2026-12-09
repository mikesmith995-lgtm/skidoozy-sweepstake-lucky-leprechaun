using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MyPrizeItem : MonoBehaviour
{

    [SerializeField]
    private Text tNo;

    [SerializeField]
    private Text tNoOfTicket;

    [SerializeField]
    private Text tTicketPlayed;

    [SerializeField]
    private Text tPrize;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetData(int no, int ticket, int played, int prize) {

        tNo.text = no.ToString();
        tNoOfTicket.text = ticket.ToString();
        tTicketPlayed.text = played.ToString();
        tPrize.text = "$" + (prize/100.0).ToString("F2");
    }
}
