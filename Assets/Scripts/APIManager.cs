using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

[Serializable]
public class GameResponseData
{
    public long GamePoolID;
    public int KioskID;
    public int GameID;
    public int Entries;
    public int Line;
    public string GameJsonResult;
    public int WinEntris;
    public bool IsFreeSpin;
}

public class GameResultPool
{
    public List<int> rns;
    public List<object> events;
    public List<object> actions;
}

namespace Mkey
{
    public class APIManager : MonoBehaviour
    {

        [DllImport("__Internal")]
        private static extern void Hello();
        [DllImport("__Internal")]
        private static extern void GetFutureResultList(int line, int page);
        [DllImport("__Internal")]
        private static extern void GetEntireResult(int line);


        private static APIManager _instance = null;

        public static APIManager Instance()
        {
            if (_instance == null)
            {
                _instance = new APIManager();
            }
            return _instance;
        }

        private SlotController slotController;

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

        // Start is called before the first frame update
        void Start()
        {

            // if (!slotController)
            // {
            //     slotController = GameObject.Find("SlotController").GetComponent<SlotController>();
            // }

            // if (!slotController) return;

            //Hello();
        }

        // Update is called once per frame
        void Update()
        {

        }

        IEnumerator GetGameResultPoolFromServer(int mode)
        {
            string url = "http://localhost:59560/Admin/GetGameResultFromPool?kioskID=18&gameID=16&lineNumber=1&betPerLine=1&mode=" + mode + "&gamepoolid=0";
            using (UnityWebRequest request = UnityWebRequest.Get(url))
            {
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError("Error: " + request.error);
                }
                else
                {
                    // Parse the JSON response
                    string jsonResponse = request.downloadHandler.text;

                    GameResponseData gameResponseData = JsonUtility.FromJson<GameResponseData>(jsonResponse);
                    GameResultPool gameResultPool = JsonUtility.FromJson<GameResultPool>(gameResponseData.GameJsonResult);

                    //Global.Instance().ReelPositionPoolList.Add(gameResultPool.rns);
                    //global.Instance().AddPoolResultList(list);

                }
            }
        }

        public void UpdateDataByLines(int line = 20) {

            if(line < 1 || line > 20) return;
            GetEntireResult(line);
            SendResultValues(line, 1);
        }

        public void GetNextPageResults() {
            int page = ++ Global.Instance().Page;
            int line = Global.Instance().LinesCount;
            
            Debug.LogError("===>" + line + "===" + page);
            GetFutureResultList(line, page);
        }

        public void SendResultValues(int line = 20, int page = 1) {
            GetFutureResultList(line, page);
        }

        public void SetResultPositionList(string str){

            string[] stringPosArray = str.Split('|');

            List<List<int>> posList = new List<List<int>>();
            List<int> resultList = new List<int>();

            foreach (string posArray in stringPosArray)
            {
                string[] stringArray = posArray.Split(' ');
                Debug.Log(posArray);
                List<int> intList = new List<int>(Array.ConvertAll(stringArray, int.Parse));
                resultList.Add(intList[intList.Count - 1]);
                intList.RemoveAt(intList.Count - 1);
                posList.Add(intList);
            }

            Debug.LogError("AddPositionList start");
            Global.Instance().AddPositionList(posList);
        }

        public void SetEntireResultList(string str) {
            string[] stringResultArray = str.Split(' ');
            List<int> intList = new List<int>(Array.ConvertAll(stringResultArray, int.Parse));
            
            for (int i = 0; i < 800; i ++) {
                intList.Add(intList[i]);
            }

            Global.Instance().AddPoolResultList(intList);
        }

    }
}