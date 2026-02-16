using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject[] characterPrefabs;
    public Transform spawnPoint;

    void Start()
    {
        int selected = PlayerPrefs.GetInt("SelectedCharacter", 0);
        Instantiate(characterPrefabs[selected], spawnPoint.position, Quaternion.identity);
    }
}
