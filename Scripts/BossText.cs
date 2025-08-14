using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossText : MonoBehaviour
{
    //prefab for health cells
    //2 colors: full and drained
    //connects to player health
    //match number of children to max health

    private Text _bossText;

    void Start() { _bossText = GetComponent<Text>(); }

    void Update()
    {
        if (_bossText != null && EnemyManager.instance._curBoss != null)
        {
            if (_bossText.text != EnemyManager.instance._curBoss.name) _bossText.text = EnemyManager.instance._curBoss.name;
        }
        else this.gameObject.SetActive(false);
    }
}
