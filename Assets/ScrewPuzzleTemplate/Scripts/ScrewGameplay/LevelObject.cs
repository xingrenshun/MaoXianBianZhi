using System;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Collections;

namespace ScrewPuzzleTemplate
{
    // Important gameplay class.
    // This script should be attached to each object that will be "dropped" when all screws are removed.
    // The object that this script attached to should have a ridigbody (isKinematic = true),
    //      a collider (that does not cover the screws collider, so screws are interactable)
    public class LevelObject : MonoBehaviour
    {
        [SerializeField] private List<Screw> relevantScrews;

        private HashSet<Screw> activeScrews;
        private Rigidbody rb;



#if UNITY_EDITOR
        [Header("Editor Only")]
        [SerializeField] private bool refreshScrews = false;
#endif

        private void Start()
        {
            rb = GetComponent<Rigidbody>();
            activeScrews = new HashSet<Screw>(relevantScrews);
            activeScrews.RemoveWhere(x => x == null);
            foreach (var screw in relevantScrews)
            {
                if (screw != null)
                    screw.OnScrewRemoved += HandleScrewRemoval;
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (refreshScrews)
            {
                Screw[] foundScrews = GetComponentsInChildren<Screw>(true);

                if (foundScrews != null && foundScrews.Length > 0)
                {
                    relevantScrews = new List<Screw>(foundScrews);
                    activeScrews = new HashSet<Screw>(relevantScrews);
                    activeScrews.RemoveWhere(x => x == null);
                }

                // Reset to false so it only triggers once per click
                refreshScrews = false;
            }
        }
#endif

        private void HandleScrewRemoval(object sender, EventArgs args)
        {
            Screw screw = sender as Screw;
            if (screw != null)
            {
                if (activeScrews.Contains(screw))
                {
                    activeScrews.Remove(screw);
                    CheckValidity();
                }
            }
        }

        private void CheckValidity()
        {
            if (activeScrews.Count == 0)
            {
                //rb.isKinematic = false;
                //float randRight = UnityEngine.Random.Range(-1f, 1f);
                //rb.AddForce((Vector3.up + randRight * Vector3.right).normalized * 100f);
                //this.transform.parent = null;
                StartCoroutine(waitforScaleAnim());
            }
        }
        IEnumerator waitforScaleAnim()
        {
            yield return new WaitForSeconds(2f);
            this.gameObject.transform.DOScale(Vector3.one,0.2f).SetEase(Ease.Linear);

        }


        public int GetRelatedScrewCount()
        {
            if (relevantScrews == null)
                return 0;
            HashSet<Screw> set = new HashSet<Screw>(relevantScrews);
            return set.Count;
        }

        public int GetActiveScrewCount()
        {
            return activeScrews.Count;
        }
    }
}