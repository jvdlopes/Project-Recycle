using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;
using Unity.Collections;

public class ScoreManager : MonoBehaviour
{
    private static readonly string[] TrashTags = { "blue_trash", "black_trash", "green_trash" };
    private static ScoreManager instance;

    public static int Score { get; private set; }
    public static int BestScore { get; private set; }
    public static int Lives { get; private set; }
    // public static int BestScore = 0;

    [SerializeField] private TMP_Text temp_score;
    [SerializeField] private TMP_Text best_score;
    [SerializeField] private TMP_Text lives_counter;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private spawner spawnerReference;
    [SerializeField] private startButton startButton;
    [SerializeField] private employeeName employeeNameReference;

    private const float CountdownDuration = 30f;
    private float timeRemaining;
    private int displayedSeconds = -1;
    private bool gameStarted = false;
    private int spawnCount = 3;
    private bool spawnCheckPending;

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
        BestScore = 0;
        Lives = 0;
        timeRemaining = 0f;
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
        if (gameStarted)
        {
            timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
            UpdateTimerText();  
            if (timeRemaining <= 0f)
            {
                gameStarted = false;
                ClearTrash();
                if(BestScore >= 10)
                {
                    instance.employeeNameReference.SetName();
                }
                startButton.ShowMenu(score: Score, lives: Lives, bestScore: BestScore);
            }
        }
        else
        {
            // return;
            ClearTrash();
            timeRemaining = 0;
            UpdateTimerText();
            // startButton.ShowMenu();
        }
    }

    public void StartGame()
    {
        timeRemaining = CountdownDuration;
        Score = 0;
        spawnCount = 3;
        Lives = 3;
        UpdateLivesText();
        UpdateScoreText();
        UpdateTimerText();
        gameStarted = true;
        TriggerSpawn();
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
        BestScore = Mathf.Max(Score, BestScore);
        instance.UpdateScoreText();
        instance.QueueSpawnIfNoTrash();
    }

    public static void LoseLife()
    {
        if (instance == null)
        {
            Debug.LogError("Add a ScoreManager component to the scene before losing lives.");
            return;
        }

        Lives--;
        instance.UpdateLivesText();

        if (Lives == 0)
        {
            instance.gameStarted = false;
            ClearTrash();
            if (instance.startButton == null)
            {
                Debug.LogError("Assign a Start Button component to Score Manager's Start Button field.", instance);
                return;
            }
            if(BestScore >= 10)
            {
                instance.employeeNameReference.SetName();
            }
            instance.startButton.ShowMenu(score: Score, lives: Lives, bestScore: BestScore);
            return;
        }
        instance.QueueSpawnIfNoTrash();
    }

    private void UpdateScoreText()
    {
        if (temp_score == null)
        {
            Debug.LogError("Assign the score TextMeshPro object to Score Manager's Temp Score field.", this);
            return;
        }

        if (best_score == null)
        {
            Debug.LogError("Assign the score TextMeshPro object to Score Manager's Best Score field.", this);
            return;
        }

        temp_score.text = "Current Score: " + Score;
        best_score.text = "Best Score: " + BestScore;
    }

    private void UpdateLivesText()
    {
        if (lives_counter == null)
        {
            Debug.LogError("Assign the lives TextMeshPro object to Score Manager's Lives Counter field.", this);
            return;
        }

        lives_counter.text = "Lives: " + Lives;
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

        for (int i = 0; i < spawnCount; i++)
        {
            spawnerReference.SpawnObject();
        }

        spawnCount++;
    }

    public static void ClearTrash()
    {
        foreach (string trashTag in TrashTags)
        {
            GameObject[] trashObjects = GameObject.FindGameObjectsWithTag(trashTag);
            foreach (GameObject trashObject in trashObjects)
            {
                Destroy(trashObject);
            }
        }
    }

    private static bool HasTrash()
    {
        foreach (string trashTag in TrashTags)
        {
            if (GameObject.FindGameObjectsWithTag(trashTag).Length > 0)
            {
                return true;
            }
        }

        return false;
    }

    private void QueueSpawnIfNoTrash()
    {
        if (spawnCheckPending)
        {
            return;
        }

        spawnCheckPending = true;
        StartCoroutine(SpawnIfNoTrashRemains());
    }

    private IEnumerator SpawnIfNoTrashRemains()
    {
        yield return null;
        spawnCheckPending = false;

        if (timeRemaining > 0f && !HasTrash())
        {
            TriggerSpawn();
        }
    }
}