using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillCard : MonoBehaviour
{
    public Skill s;
    public Image img;
    public Text nameText;
    public Text descText;

    void Start()
    {
        if (s == null) Destroy(this.gameObject);
        if (img != null) img.sprite = s._icon;
        if (nameText != null) nameText.text = s.name;
        if (descText != null) descText.text = s._description;
    }
    public void OnSelect()
    {
        PlayerCharacter.instance.AddSkill(s);
        GameManager.instance.LoopGame();
    }
}
