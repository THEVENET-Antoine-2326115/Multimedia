using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI scoreText; 

    public void UpdateScore(int score)
    {
        scoreText.text = "Score: " + score;
    }
}