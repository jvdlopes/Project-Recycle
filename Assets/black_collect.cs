using NUnit.Framework.Internal;
using UnityEngine;

public class black_collect : MonoBehaviour
{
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
        if (other.CompareTag("black_trash"))
        {
            Destroy(other.gameObject);
            ScoreManager.AddPoint();
        }
    }
}
