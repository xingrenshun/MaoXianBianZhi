using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzleTemplate
{
    // Important gameplay class. This is where the screws from free spots will go to, when user clicks that "clear" button
    public class FreeSpotStorage : MonoBehaviour
    {
        public List<MyColor> screwColorsInside = new List<MyColor>();
        private List<RectTransform> hiddenRects = new List<RectTransform>();

        public void ClearAllFreeSpots()
        {
            // call ad api
            AdsLoader.PlayRewarded((displayed) =>
            {
                if (displayed)
                {
                    DoClear();
                }
                else
                {
                    // add real error handling here
                    if (GameManager.Instance != null)
                        GameManager.Instance.ShowMessage("广告未看完，无法清空");
                }
            });
        }

        private void DoClear()
        {
            var freeSpots = ScrewGameManager.Instance.GetFreeSpots();
            foreach (var spot in freeSpots)
            {
                if (spot.IsFree)
                    continue;

                var color = spot.HoldingScrewColor;
                var rect = spot.RemoveScrewToStorage(this);
                hiddenRects.Add(rect);
                screwColorsInside.Add(color);
            }
        }

        public void GetScrewOut(MyColor color, Box destinationBox)
        {
            int ind = screwColorsInside.FindIndex(x => x == color);

            if (ind == -1)
            {
                Debug.LogError("Failed to get index when removing from free spot storage");
                return;
            }

            var rect = hiddenRects[ind];
            if (rect == null)
            {
                Debug.LogError("Failed to get rect when removing from free spot storage");
            }

            rect.gameObject.SetActive(true);

            // remove already now! so we don't need to wait a lot just for the anim
            hiddenRects.RemoveAt(ind);
            screwColorsInside.RemoveAt(ind);

            StartCoroutine(MoveScrewToDestination(rect, destinationBox));
        }

        private IEnumerator MoveScrewToDestination(RectTransform rect, Box destinationBox)
        {
            Vector2 startPos = rect.position;
            Vector2 endPos = destinationBox.GetHoleToFill().position;
            float duration = 0.5f;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                float t = elapsedTime / duration;
                // InOutQuad easing
                t = t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;

                rect.position = Vector2.Lerp(startPos, endPos, t);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            // Ensure we end at exact position
            rect.position = endPos;

            // Handle completion
            Destroy(rect.gameObject);
            destinationBox.AddScrew(false);
        }
    }
}