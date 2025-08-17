using UnityEngine;

public class Stop : MonoBehaviour
{
    private Rigidbody2D Bodyy;

    private void Start()
    {
        Bodyy = GetComponent<Rigidbody2D>();
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ball")){
            Debug.Log("Collided");

            Bodyy.angularVelocity = 0f;
            Bodyy.linearVelocity = Vector2.zero;

        }
        else
        {
            Debug.Log("Not Collided");
        }
    }
}
