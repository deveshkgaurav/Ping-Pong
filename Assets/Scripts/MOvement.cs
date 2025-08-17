using UnityEngine;

public class MOvement : MonoBehaviour
{
    [SerializeField] private float speed = 15.0f;
    
    void Start()
    {
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        Vector2 move = new Vector2(horizontal, 0f);

        transform.Translate(move * speed * Time.deltaTime);
    }

}