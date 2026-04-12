using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterSelector : MonoBehaviour
{
    public TMP_Dropdown characterDropdown;
    public Image characterImage;
    public TMP_Text descriptionText;

    public Sprite knightSprite;
    public Sprite wizardSprite;

    [TextArea(3, 10)]
    public string knightDescription;

    [TextArea(3, 10)]
    public string wizardDescription;

    public void ChangeCharacter()
    {
        if (characterDropdown.value == 1)
        {
            characterImage.sprite = knightSprite;
            characterImage.color = Color.white;
            descriptionText.text = knightDescription;
        }
        else if (characterDropdown.value == 2)
        {
            characterImage.sprite = wizardSprite;
            characterImage.color = Color.white;
            descriptionText.text = wizardDescription;
        }
        else
        {
            characterImage.sprite = null;
            characterImage.color = Color.darkGreen;
            descriptionText.text = "Lūdzu, izvēlies tēlu!";
        }
    }
}