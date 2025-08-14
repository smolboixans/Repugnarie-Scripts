using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager instance;
    void Awake()
    {
        if (instance != null && instance != this) Destroy(this.gameObject);
        if (instance == null) instance = this;
    }
    // manage what enemy/boss is currently fighting
    public ActionAgent _curBoss;

    public GameObject _fullBossBar;
    public Image _bossBar;

    void Update()
    {
        if (_bossBar != null && _curBoss != null)
        {
            _bossBar.fillAmount = (float)_curBoss.GetHealth() / (float)_curBoss._charStats._maxHealth;
        }
        else _fullBossBar.SetActive(false);
    }
}
