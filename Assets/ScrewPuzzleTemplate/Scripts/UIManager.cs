using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace ScrewPuzzleTemplate
{
    // a tiny script to handle some of the UI logic
    public class UIManager : MonoBehaviour
    {
        [SerializeField]
        private GameObject losePopupPrefab;
        [SerializeField]
        private TextMeshProUGUI screwCntText;

        public Text LevelNoText;

        private void Start()
        {
            ScrewGameManager.Instance.OnGameResult += OnGameResult;
            ScrewGameManager.Instance.OnScrewNumberUpdate += HandleOnScrewNumberUpdate;
            HandleOnScrewNumberUpdate(this, ScrewGameManager.Instance.GetScrewLeftCnt());
            setlevelNumtext();
        }

        private void OnGameResult(object sender, bool e)
        {
            if (e == true)
            {
                // win
                GameManager.Instance.OnLevelComplete();
            }
            else
            {
                // lose
                OpenPopUp(losePopupPrefab);
            }
        }

        private void OpenPopUp(GameObject popupPrefab)
        {
            var canvas = GameManager.Instance.GameCanvas;
            var popup = Instantiate(popupPrefab, canvas.transform);
        }

        private void HandleOnScrewNumberUpdate(object sender, int screwLeftCnt)
        {
            screwCntText.text = "剩余螺丝：" + screwLeftCnt.ToString();
        }

        public void setlevelNumtext()
        {
            //ScrewGameLevelManager.instance.setleveltext(ScrewGameLevelManager.instance.GetCurrentLevel());
            LevelNoText.text = "第 " + (ScrewGameLevelManager.instance.GetCurrentLevel() + 1).ToString() + " 关";
        }

    public void gotohome()
    {
        PlayerPrefs.SetInt("PlayAppOpen", 1);

        UserInteractions.instance.gameObject.SetActive(false);
        LoadingScript.Instance.LoadScene("MainMenu");
    }
    }

}
