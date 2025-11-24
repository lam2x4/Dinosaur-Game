using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private float gameSpeed = 5f;
    [SerializeField]
    private float speedIncrease = 0.15f;
    [SerializeField]
    private TextMeshProUGUI scoreText;
    [SerializeField]
    private TextMeshProUGUI highScoreText;

    public float score = 0;
    [SerializeField]
    private GameObject scoreTextObject;
    [SerializeField]
    private GameObject gameStartMess;
    [SerializeField]
    private GameObject gameOverMess;
    private bool isGameOver = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    // References
    public float GetGameSpeed()
    {
        return gameSpeed;
    }

    // Start is called once before the first execution of Update
    void Start()
    {
        StartGame();
        UpdateHighScore();
    }

    // Update is called once per frame
    void Update()
    {
        HandleStartGameInput();
        if (!isGameOver)
        {
            UpdateGameSpeed();
            UpdateScore();    

        }
        CheckHighScore();

    }

    private void UpdateGameSpeed()
    {
        gameSpeed += Time.deltaTime * speedIncrease;
    }
    private void UpdateScore()
    {
        score += Time.deltaTime * 10;
        scoreText.text = "Score: " + Mathf.FloorToInt(score);
        
    }

    private void CheckHighScore()
    {
        if (score > PlayerPrefs.GetFloat("HighScore", 0))
        {
            PlayerPrefs.SetFloat("HighScore", score);
        }
    }

    private void UpdateHighScore()
    {

        highScoreText.text = "HighScore: " + Mathf.FloorToInt(PlayerPrefs.GetFloat("HighScore", score));

    }
    private void StartGame()
    {
        Time.timeScale = 0;
        scoreTextObject.SetActive(false);
        gameStartMess.SetActive(true);
        gameOverMess.SetActive(false);
    }

    // References
    private void HandleStartGameInput()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            Time.timeScale = 1;
            scoreTextObject.SetActive(true);
            gameStartMess.SetActive(false);
        }
    }
    public void GameOver()
    {
        isGameOver = true;
        gameOverMess.SetActive(true);
        Time.timeScale = 0;
        StartCoroutine(ReloadScene());
    }

    private IEnumerator ReloadScene()
    {
        yield return new WaitForSecondsRealtime(1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


}
