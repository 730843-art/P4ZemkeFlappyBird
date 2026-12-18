using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bird : MonoBehaviour
{
    public float upForce = 200f;
    private bool isDead = false;
    private Rigidbody2D rb2d;
    private Animator anim;

    public AudioClip flap;

    public AudioClip die;

    AudioSource audioSource;

    // use this for initalisation


    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead == false)
        {
            if (Input.GetMouseButtonDown(0))
            {
                rb2d.velocity = Vector2.zero;
                rb2d.AddForce(new Vector2(0, upForce));
                // play flap animation
                anim.SetTrigger("Flap");

                PlaySound(flap);
            }

        }
    }
    void OnCollisionEnter2D()
     {
        isDead = true;
        //play DIE animatin
        anim.SetTrigger("Dead");
        //call from the control script
        GameControl.instance.BirdDied();

        PlaySound(die);
     }


    public void PlaySound(AudioClip clip)
    {
      audioSource.PlayOneShot(clip);
    }


}