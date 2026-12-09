using UnityEngine;
using System;
using System.Collections;
namespace Mkey
{
    public class SlotSymbol : MonoBehaviour
    {
        [SerializeField]
        private SpriteRenderer sR;
        [SerializeField]
        private IconSpriteDeformerMesh deformer;
        [SerializeField]
        private bool useDeformer;
        [SerializeField]
        private float speed = 0;

        #region properties
        public SlotIcon Icon { get; private set; }
        public int IconID;//{ get; private set; }
        public SlotGroupBehavior Reel { get; private set; }
        private SlotSymbol NextSymbol { get; set; }
        #endregion properties

        #region temp vars
        private int defaultSortingOrder = 10;
        private int defaultSortingLayerID = 0;// ID of the default sorting layer is always 0.
        private GameObject particles;
        private Vector3 pos;
        private Vector3 oldPos;
        private SlotController Slot { get; set; }
        private WinSymbolBehavior wsb;
        private WinSymbolBehavior wsb_extra;
        #endregion temp vars

        #region regular
        private void Start()
        {
            pos = transform.position;
            oldPos = transform.position;
            Slot = GetComponentInParent<SlotController>();
            Reel = GetComponentInParent<SlotGroupBehavior>();
        }

        private void Update()
        {
            pos = transform.position;
            speed = (pos - oldPos).magnitude / Time.deltaTime;
            oldPos = pos;
            SetIcon(speed > 10);
        }

        private void OnDestroy()
        {
            DestroyWinObject();
        }

        private void OnDisable()
        {
            DestroyWinObject();
        }
        #endregion regular

        public Action<SlotSymbol> WinShowEvent;
        public Action<SlotSymbol> WinShowCancelEvent;

        internal void SetIcon(SlotIcon icon, int iconID)
        {
            IconID = iconID;
            Icon = icon;
            SetIcon(speed > 0);

            // change icon scale
            transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
            // else if(IconID == 0 || IconID > 5) transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
            // else transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
            // if(IconID == 10 || IconID == 9 || IconID == 0) transform.localScale = new Vector3(2.1f, 2.1f, 2.1f);
            // else transform.localScale = new Vector3(2.5f, 2.5f, 2.5f);
        }

        private void SetIcon(bool blur)
        {
            if (Icon == null) return;
            if (sR)
            {
                sR.sprite = (blur && Icon.iconBlur) ? Icon.iconBlur : Icon.iconSprite;
            }
            else if (deformer)
            {
                deformer.SetTexture((blur && Icon.iconBlur) ? Icon.iconBlur.texture : Icon.iconSprite.texture);
            }


        }

        #region win animation
        internal void ShowParticles(bool activity, GameObject particlesPrefab)
        {
            if (activity)
            {
                if (particlesPrefab)
                {
                    if (particles == null)
                    {
                        particles = Instantiate(particlesPrefab, transform.position, transform.rotation);
                        particles.transform.parent = transform.parent;
                        particles.transform.localScale = transform.localScale;
                    }
                }
            }
            else
            {
                if (particles)
                {
                    GameObject p = particles;
                    particles = null;
                    Destroy(p);
                }
            }
        }

        internal void ShowWinPrefab(string tag)
        {
            DestroyWinObject();

            // get prefab by tag from icon or from slotcontroller
            WinSymbolBehavior wsbPrefab = Icon.GetWinPrefab(tag);
            if (!wsbPrefab) wsbPrefab = Slot.GetWinPrefab(tag);
            if (!wsbPrefab) return;

            // Debug.LogError("in showwinprefab");

            wsb = Instantiate(wsbPrefab);
            wsb.transform.GetChild(1).gameObject.SetActive(false);
            wsb.GetComponent<Animator>().enabled = false;
            wsb.transform.parent = transform;
            wsb.transform.localScale = new Vector3(1f, 1f, 1f);
            wsb.transform.localPosition = Vector3.zero;
            wsb.transform.localEulerAngles = Vector3.zero;
            WinShowEvent?.Invoke(this);
        }

        internal void DestroyWinObject()
        {
            ShowSymbol();
            if (wsb)
            {
                // Debug.LogError("in destroy win object");
                WinSymbolBehavior wsbTemp = wsb;
                wsb = null;
                Destroy(wsbTemp.gameObject);
            }
            WinShowCancelEvent?.Invoke(this);
        }


