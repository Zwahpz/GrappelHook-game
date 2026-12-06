using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;


public class GameManager : MonoBehaviour
{
    
    public static GameManager Instance { get; private set; }

    [SerializeField] TMP_Text timerText;     // timer
    [SerializeField] TMP_Text counterText;   // coin counter
    [SerializeField] TMP_Text finishText;    // Complition text

    int total;
    int collected;
    float time;
    bool finished;

    const string BestTimeKey = "BestTime";   // Highscore
    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // finds how many coins there are 
        total = FindObjectsByType<Collectible>(FindObjectsSortMode.None).Length;
        finishText.gameObject.SetActive(false);
        UpdateCounter();
    }

    void Update()
    {
        if (!finished)
        {
            time += Time.deltaTime;   
            timerText.text = FormatTime(time);
        }

        // The R key restarts
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            Restart();
    }

    // Is called when a coin is collected 
    public void Collect()
    {
        if (finished) return;

        collected++;
        UpdateCounter();

        if (collected >= total) Finish();
    }

    void Finish()
    {
        finished = true;

        // loades the best time, is just a big number if there isent one yet 
        float best = PlayerPrefs.GetFloat(BestTimeKey, float.MaxValue);
        bool newBest = time < best;

        if (newBest)
        {
            best = time;
            PlayerPrefs.SetFloat(BestTimeKey, best);
            PlayerPrefs.Save();
        }

        finishText.text = "Finished!\n"
                        + "Time: " + FormatTime(time) + "\n"
                        + (newBest ? "New best time!" : "Best: " + FormatTime(best)) + "\n\n"
                        + "Press R to restart";
        finishText.gameObject.SetActive(true);
    }

    void UpdateCounter()
    {
        counterText.text = "Coins: " + collected + "/" + total;
    }

    // Turns 75.5 seconds into "1:15.50"
    string FormatTime(float t)
    {
        int minutes = (int)(t / 60f);
        float seconds = t % 60f;
        return minutes + ":" + seconds.ToString("00.00");
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
