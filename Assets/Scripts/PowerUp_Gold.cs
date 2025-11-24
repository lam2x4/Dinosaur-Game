using System.Collections;
using UnityEngine;

public class PowerUp_Gold : MonoBehaviour
{
    private float leftBoundary = -10f;
    [SerializeField]
    private Renderer objectRenderer;
    private Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
    }
    void Update()
    {
        MoverCoin();
    }
    private void MoverCoin()
    {
        transform.position += Vector3.left * GameManager.instance.GetGameSpeed() * Time.deltaTime;
        if (transform.position.x < leftBoundary)
        {

        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            anim.SetBool("IsCollected", true);
            SpawnerCoin spawnerCoin = GameObject.Find("SpawnerCoin").GetComponent<SpawnerCoin>();
            spawnerCoin.SpawnCoinPowerUp();
            Player pl = collision.GetComponent<Player>();
            Timer timer = GameObject.Find("TimerController").GetComponent<Timer>();
            timer.setTime();
            timer.DisplayGoldFlying();
            pl.Fly();
            StartCoroutine(DelayedLanding(pl, 5f));

        }
    }
    private IEnumerator DelayedLanding(Player pl, float delayTime)
    {
        // Chờ trong khoảng thời gian delayTime (5 giây)
        yield return new WaitForSeconds(delayTime);

        // Gọi Landing sau khi chờ
        pl.Landing();
    }
}
