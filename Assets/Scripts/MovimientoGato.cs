// MovimientoGato.cs
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(AudioSource))]
public class MovimientoGato : MonoBehaviour
{
    Rigidbody2D rb;
    Animator animator;
    AudioSource fuenteAudio;

    [Header("Sonido de salto")]
    public AudioClip sonidoSalto;

    [Header("Movimiento")]
    public float velocidad = 5f;

    [Header("Salto")]
    public float fuerzaSaltoInicial = 10f;
    public float fuerzaSaltoSostenido = 5f;
    [Tooltip("No permite prolongar el salto más de este tiempo (s)")]
    public float maxJumpHoldTime = 1f;

    [Header("Detección de suelo")]
    public LayerMask capaSuelo;
    public float distanciaRaycast = 0.15f;

    float inputHorizontal;
    bool estaEnSuelo;
    bool estabaEnSuelo;
    bool isHoldingJump;
    float jumpHoldTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        fuenteAudio = GetComponent<AudioSource>();
        fuenteAudio.playOnAwake = false;
        estabaEnSuelo = true;
    }

    void Update()
    {
        LeerInput();
        ComprobarSuelo();
        MoverGato();
        IniciarYControlarSalto();
    }

    void FixedUpdate()
    {
        if (isHoldingJump && jumpHoldTime < maxJumpHoldTime)
        {
            rb.velocity = new Vector2(rb.velocity.x, fuerzaSaltoSostenido);
            jumpHoldTime += Time.fixedDeltaTime;
        }
        else
        {
            isHoldingJump = false;
        }
    }


    void LeerInput()
    {
        inputHorizontal = Input.GetAxisRaw("Horizontal");
        animator.SetBool("IsWalking", Mathf.Abs(inputHorizontal) > 0.1f);
    }

    void ComprobarSuelo()
    {
        var hit = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            distanciaRaycast,
            capaSuelo
        );
        estaEnSuelo = hit.collider != null;

        if (!estabaEnSuelo && estaEnSuelo)
        {
            animator.SetBool("IsJumping", false);
            isHoldingJump = false;
        }

        estabaEnSuelo = estaEnSuelo;
    }

    void MoverGato()
    {
        var vel = rb.velocity;
        rb.velocity = new Vector2(inputHorizontal * velocidad, vel.y);

        if (inputHorizontal > 0)
            transform.localScale = new Vector3(0.15f, transform.localScale.y, 1f);
        else if (inputHorizontal < 0)
            transform.localScale = new Vector3(-0.15f, transform.localScale.y, 1f);
    }

    void IniciarYControlarSalto()
    {
        if (Input.GetButtonDown("Jump") && estaEnSuelo)
        {
            rb.velocity = new Vector2(rb.velocity.x, 0f);
            rb.AddForce(Vector2.up * fuerzaSaltoInicial, ForceMode2D.Impulse);

            animator.SetBool("IsJumping", true);
            isHoldingJump = true;
            jumpHoldTime = 0f;

            if (sonidoSalto != null)
                fuenteAudio.PlayOneShot(sonidoSalto);
        }
        if (Input.GetButtonUp("Jump"))
        {
            isHoldingJump = false;
        }
    }
}
