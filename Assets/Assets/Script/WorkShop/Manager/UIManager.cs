using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : Player
{
    public static UIManager Instance;

    [Header("Player UI")]
    public Slider hpSlider;
    public TextMeshProUGUI levelText;

    private void Awake()
    {
        Instance = this;
    }

    public void UpdateHP(int health, int maxHealth)
    {
        hpSlider.maxValue = maxHealth;
        hpSlider.value = health;
    }

    public void UpdateLevel(int Level)
    {
        levelText.text = "Lv. " + player.Level;
    }
}