using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class ScrewGameLevelManager : MonoBehaviour
{
    public GameObject[] levels; // Assign level GameObjects in Inspector

    private int totalLevels;
    private int currentLevel;
    public static ScrewGameLevelManager instance;


    public string PrefCurrentLevel = "ScrewGameLevelManager";

    public GameObject audioPrefab; // Assign OneShotAudio prefab in Inspector
    public AudioClip screwOutSound,MovtoBxSound,BoxinSound;    // Assign any audio clip to play

    public Text LevelNo;

    public GameObject CurrentActiveLevel;

    public GameObject FirstCamera;

    void Awake()
    {
        instance = this;
    }

    IEnumerator Start()
    {
        totalLevels = levels.Length;
        currentLevel = PlayerPrefs.GetInt(PrefCurrentLevel, 0);
        //yield return new WaitForSeconds(1f);
        ActivateLevel(currentLevel);

        //MaxAdsManager.Instance.ShowBanner();
        //MaxAdsManager.Instance.HideMrec();


        yield return null;
    }

    public void CompleteLevel()
    {
        // Mark this level as completed
        PlayerPrefs.SetInt("Scre3DGame_" + currentLevel, 1);

        // Decide next level index
        int nextLevel = -1;

        for (int i = 0; i < totalLevels; i++)
        {
            if (PlayerPrefs.GetInt("Scre3DGame_" + i, 0) == 0)
            {
                nextLevel = i;
                break;
            }
        }

        // If all are complete, pick random
        if (nextLevel == -1)
        {
            nextLevel = Random.Range(0, totalLevels);
            Debug.Log("All levels completed. Repeating a random level.");
        }

        // Save next level to PlayerPrefs
        PlayerPrefs.SetInt(PrefCurrentLevel, nextLevel);

        // Reload the same scene
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void ActivateLevel(int levelIndex)
    {
        // Disable all levels
        for (int i = 0; i < levels.Length; i++)
        {
            //levels[i].SetActive(i == levelIndex);
            if (i == levelIndex)
            {
                CurrentActiveLevel= Instantiate(levels[i], Vector3.zero, Quaternion.identity);
                levels[i].gameObject.SetActive(true);
                CurrentActiveLevel = levels[i];
            }
        }

        FirstCamera.SetActive(false);
        Debug.LogError("Activated Level: " + levelIndex);
    }

    public void ResetProgress()
    {
        PlayerPrefs.DeleteAll();
        currentLevel = 0;
        PlayerPrefs.SetInt(PrefCurrentLevel, 0);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Debug.Log("Progress Reset.");
    }

    public int GetCurrentLevel()
    {
        return currentLevel;
    }

  
    public void restartgame()
    {


    }

    public void gotohome()
    {
        //UIInputBlocker.BlockNextClick();

        PlayerPrefs.SetInt("PlayAppOpen", 1);

        //LoadingScript.Instance.LoadScene("MainMenu");
        
    }

    public void PlayScrewOutSound()
    {
        GameObject soundGO = Instantiate(audioPrefab, transform.position, Quaternion.identity);
        AudioSource audioSource = soundGO.GetComponent<AudioSource>();

        audioSource.clip = screwOutSound;
        audioSource.Play();

        Destroy(soundGO, screwOutSound.length);
    }

    public void PlayMovetoBoxSound()
    {
        GameObject soundGO = Instantiate(audioPrefab, transform.position, Quaternion.identity);
        AudioSource audioSource = soundGO.GetComponent<AudioSource>();

        audioSource.clip = MovtoBxSound;
        audioSource.Play();

        Destroy(soundGO, MovtoBxSound.length);
    }
    public void PlayBoxInSound()
    {
        GameObject soundGO = Instantiate(audioPrefab, transform.position, Quaternion.identity);
        AudioSource audioSource = soundGO.GetComponent<AudioSource>();

        audioSource.clip = BoxinSound;
        audioSource.Play();

        Destroy(soundGO, BoxinSound.length);
    }





    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            CompleteLevel();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        }
    }

}