using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public GameObject x2JumpText;
    public GameObject goldFlying;
    public Image timer_linear_image;
    public GameObject timebar;
    private float time_remaining;
    public float max_time = 5.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (time_remaining > 0)
        {
            time_remaining -= Time.deltaTime;
            timer_linear_image.fillAmount = time_remaining / max_time;
        }
        else { timebar.SetActive(false); }
    }

    public void setTime()
    {
        time_remaining = max_time;
        timebar.SetActive(true);
    }

    public void Displayx2JumpText()
    {
        StartCoroutine(displayText(x2JumpText,1f));
    }

    public void DisplayGoldFlying()
    {
        StartCoroutine(displayText(goldFlying, 1f));
    }
    private IEnumerator displayText(GameObject text,float duration)
    {
        text.SetActive(true);
        yield return new WaitForSeconds(duration);
        text.SetActive(false);
    }
}
