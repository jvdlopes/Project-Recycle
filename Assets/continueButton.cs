using UnityEngine;
using TMPro;

public class continueButton : MonoBehaviour
{
    [SerializeField] private Canvas canvasToHide;
    [SerializeField] private TMP_Text storyText;
    [SerializeField] private ScoreManager scoreManager;
    public static int PageIndex { get; private set; }

    public void Awake()
    {
        PageIndex = 0;
        UpdateText();
    }

    public void HideMenu()
    {
        canvasToHide.gameObject.SetActive(false);
    }

    public void Continue()
    {
        PageIndex++;
        UpdateText();
    }

    public void UpdateText()
    {
        switch (PageIndex)
        {
            case 0:
                storyText.text = "Hello! \nWelcome to your new job as a trash collector! \nYour goal is to sort the trash into the correct bins.";
                break;
            case 1:
                storyText.text = "In front of you, you'll see three bins: a blue bin for recyclables, a black bin for general waste, and a green bin for compostable items.";
                break;
            case 2:
                storyText.text = "Behind you is a pipe that will drop trash items.\nGarbage will come in increasing waves, but a new wave will only start when you have sorted all the trash from the previous wave.";
                break;
            case 3:
                storyText.text = "You need to be quick and accurate, you only have 30 seconds to sort as much trash as you can. If you make 3 mistakes, the game will end.";
                break;
            case 4:
                storyText.text = "Your goal is to get the highest score possible! You could maybe even become employee of the month if you can sort over 25 items!\nGood luck!";
                break;
            case 5:
                storyText.text = "Now get out there and start sorting!";
                break;
            default:
                HideMenu();
                scoreManager.StartGame();
                break;
        }
    }
}
