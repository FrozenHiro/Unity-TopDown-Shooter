using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{

    public static GameManager instance;
    public TMP_Text scoreText;
    public TMP_Text healthText;
    private int score = 0;

    private void Awake()
    {
        //singleton pattern
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Score: " + score;
    }

    public int DecreaseHealth(int health)
    {
        health--;
        healthText.text = "Health: " + health;
        return health;
    }

    public int GetScore() { return score; }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
