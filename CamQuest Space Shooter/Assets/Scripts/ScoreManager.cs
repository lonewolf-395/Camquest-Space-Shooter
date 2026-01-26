using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    // Start is called before the first frame update
    public int score = 0;
    public TextMeshProUGUI ScoreText;

    void Start()
    {
        UpdateScoreUI();
    }
    public void AddScore(int amount)
    {
        score+=amount;
        UpdateScoreUI();
    }
    void UpdateScoreUI()
    {
        ScoreText.text= score.ToString();
    }
    public void resetscore()
    {
        ScoreText.text="0";
        score=0;
    }
}
