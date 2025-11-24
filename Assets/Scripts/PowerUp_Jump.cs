using System;
using System.Collections;
using UnityEngine;

public class PowerUp_Jump : MonoBehaviour
{
    private float leftBoundary = -10f;
    [SerializeField]
    
    private Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        anim = GetComponent<Animator>();
    }
    void Update()
    {
        MoverCoin();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            anim.SetBool("IsCollected", true);
            Timer timer = GameObject.Find("TimerController").GetComponent<Timer>();
            timer.setTime();
            timer.Displayx2JumpText();
            IncreaseJumping(collision);
          
            
        }
    }

    private void MoverCoin()
    {
        transform.position += Vector3.left * GameManager.instance.GetGameSpeed() * Time.deltaTime;
        if (transform.position.x < leftBoundary)
        {
           
        }
    }

    public void IncreaseJumping(Collider2D other)
    {
        Player pl = other.GetComponent<Player>();
        StartCoroutine(JumpPowerUpForTime(pl, 5f));
    }

    private IEnumerator JumpPowerUpForTime(Player pl, float duration)
    {
        Debug.Log($"JumpPower ");
        pl.JumpPowerUp(22f);
        yield return new WaitForSeconds(duration);
        pl.JumpPowerUp(15f);
        Debug.Log($"JumpPower restored");
        Destroy(gameObject);
    }



}
