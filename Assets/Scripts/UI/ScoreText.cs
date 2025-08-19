using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreText : MonoBehaviour
{
   public TextMeshProUGUI scoreText;
   public GameManager gameManager;

   void Update()
   {
      scoreText.text = gameManager.totalScore.ToString();
   }
}
