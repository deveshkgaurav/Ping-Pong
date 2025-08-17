using UnityEngine;

public class Over : MonoBehaviour
{

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "End")
        {

            Time.timeScale = 0f;
            Destroy(gameObject, 0f);
        }
    }
}
