using UnityEngine;

public class spawner : MonoBehaviour
{
    [SerializeField] private GameObject capsule;
    [SerializeField] private GameObject sphere;
    [SerializeField] private GameObject cylinder;
    public void recievetrigger()
    {
        SpawnObject();
    }
    public void SpawnObject()
    {
        int shape = Random.Range(0, 3);
        GameObject objectToSpawn = shape == 0 ? capsule : shape == 1 ? sphere : cylinder;
        string tagToAssign = shape == 0 ? "green_trash" : shape == 1 ? "blue_trash" : "black_trash";

        if (objectToSpawn == null)
        {
            Debug.LogError("Assign an object to spawn in the Inspector.", this);
            return;
        }

        GameObject spawnedObject = Instantiate(objectToSpawn, transform.position, transform.rotation);
        spawnedObject.tag = tagToAssign;
    }
}
