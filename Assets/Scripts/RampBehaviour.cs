using System;
using UnityEngine;

public class RampBehaviour : MonoBehaviour
{
    private Rigidbody2D rb;
    private void OnCollisionEnter2D(Collision2D other)
    {
       rb = other.gameObject.GetComponent<Rigidbody2D>();
       rb.AddForce(GameParameters.rampHelperValueHorizontal * Vector2.right, ForceMode2D.Impulse);
       rb.AddForce(GameParameters.rampHelperValueVertical * Vector2.up, ForceMode2D.Impulse);
    }
}
