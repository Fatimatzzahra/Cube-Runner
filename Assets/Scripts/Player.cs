using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;


public class Player : MonoBehaviour
{
   public Rigidbody rb;
   public float speed;
   public float maxX;
   public float minX; 
   public TMP_Text ScoreText;  
   public GameObject GameOverPanel;
    public int redCubesCollected = 0;
    public int Score = 0;
    bool IsGameOver = (false);
    public GameObject taptostartPanel;
    bool gameStarted = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;
        IsGameOver = false;
        redCubesCollected = 0;
        GameOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        {
            if (IsGameOver) return;

            if (!gameStarted)
            {
                if (Input.GetMouseButtonDown(0))   // works for mouse click and screen tap
                {
                    StartGame();
                }
                return;   // nothing below runs until the game starts
            }
        transform.position = transform.position + new Vector3(0, 0, 1f) *Time.deltaTime * speed;
        Vector3 playerPos = transform.position;
        playerPos.x = Mathf.Clamp (playerPos.x, minX, maxX);

        if (playerPos.x < minX) 
        {
        playerPos.x = minX;   
        }  
        transform.position = playerPos;

        if(playerPos.x > maxX)
        {
        playerPos.x = maxX;   
        }
        transform.position = playerPos;

        if(!IsGameOver)
        {
             PlayerMovement();
        }
        HandleScore();

        } }
    
    public void FixedUpdate()
    {
     rb.AddForce(Vector3.left * 1f * Time.deltaTime); 
     rb.AddForce(Vector3.right * 1f * Time.deltaTime);
        //rb.AddForce(0, 0, 50f * Time.deltaTime);
        if (!gameStarted || IsGameOver) return;
    }

    void StartGame()
    {
        gameStarted = true;
        taptostartPanel.SetActive(false);
    }
    public void HandleScore()
    {
        ScoreText.text = (transform.position.z + 147).ToString("#"); 
    }

    public void PlayerMovement()
    {

    if (Input.GetKey(KeyCode.LeftArrow) || (Input.GetKey(KeyCode.A)))
        {
            transform.position = transform.position - new Vector3(5f * Time.deltaTime, 0, 0);
        }
    if (Input.GetKey(KeyCode.RightArrow) || (Input.GetKey(KeyCode.D)))
        {
           transform.position = transform.position + new Vector3(5f * Time.deltaTime, 0, 0);
        }
    }
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Hit: " + other.name + " | tag: " + other.tag);

        if (IsGameOver) return;

        switch (other.tag)
        {
            case "Redcube":
                CollectRedCube(other.gameObject);
                Score += 1;
                Destroy(other.gameObject);
                HandleScore();
                break;

            case "Obstacle":

                GameOver();
                break;
        }
    }
    void CollectRedCube(GameObject Redcube)
    {
        redCubesCollected++;
        Destroy(Redcube);
    }
    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void GameOver()
    {
        GameOverPanel.SetActive(true);
        IsGameOver = true;
        Time.timeScale = 0f;
    }
    public void QuitGame()
    {
        Debug.Log("Quit pressed");
        Application.Quit();
    }
   
}

