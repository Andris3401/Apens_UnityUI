using UnityEngine;
using TMPro;
using System;

public class CharacterInfoUI : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TMP_InputField birthYearInput;
    public TMP_Text infoText;

    public void ShowCharacterInfo()
    {
        string characterName = nameInput.text;
        string birthYearText = birthYearInput.text;

        if (string.IsNullOrEmpty(characterName) || string.IsNullOrEmpty(birthYearText))
        {
            infoText.text = "Lūdzu ievadi vārdu un dzimšanas gadu.";
            return;
        }

        int birthYear = int.Parse(birthYearText);
        int age = DateTime.Now.Year - birthYear;

        infoText.text = "Supervaronis " + characterName + " ir " + age + " gadus vecs!";
    }
}