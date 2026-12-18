using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GameControl : MonoBehaviour
{
    // creating the variables I need For this sxcript
    public GameObject gameOvertext;
    public bool gameOver = false;

    public static GameControl instance;

    public float scrollSpeed = -1.5f;

    private float score = 0;

    public AudioClip scoreSound;
    AudioSource audioSource;

    public Text scoreText;
    // awake is called before the start function
    void Awake()
    { 
        
        if (instance == null)
        {

            instance = this;
       }

        else if (instance != this)
       {
            Destroy(gameObject);


        }


    }
    // Start is called before the first frame update
    void Start()
    {
       audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver == true && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        }
            

    }


    public void BirdScored()
    {
        //ASDFGHJKLASDFGHJKL;ASDFGHJKL
        if (gameOver)
            return;
        score++;
        scoreText.text = "Score: " + score.ToString();

        audioSource.PlayOneShot(scoreSound);


    }

    public void BirdDied ()
    {
        // set game over text to active 
        gameOvertext.SetActive(true);
        gameOver = true;

    }



}


