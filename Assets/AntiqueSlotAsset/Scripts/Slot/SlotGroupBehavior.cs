using UnityEngine;
using System;
using System.Collections.Generic;

namespace Mkey
{
    public class SlotGroupBehavior : MonoBehaviour
    {
        public List<int> symbOrder;
        public List<Triple> triples;
        [SerializeField]
        [Tooltip("Symbol windows, from top to bottom")]
        private RayCaster[] rayCasters;

        [Space(16, order = 0)]
        [SerializeField]
        [Tooltip("sec, additional rotation time")]
        private float addRotateTime = 0f;
        [SerializeField]
        [Tooltip("sec, delay time for spin")]
        private float spinStartDelay = 0f;
        [Tooltip("min 0% - max 20%, change spinStartDelay")]
        [SerializeField]
        private int spinStartRandomize = 0;
        [SerializeField]
        private int spinSpeedMultiplier = 1;

        [Space(16, order = 0)]
        [SerializeField]
        [Tooltip("If true - reel set to random position at start")]
        private bool randomStartPosition = false;
        [Space(16, order = 0)]
        [SerializeField]
        [Tooltip("Tile size by Y")]
        private float tileSizeY = 3.13f;
        [SerializeField]
        [Tooltip("Additional space between tiles")]
        private float gapY = 0.35f; // additional space 
        [SerializeField]
        [Tooltip("Link to base (bottom raycaster)")]
        private bool baseLink = false;

        #region simulate
        [SerializeField]
        private bool simulate = false;
        [SerializeField]
        public int simPos = 0;
        #endregion simulate

        [Tooltip("ReelSymbols source")]
        public SlotGroupBehavior CopyFrom;

        #region temp vars
        private float anglePerTileRad = 0;
        private float anglePerTileDeg = 0;
        private TweenSeq tS;
        private Transform TilesGroup;
        private SlotSymbol[] slotSymbols;
        private SlotIcon[] sprites;

        private int lastChanged = -1;
        private bool debugreel = false;
        private int tileCount;
        private int windowSize;
        private int topSector = 0;
        private int tempSectors = 0;
        private SlotController controller;
        #endregion temp vars

        #region properties 
        public int NextOrderPosition { get; private set; }
        public int CurrOrderPosition { get; private set; }
        public RayCaster[] RayCasters { get { return rayCasters; } }
        #endregion properties 

        private SoundMaster MSound { get { return SoundMaster.Instance; } }

        #region dev
        public string orderJsonString;
        #endregion dev

        private GameObject suspanceObj;

