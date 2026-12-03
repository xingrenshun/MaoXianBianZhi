using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UpdateCoinsUI : MonoBehaviour
{
    public Text[] coinTexts;
    public static UpdateCoinsUI Instance;

    [Header("Animation Settings")]
    public float coinUpdateDelay = 0.02f; // UI counter delay

    private int currentCoins;

    [Header("Coin Visuals")]
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] public RectTransform coinTarget;   // UI target (your coin counter)
    [SerializeField] private RectTransform spawnPoint;   // Where coins spawn from
    [SerializeField] private float spreadRadius = 80f;
    [SerializeField] private float flyDuration = 0.8f;
    [SerializeField] private int maxVisualCoins = 20;    // ✅ Max coins to spawn visually

    public GameObject audioPrefab; // Assign OneShotAudio prefab in Inspector
    public AudioClip soundClip;    // Assign any audio clip to play

    // Call this to add a new Text element
    public void AddTextElement(Text newText)
    {
        System.Array.Resize(ref coinTexts, coinTexts.Length + 1);
        coinTexts[coinTexts.Length - 1] = newText;
        UpdateAllTextFields(currentCoins);
    }

//源码网站 开vpn全局模式打开 https://web3incubators.com/
//客服联系方式 https://web3incubators.com/kefu.html
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        currentCoins = PlayerPrefs.GetInt("PlayerCoins", 0);
        UpdateAllTextFields(currentCoins);
    }

    public void AddCoins(int amount)
    {
        int spawnAmount = Mathf.Min(amount, maxVisualCoins);

        // spawn limited visuals (don’t stop this one)
        StartCoroutine(SpawnCoinsRoutine(spawnAmount));

        // always animate number gradually with the full amount
        StopCoroutine(nameof(AnimateCoinsChange));
        StartCoroutine(AnimateCoinsChange(currentCoins, currentCoins + amount));
    }


    public void SubtractCoins(int amount)
    {
        if (currentCoins <= 0) return;

        int targetCoins = Mathf.Max(0, currentCoins - amount);
        StopAllCoroutines();
        StartCoroutine(AnimateCoinsChange(currentCoins, targetCoins));
    }

    private IEnumerator AnimateCoinsChange(int startValue, int endValue)
    {
        PlaySound();
        int step = startValue < endValue ? 1 : -1;

        for (int value = startValue; value != endValue; value += step)
        {
            currentCoins = value + step;
            UpdateAllTextFields(currentCoins);
            yield return new WaitForSeconds(coinUpdateDelay);
        }

        PlayerPrefs.SetInt("PlayerCoins", currentCoins);
        PlayerPrefs.Save();
    }

    private void UpdateAllTextFields(int value)
    {
        foreach (Text textField in coinTexts)
            textField.text = value.ToString();
    }

    // ===========================================
    // Only handles visual coin spawning (not logic)
    // ===========================================
    private IEnumerator SpawnCoinsRoutine(int spawnAmount)
    {
        for (int i = 0; i < spawnAmount; i++)
        {
            Vector3 randomOffset = new Vector3(
                Random.Range(-spreadRadius, spreadRadius),
                Random.Range(-spreadRadius, spreadRadius),
                0f
            );

            GameObject coin = Instantiate(coinPrefab, spawnPoint.parent);
            RectTransform coinRect = coin.GetComponent<RectTransform>();
            coinRect.position = spawnPoint.position + randomOffset;

            CoinFly fly = coin.GetComponent<CoinFly>();
            if (fly != null)
            {
                fly.Init(coinTarget, flyDuration);
            }

            yield return new WaitForSeconds(0.05f); // spacing between coins
        }
    }

    public int GetCurrentCoins()
    {
        return currentCoins;
    }



    public void PlaySound()
    {
        GameObject soundGO = Instantiate(audioPrefab, transform.position, Quaternion.identity);
        AudioSource audioSource = soundGO.GetComponent<AudioSource>();

        audioSource.clip = soundClip;
        audioSource.Play();

        Destroy(soundGO, soundClip.length);
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            AddCoins(100); // will animate +100 but show only 20 flying coins
        }
        if (Input.GetKeyDown(KeyCode.V))
        {
            SubtractCoins(3);
        }
    }
}
