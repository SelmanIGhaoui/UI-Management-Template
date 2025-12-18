using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Rigidbody2D rb;
    private CapsuleCollider2D col;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CapsuleCollider2D>();

        rb.linearVelocityX = -8;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerController>().GetHurt();
            Destroy(this.gameObject);
        }
    }


}