        #region regular
        private void Start()
        {
            controller = GetComponentInParent<SlotController>();
            if (controller)
            {
                controller.StartSpinEvent += StartSpinEventHandler;
                controller.EndSpinEvent += EndSpinEventHandler;
            }

            if (gameObject.name == "SlotGroup (0)")
                symbOrder = new List<int>() { 0, 0, 9, 6, 6, 10, 6, 4, 5, 7, 0, 6, 0, 3, 3, 1, 2, 1, 5, 1, 1, 2, 5, 1, 1, 1, 1, 3, 3, 1, 2, 0, 6, 3, 3, 0, 5, 2, 5, 7, 1, 7, 2, 0, 0, 4, 7, 7, 2, 1, 0, 1, 5, 0, 3, 6, 3, 7, 1, 3, 6, 7, 2, 0, 1, 2, 4, 3, 4, 3, 1, 5, 0, 6, 3, 3, 3, 2, 6, 3, 2, 1, 1, 6, 5, 3, 3, 1, 6, 3, 1, 5, 1, 1, 5, 7, 0, 4, 1, 2, 6, 1, 3, 0, 1, 7, 3, 2, 4, 4, 7, 6, 6, 7, 5, 0, 4, 7, 0, 5, 6, 0, 5, 4, 4, 5, 0, 3, 0, 0, 3, 1, 1, 5, 0, 0, 7, 4, 7, 1, 6, 7, 5, 2, 2, 0, 0, 1, 3, 3, 6, 0, 1, 6, 2, 0, 2, 1, 4, 2, 1, 2, 0, 2, 4, 0, 0, 1, 0, 3, 0, 3, 4, 4, 4, 2, 3, 0, 1, 4, 6, 7, 4, 4, 0, 5, 0, 7, 2, 2, 1, 5, 3, 2, 0, 1, 5, 2, 0, 2, 3, 1, 2, 5, 2, 6, 2, 3, 1, 1, 0, 2, 0, 1, 0, 7, 1, 0, 8, 7, 4, 7, 2 };
            if (gameObject.name == "SlotGroup (1)")
                symbOrder = new List<int>() { 3, 1, 9, 2, 4, 10, 1, 7, 1, 1, 7, 2, 7, 6, 0, 3, 1, 0, 6, 0, 0, 5, 3, 1, 3, 0, 2, 1, 1, 2, 0, 2, 4, 4, 2, 2, 3, 3, 6, 4, 6, 5, 0, 1, 0, 0, 3, 1, 1, 0, 7, 5, 7, 7, 1, 1, 5, 0, 5, 4, 0, 1, 6, 0, 3, 0, 2, 4, 7, 6, 2, 8, 1, 6, 1, 5, 7, 4, 5, 1, 0, 4, 7, 3, 5, 3, 2, 4, 2, 7, 5, 3, 1, 0, 6, 2, 5, 2, 4, 6, 1, 1, 1, 5, 2, 3, 2, 6, 0, 3, 6, 2, 0, 7, 5, 3, 7, 2, 3, 3, 0, 3, 1, 6, 3, 0, 1, 4, 7, 1, 3, 6, 1, 0, 4, 7, 1, 6, 4, 0, 7, 1, 3, 3, 4, 5, 0, 5, 5, 4, 3, 5, 4, 6, 1, 3, 4, 5, 6, 1, 6, 1, 6, 0, 1, 2, 0, 7, 0, 0, 0, 7, 6, 2, 0, 0, 0, 0, 6, 1, 0, 1, 2, 5, 0, 7, 4, 1, 2, 2, 5, 1, 4, 3, 0, 3, 2, 2, 0, 3, 2, 5, 3, 3, 1, 2, 1, 0, 3, 4, 1, 0, 1, 1, 2, 2, 2, 7, 3, 7, 0, 0, 2 };
            if (gameObject.name == "SlotGroup (2)")
                symbOrder = new List<int>() { 7, 7, 9, 7, 0, 10, 1, 2, 3, 0, 8, 1, 6, 2, 5, 1, 1, 7, 1, 6, 6, 0, 3, 6, 1, 3, 2, 4, 2, 4, 3, 4, 4, 0, 3, 2, 2, 3, 0, 7, 6, 1, 6, 3, 4, 5, 1, 2, 6, 0, 5, 1, 5, 0, 7, 7, 4, 3, 3, 4, 2, 1, 5, 6, 6, 7, 7, 0, 4, 0, 2, 4, 6, 0, 5, 1, 0, 4, 2, 0, 2, 0, 1, 0, 7, 2, 3, 1, 0, 7, 0, 0, 2, 3, 0, 2, 5, 4, 2, 6, 1, 3, 5, 4, 1, 2, 1, 5, 7, 3, 5, 3, 0, 1, 6, 3, 7, 5, 3, 0, 0, 2, 0, 0, 5, 1, 0, 2, 3, 3, 6, 4, 7, 2, 1, 5, 0, 4, 0, 2, 1, 1, 5, 1, 0, 5, 1, 5, 2, 3, 2, 1, 0, 5, 1, 1, 3, 3, 4, 5, 2, 0, 4, 7, 4, 3, 1, 4, 0, 1, 5, 3, 3, 6, 6, 1, 0, 1, 1, 6, 3, 1, 7, 2, 1, 1, 1, 6, 2, 4, 0, 5, 3, 2, 3, 1, 1, 7, 3, 7, 2, 0, 0, 3, 2, 0, 0, 1, 1, 0, 7, 0, 6, 2, 6, 7, 2, 0, 1, 6, 4, 0, 3 };
            if (gameObject.name == "SlotGroup (3)")
                symbOrder = new List<int>() { 3, 3, 9, 3, 6, 10, 1, 2, 4, 6, 2, 0, 2, 8, 6, 1, 0, 1, 1, 0, 2, 3, 5, 5, 6, 2, 0, 7, 3, 1, 2, 5, 3, 6, 3, 7, 1, 3, 0, 3, 5, 0, 6, 2, 3, 6, 6, 1, 3, 7, 1, 5, 6, 2, 3, 4, 6, 2, 2, 4, 2, 3, 0, 6, 1, 1, 0, 3, 1, 2, 7, 5, 0, 3, 1, 0, 7, 6, 7, 2, 6, 0, 1, 5, 2, 5, 1, 0, 5, 4, 4, 1, 4, 1, 7, 1, 1, 0, 7, 3, 4, 0, 2, 1, 1, 2, 2, 0, 4, 2, 2, 5, 0, 7, 1, 0, 0, 2, 1, 0, 1, 3, 2, 7, 1, 4, 1, 0, 0, 7, 4, 1, 1, 4, 6, 5, 4, 0, 2, 0, 2, 7, 1, 1, 2, 5, 1, 7, 2, 0, 5, 6, 2, 0, 0, 0, 0, 0, 2, 3, 5, 5, 2, 4, 1, 3, 3, 7, 0, 5, 2, 0, 0, 6, 7, 1, 4, 5, 3, 0, 5, 0, 1, 4, 5, 3, 0, 1, 1, 3, 6, 4, 3, 1, 0, 3, 6, 1, 5, 3, 0, 7, 4, 3, 2, 7, 1, 4, 0, 1, 7, 0, 1, 3, 4, 3, 4, 6, 7, 0, 3, 6, 7 };
            if (gameObject.name == "SlotGroup (4)")
                symbOrder = new List<int>() { 2, 0, 9, 1, 4, 10, 2, 4, 2, 3, 1, 0, 3, 0, 6, 7, 5, 4, 1, 0, 3, 0, 0, 7, 7, 2, 2, 1, 3, 0, 3, 0, 7, 6, 1, 0, 2, 5, 7, 1, 0, 2, 3, 0, 3, 1, 5, 0, 1, 0, 1, 3, 3, 0, 1, 1, 7, 4, 6, 5, 4, 0, 6, 1, 1, 3, 4, 6, 0, 1, 5, 3, 5, 2, 4, 3, 7, 2, 0, 1, 3, 2, 0, 3, 1, 2, 1, 1, 6, 0, 5, 3, 3, 7, 4, 1, 6, 0, 7, 7, 1, 3, 1, 6, 1, 2, 6, 3, 3, 0, 2, 0, 3, 1, 7, 0, 0, 4, 4, 6, 1, 0, 5, 1, 1, 1, 2, 6, 5, 0, 3, 4, 1, 6, 4, 5, 3, 5, 4, 4, 3, 7, 0, 6, 3, 3, 2, 3, 1, 2, 8, 6, 2, 2, 5, 2, 3, 5, 2, 5, 0, 1, 0, 5, 6, 0, 4, 2, 5, 7, 0, 4, 0, 5, 1, 4, 7, 6, 1, 0, 6, 3, 2, 2, 2, 2, 3, 7, 1, 0, 7, 7, 1, 0, 5, 4, 0, 1, 2, 5, 4, 7, 0, 5, 0, 7, 1, 2, 2, 1, 4, 2, 3, 0, 2, 7, 6, 1, 1, 6, 6, 0, 1 };

            suspanceObj = transform.GetChild(2).gameObject;
            suspanceObj.SetActive(false);
            Debug.LogError("suspance obj = " + suspanceObj);
        }

