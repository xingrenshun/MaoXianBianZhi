using Solo.MOST_IN_ONE;
using UnityEngine;
//using MoreMountains.NiceVibrations;

public class HapticManager : SingletonDoNotDestroy<HapticManager>
{
    public enum HapticType
    {
        Light,
        Medium,
        Heavy,
        Success,
        Warning,
        Failure,
        Rigid,
        Soft,
        Selection,
        Custom
    }

    [Tooltip("Used only for Custom vibration")]
    public float customIntensity = 0.5f; // 0 to 1
    public float customSharpness = 0.5f; // 0 to 1

    public void PlayHaptic(HapticType type)
    {
        if (PlayerPrefs.GetInt("vibrate", 1) != 1)
        {
            return;
        }
        switch (type)
        {
            case HapticType.Light:
                Most_HapticFeedback.Generate(Most_HapticFeedback.HapticTypes.LightImpact);

                //MMVibrationManager.Haptic(HapticTypes.LightImpact);
                break;
            case HapticType.Medium:
                Most_HapticFeedback.Generate(Most_HapticFeedback.HapticTypes.MediumImpact);

                //MMVibrationManager.Haptic(HapticTypes.MediumImpact);
                break;
            case HapticType.Heavy:
                //MMVibrationManager.Haptic(HapticTypes.HeavyImpact);
                Most_HapticFeedback.Generate(Most_HapticFeedback.HapticTypes.HeavyImpact);

                break;
            case HapticType.Success:
                //MMVibrationManager.Haptic(HapticTypes.Success);
                Most_HapticFeedback.Generate(Most_HapticFeedback.HapticTypes.Success);

                break;
            case HapticType.Warning:
                //MMVibrationManager.Haptic(HapticTypes.Warning);
                Most_HapticFeedback.Generate(Most_HapticFeedback.HapticTypes.Warning);

                break;
            case HapticType.Failure:
                //MMVibrationManager.Haptic(HapticTypes.Failure);
                Most_HapticFeedback.Generate(Most_HapticFeedback.HapticTypes.Failure);

                break;
            case HapticType.Rigid:
                //MMVibrationManager.Haptic(HapticTypes.RigidImpact);
                Most_HapticFeedback.Generate(Most_HapticFeedback.HapticTypes.RigidImpact);

                break;
            case HapticType.Soft:
                //MMVibrationManager.Haptic(HapticTypes.SoftImpact);
                Most_HapticFeedback.Generate(Most_HapticFeedback.HapticTypes.SoftImpact);

                break;
            case HapticType.Selection:
                //MMVibrationManager.Haptic(HapticTypes.Selection);
                Most_HapticFeedback.Generate(Most_HapticFeedback.HapticTypes.Selection);

                break;
            case HapticType.Custom:
                PlayCustomVibration();
                break;
        }
    }

    private void PlayCustomVibration()
    {
        Most_HapticFeedback.Generate(Most_HapticFeedback.HapticTypes.MediumImpact);

        //MMVibrationManager.TransientHaptic(customIntensity, customSharpness, true);
    }
}
