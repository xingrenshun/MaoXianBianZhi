using UnityEngine;

namespace ScrewPuzzleTemplate
{
    // This is a nice helper class to validate the level object setup.
    // It will print those level objects which do not have any screws set.
    public class ValidationHelper : MonoBehaviour
    {
        [SerializeField] private Transform worldParentObj;

        public void CheckValidation()
        {
            var comps = worldParentObj.GetComponentsInChildren(typeof(LevelObject));
            foreach (var comp in comps)
            {
                var levelObj = comp as LevelObject;
                if (levelObj != null)
                {
                    var rb = levelObj.GetComponent<Rigidbody>();
                    if (rb == null || !rb.isKinematic)
                    {
                        Debug.Log(levelObj.name + " is not set correctly: need rigidbody or rigidbody non kinematic");
                    }

                    if (levelObj.GetRelatedScrewCount() == 0)
                    {
                        Debug.Log(levelObj.name + " is not set correctly: no relevant screws");
                    }
                }
            }

            Debug.Log("Validation check completed");
        }
    }
}