        public void SetSuspance(bool flag)
        {
            suspanceObj.SetActive(flag);
            suspanceObj.GetComponent<SuspanceAnimController>().PlaySuspanceAnim();
            if (flag) MSound.PlaySuspanceSound();
        }

        private void OnValidate()
        {
            spinStartRandomize = (int)Mathf.Clamp(spinStartRandomize, 0, 20);
            spinStartDelay = Mathf.Max(0, spinStartDelay);
            spinSpeedMultiplier = Mathf.Max(0, spinSpeedMultiplier);
            addRotateTime = Mathf.Max(0, addRotateTime);
        }

        private void OnDestroy()
        {
            if (controller)
            {
                controller.StartSpinEvent -= StartSpinEventHandler;
                controller.EndSpinEvent -= EndSpinEventHandler;
            }
            CancelRotation();
        }

        private void OnDisable()
        {
            CancelRotation();
        }
        #endregion regular

        public float[] SymbProbabilities
        {
            get; private set;
        }

        /// <summary>
        /// Instantiate slot tiles 
        /// </summary>
        internal void CreateSlotCylinder(SlotIcon[] sprites, int tileCount, GameObject tilePrefab)
        {
            CurrOrderPosition = 0;
            this.sprites = sprites;
            this.tileCount = tileCount;
            slotSymbols = new SlotSymbol[tileCount];

            // create Reel transform
            TilesGroup = (new GameObject()).transform;
            TilesGroup.localScale = transform.lossyScale;
            TilesGroup.parent = transform;
            TilesGroup.localPosition = Vector3.zero;
            TilesGroup.name = "Reel(" + name + ")";

            // calculate reel geometry
            float distTileY = tileSizeY + gapY; //old float distTileY = 3.48f;

            anglePerTileDeg = 360.0f / (float)tileCount;
            anglePerTileRad = anglePerTileDeg * Mathf.Deg2Rad;
            float radius = (distTileY / 2f) / Mathf.Tan(anglePerTileRad / 2.0f); //old float radius = ((tileCount + 1) * distTileY) / (2.0f * Mathf.PI);

            windowSize = rayCasters.Length;

            bool isEvenRayCastersCount = (windowSize % 2 == 0);
            int dCount = (isEvenRayCastersCount) ? windowSize / 2 - 1 : windowSize / 2;
            float addAnglePerTileDeg = (isEvenRayCastersCount) ? -anglePerTileDeg * dCount - anglePerTileDeg / 2f : -anglePerTileDeg;
            float addAnglePerTileRad = (isEvenRayCastersCount) ? -anglePerTileRad * dCount - anglePerTileRad / 2f : -anglePerTileRad;
            topSector = windowSize - 1;

            TilesGroup.localPosition = new Vector3(TilesGroup.localPosition.x, TilesGroup.localPosition.y, radius); // offset reel position by z-coordinat

            // orient to base rc
            RayCaster baseRC = rayCasters[rayCasters.Length - 1]; // bottom raycaster
            float brcY = baseRC.transform.localPosition.y;
            float dArad = 0f;
            if (brcY > -radius && brcY < radius && baseLink)
            {
                float dY = brcY - TilesGroup.localPosition.y;
                dArad = Mathf.Asin(dY / radius);
                //    Debug.Log("dY: "+ dY + " ;dArad: " + dArad  + " ;deg: " + dArad* Mathf.Rad2Deg);
                addAnglePerTileRad = dArad;
                addAnglePerTileDeg = dArad * Mathf.Rad2Deg;
            }
            else if (baseLink)
            {
                Debug.Log("Base Rc position out of reel radius");
            }

            //create reel tiles
            for (int i = 0; i < tileCount; i++)
            {
                float n = (float)i;
                float tileAngleRad = n * anglePerTileRad + addAnglePerTileRad; // '- anglePerTileRad' -  symborder corresponds to visible symbols on reel before first spin 
                float tileAngleDeg = n * anglePerTileDeg + addAnglePerTileDeg;

                //  slotSymbols[i] = Instantiate(tilePrefab,  transform.position, Quaternion.identity).GetComponent<SlotSymbol>();
                slotSymbols[i] = Instantiate(tilePrefab, TilesGroup).GetComponent<SlotSymbol>();
                // slotSymbols[i].transform.parent = TilesGroup;
                slotSymbols[i].transform.localPosition = new Vector3(0, radius * Mathf.Sin(tileAngleRad), -radius * Mathf.Cos(tileAngleRad));
                slotSymbols[i].transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
                slotSymbols[i].transform.localEulerAngles = new Vector3(tileAngleDeg, 0, 0);
                slotSymbols[i].name = "SlotSymbol: " + String.Format("{0:00}", i);
            }

            //set symbols
            for (int i = 0; i < tileCount; i++)
            {
                int symNumber = symbOrder[GetNextSymb()];
                slotSymbols[i].SetIcon(sprites[symNumber], symNumber);
                // debugreel.LogError(gameObject.name + " :: " + IconID);

            }
            lastChanged = tileCount - 1;

            SymbProbabilities = GetReelSymbHitPropabilities(sprites);
            CurrOrderPosition = 0; // offset  '- anglePerTileRad' - 

            // set random start position
            if (randomStartPosition)
            {
                NextOrderPosition = UnityEngine.Random.Range(0, symbOrder.Count);
                float angleX = GetAngleToNextSymb(NextOrderPosition);
                topSector += Mathf.Abs(Mathf.RoundToInt(angleX / anglePerTileDeg));
                topSector = (int)Mathf.Repeat(topSector, tileCount);
                TilesGroup.Rotate(-angleX, 0, 0);
                CurrOrderPosition = NextOrderPosition;
                WrapSymbolTape((-angleX));

                List<int> currentReelPositions = Global.Instance().GetCurrentReelPositions();
                for (int i = 0; i < 5; i++)
                    if (gameObject.name == "SlotGroup (" + i + ")" && currentReelPositions[i] == -1) currentReelPositions[i] = NextOrderPosition;
            }
            if (debugreel) SignTopSymbol(topSector);
        }

