using UnityEngine;
using TMPro;

namespace ScrewPuzzleTemplate
{
    // used for example scenes. Display a simple dialog with a text message.
    public class AnyDialog : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI messageText;

        public void InitMessage(string message)
        {
            messageText.text = message;
        }
    }
}