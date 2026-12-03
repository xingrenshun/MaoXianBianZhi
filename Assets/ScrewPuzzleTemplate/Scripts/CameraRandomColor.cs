using UnityEngine;

namespace ScrewPuzzleTemplate
{
    // this gives a random light color background to the scene
    // if you don't need this, just remove this script
    public class CameraRandomColor : MonoBehaviour
    {
        private void Awake()
        {
            Camera cam = GetComponent<Camera>();
            if (cam != null)
            {
                cam.backgroundColor = GetRandomColor();
            }
        }

        private Color GetRandomColor()
        {
            float r = Random.Range(200f / 255f, 1f);
            float g = Random.Range(200f / 255f, 1f);
            float b = Random.Range(200f / 255f, 1f);
            return new Color(r, g, b);
        }
    }
}