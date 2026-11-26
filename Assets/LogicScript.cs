using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public int playerscore;
    public Text scoretext;
    public GameObject gameoverscreen;

    // speed settings
    public float baseSpeed = 5f;        // starting speed
    public float maxSpeed = 12f;        // speed never goes above this
    public int scoreStep = 5;           // speed goes up every 5 points
    public float speedIncrement = 0.5f; // how much it goes up each step

    public bool isGameOver = false;

    public float GetSpeed()
    {
        if (isGameOver) return 0f;      // pipes freeze on game over

        float speed = baseSpeed + (playerscore / scoreStep) * speedIncrement;
        return Mathf.Min(speed, maxSpeed);
    }

    [ContextMenu("Increase Score")]
    public void addscore(int scoretoadd)
    {
        playerscore = playerscore + scoretoadd;
        scoretext.text = playerscore.ToString();
    }

    public void restartgame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameover()
    {
        gameoverscreen.SetActive(true);
        isGameOver = true;
    }
}