        /// <summary>
        /// Async rotate cylinder
        /// </summary>
        internal void NextRotateCylinderEase(EaseAnim mainRotType, EaseAnim inRotType, EaseAnim outRotType,
                                        float mainRotTime, float mainRotateTimeRandomize,
                                        float inRotTime, float outRotTime,
                                        float inRotAngle, float outRotAngle,
                                        int nextOrderPosition, Action rotCallBack)

        {
            NextOrderPosition = (!simulate) ? nextOrderPosition : simPos;

            // start spin delay
            spinStartDelay = Mathf.Max(0, spinStartDelay);
            float spinStartRandomizeF = Mathf.Clamp(spinStartRandomize / 100f, 0f, 0.2f);
            float startDelay = UnityEngine.Random.Range(spinStartDelay * (1.0f - spinStartRandomizeF), spinStartDelay * (1.0f + spinStartRandomizeF));

            startDelay = Global.Instance().IsPreview > 0 ? 0 : startDelay;

            // check range before start
            inRotTime = Mathf.Clamp(inRotTime, 0, 1f);
            inRotAngle = Mathf.Clamp(inRotAngle, 0, 10);

            outRotTime = Mathf.Clamp(outRotTime, 0, 1f);
            outRotAngle = Mathf.Clamp(outRotAngle, 0, 10);

            // create reel rotation sequence - 4 parts  in - (continuous) - main - out
            float oldVal = 0f;
            tS = new TweenSeq();
            float angleX = 0;
            tempSectors = 0;

            tS.Add((callBack) => // in rotation part
            {
                SimpleTween.Value(gameObject, 0f, inRotAngle, inRotTime)
                                  .SetOnUpdate((float val) =>
                                  {
                                      TilesGroup.Rotate(val - oldVal, 0, 0);
                                      oldVal = val;
                                  })
                                  .AddCompleteCallBack(() =>
                                  {
                                      callBack();
                                  }).SetEase(inRotType).SetDelay(startDelay);
            });

            if (NextOrderPosition == -1)
                tS.Add((callBack) => // continuous rotation
                {
                    RecurRotation(mainRotTime / 1.0f, callBack);
                });

            tS.Add((callBack) =>  // main rotation part
            {
                oldVal = 0f;
                addRotateTime = Mathf.Max(0, addRotateTime);
                mainRotateTimeRandomize = Mathf.Clamp(mainRotateTimeRandomize, 0f, 0.2f);
                // mainRotTime = addRotateTime + UnityEngine.Random.Range(mainRotTime * (1.0f - mainRotateTimeRandomize), mainRotTime * (1.0f + mainRotateTimeRandomize));
                mainRotTime += addRotateTime;
                // Set Rotate Time To Zero For Preview
                mainRotTime = Global.Instance().IsPreview > 0 ? 0 : mainRotTime;


                spinSpeedMultiplier = Mathf.Max(0, spinSpeedMultiplier);
                angleX = GetAngleToNextSymb(NextOrderPosition) + anglePerTileDeg * symbOrder.Count * spinSpeedMultiplier;
                if (debugreel) Debug.Log(name + ", angleX : " + angleX);
                SimpleTween.Value(gameObject, 0, -(angleX + outRotAngle + inRotAngle), mainRotTime)
                                  .SetOnUpdate((float val) =>
                                  {
                                      // check rotation angle 
                                      TilesGroup.Rotate(val - oldVal, 0, 0);
                                      oldVal = val;
                                      if (val < -inRotAngle && val >= -(angleX + inRotAngle)) WrapSymbolTape(val + inRotAngle);
                                  })
                                  .AddCompleteCallBack(() =>
                                  {
                                      WrapSymbolTape(angleX);
                                      topSector += Mathf.Abs(Mathf.RoundToInt(angleX / anglePerTileDeg));
                                      topSector = (int)Mathf.Repeat(topSector, tileCount);
                                      if (debugreel) SignTopSymbol(topSector);


                                      suspanceObj.GetComponent<SuspanceAnimController>().StopSuspanceAnim();
                                      suspanceObj.SetActive(false);


                                      int endSymbolSoundIndex = 0;
                                      if (IsContainsBonus(topSector)) endSymbolSoundIndex = 1;
                                      if (IsContainsFreespin(topSector)) endSymbolSoundIndex = 2;
                                      if (Global.Instance().IsPreview == 0)
                                          MSound.PlayReelStopSound(endSymbolSoundIndex);


                                      callBack();
                                  }).SetEase(mainRotType);
            });

            tS.Add((callBack) =>  // out rotation part
            {
                oldVal = 0f;
                SimpleTween.Value(gameObject, 0, outRotAngle, outRotTime)
                                  .SetOnUpdate((float val) =>
                                  {
                                      TilesGroup.Rotate(val - oldVal, 0, 0);
                                      oldVal = val;
                                  })
                                  .AddCompleteCallBack(() =>
                                  {
                                      CurrOrderPosition = NextOrderPosition;
                                      rotCallBack?.Invoke();
                                      callBack();
                                  }).SetEase(outRotType);
            });

            tS.Start();
        }

