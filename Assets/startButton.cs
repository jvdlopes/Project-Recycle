using UnityEngine;

public class startButton : MonoBehaviour
{
    [SerializeField] private Canvas canvasToHide;
    [SerializeField] private ScoreManager scoreManager;

    public void HideMenu()
    {
        if (canvasToHide == null)
        {
            Debug.LogError("Assign a Canvas to the Start Button's Canvas To Hide field.", this);
            return;
        }

        canvasToHide.gameObject.SetActive(false);
        if (scoreManager == null)
        {
            Debug.LogError("Assign a ScoreManager to the Start Button's Score Manager field.", this);
            return;
        }

        scoreManager.StartGame();
    }

    public void ShowMenu()
    {
        canvasToHide.gameObject.SetActive(true);
    }

    void Update()
    {
        
    }
}
