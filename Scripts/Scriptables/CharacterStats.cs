using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Character", menuName = "Scriptable Objects/My Custom Characters")]
public class CharacterStats : ScriptableObject
{
    public Sprite _mainSprite;
    public int _maxHealth = 5; // how much health capacity a character has
    public int _classDie = 2; // what die has to be rolled for specific situations
    public int _speed = 3; // how fast the character is
    public int _attack = 2; // how much likely can the character hit an attack
    public int _damage = 1; // how much damage bonus does the character have
    public int _armor = 12; // how high does an attack have to roll for it to hit the character

    public CharacterStats(CharacterStats dupe)
    {
        _mainSprite = dupe._mainSprite;
        _maxHealth = dupe._maxHealth;
        _classDie = dupe._classDie;
        _speed = dupe._speed;
        _attack = dupe._attack;
        _damage = dupe._damage;
        _armor = dupe._armor;
    }

    public CharacterStats Clone()
    {
        return Instantiate(this);
    }
}

