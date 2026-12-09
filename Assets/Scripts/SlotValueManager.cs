using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
using System.Threading;

public class SpinResult
{
    public List<int> result;
    public List<List<int>> playedSpin;
    public bool isFreeSpin;
    public bool isBonusGame;
}

public class PaytableEntry
{
    public OnData on { get; set; }
    public double[] pay { get; set; }
}

public class OnData
{
    public int[] occurs { get; set; }
    public int of { get; set; }
    public string mode { get; set; }
}
namespace Mkey
{


    public class SlotValueManager : MonoBehaviour
    {
        private int POOL_AMOUNT = 10;
        public delegate void CallBackAction();
        public delegate void ReelPosCallback(List<int> reelPos);
        private static SlotValueManager _instance = null;

        public static SlotValueManager Instance()
        {
            if (_instance == null)
            {
                _instance = new SlotValueManager();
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

            ChangeReelTextToNumber();
        }

        private int isComputing = 0;
        private bool isCompueted = false;
        private List<List<int>> reelPositionResult = new List<List<int>>();
        private static System.Random random = new System.Random();
        private List<int> reelCount = new List<int>();

        private string[] symbols = new string[] { "symbol_1", "symbol_2", "symbol_3", "symbol_4", "symbol_5", "symbol_6", "symbol_7", "symbol_8", "symbol_9", "symbol_10", "symbol_11" };
        private int[][] paylines = new int[][] {
        new int[] { 1, 1, 1, 1, 1 },
        new int[] { 0, 0, 0, 0, 0 },
        new int[] { 2, 2, 2, 2, 2 },
        new int[] { 0, 1, 2, 1, 0 },
        new int[] { 2, 1, 0, 1, 2 },
        new int[] { 1, 0, 1, 0, 1 },
        new int[] { 1, 2, 1, 2, 1 },
        new int[] { 0, 0, 1, 2, 2 },
        new int[] { 2, 2, 1, 0, 0 },
        new int[] { 1, 2, 1, 0, 1 },
        new int[] { 1, 0, 1, 2, 1 },
        new int[] { 0, 1, 1, 1, 0 },
        new int[] { 2, 1, 1, 1, 2 },
        new int[] { 0, 1, 0, 1, 0 },
        new int[] { 2, 1, 2, 1, 2 },
        new int[] { 1, 1, 0, 1, 1 },
        new int[] { 1, 1, 2, 1, 1 },
        new int[] { 0, 0, 2, 0, 0 },
        new int[] { 2, 2, 0, 2, 2 },
        new int[] { 0, 2, 2, 2, 0 }
    };

        private List<PaytableEntry> paytable = new List<PaytableEntry> {

        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 7, mode = "line" }, pay = new double[] { 8, 8.5, 9 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 6, mode = "line" }, pay = new double[] { 7, 7.5, 8 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 5, mode = "line" }, pay = new double[] { 6, 6.5, 7 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 4, mode = "line" }, pay = new double[] { 5, 5.5, 6 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 3, mode = "line" }, pay = new double[] { 4, 4.5, 5 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 2, mode = "line" }, pay = new double[] { 3, 3.5, 4 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 1, mode = "line" }, pay = new double[] { 2, 2.5, 3 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 0, mode = "line" }, pay = new double[] { 1, 1.5, 2 } },

        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 9, mode = "scatter" }, pay = new double[] { 0, 0, 0} },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 10, mode = "scatter" }, pay = new double[] { 0, 0, 0 } }
    };

        private List<List<string>> reels = new List<List<string>>
    {
        new List<string>
        {
            "symbol_1", "symbol_1", "symbol_10", "symbol_7", "symbol_7", "symbol_11", "symbol_7", "symbol_5", "symbol_6", "symbol_8", "symbol_1", "symbol_7", "symbol_1", "symbol_4", "symbol_4", "symbol_2", "symbol_3", "symbol_2", "symbol_6", "symbol_2", "symbol_2", "symbol_3", "symbol_6", "symbol_2", "symbol_2", "symbol_2", "symbol_2", "symbol_4", "symbol_4", "symbol_2", "symbol_3", "symbol_1", "symbol_7", "symbol_4", "symbol_4", "symbol_1", "symbol_6", "symbol_3", "symbol_6", "symbol_8", "symbol_2", "symbol_8", "symbol_3", "symbol_1", "symbol_1", "symbol_5", "symbol_8", "symbol_8", "symbol_3", "symbol_2", "symbol_1", "symbol_2", "symbol_6", "symbol_1", "symbol_4", "symbol_7", "symbol_4", "symbol_8", "symbol_2", "symbol_4", "symbol_7", "symbol_8", "symbol_3", "symbol_1", "symbol_2", "symbol_3", "symbol_5", "symbol_4", "symbol_5", "symbol_4", "symbol_2", "symbol_6", "symbol_1", "symbol_7", "symbol_4", "symbol_4", "symbol_4", "symbol_3", "symbol_7", "symbol_4", "symbol_3", "symbol_2", "symbol_2", "symbol_7", "symbol_6", "symbol_4", "symbol_4", "symbol_2", "symbol_7", "symbol_4", "symbol_2", "symbol_6", "symbol_2", "symbol_2", "symbol_6", "symbol_8", "symbol_1", "symbol_5", "symbol_2", "symbol_3", "symbol_7", "symbol_2", "symbol_4", "symbol_1", "symbol_2", "symbol_8", "symbol_4", "symbol_3", "symbol_5", "symbol_5", "symbol_8", "symbol_7", "symbol_7", "symbol_8", "symbol_6", "symbol_1", "symbol_5", "symbol_8", "symbol_1", "symbol_6", "symbol_7", "symbol_1", "symbol_6", "symbol_5", "symbol_5", "symbol_6", "symbol_1", "symbol_4", "symbol_1", "symbol_1", "symbol_4", "symbol_2", "symbol_2", "symbol_6", "symbol_1", "symbol_1", "symbol_8", "symbol_5", "symbol_8", "symbol_2", "symbol_7", "symbol_8", "symbol_6", "symbol_3", "symbol_3", "symbol_1", "symbol_1", "symbol_2", "symbol_4", "symbol_4", "symbol_7", "symbol_1", "symbol_2", "symbol_7", "symbol_3", "symbol_1", "symbol_3", "symbol_2", "symbol_5", "symbol_3", "symbol_2", "symbol_3", "symbol_1", "symbol_3", "symbol_5", "symbol_1", "symbol_1", "symbol_2", "symbol_1", "symbol_4", "symbol_1", "symbol_4", "symbol_5", "symbol_5", "symbol_5", "symbol_3", "symbol_4", "symbol_1", "symbol_2", "symbol_5", "symbol_7", "symbol_8", "symbol_5", "symbol_5", "symbol_1", "symbol_6", "symbol_1", "symbol_8", "symbol_3", "symbol_3", "symbol_2", "symbol_6", "symbol_4", "symbol_3", "symbol_1", "symbol_2", "symbol_6", "symbol_3", "symbol_1", "symbol_3", "symbol_4", "symbol_2", "symbol_3", "symbol_6", "symbol_3", "symbol_7", "symbol_3", "symbol_4", "symbol_2", "symbol_2", "symbol_1", "symbol_3", "symbol_1", "symbol_2", "symbol_1", "symbol_8", "symbol_2", "symbol_1", "symbol_9", "symbol_8", "symbol_5", "symbol_8", "symbol_3"
        },
        new List<string>
        {
            "symbol_4", "symbol_2", "symbol_10", "symbol_3", "symbol_5", "symbol_11", "symbol_2", "symbol_8", "symbol_2", "symbol_2", "symbol_8", "symbol_3", "symbol_8", "symbol_7", "symbol_1", "symbol_4", "symbol_2", "symbol_1", "symbol_7", "symbol_1", "symbol_1", "symbol_6", "symbol_4", "symbol_2", "symbol_4", "symbol_1", "symbol_3", "symbol_2", "symbol_2", "symbol_3", "symbol_1", "symbol_3", "symbol_5", "symbol_5", "symbol_3", "symbol_3", "symbol_4", "symbol_4", "symbol_7", "symbol_5", "symbol_7", "symbol_6", "symbol_1", "symbol_2", "symbol_1", "symbol_1", "symbol_4", "symbol_2", "symbol_2", "symbol_1", "symbol_8", "symbol_6", "symbol_8", "symbol_8", "symbol_2", "symbol_2", "symbol_6", "symbol_1", "symbol_6", "symbol_5", "symbol_1", "symbol_2", "symbol_7", "symbol_1", "symbol_4", "symbol_1", "symbol_3", "symbol_5", "symbol_8", "symbol_7", "symbol_3", "symbol_9", "symbol_2", "symbol_7", "symbol_2", "symbol_6", "symbol_8", "symbol_5", "symbol_6", "symbol_2", "symbol_1", "symbol_5", "symbol_8", "symbol_4", "symbol_6", "symbol_4", "symbol_3", "symbol_5", "symbol_3", "symbol_8", "symbol_6", "symbol_4", "symbol_2", "symbol_1", "symbol_7", "symbol_3", "symbol_6", "symbol_3", "symbol_5", "symbol_7", "symbol_2", "symbol_2", "symbol_2", "symbol_6", "symbol_3", "symbol_4", "symbol_3", "symbol_7", "symbol_1", "symbol_4", "symbol_7", "symbol_3", "symbol_1", "symbol_8", "symbol_6", "symbol_4", "symbol_8", "symbol_3", "symbol_4", "symbol_4", "symbol_1", "symbol_4", "symbol_2", "symbol_7", "symbol_4", "symbol_1", "symbol_2", "symbol_5", "symbol_8", "symbol_2", "symbol_4", "symbol_7", "symbol_2", "symbol_1", "symbol_5", "symbol_8", "symbol_2", "symbol_7", "symbol_5", "symbol_1", "symbol_8", "symbol_2", "symbol_4", "symbol_4", "symbol_5", "symbol_6", "symbol_1", "symbol_6", "symbol_6", "symbol_5", "symbol_4", "symbol_6", "symbol_5", "symbol_7", "symbol_2", "symbol_4", "symbol_5", "symbol_6", "symbol_7", "symbol_2", "symbol_7", "symbol_2", "symbol_7", "symbol_1", "symbol_2", "symbol_3", "symbol_1", "symbol_8", "symbol_1", "symbol_1", "symbol_1", "symbol_8", "symbol_7", "symbol_3", "symbol_1", "symbol_1", "symbol_1", "symbol_1", "symbol_7", "symbol_2", "symbol_1", "symbol_2", "symbol_3", "symbol_6", "symbol_1", "symbol_8", "symbol_5", "symbol_2", "symbol_3", "symbol_3", "symbol_6", "symbol_2", "symbol_5", "symbol_4", "symbol_1", "symbol_4", "symbol_3", "symbol_3", "symbol_1", "symbol_4", "symbol_3", "symbol_6", "symbol_4", "symbol_4", "symbol_2", "symbol_3", "symbol_2", "symbol_1", "symbol_4", "symbol_5", "symbol_2", "symbol_1", "symbol_2", "symbol_2", "symbol_3", "symbol_3", "symbol_3", "symbol_8", "symbol_4", "symbol_8", "symbol_1", "symbol_1", "symbol_3"
        },
        new List<string>
        {
            "symbol_8", "symbol_8", "symbol_10", "symbol_8", "symbol_1", "symbol_11", "symbol_2", "symbol_3", "symbol_4", "symbol_1", "symbol_9", "symbol_2", "symbol_7", "symbol_3", "symbol_6", "symbol_2", "symbol_2", "symbol_8", "symbol_2", "symbol_7", "symbol_7", "symbol_1", "symbol_4", "symbol_7", "symbol_2", "symbol_4", "symbol_3", "symbol_5", "symbol_3", "symbol_5", "symbol_4", "symbol_5", "symbol_5", "symbol_1", "symbol_4", "symbol_3", "symbol_3", "symbol_4", "symbol_1", "symbol_8", "symbol_7", "symbol_2", "symbol_7", "symbol_4", "symbol_5", "symbol_6", "symbol_2", "symbol_3", "symbol_7", "symbol_1", "symbol_6", "symbol_2", "symbol_6", "symbol_1", "symbol_8", "symbol_8", "symbol_5", "symbol_4", "symbol_4", "symbol_5", "symbol_3", "symbol_2", "symbol_6", "symbol_7", "symbol_7", "symbol_8", "symbol_8", "symbol_1", "symbol_5", "symbol_1", "symbol_3", "symbol_5", "symbol_7", "symbol_1", "symbol_6", "symbol_2", "symbol_1", "symbol_5", "symbol_3", "symbol_1", "symbol_3", "symbol_1", "symbol_2", "symbol_1", "symbol_8", "symbol_3", "symbol_4", "symbol_2", "symbol_1", "symbol_8", "symbol_1", "symbol_1", "symbol_3", "symbol_4", "symbol_1", "symbol_3", "symbol_6", "symbol_5", "symbol_3", "symbol_7", "symbol_2", "symbol_4", "symbol_6", "symbol_5", "symbol_2", "symbol_3", "symbol_2", "symbol_6", "symbol_8", "symbol_4", "symbol_6", "symbol_4", "symbol_1", "symbol_2", "symbol_7", "symbol_4", "symbol_8", "symbol_6", "symbol_4", "symbol_1", "symbol_1", "symbol_3", "symbol_1", "symbol_1", "symbol_6", "symbol_2", "symbol_1", "symbol_3", "symbol_4", "symbol_4", "symbol_7", "symbol_5", "symbol_8", "symbol_3", "symbol_2", "symbol_6", "symbol_1", "symbol_5", "symbol_1", "symbol_3", "symbol_2", "symbol_2", "symbol_6", "symbol_2", "symbol_1", "symbol_6", "symbol_2", "symbol_6", "symbol_3", "symbol_4", "symbol_3", "symbol_2", "symbol_1", "symbol_6", "symbol_2", "symbol_2", "symbol_4", "symbol_4", "symbol_5", "symbol_6", "symbol_3", "symbol_1", "symbol_5", "symbol_8", "symbol_5", "symbol_4", "symbol_2", "symbol_5", "symbol_1", "symbol_2", "symbol_6", "symbol_4", "symbol_4", "symbol_7", "symbol_7", "symbol_2", "symbol_1", "symbol_2", "symbol_2", "symbol_7", "symbol_4", "symbol_2", "symbol_8", "symbol_3", "symbol_2", "symbol_2", "symbol_2", "symbol_7", "symbol_3", "symbol_5", "symbol_1", "symbol_6", "symbol_4", "symbol_3", "symbol_4", "symbol_2", "symbol_2", "symbol_8", "symbol_4", "symbol_8", "symbol_3", "symbol_1", "symbol_1", "symbol_4", "symbol_3", "symbol_1", "symbol_1", "symbol_2", "symbol_2", "symbol_1", "symbol_8", "symbol_1", "symbol_7", "symbol_3", "symbol_7", "symbol_8", "symbol_3", "symbol_1", "symbol_2", "symbol_7", "symbol_5", "symbol_1", "symbol_4"
        },
        new List<string>
        {
            "symbol_4", "symbol_4", "symbol_10", "symbol_4", "symbol_7", "symbol_11", "symbol_2", "symbol_3", "symbol_5", "symbol_7", "symbol_3", "symbol_1", "symbol_3", "symbol_9", "symbol_7", "symbol_2", "symbol_1", "symbol_2", "symbol_2", "symbol_1", "symbol_3", "symbol_4", "symbol_6", "symbol_6", "symbol_7", "symbol_3", "symbol_1", "symbol_8", "symbol_4", "symbol_2", "symbol_3", "symbol_6", "symbol_4", "symbol_7", "symbol_4", "symbol_8", "symbol_2", "symbol_4", "symbol_1", "symbol_4", "symbol_6", "symbol_1", "symbol_7", "symbol_3", "symbol_4", "symbol_7", "symbol_7", "symbol_2", "symbol_4", "symbol_8", "symbol_2", "symbol_6", "symbol_7", "symbol_3", "symbol_4", "symbol_5", "symbol_7", "symbol_3", "symbol_3", "symbol_5", "symbol_3", "symbol_4", "symbol_1", "symbol_7", "symbol_2", "symbol_2", "symbol_1", "symbol_4", "symbol_2", "symbol_3", "symbol_8", "symbol_6", "symbol_1", "symbol_4", "symbol_2", "symbol_1", "symbol_8", "symbol_7", "symbol_8", "symbol_3", "symbol_7", "symbol_1", "symbol_2", "symbol_6", "symbol_3", "symbol_6", "symbol_2", "symbol_1", "symbol_6", "symbol_5", "symbol_5", "symbol_2", "symbol_5", "symbol_2", "symbol_8", "symbol_2", "symbol_2", "symbol_1", "symbol_8", "symbol_4", "symbol_5", "symbol_1", "symbol_3", "symbol_2", "symbol_2", "symbol_3", "symbol_3", "symbol_1", "symbol_5", "symbol_3", "symbol_3", "symbol_6", "symbol_1", "symbol_8", "symbol_2", "symbol_1", "symbol_1", "symbol_3", "symbol_2", "symbol_1", "symbol_2", "symbol_4", "symbol_3", "symbol_8", "symbol_2", "symbol_5", "symbol_2", "symbol_1", "symbol_1", "symbol_8", "symbol_5", "symbol_2", "symbol_2", "symbol_5", "symbol_7", "symbol_6", "symbol_5", "symbol_1", "symbol_3", "symbol_1", "symbol_3", "symbol_8", "symbol_2", "symbol_2", "symbol_3", "symbol_6", "symbol_2", "symbol_8", "symbol_3", "symbol_1", "symbol_6", "symbol_7", "symbol_3", "symbol_1", "symbol_1", "symbol_1", "symbol_1", "symbol_1", "symbol_3", "symbol_4", "symbol_6", "symbol_6", "symbol_3", "symbol_5", "symbol_2", "symbol_4", "symbol_4", "symbol_8", "symbol_1", "symbol_6", "symbol_3", "symbol_1", "symbol_1", "symbol_7", "symbol_8", "symbol_2", "symbol_5", "symbol_6", "symbol_4", "symbol_1", "symbol_6", "symbol_1", "symbol_2", "symbol_5", "symbol_6", "symbol_4", "symbol_1", "symbol_2", "symbol_2", "symbol_4", "symbol_7", "symbol_5", "symbol_4", "symbol_2", "symbol_1", "symbol_4", "symbol_7", "symbol_2", "symbol_6", "symbol_4", "symbol_1", "symbol_8", "symbol_5", "symbol_4", "symbol_3", "symbol_8", "symbol_2", "symbol_5", "symbol_1", "symbol_2", "symbol_8", "symbol_1", "symbol_2", "symbol_4", "symbol_5", "symbol_4", "symbol_5", "symbol_7", "symbol_8", "symbol_1", "symbol_4", "symbol_7", "symbol_8"
        },
        new List<string>
        {
            "symbol_3", "symbol_1", "symbol_10", "symbol_2", "symbol_5", "symbol_11", "symbol_3", "symbol_5", "symbol_3", "symbol_4", "symbol_2", "symbol_1", "symbol_4", "symbol_1", "symbol_7", "symbol_8", "symbol_6", "symbol_5", "symbol_2", "symbol_1", "symbol_4", "symbol_1", "symbol_1", "symbol_8", "symbol_8", "symbol_3", "symbol_3", "symbol_2", "symbol_4", "symbol_1", "symbol_4", "symbol_1", "symbol_8", "symbol_7", "symbol_2", "symbol_1", "symbol_3", "symbol_6", "symbol_8", "symbol_2", "symbol_1", "symbol_3", "symbol_4", "symbol_1", "symbol_4", "symbol_2", "symbol_6", "symbol_1", "symbol_2", "symbol_1", "symbol_2", "symbol_4", "symbol_4", "symbol_1", "symbol_2", "symbol_2", "symbol_8", "symbol_5", "symbol_7", "symbol_6", "symbol_5", "symbol_1", "symbol_7", "symbol_2", "symbol_2", "symbol_4", "symbol_5", "symbol_7", "symbol_1", "symbol_2", "symbol_6", "symbol_4", "symbol_6", "symbol_3", "symbol_5", "symbol_4", "symbol_8", "symbol_3", "symbol_1", "symbol_2", "symbol_4", "symbol_3", "symbol_1", "symbol_4", "symbol_2", "symbol_3", "symbol_2", "symbol_2", "symbol_7", "symbol_1", "symbol_6", "symbol_4", "symbol_4", "symbol_8", "symbol_5", "symbol_2", "symbol_7", "symbol_1", "symbol_8", "symbol_8", "symbol_2", "symbol_4", "symbol_2", "symbol_7", "symbol_2", "symbol_3", "symbol_7", "symbol_4", "symbol_4", "symbol_1", "symbol_3", "symbol_1", "symbol_4", "symbol_2", "symbol_8", "symbol_1", "symbol_1", "symbol_5", "symbol_5", "symbol_7", "symbol_2", "symbol_1", "symbol_6", "symbol_2", "symbol_2", "symbol_2", "symbol_3", "symbol_7", "symbol_6", "symbol_1", "symbol_4", "symbol_5", "symbol_2", "symbol_7", "symbol_5", "symbol_6", "symbol_4", "symbol_6", "symbol_5", "symbol_5", "symbol_4", "symbol_8", "symbol_1", "symbol_7", "symbol_4", "symbol_4", "symbol_3", "symbol_4", "symbol_2", "symbol_3", "symbol_9", "symbol_7", "symbol_3", "symbol_3", "symbol_6", "symbol_3", "symbol_4", "symbol_6", "symbol_3", "symbol_6", "symbol_1", "symbol_2", "symbol_1", "symbol_6", "symbol_7", "symbol_1", "symbol_5", "symbol_3", "symbol_6", "symbol_8", "symbol_1", "symbol_5", "symbol_1", "symbol_6", "symbol_2", "symbol_5", "symbol_8", "symbol_7", "symbol_2", "symbol_1", "symbol_7", "symbol_4", "symbol_3", "symbol_3", "symbol_3", "symbol_3", "symbol_4", "symbol_8", "symbol_2", "symbol_1", "symbol_8", "symbol_8", "symbol_2", "symbol_1", "symbol_6", "symbol_5", "symbol_1", "symbol_2", "symbol_3", "symbol_6", "symbol_5", "symbol_8", "symbol_1", "symbol_6", "symbol_1", "symbol_8", "symbol_2", "symbol_3", "symbol_3", "symbol_2", "symbol_5", "symbol_3", "symbol_4", "symbol_1", "symbol_3", "symbol_8", "symbol_7", "symbol_2", "symbol_2", "symbol_7", "symbol_7", "symbol_1", "symbol_2"
        }
    };

        private List<List<int>> reelNumbers = new List<List<int>>();



        void Start()
        {



            // for (int i = 0; i < 5; i ++) {
            //     reelCount.Add(reels[i].Count) ;
            //     Debug.Log("<<<<" + reels[i].Count);
            // }

            // SpinResult spinResult = FindPlayedSpin(new List<int> { 92, 139, 171, 179, 126 });

            // for (int i = 0; i < 5; i++) for (int j = 0; j < spinResult.playedSpin[i].Count; j++) Debug.LogWarning("<<" + spinResult.playedSpin[i][j] + ">>");

            // // Debug.LogWarning("--------------------");

            // for (int i = 0; i < spinResult.result.Count; i++)
            // {
            //     Debug.LogWarning("==" + spinResult.result[i]);
            // }

        }

        void Update()
        {
            if (isComputing == POOL_AMOUNT && isCompueted == false)
            {
                isCompueted = true;
                isComputing = 0;

                Global.Instance().LoadDataEnded();
                Global.Instance().AddPositionList(reelPositionResult);
                // Debug.LogError("Stop coroutine");
            }
        }


        public void LoadData(int lines = 20)
        {

            // Debug.LogError("Start coroutine");
            ConstractValues(lines);
        }

        private async void ConstractValues(int lines = 20)
        {


            List<int> rands = new List<int>();
            List<List<int>> posList = new List<List<int>>();

            for (int i = 0; i < POOL_AMOUNT; i++)
            {
                // Generate random numbers on the main thread
                int rand = UnityEngine.Random.Range(4, lines + 1);
                if (i == 1) rand = 3;
                if (i == 2) rand = 2;
                rands.Add(rand);
            }
            // Debug.Log("===== Constract Values get randoms===== ");
            Global.Instance().AddPoolResultList(rands);

            List<int> pos = new List<int>();

            isComputing = 0;
            isCompueted = false;
            reelPositionResult.Clear();

            int index = 0;

            foreach (var rand in rands)
            {

                // Debug.Log("--" + rand);
                await Task.Run(() => GetReelPositionsThread(index++, lines, rand));
                // yield return StartCoroutine(GetReelPositionsCoroutine(index++, lines, rand));

                // Thread thread = new Thread(new ParameterizedThreadStart(GetReelPositionsThread));
                // thread.Start(new GetReelPositionParams(0, 20, rand));

                //pos = GetReelPositionsCoroutine(20, rand);
                //posList.Add(pos);
            }
        }


        private int CheckBonusGame(List<List<int>> playedSpin)
        {
            int count = 0;
            foreach (var reel in playedSpin)
            {
                foreach (var item in reel)
                {
                    if (symbols[item] == "symbol_11") count++;
                }
            }
            return count >= 3 ? count : 0;
        }

        private int CheckFreeSpin(List<List<int>> playedSpin)
        {
            int count = 0;
            foreach (var reel in playedSpin)
            {
                foreach (var item in reel)
                {
                    if (symbols[item] == "symbol_10") count++;
                }
            }
            return count >= 3 ? count : 0;
        }

        private int IsSameValues(List<int> values)
        {
            values.RemoveAll(item => symbols[item] == "symbol_9");
            if (values.Count == 0) return 0;
            values.Sort();
            return values[0] == values[values.Count - 1] ? values[0] : -1;
        }

        private double GetValues(int number, int count)
        {
            foreach (var item in paytable)
            {
                if (item.on.of == number)
                {
                    return item.pay[count - 3];
                }
            }
            return 0;
        }

        private List<int> CalculatePlayedSpinValue(List<List<int>> playedSpin)
        {
            List<int> result = new List<int> { 0 };
            double winEntries = 0;

            for (int index = 0; index < paylines.Length; index++)
            {
                int currentNumber;
                if ((currentNumber = IsSameValues(new List<int> {
                playedSpin[0][paylines[index][0]], playedSpin[1][paylines[index][1]],
                playedSpin[2][paylines[index][2]], playedSpin[3][paylines[index][3]],
                playedSpin[4][paylines[index][4]]
            })) != -1)
                {
                    winEntries += GetValues(currentNumber, 5);
                }
                else if ((currentNumber = IsSameValues(new List<int> {
                playedSpin[0][paylines[index][0]], playedSpin[1][paylines[index][1]],
                playedSpin[2][paylines[index][2]], playedSpin[3][paylines[index][3]]
            })) != -1)
                {
                    winEntries += GetValues(currentNumber, 4);
                }
                else if ((currentNumber = IsSameValues(new List<int> {
                playedSpin[0][paylines[index][0]], playedSpin[1][paylines[index][1]],
                playedSpin[2][paylines[index][2]]
            })) != -1)
                {
                    winEntries += GetValues(currentNumber, 3);
                }

                result.Add((int)Math.Floor(winEntries * 2 + 0.01f));
            }

            return result;
        }

        private SpinResult FindPlayedSpin(List<int> reelPos)
        {
            List<List<int>> playedSpin = new List<List<int>>();

            for (int index = 0; index < reelPos.Count; index++)
            {
                List<int> temp = new List<int>();
                temp.Add(reelNumbers[index][(reelPos[index] + 2) % reelNumbers[index].Count]);
                temp.Add(reelNumbers[index][(reelPos[index] + 1) % reelNumbers[index].Count]);
                temp.Add(reelNumbers[index][reelPos[index]]);

                playedSpin.Add(temp);
            }

            List<int> result = CalculatePlayedSpinValue(playedSpin);
            bool isFreeSpin = CheckFreeSpin(playedSpin) > 0;
            bool isBonusGame = CheckBonusGame(playedSpin) > 0;

            return new SpinResult { result = result, playedSpin = playedSpin, isFreeSpin = isFreeSpin, isBonusGame = isBonusGame };
        }

        private int GetRandomNumber(int index)
        {

            if (reelCount.Count == 0)
            {
                for (int i = 0; i < 5; i++) reelCount.Add(reels[i].Count);
            }

            int randomNumber = random.Next(0, reelCount[index]);
            return randomNumber;
        }

        private void ChangeReelTextToNumber()
        {

            if (reels == null || reels.Count == 0)
            {
                Debug.LogError("Reels list is null or empty.");
                return;
            }

            if (symbols == null || symbols.Length == 0)
            {
                Debug.LogError("Symbols array is null or empty.");
                return;
            }

            try
            {
                foreach (var reel in reels)
                {
                    List<int> temp = new List<int>();

                    foreach (var item in reel)
                    {
                        int itemIndex = Array.FindIndex(symbols, s => s.Equals(item));

                        if (itemIndex == -1)
                        {
                            Debug.LogError($"Item '{item}' not found in symbols array.");
                            // Handle the error appropriately, e.g., skip the item or use a default index.
                            continue;
                        }

                        temp.Add(itemIndex);
                    }

                    reelNumbers.Add(temp);
                }
            }
            catch (Exception e)
            {
                Debug.LogError("Exception occurred in ChangeReelTextToNumber: " + e.ToString());
                throw;  // Rethrow the exception to handle it further up if needed
            }
        }

        public void GetReelPositionsThread(int threadIndex, int line, int targetNumber)
        {
            List<int> reelPos = new List<int>();

            while (true)
            {
                reelPos.Clear();

                // Generate reel positions
                for (int i = 0; i < 5; i++)
                {
                    reelPos.Add(GetRandomNumber(i));
                    // Debug.LogError(reelPos[i] + "   ===    " + line + "   >><<   " + targetNumber);
                }

                // Check if the condition is met
                SpinResult result = FindPlayedSpin(reelPos);

                if (targetNumber == 3)
                {
                    if (result.isBonusGame)
                    {
                        reelPositionResult.Add(reelPos);
                        isComputing++;
                        //  Debug.LogError("{"+threadIndex+"}--->" + targetNumber + " :: " + reelPos[0] + ", " + reelPos[1] + ", " + reelPos[2] + ", " + reelPos[3] + ", " + reelPos[4]);

                        return;
                    }

                }
                else if (targetNumber == 2)
                {
                    if (result.isFreeSpin)
                    {
                        reelPositionResult.Add(reelPos);
                        isComputing++;
                        //  Debug.LogError("{"+threadIndex+"}--->" + targetNumber + " :: " + reelPos[0] + ", " + reelPos[1] + ", " + reelPos[2] + ", " + reelPos[3] + ", " + reelPos[4]);

                        return;
                    }

                }
                else if (result.result[line] == targetNumber * 2)
                {
                    reelPositionResult.Add(reelPos);
                    isComputing++;
                    // Debug.LogError("("+threadIndex+")--->" + targetNumber + " :: " + reelPos[0] + ", " + reelPos[1] + ", " + reelPos[2] + ", " + reelPos[3] + ", " + reelPos[4]);
                    return;
                }
            }
        }

        public class GetReelPositionParams
        {
            public int index { get; private set; }
            public int line { get; private set; }
            public int targetNumber { get; private set; }

            public GetReelPositionParams(int _index, int _line, int _targetNumber)
            {
                index = _index;
                line = _line;
                targetNumber = _targetNumber;
            }
        }


    }
}