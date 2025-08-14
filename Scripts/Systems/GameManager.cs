using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    void Awake()
    {
        if (instance != null && instance != this) Destroy(this.gameObject);
        if (instance == null) instance = this;
    }

    public GameState _gameState;
    public int score;
    public GameObject pauseScreen, gameOverScreen, victoryScreen;

    private GameState prevState;
    public bool paused = false;

    void Start()
    {
        paused = false;
    }
    void Update()
    {
        Time.timeScale = paused ? 0 : 1;
        if (Input.GetKeyDown(KeyCode.Escape)) Pause();

        if (paused)
            _gameState = GameState.Paused;
        else
            _gameState = GameState.InGame;

        if (PlayerCharacter.instance._charState == CharacterState.Dead)
        {
            if (PlayerCharacter.instance._charStats._maxHealth > 0)
                _gameState = GameState.Idle;
            else
                _gameState = GameState.GameOver;
        }
        else if (EnemyManager.instance._curBoss == null) _gameState = GameState.Victory;
        
        if (_gameState == GameState.Paused) pauseScreen.SetActive(true);
        else pauseScreen.SetActive(false);

        if (prevState != _gameState)
        {
            switch (_gameState)
            {
                case GameState.Idle:
                    if (PlayerCharacter.instance._charState == CharacterState.Dead)
                    {
                        SkillSelection.instance.OpenSelection();
                        paused = true;
                    }
                    break;
                case GameState.GameOver:
                    if (gameOverScreen != null) gameOverScreen.SetActive(true);
                    paused = true;
                    pauseScreen.SetActive(false);
                    break;
                case GameState.Victory:
                    if (victoryScreen != null) victoryScreen.SetActive(true);
                    AddScore(5000);
                    paused = true;
                    pauseScreen.SetActive(false);
                    break;
            }
        }

        prevState = _gameState;
    }

    public void LoopGame()
    {
        _gameState = GameState.InGame;
        PlayerCharacter.instance.Revive();
        paused = false;
        SkillSelection.instance._selectionMenu.SetActive(false);
    }

    public void ResetScore()
    {
        score = 0;
    }

    public void CutScore()
    {
        score /= 2;
    }

    public void AddScore(int points)
    {
        score += points;
    }
    
    public void Pause() { paused = !paused; }
 }
