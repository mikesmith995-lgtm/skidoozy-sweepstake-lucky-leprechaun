using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundManager : MonoBehaviour
{

    private static BackgroundManager _instance = null;
    public static BackgroundManager Instance()
    {
        if (_instance == null)
        {
            _instance = new BackgroundManager();
        }
        return _instance;
    }

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }


    [SerializeField]
    private List<SpriteRenderer> backgrounds;

    [SerializeField]
    private Animator logo;

    private Coroutine freespinCoroutine = null;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SetStartFreeSpin()
    {
        if (freespinCoroutine != null)
        {
            StopCoroutine(freespinCoroutine);
            freespinCoroutine = null;
        }

        //SetBackgroundColor(new Color(1, 1, 1, 1), new Color(1, 1, 1, 0), 3f);

        logo.SetInteger("status", 1);
    }

    public void SetStopFreeSpin()
    {

        if (freespinCoroutine != null)
        {
            StopCoroutine(freespinCoroutine);
            freespinCoroutine = null;
        }

        //SetBackgroundColor(new Color(1, 1, 1, 0), new Color(1, 1, 1, 1), 3f, false);
        logo.SetInteger("status", 0);

    }

    private void SetBackgroundColor(Color startColor, Color endColor, float duration, bool isStart = true)
    {

        freespinCoroutine = StartCoroutine(SetColorCoroutine(startColor, endColor, duration, isStart));
    }

    IEnumerator SetColorCoroutine(Color startColor, Color endColor, float duration, bool isStart = true)
    {
        float timeElapsed = 0f;
        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;

            backgrounds[2].color = Color.Lerp(startColor, endColor, t);

            timeElapsed += Time.deltaTime;
            yield return null;
        }


        while (isStart)
        {

            float dur = UnityEngine.Random.Range(1, 40) / 10.0f;
            yield return new WaitForSeconds(dur);

            backgrounds[1].gameObject.SetActive(false);
            yield return new WaitForSeconds(0.1f);
            backgrounds[1].gameObject.SetActive(true);

        }
    }


}
