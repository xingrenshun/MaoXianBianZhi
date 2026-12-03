using UnityEngine;
using DG.Tweening;

//源码网站 开vpn全局模式打开 https://web3incubators.com/
//客服联系方式 https://web3incubators.com/kefu.html
public class CoinFly : MonoBehaviour
{
    private Transform target;
    private float moveDuration;
    private Ease moveEase;

    public GameObject audioPrefab; // Assign OneShotAudio prefab in Inspector
    public AudioClip soundClip;    // Assign any audio clip to play

    public void Init(Transform target, float moveDuration = 0.8f, Ease moveEase = Ease.InBack)
    {
        this.target = target;
        this.moveDuration = moveDuration;
        this.moveEase = moveEase;
        PlaySound();
        Animate();
    }

    private void Animate()
    {
        // Optional: little scale pop
        transform.localScale = Vector3.zero;
        transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack);

        // Fly to target
        transform.DOMove(target.position, moveDuration)
            .SetEase(moveEase)
            .OnComplete(() => Destroy(gameObject));
    }

    public void PlaySound()
    {
        GameObject soundGO = Instantiate(audioPrefab, transform.position, Quaternion.identity);
        AudioSource audioSource = soundGO.GetComponent<AudioSource>();
        audioSource.pitch = 1.2f;
        audioSource.clip = soundClip;
        audioSource.Play();

        Destroy(soundGO, soundClip.length);
    }

}
