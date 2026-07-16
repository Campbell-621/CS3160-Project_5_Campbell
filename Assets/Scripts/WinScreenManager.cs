using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreenManager : MonoBehaviour
{
    public bool gameIsWon = false;

    private void Start()
    {
        // Check if there is a win screen manager already in the game
        var previousWinScreenManager = FindAnyObjectByType<WinScreenManager>();

        // If it exists and its not me, destroy self (no use for more than 1)
        if (previousWinScreenManager != null && previousWinScreenManager != this)
        {
            Destroy(gameObject);
        }
        // If another win screen manager does not exist, keep this one forever
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        // If the game is won, load the win screen
        if (gameIsWon)
        {
            LoadWinScreen();
        }
    }

    public void WinGame()
    {
        // Set the bool to track that the game was won
        // Then load the win screen
        gameIsWon = true;
        // LoadWinScreen();
        // Update() will load win screen
    }

    public void LoadWinScreen()
    {
        // Load the win screen, this is only supposed to happen once
        gameIsWon = false;
        SceneManager.LoadScene("Project 5 - Win Screen");
    }
}
