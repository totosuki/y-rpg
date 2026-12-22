using UnityEngine;
using TMPro;

public class StatusController : MonoBehaviour
{   
    [SerializeField] private TextMeshProUGUI hpText;
    [SerializeField] private TextMeshProUGUI nameText;
    
    public void DisplayStatus(string name, int level, HitPoints hp, int startingHp)
    {
        nameText.text = $"{name} Lv.{level}";
        UpdateHp(hp, startingHp);
    }

    public void UpdateHp(HitPoints hp, int startingHp)
    {
        hpText.text = $"HP: {hp.Value}/{startingHp}";
    }
}