        public bool IsContainsBonus(int topSector)
        {

            if (slotSymbols[topSector].IconID == 10) return true;
            if (slotSymbols[(topSector - 1 + slotSymbols.Length) % slotSymbols.Length].IconID == 10) return true;
            if (slotSymbols[(topSector - 2 + slotSymbols.Length) % slotSymbols.Length].IconID == 10) return true;

            return false;
        }

        public bool IsContainsFreespin(int topSector)
        {

            if (slotSymbols[topSector].IconID == 9) return true;
            if (slotSymbols[(topSector - 1 + slotSymbols.Length) % slotSymbols.Length].IconID == 9) return true;
            if (slotSymbols[(topSector - 2 + slotSymbols.Length) % slotSymbols.Length].IconID == 9) return true;

            return false;
        }

        internal void ForceStop()
        {
            throw new NotImplementedException();
        }

        private void RecurRotation(float rotTime, Action completeCallBack)
        {
            float newAngle = -anglePerTileDeg * symbOrder.Count;
            tempSectors = 0;
            float oldVal = 0;
            SimpleTween.Value(gameObject, 0, newAngle, rotTime)
                                .SetOnUpdate((float val) =>
                                {
                                    if (this)
                                    {
                                        TilesGroup.Rotate(val - oldVal, 0, 0);
                                        oldVal = val;
                                        WrapSymbolTape(val);
                                    }
                                })
                                .AddCompleteCallBack(() =>
                                {
                                    WrapSymbolTape(newAngle);
                                    tempSectors = 0;
                                    topSector += symbOrder.Count;
                                    topSector = (int)Mathf.Repeat(topSector, tileCount);
                                    if (NextOrderPosition == -1) RecurRotation(rotTime, completeCallBack);
                                    else { completeCallBack?.Invoke(); }
                                }).SetEase(EaseAnim.EaseLinear);
        }

