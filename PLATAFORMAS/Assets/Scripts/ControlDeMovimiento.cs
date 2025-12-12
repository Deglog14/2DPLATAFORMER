using UnityEngine;
using System.Collections;

public class ControlDeMovimiento : MonoBehaviour
{
    //llamar a los componentes necesarios
    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;

    private float movimientoHorizontal = 0f;

    [SerializeField]private float velocidadMovimiento = 5f;
    [SerializeField]private float saltoFuerza = 10f;
    [SerializeField]private LayerMask capaSuelo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        capaSuelo = LayerMask.GetMask("Suelo");
    }

    // Update is called once per frame
    void Update()
    {
        movimientoHorizontal = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump") && EstaEnSuelo())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, saltoFuerza);
        }
    }


    void FixedUpdate()
    {
        // Aplicamos la velocidad al rigidbody
        rb.linearVelocity = new Vector2(movimientoHorizontal * velocidadMovimiento, rb.linearVelocity.y);
    }
    private bool EstaEnSuelo()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0f, Vector2.down, 0.1f, capaSuelo);
        return raycastHit.collider != null;
    }
}
