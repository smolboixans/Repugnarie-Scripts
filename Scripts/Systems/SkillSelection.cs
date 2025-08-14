using System.Collections.Generic;
using UnityEngine;

public class SkillSelection : MonoBehaviour
{
    //holds all the powerups and skills
    //also holds the ui for the skill selection
    //and the functions for the ui
    public static SkillSelection instance;
    void Awake()
    {
        if (instance != null && instance != this) Destroy(this.gameObject);
        if (instance == null) instance = this;
    }

    public GameObject _selectionMenu;
    [SerializeField] private List<Skill> _skills;
    [SerializeField] private List<PowerUp> _buffs;

    [SerializeField] private int maxSelection = 3;

    [SerializeField] private GameObject skillCard, buffCard;
    [SerializeField] private Transform cardsParent;

    public void OpenSelection()
    {
        _selectionMenu.SetActive(true);
        Roll();
    }

    public void Roll()
    {
        ClearParent();
        List<PowerUp> buffs = GetRandomBuffs();
        foreach (PowerUp pup in buffs)
        {
            Instantiate(buffCard, cardsParent).GetComponent<BuffCard>().p = pup;
        }
        while (cardsParent.childCount < 3)
        {
            if (PlayerCharacter.instance.IsMaxSkills()) Instantiate(skillCard, cardsParent).GetComponent<SkillCard>().s = GetRandomSkill();
            else Instantiate(buffCard, cardsParent).GetComponent<BuffCard>().p = GetRandomBuff();
        }
    }

    void ClearParent()
    {
        foreach (SkillCard sc in cardsParent.GetComponentsInChildren<SkillCard>())
            Destroy(sc.gameObject);
        foreach (BuffCard bc in cardsParent.GetComponentsInChildren<BuffCard>())
            Destroy(bc.gameObject);
    }

    public List<PowerUp> GetRandomBuffs()
    {
        int roll = Random.Range(0, 4);
        List<PowerUp> temp = new List<PowerUp>();
        for (int i = 0; i < roll; i++)
        {
            PowerUp t = _buffs[Random.Range(0, _buffs.Count)];
            if (!temp.Contains(t)) temp.Add(t);
        }
        return temp;
    }
    public Skill GetRandomSkill()
    {
        return _skills[Random.Range(0, _skills.Count)];
    } 
    
    public PowerUp GetRandomBuff()
    {
        return _buffs[Random.Range(0, _buffs.Count)];
    } 
}