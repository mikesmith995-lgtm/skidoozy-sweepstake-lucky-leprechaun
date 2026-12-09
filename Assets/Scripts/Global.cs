using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace Mkey
{

    [Serializable]
    public class MyPrizeData
    {

        public int index;
        public int count;
        public int used;
        public int value;

        public MyPrizeData(int _index, int _count, int _used, int _value)
        {
            index = _index;
            count = _count;
            used = _used;
            value = _value;
        }
    }

    public class Global : MonoBehaviour
    {
        private static Global _instance = null;

        public static Global Instance()
        {
            if (_instance == null)
            {
                _instance = new Global();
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
        private GameObject loadingPopup;
        [SerializeField]
        public SlotControls controls;

        private int isPreview = 0;
        public int IsPreview
        {
            get { return isPreview; }
            set { isPreview = value; }
        }

        private int m_page = 1;
        public int Page
        {
            get { return m_page; }
            set { m_page = value; }
        }
        private int m_LinesCount = 20;
        public int LinesCount
        {
            get { return m_LinesCount; }
            set { m_LinesCount = value; }
        }

        public bool isPlayed = false;

        private int CurrentPoolIndex = 0;
        private List<List<int>> ReelPositionPoolList = new List<List<int>>();
        public List<int> ReelResultList = new List<int>();
        private List<int> currentReelPositions = new List<int>() { -1, -1, -1, -1, -1 };

        Dictionary<int, MyPrizeData> prizeCount = new Dictionary<int, MyPrizeData>();

        private Coroutine loadingCoroutine;

        private bool isLoadingData = false;

        #region events

        public Action MaxBetEvent;
        public bool isMaxBet = false;
        public bool isColoredLineShow = false;

        public int WildID = 8;
        public int BomusID = 10;

        #endregion

        // Start is called before the first frame update
        void Start()
        {
            //LoadData();

            // int rand = UnityEngine.Random.Range(0, 100);
            // // rand = 1;
            // HumanAnimationController.Instance().PlayHumanAnimation(rand % 2);

            // if (rand == 1)
            // {
            //     SlotController slotController = FindObjectOfType<SlotController>();
            //     slotController.UpdateGirlIcon();
            // }
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void Quit()
        {
#if UNITY_WEBGL
            // WebGL specific behavior
            Application.ExternalEval("window.close();");
#elif UNITY_EDITOR
            // Editor specific behavior
            UnityEditor.EditorApplication.isPlaying = false; // Stop play mode
#else
            // Other platform behavior
            Application.Quit();
#endif


        }

        public void SetCurrentReelPositions(List<int> _currentPositions)
        {
            currentReelPositions = _currentPositions;
        }
        public List<int> GetCurrentReelPositions()
        {
            return currentReelPositions;
        }

        public void IncreaseCurrentPoolIndex()
        {
            CurrentPoolIndex++;
            if (ReelPositionPoolList.Count < CurrentPoolIndex + 5) APIManager.Instance().GetNextPageResults();
        }

        public List<int> GetNextReelPositions()
        {
            return ReelPositionPoolList[CurrentPoolIndex];
        }

        public int GetCurrentReelResults()
        {
            if (ReelResultList.Count > CurrentPoolIndex && CurrentPoolIndex > 0)
                return ReelResultList[CurrentPoolIndex - 1];
            return 0;
        }

        public int GetNextReelResults()
        {
            if (ReelResultList.Count > CurrentPoolIndex)
                return ReelResultList[CurrentPoolIndex];
            return 0;
        }

        public List<int> GetAllFutureResults()
        {
            Debug.LogWarning("Future results = " + ReelResultList.Count + " : " + ReelPositionPoolList.Count);
            List<int> result = new List<int>();

            for (int i = CurrentPoolIndex; i < ReelResultList.Count; i++) result.Add(ReelResultList[i]);

            return result;
        }

        public int GetAllFutureResultsCount()
        {
            return ReelResultList.Count - CurrentPoolIndex;
        }

        public Dictionary<int, MyPrizeData> GetMyPrizeResults()
        {
            return prizeCount;
        }

        public void AddPoolResultList(List<int> results)
        {
            // Debug.LogError("multiple by line bet = " + controls.LineBet);
            ReelResultList = results.Select(x => x * controls.LineBet).ToList();

            List<int> temp = new List<int>(results);

            temp.Sort((a, b) => b.CompareTo(a));
            prizeCount.Clear();

            for (int i = 0, index = 1; i < temp.Count; i++)
            {
                int key = controls.LineBet * temp[i];

                if (prizeCount.ContainsKey(key))
                {
                    MyPrizeData mpd = prizeCount[key];
                    prizeCount[key] = new MyPrizeData(mpd.index, mpd.count + 1, mpd.used, key);
                }
                else
                {
                    MyPrizeData mpd = new MyPrizeData(index++, 1, 0, key);
                    prizeCount[key] = mpd;
                }
            }
        }

        public void AddMyPrizeValue(int value)
        {

            value /= 10;
            if (prizeCount.ContainsKey(value))
            {
                MyPrizeData mpd = prizeCount[value];
                prizeCount[value] = new MyPrizeData(mpd.index, mpd.count, mpd.used + 1, mpd.value);

                Debug.Log(value + " - value changed");
            }
        }

        public void AddPositionList(List<List<int>> pos)
        {
            ReelPositionPoolList = pos;

            // Debug.LogError("Is max bet = " + isMaxBet);
            // After get all values, check is max bet
            if (isMaxBet)
            {
                Debug.LogError("Max Bet Click");
                StartCoroutine(playMaxBet());
            }
            Global.Instance().isMaxBet = false;
        }

        IEnumerator playMaxBet()
        {
            yield return new WaitForSeconds(1);
            MaxBetEvent?.Invoke();
        }

        public void LoadData(int lines = 20)
        {

            if (isLoadingData) return;
            if (lines < 1 || lines > 20) return;
            isLoadingData = true;
            // Debug.Log("is loading = " + isLoadingData);
            ShowLoadingPanel();

            SlotValueManager.Instance().LoadData(lines);
        }

        public void LoadDataEnded()
        {

            isLoadingData = false;
            Transform loadBar = GameObject.Find("LoadBar").transform;
            StopCoroutine(loadingCoroutine);
            loadingCoroutine = null;

            HideLoadingPanel();
        }

        public void ShowLoadingPanel()
        {
            loadingPopup.SetActive(true);
            Debug.LogError("Stress");
            Transform loadBar = GameObject.Find("LoadBar").transform;
            loadingCoroutine = StartCoroutine(Rotate(loadBar));
        }
        public void HideLoadingPanel()
        {
            loadingPopup.SetActive(false);
            Debug.LogError("Stress2");
        }

        private IEnumerator Rotate(Transform objTransform)
        {
            float rotationSpeed = -300f;
            while (true)
            {
                objTransform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
                yield return null; // Wait for the next frame
            }
        }

    }
}