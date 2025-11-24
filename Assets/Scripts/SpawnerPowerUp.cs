using UnityEngine;

public class SpawnerPowerUp : MonoBehaviour
{
    [SerializeField] private GameObject[] obstacles;
    [SerializeField] private Transform lowPos;
    private float timer = 0f;
    [SerializeField] private float spawnRate = 20f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnRate)
        {
            SpawnPowerUp();
            timer = 0;
        }
    }

    private void SpawnPowerUp()
    {
        int index = Random.Range(0, obstacles.Length);
        GameObject obstacle = Instantiate(obstacles[index], lowPos.position, Quaternion.identity);

    }
}
