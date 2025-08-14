using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShowSkills : MonoBehaviour
{
    //prefab for health cells
    //2 colors: full and drained
    //connects to player health
    //match number of children to max health

    private Image _skillIcon;
    public int ind;

    void Start() { _skillIcon = GetComponent<Image>(); }

    void Update()
    {
        if (_skillIcon != null && PlayerCharacter.instance.GetSkills() != null)
        {
            _skillIcon.color = Color.gray;
            if (_skillIcon.sprite != PlayerCharacter.instance.GetSkills()[ind]._icon)
            {
                _skillIcon.sprite = PlayerCharacter.instance.GetSkills()[ind]._icon;
                _skillIcon.color = Color.gray;
            }
        }
        else _skillIcon.color = Color.black;
    }
}