        /// <summary>
        /// Change icon on reel appropriate to symbOrder
        /// </summary>
        private void WrapSymbolTape(float dA)
        {
            int sectors = Mathf.Abs(Mathf.RoundToInt(dA / anglePerTileDeg));
            bool found = false;

            for (int i = topSector + tempSectors; i < topSector + sectors + 3; i++)
            {
                int ip = (int)Mathf.Repeat(i, tileCount);
                tempSectors = i - topSector; // if (debugreel) Debug.Log("search sectors: " + sectors + ";  i: " + i);

                if (!found)
                {
                    found = (ip == lastChanged);
                }
                else // wrap tape at last changed
                {
                    if (debugreel) Debug.Log("found: " + found);
                    int symNumber = symbOrder[GetNextSymb()];
                    slotSymbols[ip].SetIcon(sprites[symNumber], symNumber);
                    lastChanged = ip; // if (debugreel) Debug.Log("set symbol in: " + ip + "; tempsectors: " + tempSectors);
                }
            }
        }

        int next = 0;
        /// <summary>
        /// Return next symb position  in symbOrder array
        /// </summary>
        /// <returns></returns>
        private int GetNextSymb()
        {
            return (int)Mathf.Repeat(next++, symbOrder.Count);
        }

        /// <summary>
        /// Return angle in degree to next symbol position in symbOrder array
        /// </summary>
        /// <param name="nextOrderPosition"></param>
        /// <returns></returns>
        private float GetAngleToNextSymb(int nextOrderPosition)
        {
            if (CurrOrderPosition < nextOrderPosition)
            {
                return (nextOrderPosition - CurrOrderPosition) * anglePerTileDeg;
            }
            return (symbOrder.Count - CurrOrderPosition + nextOrderPosition) * anglePerTileDeg;
        }

