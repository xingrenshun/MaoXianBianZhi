using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UpdateStarsUI : MonoBehaviour
{
    public Text[] coinTexts;
    public static UpdateStarsUI Instance;

    [Header("Animation Settings")]
    public float coinUpdateDelay = 0.02f; // UI counter delay

    private int currentStars;

    [Header("Coin Visuals")]
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private RectTransform coinTarget;   // UI target (your coin counter)
    [SerializeField] private RectTransform spawnPoint;   // Where coins spawn from
    [SerializeField] private float spreadRadius = 80f;
    [SerializeField] private float flyDuration = 0.8f;
    [SerializeField] private int maxVisualCoins = 20;    // ✅ Max coins to spawn visually


    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        currentStars = PlayerPrefs.GetInt("PlayerStars", 10);
        UpdateAllTextFields(currentStars);
    }

    public void AddCoins(int amount)
    {
        int spawnAmount = Mathf.Min(amount, maxVisualCoins);

        // spawn limited visuals (don’t stop this one)
        StartCoroutine(SpawnCoinsRoutine(spawnAmount));

        // always animate number gradually with the full amount
        StopCoroutine(nameof(AnimateCoinsChange));
        StartCoroutine(AnimateCoinsChange(currentStars, currentStars + amount));
    }


    public void SubtractCoins(int amount)
    {
        if (currentStars <= 0) return;

        int targetCoins = Mathf.Max(0, currentStars - amount);
        StopAllCoroutines();
        StartCoroutine(AnimateCoinsChange(currentStars, targetCoins));
    }

    private IEnumerator AnimateCoinsChange(int startValue, int endValue)
    {
        int step = startValue < endValue ? 1 : -1;

        for (int value = startValue; value != endValue; value += step)
        {
            currentStars = value + step;
            UpdateAllTextFields(currentStars);
            yield return new WaitForSeconds(coinUpdateDelay);
        }

        PlayerPrefs.SetInt("PlayerStars", currentStars);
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

    public int GetCurrentStars()
    {
        return currentStars;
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
