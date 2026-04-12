using UnityEngine;
using UnityEngine.UI;

public class EquipmentUI : MonoBehaviour
{
    public GameObject headPanel;
    public GameObject torsoPanel;
    public GameObject legsPanel;
    public GameObject weaponPanel;
    public GameObject protectionPanel;

    public Toggle headToggle;
    public Toggle torsoToggle;
    public Toggle legsToggle;
    public Toggle weaponToggle;
    public Toggle protectionToggle;

    public void ShowHead()
    {
        if (headToggle.isOn)
        {
            HideAll();
            headPanel.SetActive(true);
        }
        else
        {
            HideAll();
        }
    }

    public void ShowTorso()
    {
        if (torsoToggle.isOn)
        {
            HideAll();
            torsoPanel.SetActive(true);
        }
        else
        {
            HideAll();
        }
    }

    public void ShowLegs()
    {
        if (legsToggle.isOn)
        {
            HideAll();
            legsPanel.SetActive(true);
        }
        else
        {
            HideAll();
        }
    }

    public void ShowWeapon()
    {
        if (weaponToggle.isOn)
        {
            HideAll();
            weaponPanel.SetActive(true);
        }
        else
        {
            HideAll();
        }
    }

    public void ShowProtection()
    {
        if (protectionToggle.isOn)
        {
            HideAll();
            protectionPanel.SetActive(true);
        }
        else
        {
            HideAll();
        }
    }

    private void HideAll()
    {
        headPanel.SetActive(false);
        torsoPanel.SetActive(false);
        legsPanel.SetActive(false);
        weaponPanel.SetActive(false);
        protectionPanel.SetActive(false);
    }
}