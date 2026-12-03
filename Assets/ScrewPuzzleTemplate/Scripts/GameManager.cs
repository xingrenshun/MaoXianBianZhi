using UnityEngine;

namespace ScrewPuzzleTemplate
{
    // this will live throughout the game, to manage some global states
    // you can add any logic that is not level specific here.
    public class GameManager : Singleton<GameManager>
    {
        [SerializeField] GameObject anyDialogPrefab;
        public GameObject GameCanvas;
        public GameObject ParticleScrew;


        public Material FadedYellowMat;
        public Material FadedGreenMat;
        public Material FadedRedwMat;
        public Material FadedPurpleMat;
        public Material FadedBlueMat;
        public Material FadedGreywMat;
        public Material FadedBrownMat;
        public Material FadedOrangeMat;
        public Material FadedPinkMat;

        public ScrewColorHelper screwColorHelper;

        protected override void Awake()
        {
            DontDestroyOnLoad(gameObject);
            base.Awake();
        }

        // a helper function to show a message
        public void ShowMessage(string message)
        {
            //var canvas = GameObject.FindGameObjectWithTag("CanvasUI");
            var dialog = Instantiate(anyDialogPrefab, GameCanvas.transform);
            dialog.GetComponent<AnyDialog>().InitMessage(message);
        }

        public void OnLevelComplete()
        {
            ShowMessage("Level Complete!");
            // You can record the progress so far, and load the next level here
        }



        public Material GetMappingMaterialFaded(MyColor color)
        {
            if (color == MyColor.YELLOW)
                return FadedYellowMat;
            else if (color == MyColor.GREEN)
                return FadedGreenMat;
            else if (color == MyColor.RED)
                return FadedRedwMat;
            else if (color == MyColor.PURPLE)
                return FadedPurpleMat;
            else if (color == MyColor.BLUE)
                return FadedBlueMat;
            else if (color == MyColor.GRAY)
                return FadedGreywMat;
            else if (color == MyColor.BROWN)
                return FadedBrownMat;
            else if (color == MyColor.ORANGE)
                return FadedOrangeMat;
            else if (color == MyColor.PINK)
                return FadedPinkMat;

            return null;
        }
    }
}
