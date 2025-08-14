using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TurnManager : MonoBehaviour
{
    public static TurnManager instance;
    void Awake()
    {
        if (instance != null && instance != this) Destroy(this.gameObject);
        if (instance == null) instance = this;
    }

    [SerializeField] private Image turnsDurBar;
    [SerializeField] private float turnDuration = 6f;

    private float elapsedDur = 0f;

    void Start()
    {
        elapsedDur = turnDuration;
    }

    void Update()
    {
        if (GameManager.instance._gameState == GameState.InGame)
        {
            if (elapsedDur > 0)
                elapsedDur -= Time.deltaTime;
            else
                ResolveTurn();

            if (turnsDurBar != null)
                turnsDurBar.fillAmount = elapsedDur / turnDuration;
        }

    }

    public void SetTurnDuration (float dur) { turnDuration = dur; }

    public void ResolveTurn()
    {
        elapsedDur = (int)PlayerCharacter.instance._charStats._speed;
        if (GridManager.instance._gameCharacters.Count > 0) {
            for (int i = 0; i < GridManager.instance._gameCharacters.Count; i++)
                GridManager.instance._gameCharacters[i].ResolveCharacter();
        }
        
        if (PlayerCharacter.instance._charState != CharacterState.Hurt && PlayerCharacter.instance._charState != CharacterState.Dead)
            GameManager.instance.AddScore(10);
    }
}
