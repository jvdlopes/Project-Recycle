using NUnit.Framework.Internal;
using UnityEngine;

public class green_collect : MonoBehaviour
{
    private static readonly string[] TrashTags = { "blue_trash", "black_trash" };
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
        GameObject trash = other.transform.root.gameObject;

        if (trash.CompareTag("green_trash"))
        {
            Destroy(trash);
            ScoreManager.AddPoint();
        }
        else
        {
            foreach (string trashTag in TrashTags)
            {
                if (trash.CompareTag(trashTag))
                {
                    Destroy(trash);
                    ScoreManager.LoseLife();
                    break;
                }
            }
        }
    }
}
