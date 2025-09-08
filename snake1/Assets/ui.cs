using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class ui : MonoBehaviour
{
    int score;
    // Start is called before the first frame update
    public TMP_Text scoreText;
    
    void Start()
    {
        ResetScore();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
   public void ResetScore() { score = 0; scoreText.text = score.ToString();
    }
    public void AddScore() {  score++;
        scoreText.text = score.ToString();
    }

}
