using UnityEngine;
using UnityEngine.UI;

public class CharacterScaleUI : MonoBehaviour
{
    public Transform character;

    public Slider heightSlider;
    public Slider widthSlider;

    public void ChangeHeight()
    {
        Vector3 scale = character.localScale;
        scale.y = heightSlider.value;
        character.localScale = scale;
    }

    public void ChangeWidth()
    {
        Vector3 scale = character.localScale;
        scale.x = widthSlider.value;
        character.localScale = scale;
    }
}