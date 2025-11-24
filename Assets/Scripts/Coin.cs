using UnityEngine;

public class Coin : MonoBehaviour
{
    public float leftBoundary = -10f;
    private Animator anim;

    // Update is called once per frame
    void Update()
    {
        MoverCoin();
    }
    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void MoverCoin()
    {
        transform.position += Vector3.left * GameManager.instance.GetGameSpeed() * Time.deltaTime;
        if (transform.position.x < leftBoundary)
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            AudioManager.instance.PlayColletingCoin();
            anim.SetBool("IsCollected", true);
           
            GameManager.instance.score +=10;
        }
    }
}
