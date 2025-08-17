using UnityEngine;

public class Velocityy : MonoBehaviour
{
    [Tooltip("The constant speed the ball will move at.")]
    public float speed = 12f;

    private Rigidbody2D rb;
    private Vector2 lastVelocity;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // 1. Get a random angle between 45 and 60 degrees
        float randomAngle;

        // First, randomly choose which angle range to use (a 50/50 chance)
        if (Random.Range(0, 2) == 0)
        {
            // If the choice is 0, pick an angle from the first range
            randomAngle = Random.Range(-30f, -60f);
        }
        else
        {
            // If the choice is 1, pick an angle from the second range
            randomAngle = Random.Range(-120f, -150f);
        }

        // 2. Convert the angle from degrees to radians
        float angleInRadians = randomAngle * Mathf.Deg2Rad;

        // 3. Create a direction vector from the angle
        Vector2 direction = new Vector2(Mathf.Cos(angleInRadians), Mathf.Sin(angleInRadians));

        // 4. Apply the velocity using the new direction and speed
        rb.linearVelocity = direction * speed; // .velocity is the same as .linearVelocity
    }

    void FixedUpdate()
    {
        lastVelocity = rb.linearVelocity;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {

        Vector2 reflection = Vector2.Reflect(lastVelocity.normalized, collision.contacts[0].normal);

        rb.linearVelocity = reflection * speed;
    }

    public void Increase()
    {
        speed += 1f;

        rb.linearVelocity = rb.linearVelocity.normalized * speed;

        Debug.Log("increaseddddddd");
    }
}