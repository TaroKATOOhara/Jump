using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BlueController : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] Transform start;
    [SerializeField] float speed = 1.0f;
    private float blueSpeed;
    [SerializeField] float jumpForce = 10.0f;
    [SerializeField] int HP = 3;
    // Start is called before the first frame update
    void Start()
    {
        transform.position = start.position;
        this.rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            rb.velocity = new Vector3(rb.velocity.x, jumpForce, 0);
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            blueSpeed = speed;
        }
        else
        {
            blueSpeed = 0;
        }

        rb.velocity = new Vector2(blueSpeed, rb.velocity.y);

        if (HP <= 0)
        {
            SceneManager.LoadScene("OverScene");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Goal")
        {
            SceneManager.LoadScene("ClearScene");
        }
        else if(collision.gameObject.tag == "Damage")
        {
            HP--;
            GetComponent<AudioSource>().Play();
        }
        else if(collision.gameObject.tag == "Restart")
        {
            HP--;
            transform.position = start.position;
        }
    }

    public int GetHP()
    {
        return HP;
    }
}
