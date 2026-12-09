using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TinController : MonoBehaviour
{
    private List<TinObject> pills;

    [SerializeField]
    private Vector2 dy;

    private int selectedIndex = 0;

    // Start is called before the first frame update
    void Start()
    {
        pills = new List<TinObject>();
        for (int i = 0; i < 3; i++)
        {
            pills.Add(transform.GetChild(i).GetComponent<TinObject>());
            transform.GetChild(i).GetChild(1).gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void InitPills(bool isPot = false)
    {
        if (isPot)
        {
            for (int i = 0; i < 3; i++)
                pills[i].transform.GetChild(1).gameObject.SetActive(true);
        }
        StartCoroutine(ShowAllPills());
    }

    public void StartJump(int index, bool isFail)
    {
        selectedIndex = index;
        if (isFail) HideCurrentGround(1);
        else StartCoroutine(HideOtherPills(index));
    }

    public void HideCurrentGround(float duration = 0)
    {
        Vector3 curPos, lastPos;

        curPos = pills[selectedIndex].transform.localPosition;
        curPos.y = dy.x;

        lastPos = pills[selectedIndex].transform.localPosition;
        lastPos.y = dy.y;

        StartCoroutine(TweenPosition(pills[selectedIndex].transform, curPos, lastPos, duration));

        //InitPills();
    }

    public void ShowPotAnim()
    {
        pills[selectedIndex].transform.GetChild(1).GetComponent<Animator>().enabled = true;
    }

    IEnumerator HideOtherPills(int index)
    {

        float timeElapsed = 0;
        float duration = 0.5f;

        Vector3 curPos, lastPos;

        for (int i = 0; i < pills.Count; i++)
        {
            if (i == index) continue;

            curPos = pills[i].transform.localPosition;
            curPos.y = dy.x;
            lastPos = pills[i].transform.localPosition;
            lastPos.y = dy.y;

            StartCoroutine(TweenPosition(pills[i].transform, curPos, lastPos, duration));
        }

        yield return new WaitForSeconds(duration);
        // PlayPrizeAnim();

        yield return new WaitForSeconds(2f);
        pills[selectedIndex].transform.GetChild(0).GetComponent<TextMesh>().text = "";

    }

    IEnumerator TweenPosition(Transform transform, Vector3 startPos, Vector3 endPos, float duration)
    {

        float timeElapsed = 0;

        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;

            transform.localPosition = Vector3.Lerp(startPos, endPos, t);

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = endPos;
    }

    IEnumerator ShowAllPills()
    {

        float timeElapsed = 0;
        float duration = 1f;

        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;

            for (int i = 0; i < pills.Count; i++)
            {

                Vector3 curPos = pills[i].transform.localPosition;
                curPos.y = dy.y;

                Vector3 lastPos = pills[i].transform.localPosition;
                lastPos.y = dy.x;

                pills[i].transform.localPosition = Vector3.Lerp(curPos, lastPos, t);
            }

            timeElapsed += Time.deltaTime;
            yield return null;
        }
    }
}
