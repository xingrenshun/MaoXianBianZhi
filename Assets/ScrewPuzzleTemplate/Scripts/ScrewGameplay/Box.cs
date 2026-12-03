using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ScrewPuzzleTemplate
{
    public enum BoxState
    {
        EMPTY,  // nothing, this happens when the level is nearly finished, and there is no longer the next box
        LOCKED, // locked, can be unlocked by watching ads or so
        ACTIVE,  // active, waiting to be filled with screws
            Temp
    }

    // Important gameplay class. This manages a "box" where three screws of the same color can be inserted to this box.
    // This assumes that the box always has only three slots to fill
    public class Box : MonoBehaviour
    {
        [SerializeField]
        private BoxColorHelper boxColorHelper;


        [SerializeField]
        private Image boxImage;
        [SerializeField]
        private Image holeImage1;
        [SerializeField]
        private Image holeImage2;
        [SerializeField]
        private Image holeImage3;
        [SerializeField]
        private GameObject unlockText;

        [SerializeField]
        public GameObject Hole1Mesh;
        [SerializeField]
        public GameObject Hole2Mesh;
        [SerializeField]
        public GameObject Hole3Mesh;

        public MyColor BoxColor { get; private set; }

        public BoxState CurrentState { get; private set; }
        private int screwCount;

        public List<GameObject> ScrewsUnderBox;
        // init the boxes when game starts
        public void InitBox(BoxState state, MyColor? color)
        {
            CurrentState = state;
            if (state == BoxState.ACTIVE)
            {
                if (color == null)
                {
                    Debug.LogError("Color is not set for active box");
                    // set it to empty instead in this case. 
                    // most likely this happens when there are only a few screws at the start of the game
                    // and we have many boxes active at the start
                    InitBox(BoxState.EMPTY, null);
                }
                else
                {
                    BoxColor = (MyColor)color;
                }

                screwCount = 0;

                // ui
                boxImage.sprite = boxColorHelper.GetBoxSprite(BoxColor);
                //holeImage1.sprite = boxColorHelper.GetEmptyScrewHoleSprite();
                //holeImage2.sprite = boxColorHelper.GetEmptyScrewHoleSprite();
                //holeImage3.sprite = boxColorHelper.GetEmptyScrewHoleSprite();
                //holeImage1.gameObject.SetActive(true);
                //holeImage2.gameObject.SetActive(true);
                //holeImage3.gameObject.SetActive(true);
                Hole1Mesh.SetActive(false);
                Hole2Mesh.SetActive(false);
                Hole3Mesh.SetActive(false);

                GameObject ChildGoten = Hole1Mesh.transform.GetChild(2).gameObject;
                ChildGoten.GetComponent<MeshRenderer>().material = boxColorHelper.GetMappingMaterialKnot(BoxColor);
                ChildGoten.SetActive(true);

                if (ChildGoten.TryGetComponent<KnotFillingShader>(out KnotFillingShader knotShader))
                {
                    knotShader.resetdata();
                }
                else
                {
                    Debug.LogWarning($"KnotFillingShader not found on {ChildGoten.name}");
                }
                GameObject ChildGoten1 = Hole2Mesh.transform.GetChild(2).gameObject;
                ChildGoten1.GetComponent<MeshRenderer>().material = boxColorHelper.GetMappingMaterialKnot(BoxColor);
                ChildGoten1.SetActive(true);

                if (ChildGoten1.TryGetComponent<KnotFillingShader>(out KnotFillingShader knotShaderr))
                {
                    knotShaderr.resetdata();
                }
                else
                {
                    Debug.LogWarning($"KnotFillingShader not found on {ChildGoten.name}");
                }
                GameObject ChildGoten2 = Hole3Mesh.transform.GetChild(2).gameObject;
                ChildGoten2.GetComponent<MeshRenderer>().material = boxColorHelper.GetMappingMaterialKnot(BoxColor);
                ChildGoten2.SetActive(true);

                if (ChildGoten2.TryGetComponent<KnotFillingShader>(out KnotFillingShader knotShaderrr))
                {
                    knotShaderrr.resetdata();
                }
                else
                {
                    Debug.LogWarning($"KnotFillingShader not found on {ChildGoten.name}");
                }

                unlockText.SetActive(false);
            }
            else if (state == BoxState.EMPTY)
            {
                boxImage.sprite = boxColorHelper.GetEmptyBoxSprite();
                holeImage1.gameObject.SetActive(false);
                holeImage2.gameObject.SetActive(false);
                holeImage3.gameObject.SetActive(false);
                Hole1Mesh.SetActive(false);
                Hole2Mesh.SetActive(false);
                Hole3Mesh.SetActive(false);

                unlockText.SetActive(false);
            }
            else if (state == BoxState.LOCKED)
            {
                boxImage.sprite = boxColorHelper.GetLockedBoxSprite();
                holeImage1.gameObject.SetActive(false);
                holeImage2.gameObject.SetActive(false);
                holeImage3.gameObject.SetActive(false);
                unlockText.SetActive(true);
                Hole1Mesh.SetActive(false);
                Hole2Mesh.SetActive(false);
                Hole3Mesh.SetActive(false);


            }else if (state == BoxState.Temp)
            {

            }




        }

        // add a screw to this box
        public void AddScrew(bool affectGlobalCnt = true)
        {
            if (CurrentState != BoxState.ACTIVE)
            {
                Debug.LogWarning("Cannot add screw to non-active box");
                return;
            }

            if (screwCount == 0)
            {
                //holeImage1.sprite = boxColorHelper.GetScrewSprite(BoxColor);
                Hole1Mesh.SetActive(true);
                GameObject ChildGoten = Hole1Mesh.transform.GetChild(2).gameObject;
                ChildGoten.GetComponent<MeshRenderer>().material = boxColorHelper.GetMappingMaterialKnot(BoxColor);
                ChildGoten.SetActive(true);

                if (ChildGoten.TryGetComponent<KnotFillingShader>(out KnotFillingShader knotShader))
                {
                    knotShader.StartReveal();
                }
                else
                {
                    Debug.LogWarning($"KnotFillingShader not found on {ChildGoten.name}");
                }
            }
            else if (screwCount == 1)
            {
                //holeImage2.sprite = boxColorHelper.GetScrewSprite(BoxColor);
                Hole2Mesh.SetActive(true);
                GameObject ChildGoten = Hole2Mesh.transform.GetChild(2).gameObject;
                ChildGoten.GetComponent<MeshRenderer>().material = boxColorHelper.GetMappingMaterialKnot(BoxColor);

                ChildGoten.SetActive(true);
                if (ChildGoten.TryGetComponent<KnotFillingShader>(out KnotFillingShader knotShader))
                {
                    knotShader.StartReveal();
                }
                else
                {
                    Debug.LogWarning($"KnotFillingShader not found on {ChildGoten.name}");
                }
            }
            else if (screwCount == 2)
            {
                //holeImage3.sprite = boxColorHelper.GetScrewSprite(BoxColor);
                Hole3Mesh.SetActive(true);
                GameObject ChildGoten = Hole3Mesh.transform.GetChild(2).gameObject;
                ChildGoten.GetComponent<MeshRenderer>().material = boxColorHelper.GetMappingMaterialKnot(BoxColor);

                ChildGoten.SetActive(true);
                if (ChildGoten.TryGetComponent<KnotFillingShader>(out KnotFillingShader knotShader))
                {
                    knotShader.StartReveal();
                }
                else
                {
                    Debug.LogWarning($"KnotFillingShader not found on {ChildGoten.name}");
                }
            }
            else
            {
                Debug.LogWarning("Cannot add more than 3 screws to a box");
                return;
            }

            screwCount++;
            if (affectGlobalCnt)
                ScrewGameManager.Instance.ScrewOut(BoxColor);

            if (screwCount >= 3)
            {
                RecycleToNextBox();
            }
        }

        // happens when this box is full, automatically move it away and get a new box with new color
        // a simple animation included in code
        private void RecycleToNextBox()
        {
            ScrewGameManager.Instance.IsBoxRecycling = true;
            // Animate the UI element moving upward
            StartCoroutine(MoveBoxUpAndRecycle());
        }

        // you can replace this with your own animation (for example implemented with Dotween)
        private IEnumerator MoveBoxUpAndRecycle()
        {
            InitBox(BoxState.Temp, null);

            yield return new WaitForSeconds(2f);
            
            // box fly up, and then reset to be the next box, then get back to the scene
            Vector2 originalPos = boxImage.rectTransform.anchoredPosition;
            Vector2 startPos = boxImage.rectTransform.anchoredPosition;
            Vector2 endPos = new Vector2(startPos.x, originalPos.y + 1000f);
            float duration = 0.3f;
            float elapsedTime = 0f;

           


            // Move up animation
            while (elapsedTime < duration)
            {
                boxImage.rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, elapsedTime / duration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            boxImage.rectTransform.anchoredPosition = endPos; // Ensure final position is exact

            // OnComplete actions after moving up
            // refill the box
            var nextColor = ScrewGameManager.Instance.GetNextBoxColor();
            if (nextColor != null)
            {
                InitBox(BoxState.ACTIVE, nextColor);
            }
            else
            {
                InitBox(BoxState.EMPTY, null);
            }

            // now move it to something very left
            boxImage.rectTransform.anchoredPosition = new Vector2(-2000f, originalPos.y);

            // Move back horizontally animation
            elapsedTime = 0f;
            startPos = boxImage.rectTransform.anchoredPosition;
            endPos = new Vector2(originalPos.x, originalPos.y);

            while (elapsedTime < duration)
            {
                boxImage.rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, elapsedTime / duration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            boxImage.rectTransform.anchoredPosition = endPos; // Ensure final position is exact
            foreach (var item in ScrewsUnderBox)
            {
                Destroy(item);
            }
            ScrewsUnderBox.Clear();
            // Final actions
            ScrewGameManager.Instance.CheckFreeSpotToBox();
            ScrewGameManager.Instance.IsBoxRecycling = false;
        }

        public RectTransform GetHoleToFill()
        {
            if (screwCount == 0)
                return holeImage1.rectTransform;
            else if (screwCount == 1)
                return holeImage2.rectTransform;
            else if (screwCount == 2)
                return holeImage3.rectTransform;
            else
                return null;
        }

        public bool IsBoxFull()
        {
            return screwCount >= 3;
        }

        // unlock the box. 
        // this will call ad api
        public void TryUnlock()
        {
            if (CurrentState != BoxState.LOCKED)
                return;

            LevelCompletedScrewTemplate.Instance.AdtoUNlockPanel.SetActive(true);

            LevelCompletedScrewTemplate.Instance.unlockbywatchingad.onClick.RemoveAllListeners();
            LevelCompletedScrewTemplate.Instance.unlockbywatchingad.onClick.AddListener(unlockwithad);

            LevelCompletedScrewTemplate.Instance.UnlockWithEconomy.onClick.RemoveAllListeners();
            LevelCompletedScrewTemplate.Instance.UnlockWithEconomy.onClick.AddListener(unlockwitheconomy);
        }

        public void unlockwithad()
        {
            // 原实现是「点一下就解锁」，根本没调广告（模板留的空壳，广告调用被注释掉了），
            // 表现为：点「看广告」盒子立刻解锁、激励视频一次都不播。
            // 现在改为真正播放抖音激励视频，只有 ended == true（完整看完）才解锁。
            if (CurrentState != BoxState.LOCKED)
                return;

            var panel = LevelCompletedScrewTemplate.Instance;
            Button adBtn = panel != null ? panel.unlockbywatchingad : null;

            if (adBtn != null && adBtn.interactable == false)
            {
                // 广告正在播，忽略连点
                return;
            }

            if (adBtn != null)
                adBtn.interactable = false;

            Debug.Log("[广告] 点击「看广告」解锁螺丝盒子，请求激励视频");

            AdsLoader.PlayRewarded((displayed) =>
            {
                if (panel != null && adBtn != null)
                    adBtn.interactable = true;

                if (displayed)
                {
                    UnlockBox();
                }
                else
                {
                    Debug.Log("[广告] 未看完广告，螺丝盒子保持锁定");
                    if (GameManager.Instance != null)
                        GameManager.Instance.ShowMessage("广告未看完，无法解锁");
                }
            });
        }

        public void unlockwitheconomy()
        {

            if (UpdateCoinsUI.Instance.GetCurrentCoins() >= 400)
            {

                UpdateCoinsUI.Instance.SubtractCoins(400);
                UnlockBox();

            }
            else
            {
                LevelCompletedScrewTemplate.Instance.AdtoUNlockPanel.SetActive(false);
                LevelCompletedScrewTemplate.Instance.notenoughcoinspanel.SetActive(true);
                Debug.LogError("Coins Are Not Enough to Unlock this item");
            }


            LevelCompletedScrewTemplate.Instance.AdtoUNlockPanel.SetActive(false);


        }

        // this will actually unlock the box
        private void UnlockBox()
        {
            // refill the box
            var nextColor = ScrewGameManager.Instance.GetNextBoxColor();
            if (nextColor != null)
            {
                InitBox(BoxState.ACTIVE, nextColor);
            }
            else
            {
                InitBox(BoxState.EMPTY, null);
            }

            LevelCompletedScrewTemplate.Instance.AdtoUNlockPanel.SetActive(false);

        }

        public int GetRemainingEmptyCnt()
        {
            return 3 - screwCount;
        }
    }
}
