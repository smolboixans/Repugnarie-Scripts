using UnityEngine;

[CreateAssetMenu(fileName = "New PowerUp", menuName = "Scriptable Objects/My Custom PowerUps")]
public class PowerUp : ScriptableObject
{
    //determine what is buffed and by how much
    //determine what skill it can buff; will also be the condition for powerup rolling
    public Sprite _icon;
    public string _description;
    [Space]
    public CharStats _statBonus;
    public int _bonusVal = 1;
    [Space]
    public Skill _affectedSkill;
    public SkillStats _skillBonus;
    public int _skillBonusVal;
}
