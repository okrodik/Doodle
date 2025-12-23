using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text ScoreText;
    public Transform player;
    public float heightInterval = 1f;

    private float nextScoreHeight;
    private int score;

    private void Start()
    {
        nextScoreHeight = player.position.y + heightInterval;
        score = 0;
        ScoreText.text = score.ToString();
    }

    private void Update()
    {
         if (player.position.y >= nextScoreHeight)
        {
            ScorePlus(1);
            nextScoreHeight += heightInterval;
        }
    }

    public void ScorePlus(int count)
    {
        score += count;
        ScoreText.text = score.ToString();
    }
}
