using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player1 : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Rigidbody2D rb;
    public Animator anim;
    Vector2 movement;
    private float searches;
    public bool key;
    public AudioSource find;
    public AudioSource search;
    public AudioSource next;
    public GameObject door;
    public GameObject messageOutdoors;
    public GameObject messageIndoors;


    // Update is called once per frame
    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        anim.SetFloat("Horizontal", movement.x);
        anim.SetFloat("Vertical", movement.y);
        anim.SetFloat("speed", movement.sqrMagnitude);
    }
    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {   // conditions for player finding keys
        if (collision.gameObject.tag == "searchable")  // player interacts with searchable object and press space
        {
            search.Play();
            Destroy(messageOutdoors);
            Destroy(messageIndoors);
            searches += 1;  // update player searches
            if (searches == 10 & key == false)  // outside door key condition
            {
                // backdoor key is found
                key = true;
                Debug.Log("______________________ Key Found ______________________");
                find.Play();
            }

            else
            {
                // player searches and finds no key
                Debug.Log("Key Not Found");
            }
        }
        if (collision.gameObject.tag == "Backdoor" & key == true)  // player interacts with door
        {
            SceneManager.LoadScene("Inside");
            next.Play();
        }
        if (collision.gameObject.tag == "garage" & key == true)  // player interacts with door
        {
            Destroy(door);
            next.Play();
        }
        if (collision.gameObject.name == "car")  // player interacts with door
        {
            SceneManager.LoadScene("Win");

        }
    }
}
