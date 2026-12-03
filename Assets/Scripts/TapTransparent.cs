using UnityEngine;

using System.Collections;

namespace ScrewPuzzleTemplate
{

    public class TapTransparent : MonoBehaviour
    {
        private MeshRenderer currentmesh;


        private Coroutine holdCoroutine;
        private float holdThreshold = 1f; // seconds to trigger faded
        //public Material mat;

        void Start()
        {
            currentmesh = GetComponent<MeshRenderer>();

        }

        void OnMouseDown()
        {
            holdCoroutine = StartCoroutine(HoldCheck());
            //StartCoroutine(ChangeColorAfter1Sec());
        }

        void OnMouseUp()
        {
            // stop hold coroutine if still running
            if (holdCoroutine != null)
            {
                StopCoroutine(holdCoroutine);
                holdCoroutine = null;

                // released before threshold → reset to normal
            }
                currentmesh.material = GameManager.Instance.screwColorHelper.GetMappingMaterial(
                    GetComponent<Screw>().ScrewColor);


            //currentmesh.material = GameManager.Instance.screwColorHelper.GetMappingMaterial(this.GetComponent<Screw>().ScrewColor);

        }

        IEnumerator HoldCheck()
        {
            yield return new WaitForSeconds(holdThreshold);

            // If we reached here, user held long enough → faded material
            currentmesh.material = GameManager.Instance.GetMappingMaterialFaded(
                GetComponent<Screw>().ScrewColor
            );

            holdCoroutine = null; // mark finished
        }

        //IEnumerator ChangeColorAfter1Sec()
        //{
        //    yield return new WaitForSeconds(1f);
        //    currentmesh.material = GameManager.Instance.GetMappingMaterialFaded(this.GetComponent<Screw>().ScrewColor);
        //}
    }
}