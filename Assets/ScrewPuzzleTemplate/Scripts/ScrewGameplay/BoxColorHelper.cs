using UnityEngine;

namespace ScrewPuzzleTemplate
{
    // a helper class for other scripts to request the sprites by color
    public class BoxColorHelper : MonoBehaviour
    {
        [Header("box color")]
        public Sprite yellowBoxSprite;
        public Sprite greenBoxSprite;
        public Sprite redBoxSprite;
        public Sprite purpleBoxSprite;
        public Sprite blueBoxSprite;
        public Sprite grayBoxSprite;
        public Sprite brownBoxSprite;
        public Sprite orangeBoxSprite;
        public Sprite pinkBoxSprite;

        [Header("screw color")]
        public Sprite yellowScrewSprite;
        public Sprite greenScrewSprite;
        public Sprite redScrewSprite;
        public Sprite purpleScrewSprite;
        public Sprite blueScrewSprite;
        public Sprite grayScrewSprite;
        public Sprite brownScrewSprite;
        public Sprite orangeScrewSprite;
        public Sprite pinkScrewSprite;


        public Material knotYellowMat;
        public Material knotGreenMat;
        public Material knotRedMat;
        public Material knotPurpleMat;
        public Material knotBlueMat;
        public Material knotGrayMat;
        public Material knotBrownMat;
        public Material knotOrangeMat;
        public Material knotPinkMat;

        [Header("Other sprites")]
        public Sprite emptyScrewSprite;
        public Sprite lockedBoxSprite;
        public Sprite emptyBoxSprite;

        public Sprite GetBoxSprite(MyColor color)
        {
            return color switch
            {
                MyColor.YELLOW => yellowBoxSprite,
                MyColor.GREEN => greenBoxSprite,
                MyColor.RED => redBoxSprite,
                MyColor.PURPLE => purpleBoxSprite,
                MyColor.BLUE => blueBoxSprite,
                MyColor.GRAY => grayBoxSprite,
                MyColor.BROWN => brownBoxSprite,
                MyColor.ORANGE => orangeBoxSprite,
                MyColor.PINK => pinkBoxSprite,
                _ => null,
            };
        }

        public Sprite GetScrewSprite(MyColor color)
        {
            return color switch
            {
                MyColor.YELLOW => yellowScrewSprite,
                MyColor.GREEN => greenScrewSprite,
                MyColor.RED => redScrewSprite,
                MyColor.PURPLE => purpleScrewSprite,
                MyColor.BLUE => blueScrewSprite,
                MyColor.GRAY => grayScrewSprite,
                MyColor.BROWN => brownScrewSprite,
                MyColor.ORANGE => orangeScrewSprite,
                MyColor.PINK => pinkScrewSprite,
                _ => null,
            };
        }


        public Material GetMappingMaterialKnot(MyColor color)
        {
            if (color == MyColor.YELLOW)
                return knotYellowMat;
            else if (color == MyColor.GREEN)
                return knotGreenMat;
            else if (color == MyColor.RED)
                return knotRedMat;
            else if (color == MyColor.PURPLE)
                return knotPurpleMat;
            else if (color == MyColor.BLUE)
                return knotBlueMat;
            else if (color == MyColor.GRAY)
                return knotGrayMat;
            else if (color == MyColor.BROWN)
                return knotBrownMat;
            else if (color == MyColor.ORANGE)
                return knotOrangeMat;
            else if (color == MyColor.PINK)
                return knotPinkMat;

            return null;
        }

        public Sprite GetEmptyBoxSprite() => emptyBoxSprite;
        public Sprite GetEmptyScrewHoleSprite() => emptyScrewSprite;
        public Sprite GetLockedBoxSprite() => lockedBoxSprite;
    }
}