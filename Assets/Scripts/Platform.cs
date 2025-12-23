using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour
{
    public float forceJump = 6f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.relativeVelocity.y < 0)
            {
                collision.gameObject.GetComponent<Rigidbody2D>().velocity = Vector2.up * forceJump;
            }
        }

        if (collision.gameObject.CompareTag("Respawn"))
        {
            float randX = Random.Range(-2, 2);
            float randY = Random.Range(transform.position.y + 14f, transform.position.y + 14.5f);
            transform.position = new Vector3(randX, randY, 0);
        }
    }
}
