using UnityEngine;

public class AddScoreScript : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        GameObject score = GameObject.FindWithTag("Score");
        ScoreScript scoreScript = score.GetComponent<ScoreScript>();
        Debug.Log("please");
        if (other.tag == "Player")
        {
            scoreScript.ChangeScore(1);
        }
    }
}
