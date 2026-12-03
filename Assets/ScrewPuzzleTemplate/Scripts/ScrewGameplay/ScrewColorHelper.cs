using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace ScrewPuzzleTemplate
{
    // this is a really nice helper where you can:
    // 1. Define some colors, and automatically randomly assign the colors to all screws in current scene.
    // 2. Get analysis of the screw color states. You can manually adjust the colors to make every color count % 3 == 0
    public class ScrewColorHelper : MonoBehaviour
    {
        public Material yellowMat;
        public Material greenMat;
        public Material redMat;
        public Material purpleMat;
        public Material blueMat;
        public Material grayMat;
        public Material brownMat;
        public Material orangeMat;
        public Material pinkMat;

        public List<MyColor> autoAssignColors;

        public Material lineyellowMat;
        public Material linegreenMat;
        public Material lineredMat;
        public Material linepurpleMat;
        public Material lineblueMat;
        public Material linegrayMat;
        public Material linebrownMat;
        public Material lineorangeMat;
        public Material linepinkMat;


        //public Material knotYellowMat;
        //public Material knotGreenMat;
        //public Material knotRedMat;
        //public Material knotPurpleMat;
        //public Material knotBlueMat;
        //public Material knotGrayMat;
        //public Material knotBrownMat;
        //public Material knotOrangeMat;
        //public Material knotPinkMat;




        public Material GetMappingMaterial(MyColor color)
        {
            if (color == MyColor.YELLOW)
                return yellowMat;
            else if (color == MyColor.GREEN)
                return greenMat;
            else if (color == MyColor.RED)
                return redMat;
            else if (color == MyColor.PURPLE)
                return purpleMat;
            else if (color == MyColor.BLUE)
                return blueMat;
            else if (color == MyColor.GRAY)
                return grayMat;
            else if (color == MyColor.BROWN)
                return brownMat;
            else if (color == MyColor.ORANGE)
                return orangeMat;
            else if (color == MyColor.PINK)
                return pinkMat;

            return null;
        }


        public Material GetMappingMaterialLine(MyColor color)
        {
            if (color == MyColor.YELLOW)
                return lineyellowMat;
            else if (color == MyColor.GREEN)
                return linegreenMat;
            else if (color == MyColor.RED)
                return lineredMat;
            else if (color == MyColor.PURPLE)
                return linepurpleMat;
            else if (color == MyColor.BLUE)
                return lineblueMat;
            else if (color == MyColor.GRAY)
                return linegrayMat;
            else if (color == MyColor.BROWN)
                return linebrownMat;
            else if (color == MyColor.ORANGE)
                return lineorangeMat;
            else if (color == MyColor.PINK)
                return linepinkMat;

            return null;
        }



        //public Material GetMappingMaterialKnot(MyColor color)
        //{
        //    if (color == MyColor.YELLOW)
        //        return knotYellowMat;
        //    else if (color == MyColor.GREEN)
        //        return knotGreenMat;
        //    else if (color == MyColor.RED)
        //        return knotRedMat;
        //    else if (color == MyColor.PURPLE)
        //        return knotPurpleMat;
        //    else if (color == MyColor.BLUE)
        //        return knotBlueMat;
        //    else if (color == MyColor.GRAY)
        //        return knotGrayMat;
        //    else if (color == MyColor.BROWN)
        //        return knotBrownMat;
        //    else if (color == MyColor.ORANGE)
        //        return knotOrangeMat;
        //    else if (color == MyColor.PINK)
        //        return knotPinkMat;

        //    return null;
        //}

        public (Dictionary<MyColor, int>, int) GetScrewCntSummary()
        {
            var dic = new Dictionary<MyColor, int>();
            var objs = GameObject.FindGameObjectsWithTag("Screw");
            int cnt = 0;
            foreach (var obj in objs)
            {
                var screw = obj.GetComponent<Screw>();
                if (screw != null)
                {
                    if (dic.ContainsKey(screw.ScrewColor))
                    {
                        dic[screw.ScrewColor]++;
                    }
                    else
                    {
                        dic[screw.ScrewColor] = 1;
                    }

                    cnt++;
                }
            }

            return (dic, cnt);
        }

        // this gets color - realistic (at least one screw of this color is accessible)
        public HashSet<MyColor> GetScrewColorRealistic()
        {
            var hashSet = new HashSet<MyColor>();
            var objs = GameObject.FindGameObjectsWithTag("Screw");
            foreach (var obj in objs)
            {
                var screw = obj.GetComponent<Screw>();
                if (screw != null)
                {
                    // skip if no need
                    if (hashSet.Contains(screw.ScrewColor))
                        continue;

                    if (!screw.IsBlockedByObject())
                        hashSet.Add(screw.ScrewColor);
                }
            }

            return hashSet;
        }

        public void DebugPrintScrewCount()
        {
#if UNITY_EDITOR
            ClearConsole();
#endif
            var (dic, cnt) = GetScrewCntSummary();
            // debug print for level design
            bool isTriple = cnt % 3 == 0;
            Debug.Log($"Total screw count: {cnt}, isTripe: {isTriple}");
            foreach (var kv in dic)
            {
                bool colorIsTriple = kv.Value % 3 == 0;
                Debug.Log($"{kv.Key.ToString()}: {kv.Value}, isTriple: {colorIsTriple}");
            }
        }

        public void AutoRandomAssignColor()
        {
            const int MAX_ATTEMPTS = 100;
            var objs = GameObject.FindGameObjectsWithTag("Screw");
            int screwCount = objs.Length;

            if (autoAssignColors == null || autoAssignColors.Count == 0)
            {
                Debug.LogError("❌ autoAssignColors list is empty.");
                return;
            }

            if (screwCount % 3 != 0)
            {
                Debug.LogError($"❌ Total screw count ({screwCount}) is not divisible by 3. Cannot meet the rule.");
                return;
            }

            for (int attempt = 0; attempt < MAX_ATTEMPTS; attempt++)
            {
                Dictionary<MyColor, int> colorCounts = new Dictionary<MyColor, int>();

                foreach (var obj in objs)
                {
                    var screw = obj.GetComponent<Screw>();
                    if (screw == null) continue;
                    int rand = Random.Range(0, autoAssignColors.Count);
                    MyColor randomColor = autoAssignColors[rand];
                    screw.ScrewColor = randomColor;
                    screw.mycurrentLineRenderer.material = GetMappingMaterialLine(autoAssignColors[rand]);

                    if (colorCounts.ContainsKey(randomColor))
                        colorCounts[randomColor]++;
                    else
                        colorCounts[randomColor] = 1;
                }

                // Check if all color counts are % 3 == 0
                bool allValid = true;
                foreach (var count in colorCounts.Values)
                {
                    if (count % 3 != 0)
                    {
                        allValid = false;
                        break;
                    }
                }

                if (allValid)
                {
                    Debug.Log($"✅ Found valid color assignment on attempt {attempt + 1}.");
                    DebugPrintScrewCount();
                    return;
                }
            }

            Debug.LogWarning("⚠️ Could not find a valid color assignment after multiple attempts.");
        }


#if UNITY_EDITOR
        private void ClearConsole()
    {
        var logEntries = System.Type.GetType("UnityEditor.LogEntries, UnityEditor.dll");
        var clearMethod = logEntries.GetMethod("Clear", BindingFlags.Static | BindingFlags.Public);
        clearMethod.Invoke(null, null);
    }
#endif

    }

}