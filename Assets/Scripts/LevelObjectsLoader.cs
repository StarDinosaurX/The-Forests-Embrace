
using UnityEngine;

public class LevelObjectsLoader : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject[] levelThemes;
    public GameObject player;

    private void Start()
    { 
        int level = LevelManager.Instance.currentLevel;

        int levelIndex = level - 1;

        if (levelIndex >= 0 && levelIndex < spawnPoints.Length)
        {
            player.transform.position = spawnPoints[levelIndex].position;
        }

        if (levelIndex >= 0 && levelIndex < levelThemes.Length)
        {
            levelThemes[levelIndex].SetActive(true);
        }
    }
}
