using NUnit.Framework.Internal;
using UnityEngine;

public class blue_collect : MonoBehaviour
{
    private static readonly string[] TrashTags = { "black_trash", "green_trash" };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("blue_trash"))
        {
            Destroy(other.gameObject);
            ScoreManager.AddPoint();
        }
        else
        {
            foreach (string trashTag in TrashTags)
                {
                    if (other.CompareTag(trashTag))
                    {
                        Destroy(other.gameObject);
                        ScoreManager.LoseLife();
                    }
                }
        }
    }
}
