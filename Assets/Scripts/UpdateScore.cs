using UnityEngine;

public class UpdateScore : MonoBehaviour
{

    public Score scoreCard;
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Control"))
        {
            if (scoreCard != null)
            {
                scoreCard.addScore();
            }
            else
            {
                Debug.Log("Not initialise");
            }
        }
    }
}
