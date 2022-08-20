using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player1 : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Rigidbody2D rb;
    public Animator anim;
    Vector2 movement;
    private float searches;
    public bool keyA;
    public bool keyB;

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
        if (collision.gameObject.tag == "searchable" & Input.GetKey("space"))  // player interacts with searchable object and press space
        {
            searches += 1;  // update player searches
            if (searches == 10)  // outside door key condition
            {
                // backdoor key is found
                keyA = true;
                Debug.Log("Backdoor Key Found");
            }
            else if (searches == 20)  // garage door key condition
            {
                // garage door key is found
                keyB = true;
                Debug.Log("Garage Key Found");
            }
            else
            {
                // player searches and finds no key
                Debug.Log("Key Not Found");
            }

        }
    }
}
