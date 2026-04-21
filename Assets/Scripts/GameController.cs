using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public float enemySpawnRate = 2f;
    float spawnTimer;
    public float spawnDist = 5f;

    public GameObject enemyPrefab;

    int score = 0;

    public TextMeshProUGUI scoreText;
    public GameObject GameOverUI;

    GameObject player;

    bool game_over = false;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        spawnTimer = enemySpawnRate;
        GameOverUI.SetActive(false);
        scoreText.gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnTimer <= 0f)
        {
            SpawnEnemy();
            spawnTimer = enemySpawnRate;
        }
        spawnTimer -= Time.deltaTime;
    }

    public void IncrementScore()
    {
        ++score;
        scoreText.SetText("Score: " + score.ToString());
    }


    public void EndGame()
    {
        if (!game_over)
        {
            GameOverUI.SetActive(true);
            scoreText.gameObject.SetActive(false);

            TextMeshProUGUI gameOverText = GameOverUI.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
            gameOverText.SetText("Game Over!\n\nScore: " + score.ToString());

            player.GetComponent<PlayerController>().enable_movement = false;

            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.Confined;
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }


    public void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


    void SpawnEnemy()
    {
        Vector3 spawnDir = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)).normalized;
        Vector3 spawnPos = player.transform.position + (spawnDir * spawnDist);
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}
