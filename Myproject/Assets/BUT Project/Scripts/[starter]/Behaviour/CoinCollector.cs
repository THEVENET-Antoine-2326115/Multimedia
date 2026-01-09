using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinCollector : MonoBehaviour
{
    [Header("Score")]
    public int score = 0;

    [Header("UI Reference")]
    public UIManager uiManager;

    private void Start()
    {
        if (uiManager != null)
        {
            uiManager.UpdateScore(score);
        }
    }

    public void AddCoin(int value)
    {
        score += value;
        Debug.Log("Score actuel : " + score);

        if (uiManager != null)
        {
            uiManager.UpdateScore(score);
        }
    }

    public int GetScore()
    {
        return score;
    }
}