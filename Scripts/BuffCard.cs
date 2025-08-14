using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuffCard : MonoBehaviour
{
    public PowerUp p;
    public Image img;
    public Text nameText;
    public Text descText;

    void Start()
    {
        if (p == null) Destroy(this.gameObject);
        if (img != null) img.sprite = p._icon;
        if (nameText != null) nameText.text = p.name;
        if (descText != null) descText.text = p._description;
    }
    public void OnSelect()
    {
        PlayerCharacter.instance.AddBuff(p);
        GameManager.instance.LoopGame();
    }
}
