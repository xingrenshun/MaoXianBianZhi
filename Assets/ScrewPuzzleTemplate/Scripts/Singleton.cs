using UnityEngine;

namespace ScrewPuzzleTemplate
{
    // A handy singleton class that can be used for any MonoBehaviour to define the class as a singleton
    public class Singleton<T> : MonoBehaviour where T : Singleton<T>
    {
        private static T instance;
        public static T Instance { get { return instance; } }

        protected virtual void Awake()
        {
            if (instance != null && gameObject != null)
            {
                Destroy(gameObject);
            }
            else
            {
                instance = (T)this;
            }
        }
    }
}