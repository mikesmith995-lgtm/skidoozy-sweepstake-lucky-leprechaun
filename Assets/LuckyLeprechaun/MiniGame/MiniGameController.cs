using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mkey;

public class MiniGameController : MonoBehaviour
{

    [SerializeField]
    private TextMesh tCurrentShotCount;
    [SerializeField]
    private TextMesh tCurrentPrizeValue;
    [SerializeField]
    private GameObject backButton;
    [SerializeField]
    private AudioClip shotSound;
    [SerializeField]
    public Transform tinContainer;


    [SerializeField]
    private MiniGameCharacter character;



    [SerializeField]
    private Transform mountain;

    [SerializeField]
    private Transform ground;


    private GuiController MGUI { get { return GuiController.Instance; } }
    private SlotPlayer MPlayer { get { return SlotPlayer.Instance; } }
    private SoundMaster MSound { get { return SoundMaster.Instance; } }

    private int m_currentShotCount = 0;
    public int CurrentShotCount
    {
        get { return m_currentShotCount; }
        set
        {
            m_currentShotCount = value;
            tCurrentShotCount.text = m_currentShotCount.ToString();

            if (m_currentShotCount == 0)
            {
                tCurrentShotCount.transform.parent.gameObject.SetActive(false);
            }
        }
    }
    private int winValue = 0;
    private int prizeValue = 0;
    public int PrizeValue
    {
        get { return prizeValue; }
        set
        {
            prizeValue = value;
            tCurrentPrizeValue.text = "$" + (prizeValue / 100.0).ToString("F2");
        }
    }
    private List<TinObject> TinObjects = new();

    private Vector3 ballTargetPos;
    private WarningMessController pUp = null;

    private void Start()
    {
        PrizeValue = 0;
        backButton.SetActive(false);

        character.OnEndJump += OnEndCharacterJumpHandler;
        //makeTins();
    }

    public void SetWinValue(int value)
    {
        winValue = value;
    }

    public void setShotCount(int count)
    {
        CurrentShotCount = count;
        CurrentShotCount += UnityEngine.Random.Range(1, 5);
    }

    public void makeTins()
    {

        for (int i = 0; i < 3; i++)
        {
            GameObject tinObject = tinContainer.GetChild(i).gameObject;
            tinObject.GetComponent<TinObject>().OnTinShotEvent += OnTinOpenEventHandler;
            tinObject.GetComponent<TinObject>().PillIndex = i;
            TinObjects.Add(tinObject.GetComponent<TinObject>());
        }
    }

    public void disableClick()
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject tinObject = tinContainer.GetChild(i).gameObject;
            tinObject.GetComponent<BoxCollider>().enabled = false;
        }
    }

    public void OnEndCharacterJumpHandler(bool flag)
    {
        if (CurrentShotCount == 0)
        {
            tinContainer.GetComponent<TinController>().ShowPotAnim();
            character.GetComponent<SpriteRenderer>().enabled = false;
            return;
        }

        character.HideMyGround();

        Vector3 endPos;

        endPos = mountain.localPosition;
        endPos.x -= 5;

        StartCoroutine(TweenPosition(mountain, mountain.localPosition, endPos, 2));

        endPos = ground.localPosition;
        endPos.x -= character.transform.localPosition.x + 14;
        StartCoroutine(TweenPosition(ground, ground.localPosition, endPos, 2));
        StartCoroutine(TweenPosition(character.transform, character.transform.localPosition, new Vector3(-14f, -1f, 0), 2));
    }

    public void OnTinOpenEventHandler(TinObject openedTin)
    {
        Debug.LogError("click tin object");
        int rns = UnityEngine.Random.Range(0, winValue - PrizeValue + 1);

        if (CurrentShotCount == 2) rns = winValue - PrizeValue;


        bool isFail = (rns == 0 && CurrentShotCount == 1);

        character.SetPrize(rns);
        character.PlayJump(openedTin.transform.localPosition, isFail);
        tinContainer.GetComponent<TinController>().StartJump(openedTin.PillIndex, isFail);

        openedTin.PrizeValue = rns;

        MSound.PlayClip(0, shotSound);

        CurrentShotCount--;

        Debug.LogError("ShipFireCoroutine");
        StartCoroutine(ShipFireCoroutine(rns));


    }

    IEnumerator ShipFireCoroutine(int prize)
    {

        yield return new WaitForSeconds(1f);

        PrizeValue += prize;
        if (prizeValue > winValue) PrizeValue = winValue;

        if (CurrentShotCount == 0)
        {
            disableClick();

            yield return new WaitForSeconds(2f);
            pUp = MGUI.ShowBonusWinMessage("Congratulations!", "You have Won: $" + (winValue / 100.0).ToString("F2"), 100f, null);

            MPlayer.SetWinCoinsCount(winValue * 10);
            MPlayer.AddCoins(winValue * 10);

            backButton.SetActive(true);
        }
    }


    public bool isExist()
    {
        return CurrentShotCount > 0;
    }

    public void CloseThisWindow()
    {
        Debug.LogError(gameObject.active);
        pUp.CloseWindow();
        Destroy(gameObject);
    }


    IEnumerator TweenPosition(Transform transform, Vector3 startPos, Vector3 endPos, float duration)
    {

        float timeElapsed = 0;

        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;

            Vector3 pos = Vector3.Lerp(startPos, endPos, t);
            transform.localPosition = pos;
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        EndJump();
    }

    public void EndJump()
    {
        ground.gameObject.GetComponent<SpriteRenderer>().enabled = true;
        ground.GetChild(0).gameObject.SetActive(false);
        ground.localPosition = new Vector3(-14f, -4.52f, 0);
        character.HideCharacterGround();

        tinContainer.GetComponent<TinController>().InitPills(CurrentShotCount == 1);
    }
}