        /// <summary>
        /// Return probabilties for eac symbol according to symbOrder array 
        /// </summary>
        /// <returns></returns>
        internal float[] GetReelSymbHitPropabilities(SlotIcon[] symSprites)
        {
            if (symSprites == null || symSprites.Length == 0) return null;
            float[] probs = new float[symSprites.Length];
            int length = symbOrder.Count;
            for (int i = 0; i < length; i++)
            {
                int n = symbOrder[i];
                probs[n]++;
            }
            for (int i = 0; i < probs.Length; i++)
            {
                probs[i] = probs[i] / (float)length;
            }
            return probs;
        }

        /// <summary>
        /// Return true if top, middle or bottom raycaster has symbol with ID == symbID
        /// </summary>
        /// <param name="symbID"></param>
        /// <returns></returns>
        public bool HasSymbolInAnyRayCaster(int symbID, ref List<SlotSymbol> slotSymbolsWithId)
        {
            slotSymbolsWithId = new List<SlotSymbol>();
            bool res = false;
            SlotSymbol sS;

            for (int i = 0; i < rayCasters.Length; i++)
            {
                sS = rayCasters[i].Symbol;
                if (sS != null && sS.IconID == symbID)
                {
                    res = true;
                    slotSymbolsWithId.Add(sS);
                }
            }

            return res;
        }

        /// <summary>
        /// Set next reel order while continuous rotation
        /// </summary>
        /// <param name="r"></param>
        internal void SetNextOrder(int r)
        {
            if (NextOrderPosition == -1)
                NextOrderPosition = r;
        }

        internal void CancelRotation()
        {
            SimpleTween.Cancel(gameObject, false);
            if (tS != null) tS.Break();
        }

        #region event handlers
        private void StartSpinEventHandler()
        {
        }

        private void EndSpinEventHandler()
        {
        }
        #endregion event handlers

        #region calculate
        public void CreateTriples()
        {
            triples = new List<Triple>();
            for (int i = 0; i < symbOrder.Count; i++)
            {
                int f = symbOrder[i];
                int s = symbOrder[(int)Mathf.Repeat(i + 1, symbOrder.Count)];
                int t = symbOrder[(int)Mathf.Repeat(i + 2, symbOrder.Count)];
                Triple triple = new Triple(new List<int> { f, s, t }, symbOrder.Count - 1);
                triples.Add(triple);
            }
        }

        public Triple GetRandomTriple()
        {
            int i = UnityEngine.Random.Range(0, symbOrder.Count);

            int f = symbOrder[i];
            int s = symbOrder[(int)Mathf.Repeat(i + 1, symbOrder.Count)];
            int t = symbOrder[(int)Mathf.Repeat(i + 2, symbOrder.Count)];

            return new Triple(new List<int> { f, s, t }, symbOrder.Count - 1);
        }
        #endregion calculate

