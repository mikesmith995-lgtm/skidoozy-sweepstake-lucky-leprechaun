using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Mkey
{
    public class GameInfoController : PopUpsController
    {
        private int currentPage = 0;
        [SerializeField]
        private Transform pageContainer;
        // Start is called before the first frame update

        [SerializeField]
        private Transform tAllFutureResultsContainer;
        [SerializeField]
        private Transform tMyPrizeResultsContainer;

        [SerializeField]
        private GameObject totalResultPrevArrow;

        [SerializeField]
        private GameObject totalResultNextArrow;

        [SerializeField]
        private GameObject[] prizeButtonGroup;

        [SerializeField]
        private Text lines;

        [SerializeField]
        private Text entryPerLine;

        private SlotController slotController;
        private SlotControls controls;

        private int currentResultPage = 1;
        private int totalResultPage = 1;
        private int ResultViewPerPage = 7 * 8;
        void Start()
        {
            pageContainer.GetChild(0).gameObject.SetActive(true);


            int totalResultPage = Global.Instance().GetAllFutureResultsCount();
            totalResultPage = (totalResultPage - 1) / ResultViewPerPage + 1;

            if (currentResultPage == 1)
            {
                totalResultPrevArrow.SetActive(false);
            }
            if (currentResultPage == totalResultPage)
            {
                totalResultNextArrow.SetActive(false);
            }

            slotController = GameObject.Find("SlotController").GetComponent<SlotController>();
            controls = slotController.controls;

            if (lines != null) lines.text = "Line: " + controls.SelectedLinesCount.ToString();
            if (entryPerLine != null) entryPerLine.text = "PlayValue : " + (controls.LineBet / 100.0).ToString("F2");


            Debug.LogError("result page view = " + totalResultPage + " : " + currentResultPage);
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void viewNextPage(string dir)
        {

            if (dir == "next") currentPage = (currentPage + 1) % pageContainer.childCount;
            else currentPage = (currentPage - 1 + pageContainer.childCount) % pageContainer.childCount;


            for (int i = 0; i < pageContainer.childCount; i++)
            {
                pageContainer.GetChild(i).gameObject.SetActive(currentPage == i ? true : false);
            }

            if (Global.Instance().isPlayed)
            {
                prizeButtonGroup[0].SetActive(false);
                prizeButtonGroup[1].SetActive(true);
            }
            else
            {
                prizeButtonGroup[0].SetActive(true);
                prizeButtonGroup[1].SetActive(false);
            }

        }

        public void closeWindow()
        {
            Destroy(gameObject);
        }

        public void ShowAllResults()
        {
            PoolResultController poolResultController = GameObject.Find("GameManagers").GetComponent<PoolResultController>();
            poolResultController.SetFutureResultContainer(tAllFutureResultsContainer);
            poolResultController.ShowNextAllResults();
        }

        public void ShowNextFutureResults(string dir)
        {
            PoolResultController poolResultController = GameObject.Find("GameManagers").GetComponent<PoolResultController>();
            poolResultController.OnClickNextButton(dir);

            int totalResultPage = Global.Instance().GetAllFutureResultsCount();
            totalResultPage = (totalResultPage - 1) / ResultViewPerPage + 1;

            if (dir == "next")
            {
                currentResultPage++;
            }
            else
            {
                currentResultPage--;
            }



            currentResultPage = Math.Min(currentResultPage, totalResultPage);
            currentResultPage = Math.Max(1, currentResultPage);

            totalResultPrevArrow.SetActive(true);
            totalResultNextArrow.SetActive(true);

            if (currentResultPage == 1)
            {
                totalResultPrevArrow.SetActive(false);
            }
            else if (currentResultPage == totalResultPage)
            {
                totalResultNextArrow.SetActive(false);
            }

        }


        public void ShowMyPrizeResults()
        {
            PoolResultController poolResultController = GameObject.Find("GameManagers").GetComponent<PoolResultController>();
            poolResultController.SetMyPrizeListContainer(tMyPrizeResultsContainer);
        }
    }
}
