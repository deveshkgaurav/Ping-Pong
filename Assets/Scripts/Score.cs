using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{

    public TextMeshProUGUI scoreCard;

    public Velocityy controller;

    int score = 0;
    void Start()
    {
        scoreCard= GetComponent<TextMeshProUGUI>();
        scoreCard.text = "Score : " + score.ToString();
    }
    

    public void addScore()
    {
        score++;
        scoreCard.text = "Score : " + score.ToString();

        if(score > 0 && score%3 == 0)
        {
            if(controller != null)
            {
                controller.Increase();
            }
            else
            {
                Debug.Log("Some error");
            }
        }
    }

}
