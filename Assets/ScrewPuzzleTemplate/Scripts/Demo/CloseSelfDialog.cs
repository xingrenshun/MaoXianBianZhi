using UnityEngine;

namespace ScrewPuzzleTemplate
{
    public class CloseSelfDialog : MonoBehaviour
    {
        public void CloseDialog()
        {
            // Close the dialog
            Destroy(gameObject);
        }
    }
}