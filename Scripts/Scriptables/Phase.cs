using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Phase", menuName = "Scriptable Objects/My Custom Phases")]
public class Phase : ScriptableObject
{
    public CharacterStats _stats;
    public List<Skill> _skills;
}