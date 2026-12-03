namespace ScrewPuzzleTemplate
{
    // A wrapper class where you can impelement your own nice vibration for mobile
    public class VibrationManager : Singleton<VibrationManager>
    {
        public void VibrateOnScrewRemoved()
        {
            // add the vibration you want when the screw is removed from the model
            HapticManager.Instance.PlayHaptic(HapticManager.HapticType.Success);
        }

        public void VibrateOnScrewBlocked()
        {
            // add the vibration you want when the screw is blocked by objects thus cannot be removed
            HapticManager.Instance.PlayHaptic(HapticManager.HapticType.Failure);

        }

        public void VibrateOnScrewInserted()
        {
            // add the vibration you want when the screw is inserted into the box or free spot (in the UI)
            HapticManager.Instance.PlayHaptic(HapticManager.HapticType.Heavy);

        }
    }
}