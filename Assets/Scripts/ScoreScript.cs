using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreScript : MonoBehaviour
{
    [SerializeField] private TMP_Text txtScore;
    [SerializeField] private int Score = 0;

    void FixedUpdate()
    {
        txtScore.text = "Score = " + Score;
    }

    public void ChangeScore(int numberChange)
    {
        Debug.Log("ouu shii");
        Score += numberChange;
    }
}
