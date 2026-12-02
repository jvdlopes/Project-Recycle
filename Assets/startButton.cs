using UnityEngine;
using TMPro;

public class startButton : MonoBehaviour
{
    [SerializeField] private Canvas canvasToHide;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private ScoreManager scoreManager;

    public void HideMenu()
    {
        canvasToHide.gameObject.SetActive(false);
        scoreManager.StartGame();
    }

    public void ShowMenu(int score, int lives, int bestScore)
    {
        if (bestScore >= 10)
        {
            resultText.text = $"You scored {score} points!\nYou made {3 - lives} mistakes\nYour best score is {bestScore} points!\nYou are the employee of the month!";
        }
        else
        {
            resultText.text = $"You scored {score} points!\nYou made {3 - lives} mistakes\nYour best score is {bestScore} points!";
        }
        canvasToHide.gameObject.SetActive(true);
    }

    void Awake()
    {
        canvasToHide.gameObject.SetActive(false);
    }
}
