using System.Collections;
using UnityEngine;

public class SpawnerCoin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject[] obstacles;
    [SerializeField] private Transform lowPos;
    [SerializeField] private Transform highPos;
    private float timer = 0f;
    [SerializeField] private float spawnRate = 5f;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnRate)
        {
            SpawnCoin();
            timer = 0;
        }
    }

    private void SpawnCoin()
    {
        int index = Random.Range(0, obstacles.Length);
        if (index == 0 || index == 1)
        {
            GameObject obstacle = Instantiate(obstacles[index], lowPos.position, Quaternion.identity);

            StartCoroutine(SpawnAdditionalCoins());
        }

    }

    public void SpawnCoinPowerUp()
    {

        GameObject obstacle = Instantiate(obstacles[0], highPos.position, Quaternion.identity);

        StartCoroutine(SpawnAdditionalCoinsPowerUp());


    }

    private IEnumerator SpawnAdditionalCoins()
    {
        int random = Random.Range(2, 5);
        for (int i = 0; i < random; i++) // Sinh thêm 3 đồng xu
        {
            // Sinh thêm một đồng xu tại vị trí
            int index = Random.Range(0, obstacles.Length);
            if (index == 0 || index == 1)
            {
                Instantiate(obstacles[index], lowPos.position, Quaternion.identity);
            }

            // Đợi một khoảng thời gian trước khi sinh đồng xu tiếp theo
            yield return new WaitForSeconds(0.1f);
        }
    }

    private IEnumerator SpawnAdditionalCoinsPowerUp()
    {
        float endTime = Time.time + 4f; // Tính thời gian kết thúc (sau 5 giây)

        while (Time.time < endTime) // Sinh đồng xu trong vòng 5 giây
        {
            Instantiate(obstacles[0], highPos.position, Quaternion.identity); // Sinh đồng xu
            yield return new WaitForSeconds(0.1f); // Đợi 0.1 giây trước khi sinh đồng xu tiếp theo
        }
    }
}
