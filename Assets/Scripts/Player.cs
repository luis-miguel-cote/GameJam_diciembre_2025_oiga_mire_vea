using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    //velocidad del personaje
    public float speed = 5;
    //aceder al componente de fisicas
    private Rigidbody2D rb2D;
    
    private float move;
    public float jumpForce =4;
    private bool isGrounded;
    public Transform groundCheck;
    public float groundRadious=0.1f;
    public LayerMask groundLayer;

    private Animator animator;


    private int coins;
    public TMP_Text textCoins;

    public AudioSource audioSource;
    public AudioClip AudioGuiro;

    void Start()
    {
        //aceder al componente dentro de unity
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        //para mover el personaje
        move = Input.GetAxisRaw("Horizontal");
        rb2D.linearVelocity = new Vector2(move * speed, rb2D.linearVelocity.y);
        //
        if (move != 0)
            transform.localScale = new Vector3(Mathf.Sign(move) * Mathf.Abs(transform.localScale.x),
                                       transform.localScale.y,
                                       transform.localScale.z);
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, jumpForce);
        }


        animator.SetBool("IsRunning", move != 0);
        animator.SetFloat("yVelocity", rb2D.linearVelocity.y);
        animator.SetBool("IsGrounded", isGrounded);
    }
        private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadious, groundLayer);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.transform.CompareTag("Coin"))
        {
            Destroy(collision.gameObject);
            coins++;
            textCoins.text = coins.ToString();
        }
        //colision con pinchos
        //if (collision.transform.CompareTag("Spikes")) 
        //{
        //    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        //}
        //colision con avismo
        if (collision.transform.CompareTag("Chasm"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        if (collision.transform.CompareTag("Barrel"))
        {
            Vector2 knockbackDir = (rb2D.position - (Vector2)collision.transform.position).normalized;
            rb2D.linearVelocity = Vector2.zero;
            rb2D.AddForce(knockbackDir * 3, ForceMode2D.Impulse);

            BoxCollider2D[] colliders = collision.gameObject.GetComponents<BoxCollider2D>();

            foreach(BoxCollider2D col in colliders)
            {
                col.enabled = false;

            }
            collision.GetComponent<Animator>().enabled=true;
            Destroy(collision.gameObject, 0.5f);
        }
        //se destruye objeto vida
        if (collision.transform.CompareTag("Vida"))
        {
            Destroy(collision.gameObject, 0.5f);
        }
    }
}

