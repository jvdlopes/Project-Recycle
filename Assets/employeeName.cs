using UnityEngine;
using TMPro;

public class employeeName : MonoBehaviour
{
    [SerializeField] private TMP_Text employeeNameText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SetName()
    {
        employeeNameText.text = "You!!!"; 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
