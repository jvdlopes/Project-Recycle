using UnityEngine;

public class spawner : MonoBehaviour
{
    [SerializeField] private GameObject sardineTin;
    [SerializeField] private GameObject cupLid;
    [SerializeField] private GameObject straws;
    [SerializeField] private GameObject sprayPaint;
    [SerializeField] private GameObject paintCan;


    [SerializeField] private GameObject waterBottle;
    [SerializeField] private GameObject can;
    [SerializeField] private GameObject bleachBottle;
    [SerializeField] private GameObject juicebox;
    [SerializeField] private GameObject paperBall;


    [SerializeField] private GameObject pizza;
    [SerializeField] private GameObject coffeeCup;
    [SerializeField] private GameObject bananaPeel;
    [SerializeField] private GameObject dirtyPlate;
    [SerializeField] private GameObject woodenFork;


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
        int rng = Random.Range(0, 5);
        switch (trash)
        {
            case "black_trash":
                switch (rng)
                {
                    case 0:
                        return straws;
                    case 1:
                        return sardineTin;
                    case 2:
                        return sprayPaint;
                    case 3:
                        return cupLid;
                    default:
                        return paintCan;
                }
            case "blue_trash":
                switch (rng)
                {
                    case 0:
                        return waterBottle;
                    case 1:
                        return can;
                    case 2:
                        return juicebox;
                    case 3:
                        return paperBall;
                    default:
                        return bleachBottle;
                }
            case "green_trash":
                switch (rng)
                    {
                        case 0:
                            return pizza;
                        case 1:
                            return bananaPeel;
                        case 2:
                            return dirtyPlate;
                        case 3:
                            return woodenFork;
                        default:
                            return coffeeCup;
                    }
            default:
                return null;
        }
    }
}
