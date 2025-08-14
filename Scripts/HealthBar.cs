using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    //prefab for health cells
    //2 colors: full and drained
    //connects to player health
    //match number of children to max health

    [SerializeField] private GameObject healthPrefab;
    [SerializeField] private Color normalColor;
    [SerializeField] private Color emptyColor;

    private List<Image> childrenSprites = new List<Image>();

    void Update()
    {
        if (PlayerCharacter.instance._charStats._maxHealth > 0)
        {
            while (childrenSprites.Count < PlayerCharacter.instance._charStats._maxHealth)
            {
                childrenSprites.Add(Instantiate(healthPrefab, this.transform).GetComponent<Image>());
            }

            while (childrenSprites.Count > PlayerCharacter.instance._charStats._maxHealth)
            {
                Destroy(childrenSprites[childrenSprites.Count-1].gameObject);
                childrenSprites.RemoveAt(childrenSprites.Count - 1);
            }

            for (int i = childrenSprites.Count-1; i >= 0; i--)
            {
                if (i > PlayerCharacter.instance.GetHealth()-1) childrenSprites[i].color = emptyColor;
                else childrenSprites[i].color = normalColor;
            }
        }
        
    }
}
