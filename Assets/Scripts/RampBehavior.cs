using UnityEngine;

public class RampBehavior : MonoBehaviour
{
    private Rigidbody2D rb;
    private void OnCollisionEnter2D(Collision2D collision)
    { 
        rb = collision.gameObject.GetComponent<Rigidbody2D>();
        rb.AddForce(GameParameters.rampVerticalForce * Vector2.up, ForceMode2D.Impulse);
        rb.AddForce(GameParameters.rampHorizontalForce * Vector2.right, ForceMode2D.Impulse);
    }
}
