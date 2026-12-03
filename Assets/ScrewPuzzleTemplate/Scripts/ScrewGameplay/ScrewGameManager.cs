using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace ScrewPuzzleTemplate
{
    // Important gameplay class. This manages the global state of the screw out gameplay.
    public class ScrewGameManager : Singleton<ScrewGameManager>
    {
        public System.EventHandler<bool> OnGameResult;    // parameter: win - true, lose - false
        public System.EventHandler<int> OnScrewNumberUpdate; // parameter: remaining screw count

        [SerializeField]
        private ScrewColorHelper screwColorHelper;
        [SerializeField]
        private List<Box> boxes;
        // here if you want the "add a free spot" feature, you can add the ui programmatically and add to this list. It should work normally with other system.
        [SerializeField]
        private List<FreeSpot> freeSpots;
        [SerializeField]
        private FreeSpotStorage freeSpotStorage;
        [SerializeField]
        private int initialActiveBoxCount = 2; // how many boxes are active at the start of the game
        [SerializeField]
        [Tooltip("Screw + Default should be good enough. What layers can be interacted. " +
        "You must have Screw layer at least. " +
        "Having default layer also make default layer block screw interaction, which is good.")]
        private LayerMask interactionLayerMasks;

        private Dictionary<MyColor, int> screwStates;
        private int screwLeftCnt;
        public bool IsBlocking { get; set; } = false;
        public bool IsBoxRecycling { get; set; } = false;
        public bool IsFreeSpotRecycling { get; set; } = false;

        public bool IsGameEnd { get; private set; } = false;


        public Canvas boxcanvas;
        public RectTransform CanvasTransform;
        public Camera GameMainCamera;

        private void Start()
        {
            (screwStates, screwLeftCnt) = screwColorHelper.GetScrewCntSummary();

            // init state
            for (int i = 0; i < 4; i++)
            {
                if (i < initialActiveBoxCount)
                {
                    boxes[i].InitBox(BoxState.ACTIVE, GetNextBoxColor());
                }
                else
                {
                    boxes[i].InitBox(BoxState.LOCKED, null);
                }
            }

            OnScrewNumberUpdate?.Invoke(this, screwLeftCnt);

            LoadingScript.Instance.Test();
        }

        public int GetScrewLeftCnt() => screwLeftCnt;

        // get a reasonable color for the next new box
        // it will return a random reasonable (at least one screw of this color is accessible in the model currently) color
        // or return the next box color if you set the predefined box color orders
        public MyColor? GetNextBoxColor()
        {
            var totalByColor = new Dictionary<MyColor, int>();
            foreach (var kv in screwStates) totalByColor[kv.Key] = kv.Value;
            foreach (var fs in freeSpots)
            {
                if (!fs.IsFree)
                {
                    if (!totalByColor.ContainsKey(fs.HoldingScrewColor)) totalByColor[fs.HoldingScrewColor] = 0;
                    totalByColor[fs.HoldingScrewColor]++;
                }
            }
            foreach (var stored in freeSpotStorage.screwColorsInside)
            {
                if (!totalByColor.ContainsKey(stored)) totalByColor[stored] = 0;
                totalByColor[stored]++;
            }

            var candidates = new List<MyColor>();
            foreach (var kv in totalByColor) if (kv.Value >= 3) candidates.Add(kv.Key);
            if (candidates.Count == 0) return null;

            var active = new HashSet<MyColor>();
            foreach (var b in boxes) if (b.CurrentState == BoxState.ACTIVE) active.Add(b.BoxColor);

            // Only allow duplicates if there are more than 3 screws
            var availableColors = new List<MyColor>();
            foreach (var c in candidates)
            {
                if (!active.Contains(c))
                {
                    availableColors.Add(c);
                }
                else if (totalByColor[c] > 3)
                {
                    // Allow duplicate only if more than 3 screws exist
                    availableColors.Add(c);
                }
            }

            // If no new colors available, return null (don't create duplicate boxes)
            if (availableColors.Count == 0) return null;

            return availableColors[Random.Range(0, availableColors.Count)];
        }

        // one screw is screwed out, updat global states
        public void ScrewOut(MyColor screwColor)
        {
            screwLeftCnt--;
            screwStates[screwColor]--;
            
            // Validate the state change
            if (screwLeftCnt < 0)
            {
                Debug.LogWarning($"Screw count went negative for color {screwColor}. Resetting to 0.");
                screwLeftCnt = 0;
                screwStates[screwColor] = 0;
            }
            
            OnScrewNumberUpdate?.Invoke(this, screwLeftCnt);
            CheckGameState();
        }

        // providing a color, get the active box with this color, null if no matching box
        public Box GetMatchingColorBox(MyColor color)
        {
            foreach (var box in boxes)
            {
                if (box.CurrentState == BoxState.ACTIVE && box.BoxColor == color)
                {
                    return box;
                }
            }

            return null;
        }

        // get the next free spot available
        public FreeSpot GetNextFreeSpot()
        {
            foreach (var spot in freeSpots)
            {
                if (spot.IsFree)
                {
                    return spot;
                }
            }

            Debug.LogWarning("game should already be over before reaching here");
            return null;
        }

        // check if there are screws that can be moved from free spot to box
        // this happens when a new box arrives
        public void CheckFreeSpotToBox()
        {
            // Remove the blocking flag temporarily
            // IsBlocking = true;
            
            StartCoroutine(DelayedCheckFreeSpotToBox());
        }

        private IEnumerator DelayedCheckFreeSpotToBox()
        {
            yield return new WaitForSeconds(0.2f); // Wait for any ongoing operations
            
            foreach (var spot in freeSpots)
            {
                if (!spot.IsFree)
                {
                    var box = GetMatchingColorBox(spot.HoldingScrewColor);
                    if (box != null && !box.IsBoxFull())
                    {
                        spot.RemoveScrew(box);
                    }
                }
            }
            
            StartCoroutine(DelayedCheckFreespotStorage());
        }

        private IEnumerator DelayedRemoveScrew(FreeSpot spot, Box box, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (!ScrewGameManager.Instance.IsBoxRecycling)
            {
                spot.RemoveScrew(box);
            }
        }

        // after checking the free spots, check the storage also to move screws from storage to the new box
        private IEnumerator DelayedCheckFreespotStorage()
        {
            yield return new WaitForSeconds(0.5f);

            // also check the storage place
            Dictionary<MyColor, int> storageStuff = new Dictionary<MyColor, int>();
            foreach (var screwColor in freeSpotStorage.screwColorsInside)
            {
                if (storageStuff.ContainsKey(screwColor))
                    storageStuff[screwColor]++;
                else
                    storageStuff[screwColor] = 1;
            }

            foreach (var kv in storageStuff)
            {
                // how many can be screwed out
                var box = GetMatchingColorBox(kv.Key);
                if (box == null)
                    continue;

                int emptyHoleCnt = box.GetRemainingEmptyCnt();
                int screwOutCnt = Mathf.Min(emptyHoleCnt, kv.Value);
                if (screwOutCnt > 0)
                {
                    // a tiny delay to screw out so they don't have some weird problem
                    for (int j = 0; j < screwOutCnt; j++)
                    {
                        freeSpotStorage.GetScrewOut(kv.Key, box);
                        yield return new WaitForSeconds(0.05f);
                    }
                }
            }

            IsBlocking = false;
        }

        // check if all screws are out (win), or all free spots are occupied (lose)
        // either way, OnGameResult will be fired (true for win, false for lose)
        public void CheckGameState()
        {
            if (IsGameEnd)
                return;

            // check if game wins or loses
            if (screwLeftCnt == 0)
            {
                // win
                Debug.LogError("Win");
                //ScrewGameLevelManager.instance.CurrentActiveLevel.SetActive(false);
                StartCoroutine(WaitforLevelComplete());
                IsGameEnd = true;
                OnGameResult?.Invoke(this, true);
            }

            bool hasFreeSpot = false;
            foreach (var spot in freeSpots)
            {
                if (spot.IsFree)
                {
                    hasFreeSpot = true;
                    break;
                }
            }

            if (!hasFreeSpot)
            {
                // lose
                Debug.Log("Lose");
                //ScrewGameLevelManager.instance.CurrentActiveLevel.SetActive(false);

                LevelCompletedScrewTemplate.Instance.OnLevelFail();

                IsGameEnd = true;
                OnGameResult?.Invoke(this, false);
            }
        }

        IEnumerator WaitforLevelComplete()
        {
            yield return new WaitForSeconds(4f);
                ScrewGameLevelManager.instance.CompleteLevel();
                LevelCompletedScrewTemplate.Instance.OnLevelCompleted();

        }

        public List<FreeSpot> GetFreeSpots() => freeSpots;

        // if we can remove the screw now. This cannot happen if the system is doing important thing.
        public bool CanOperate()
        {
            return !IsBlocking  && !IsFreeSpotRecycling;
        }

        public int GetUnlockedBoxCount()
        {
            int cnt = 0;
            for (int i = 0; i < boxes.Count; i++)
            {
                if (boxes[i].CurrentState != BoxState.LOCKED)
                {
                    cnt++;
                }
            }

            return cnt;
        }

        public LayerMask GetInteractionLayerMasks() => interactionLayerMasks;

        // Add this method to get accurate screw counts
        public int GetScrewCountForColor(MyColor color)
        {
            int count = screwStates.ContainsKey(color) ? screwStates[color] : 0;
            
            // Add screws in free spots
            foreach (var spot in freeSpots)
            {
                if (!spot.IsFree && spot.HoldingScrewColor == color)
                {
                    count++;
                }
            }
            
            // Add screws in storage
            foreach (var storedColor in freeSpotStorage.screwColorsInside)
            {
                if (storedColor == color)
                {
                    count++;
                }
            }
            
            return count;
        }
    }
}