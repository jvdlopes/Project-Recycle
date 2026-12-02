using UnityEngine;

public class spawner : MonoBehaviour
{
    [SerializeField] private GameObject capsule;
    [SerializeField] private GameObject coffeeCup;

    [SerializeField] private GameObject sphere;


    [SerializeField] private GameObject cylinder;
    [SerializeField] private GameObject cupLid;


    public void recievetrigger()
    {
        SpawnObject();
    }
    public void SpawnObject()
    {
        int shape = Random.Range(0, 3);

        string tagToAssign = shape == 0 ? "green_trash" : shape == 1 ? "blue_trash" : "black_trash";
        GameObject objectToSpawn = GetPrefabForTrash(tagToAssign);

        if (objectToSpawn == null)
        {
            Debug.LogError($"Could not find a prefab for '{tagToAssign}' trash. Check the tag and assign its prefab in the Inspector.", this);
            return;
        }

        GameObject spawnedObject = Instantiate(objectToSpawn, transform.position, transform.rotation);
        spawnedObject.tag = tagToAssign;
    }

    private GameObject GetPrefabForTrash(string trash)
    {
        int rng = Random.Range(0, 2);
        switch (trash)
        {
            case "green_trash":
                if (rng == 0)
                {
                    return coffeeCup;
                }
                else
                {
                    return capsule;
                }
            case "blue_trash":
                return sphere;
            case "black_trash":
                if (rng == 0)
                {
                    return cylinder;
                }
                else
                {
                    return cupLid;
                }
            default:
                return null;
        }
    }
}
