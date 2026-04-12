using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterSelector : MonoBehaviour
{
    public TMP_Dropdown characterDropdown;
    public Image characterImage;

    public Sprite knightSprite;
    public Sprite wizardSprite;

    public void ChangeCharacter()
    {
        if (characterDropdown.value == 0)
        {
            characterImage.sprite = knightSprite;
        }
        else if (characterDropdown.value == 1)
        {
            characterImage.sprite = wizardSprite;
        }
    }
}