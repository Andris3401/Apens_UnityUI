using UnityEngine;

public class EquipmentUI : MonoBehaviour
{
    public GameObject headPanel;
    public GameObject torsoPanel;
    public GameObject legsPanel;
    public GameObject weaponPanel;
    public GameObject protectionPanel;

    public void ShowHead()
    {
        HideAll();
        headPanel.SetActive(true);
    }

    public void ShowTorso()
    {
        HideAll();
        torsoPanel.SetActive(true);
    }

    public void ShowLegs()
    {
        HideAll();
        legsPanel.SetActive(true);
    }

    public void ShowWeapon()
    {
        HideAll();
        weaponPanel.SetActive(true);
    }

    public void ShowProtection()
    {
        HideAll();
        protectionPanel.SetActive(true);
    }

    void HideAll()
    {
        headPanel.SetActive(false);
        torsoPanel.SetActive(false);
        legsPanel.SetActive(false);
        weaponPanel.SetActive(false);
        protectionPanel.SetActive(false);
    }
}