        internal void ShowExtraWinPrefab(string tag, Transform winText, int dx, int dy)
        {
            DestroyExtraWinPrefab();

            // get prefab by tag from icon or from slotcontroller
            WinSymbolBehavior wsbPrefab = Icon.GetWinPrefab(tag);
            if (!wsbPrefab) wsbPrefab = Slot.GetWinPrefab(tag);
            if (!wsbPrefab) return;

            // Debug.LogError("in showwinprefab");

            wsb_extra = Instantiate(wsbPrefab);
            wsb_extra.transform.GetChild(0).gameObject.SetActive(false);
            wsb_extra.GetComponent<Animator>().enabled = true;
            wsb_extra.transform.parent = transform;
            wsb_extra.transform.localScale = new Vector3(2f, 2f, 2f);
            wsb_extra.transform.localPosition = Vector3.zero;
            wsb_extra.transform.localEulerAngles = Vector3.zero;
            wsb_extra.GetComponent<SpriteRenderer>().sortingOrder = 100;

            if (winText)
            {
                winText.parent = wsb_extra.transform;
                winText.transform.localPosition = new Vector3(0, -1.22f, 0);
                winText.gameObject.SetActive(true);
            }



            StartCoroutine(TweenExtraWinEffect(2.2f, dx, dy));
        }

        IEnumerator TweenExtraWinEffect(float duration, int dx, int dy)
        {

            float timeElapsed = 0f;
            Vector3 startScale = new Vector3(1f, 1f, 1f);

            duration -= 1f;

            if (wsb_extra != null)
            {
                Vector3 startPos = wsb_extra.transform.position;
                Vector3 endPos = wsb_extra.transform.position;

                if (dx == -1)
                {
                    endPos.x -= 1.6f;
                    // Debug.LogError("isLastPos");
                }
                if (dy != 0)
                {
                    endPos.y += 3f * dy;
                }

                Debug.LogError("====>>>>>>>>>" + dx + " ::: " + dy);

                while (timeElapsed < duration)
                {
                    float t = timeElapsed / duration;

                    if (wsb_extra == null) break;

                    wsb_extra.transform.localScale = Vector3.Lerp(new Vector3(1f, 1f, 1f), new Vector3(2f, 2f, 2f), t);
                    wsb_extra.transform.position = Vector3.Lerp(startPos, endPos, t);

                    timeElapsed += Time.deltaTime;
                    yield return null;
                }

                if (wsb_extra != null)
                {
                    wsb_extra.transform.localScale = new Vector3(2f, 2f, 2f);
                    wsb_extra.transform.position = endPos;
                }

            }



            // yield return new WaitForSeconds(1.4f);

            // timeElapsed = 0;
            // while (timeElapsed < duration)
            // {
            //     float t = timeElapsed / duration;
            //     wsb_extra.transform.localScale = Vector3.Lerp(new Vector3(1f, 1f, 1f), new Vector3(0.5f, 0.5f, 0.5f), t);
            //     timeElapsed += Time.deltaTime;
            //     yield return null;
            // }
            // wsb_extra.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);



        }

        internal void DestroyExtraWinPrefab()
        {
            if (wsb_extra)
            {
                // Debug.LogError("in destroy win object");
                WinSymbolBehavior wsbTemp = wsb_extra;
                wsb_extra = null;
                Destroy(wsbTemp.gameObject);
            }
        }



        internal Sprite GetSprite()
        {
            return (Icon != null) ? Icon.iconSprite : null;
        }

        internal int GetSortingOrder()
        {
            if (sR) return sR.sortingOrder;
            if (deformer) return deformer.SortingOrder;
            return defaultSortingOrder;
        }

        internal int GetSortingLayerID()
        {
            if (sR) return sR.sortingLayerID;
            if (deformer) return deformer.SortingLayerID;
            return defaultSortingLayerID;
        }

        internal void HideSymbol()
        {
            if (sR) sR.enabled = false;
            else
            {
                MeshRenderer mR = GetComponent<MeshRenderer>();
                if (mR) mR.enabled = false;
            }
        }

        internal void ShowSymbol()
        {
            if (sR) sR.enabled = true;
            else
            {
                MeshRenderer mR = GetComponent<MeshRenderer>();
                if (mR) mR.enabled = true;
            }
        }
        #endregion win animation

        #region alias
        public SlotSymbol GetAlias()
        {
            return GetComponentInChildren<SlotSymbol>();
        }

        public SlotSymbol SetAlias(SlotSymbol prefab)
        {
            return Instantiate(prefab, transform);
        }
        #endregion alias

        private void StartSpinEventHandler()
        {

        }

        private void EndSpinEventHandler()
        {

        }

        private void LandOnReelEventHandler()
        {

        }

        public override string ToString()
        {
            return (sR && sR.sprite) ? sR.sprite.name : "null sprite";
        }

    }
}