        #region dev
        public void OrderTostring()
        {
            string res = "";
            for (int i = 0; i < symbOrder.Count; i++)
            {
                res += (i + ") ");
                res += symbOrder[i];
                if (i < symbOrder.Count - 1) res += "; ";
            }

            Debug.Log(res);
        }

        private void SignTopSymbol(int top)
        {
            for (int i = 0; i < slotSymbols.Length; i++)
            {
                if (slotSymbols[i].name.IndexOf("Top") != -1) slotSymbols[i].name = "SlotSymbol: " + String.Format("{0:00}", i);
            }

            slotSymbols[top].name = "Top - " + slotSymbols[top].name;
        }

        public int GetRaycasterIndex(RayCaster rC)
        {
            int res = -1;
            if (!rC) return res;
            for (int i = 0; i < RayCasters.Length; i++)
            {
                if (RayCasters[i] == rC) return i;
            }
            return res;
        }

        public string CheckRaycasters()
        {
            string res = "";
            if (RayCasters == null || RayCasters.Length == 0) return "need to setup raycasters";

            for (int i = 0; i < RayCasters.Length; i++)
            {
                if (!RayCasters[i]) res += (i + ")raycaster - null; ");
                else { res += (i + ")" + RayCasters[i].name + "; "); }
            }
            return res;
        }

        public void SetDefaultChildRaycasters()
        {
            RayCaster[] rcs = GetComponentsInChildren<RayCaster>(true);
            rayCasters = rcs;

        }

        public string OrderToJsonString()
        {
            string res = "";
            ListWrapperStruct<int> lW = new ListWrapperStruct<int>(symbOrder);
            res = JsonUtility.ToJson(lW);
            return res;
        }

        public void SetOrderFromJson()
        {
            Debug.Log("Json viewer - " + "http://jsonviewer.stack.hu/");
            Debug.Log("old reel symborder json: " + OrderToJsonString());

            if (string.IsNullOrEmpty(orderJsonString))
            {
                Debug.Log("orderJsonString : empty");
                return;
            }

            ListWrapperStruct<int> lWPB = JsonUtility.FromJson<ListWrapperStruct<int>>(orderJsonString);
            if (lWPB != null && lWPB.list != null && lWPB.list.Count > 0)
            {
                symbOrder = lWPB.list;
            }
        }
        #endregion dev
    }

    [Serializable]
    public class Triple
    {
        public List<int> ordering;
        public int number;

        public Triple(List<int> ordering, int number)
        {
            this.ordering = new List<int>(ordering);
            this.number = number;
        }

        public override string ToString()
        {
            string res = "";
            for (int i = 0; i < ordering.Count; i++)
            {
                res += ordering[i];
                if (i < ordering.Count - 1) res += ", ";
            }
            return res;
        }
    }
}
/*
  /// <summary>
        /// Change icon on reel appropriate to symbOrder
        /// </summary>
        private void WrapSymbolTape(float dA)
        {
            int sectors = Mathf.Abs(Mathf.RoundToInt(dA / anglePerTileDeg));
            bool found = false;
            for (int i = topSector + tempSectors; i < topSector + sectors + 3; i++)
            {
                int ip = (int)Mathf.Repeat(i, tileCount);
                tempSectors = i - topSector;
                if (debugreel) Debug.Log("search sectors: " + sectors + ";  i: " + i);

                if (!found)
                {
                    found = (ip == lastChanged);
                }
                else //if(found) wrap tape at last changed
                {
                    if (debugreel) Debug.Log("found: " + found);
                   // for (int ii = i+1; ii < topSector + sectors + 3; ii++)
                    {
                     //   ip = (int)Mathf.Repeat(ii, tileCount);
                        int symNumber = symbOrder[GetNextSymb()];
                        slotSymbols[ip].SetIcon(sprites[symNumber], symNumber, false);
                        lastChanged = ip;
                       // tempSectors++;
                        if (debugreel) Debug.Log("set symbol in: " + ip + "; tempsectors: " + tempSectors);
                    }
                   // return;
                }
            }
        }
 */
