using UnityEngine;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;
using Unity.Collections;

public class ScoreManager : MonoBehaviour
{
    private static ScoreManager instance;

    public static int Score { get; private set; }

    [SerializeField] private TMP_Text temp_score;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private spawner spawnerReference;

    private const float CountdownDuration = 30f;
    private float timeRemaining;
    private int displayedSeconds = -1;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.LogError("Only one ScoreManager can be active.", this);
            enabled = false;
            return;
        }

        instance = this;
        Score = 0;
        for(int x=0; x<=2; x++)
        {
            TriggerSpawn();
        }
        timeRemaining = CountdownDuration;
        UpdateScoreText();
        if (timerText == null)
        {
            Debug.LogError("Assign the timer TextMeshPro object to Score Manager's Timer Text field.", this);
        }
        else
        {
            UpdateTimerText();
        }
    }

    private void Update()
    {
        if (timeRemaining <= 0f)
        {
            ClearTrash();
            return;
        }

        timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
        UpdateTimerText();
    }

    public static void AddPoint()
    {
        if (instance == null)
        {
            Debug.LogError("Add a ScoreManager component to the scene before adding points.");
            return;
        }

        if (instance.timeRemaining <= 0f)
        {
            return;
        }

        Score++;
        instance.UpdateScoreText();
        instance.TriggerSpawn();
    }

    private void UpdateScoreText()
    {
        if (temp_score == null)
        {
            Debug.LogError("Assign the score TextMeshPro object to Score Manager's Temp Score field.", this);
            return;
        }

        temp_score.text = "Current Score: " + Score;
    }

    private void UpdateTimerText()
    {
        int secondsRemaining = Mathf.CeilToInt(timeRemaining);
        if (secondsRemaining == displayedSeconds)
        {
            return;
        }

        displayedSeconds = secondsRemaining;
        timerText.text = "Time: " + secondsRemaining;
    }

    public void TriggerSpawn()
    {
        if (spawnerReference == null)
        {
            Debug.LogError("Assign a Spawner component to Score Manager's Spawner Reference field.", this);
            return;
        }

        spawnerReference.SpawnObject();
    }

    public static void ClearTrash()
    {
        string[] trashTags = { "blue_trash", "black_trash", "green_trash" };
        foreach (string trashTag in trashTags)
        {
            GameObject[] trashObjects = GameObject.FindGameObjectsWithTag(trashTag);
            foreach (GameObject trashObject in trashObjects)
            {
                Destroy(trashObject);
            }
        }
    }
}