using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameControl : MonoBehaviour
{
    // creating the variables I need For this sxcript
    public GameObject gameOvertext;
    public bool gameOver = false;

    public static GameControl instance;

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
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void BirdDied ()
    {
        // set game over text to active 
        gameOvertext.SetActive(true);
        gameOver = true;

    }



}


