using UnityEngine;

// Controla el movimiento, el salto, la animación y la recogida de objetos. Autora: Nathaly Ycaza.
public class PlayerController : MonoBehaviour
{
    [SerializeField, Min(0)] private float speed = 5f;
    [SerializeField, Min(0)] private float jumpForce = 7f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    private Rigidbody2D rb;
    private PlayerHealth salud;
    private Animator animator;
    private bool isGrounded;
    private float moveInput;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip jumpSound;

    private void Awake()
    {
        salud = GetComponent<PlayerHealth>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        IntentarRecoger(other);
    }

    // Permite recoger un corazón si perdemos vida mientras seguimos en contacto.
    private void OnTriggerStay2D(Collider2D other)
    {
        IntentarRecoger(other);
    }

    private void IntentarRecoger(Collider2D other)
    {
        IRecolectable objeto = other.GetComponentInParent<IRecolectable>();
        if (objeto != null)
            objeto.Recoger(salud);
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0f) return;

        moveInput = Input.GetAxisRaw("Horizontal");

        if (moveInput > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0)
            transform.localScale = new Vector3(-1, 1, 1);
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
        if(Input.GetButtonDown("Jump") && isGrounded)
        {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        if (audioSource != null && jumpSound != null) audioSource.PlayOneShot(jumpSound);
        }
        animator.SetBool("isJumping", !isGrounded);
        animator.SetBool("isRunning", moveInput != 0);
    }
    void FixedUpdate()
    {
        //el movimiento fisico va en FixedUpdate, no en Update
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }



}
