using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniGameCharacter : MonoBehaviour
{
    public Action<bool> OnEndJump; // spin result event <coins, isBigWin>

    [SerializeField]
    private List<GameObject> ground;

    [SerializeField]
    private TextMesh prize;

    [SerializeField]
    private Transform mountain;
    private float getYPos(float x) => -(x) * x + (x);

    private Animator animator;


    private int m_prize = 0;
    public int Prize
    {
        get { return m_prize; }
        set
        {
            m_prize = value;
            prize.text = "$" + (m_prize / 100.0f).ToString("F2");
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ChangeAnimStatus(int status)
    {
        animator.SetInteger("status", status);
    }

    public void SetPrize(int _prize)
    {
        Prize = _prize;
    }

    public void PlayJump(Vector3 targetPos, bool isFail)
    {
        Debug.LogError(transform.localPosition);
        Debug.LogError(targetPos);
        animator.SetInteger("status", 1);
        targetPos.y = transform.localPosition.y;

        StartCoroutine(TweenPosition(transform, transform.localPosition, targetPos, 1f, isFail));
    }

    public void ShowCharacterGround()
    {
        ground[0].SetActive(true);
        ground[1].SetActive(true);
    }

    public void HideCharacterGround()
    {
        ground[0].SetActive(false);
        ground[1].SetActive(false);
    }


    IEnumerator TweenPosition(Transform transform, Vector3 startPos, Vector3 endPos, float duration, bool isFail)
    {

        float timeElapsed = 0;

        float length = endPos.x - startPos.x;
        if (isFail) endPos.x += 10;

        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;

            Vector3 pos = Vector3.Lerp(startPos, endPos, t);

            pos.y = getYPos((pos.x - startPos.x) / length) * 20 - 1;

            transform.localPosition = pos;


            timeElapsed += Time.deltaTime;
            yield return null;
        }


        ShowCharacterGround();
        OnEndJump.Invoke(true);
        StartCoroutine(ShowPrizeAnim());
    }

    IEnumerator ShowPrizeAnim()
    {


        float timeElapsed = 0;
        float duration = 1.5f;

        prize.color = new Color(0.6f, 0.44f, 0.07f, 1);
        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;
            Vector3 pos = Vector3.Lerp(new Vector3(0, -1, 0), new Vector3(0, 2.5f, 0), t);

            prize.transform.localPosition = pos;

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        prize.transform.localPosition = new Vector3(0, 2.5f, 0);

        timeElapsed = 0;
        duration = 1.5f;
        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;
            float opacity = Mathf.Lerp(1, 0, t);
            prize.color = new Color(0.6f, 0.44f, 0.07f, opacity);

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        prize.color = new Color(0.6f, 0.44f, 0.07f, 0);


    }

    public void HideMyGround()
    {
        transform.parent.GetComponent<MiniGameController>().tinContainer.GetComponent<TinController>().HideCurrentGround();
    }
}
