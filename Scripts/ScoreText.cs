using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreText : MonoBehaviour
{
    //prefab for health cells
    //2 colors: full and drained
    //connects to player health
    //match number of children to max health

    private Text _scoreText;

    void Start() { _scoreText = GetComponent<Text>(); }

    void Update()
    {
        if (_scoreText != null)
        {
            string scr = GameManager.instance.score.ToString();
            string newScr = "";
            for (int i = 7; i >= 0; i--)
            {
                if (i >= scr.Length) newScr += "0";
                else newScr += scr[scr.Length - 1 - i];
            }
            _scoreText.text = newScr;
        }
    }
}
