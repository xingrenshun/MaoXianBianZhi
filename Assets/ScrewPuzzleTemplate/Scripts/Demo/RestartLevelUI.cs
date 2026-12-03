using UnityEngine;
using UnityEngine.SceneManagement;

namespace ScrewPuzzleTemplate
{
    public class RestartLevelUI : MonoBehaviour
    {
        public void RestartLevel()
        {
            ScrewGameLevelManager.instance.CompleteLevel();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}