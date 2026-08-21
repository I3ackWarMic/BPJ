using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class _3DWeaponSystem : MonoBehaviour
{
    public string weaponName = "Greatsword";
    public float baseDamage = 150f;
    public float maxDurability = 100f;
    public float currentDurability = 100f;
    public Slider durabilitySlider;
    public Image sliderFillImage;
    public TextMeshProUGUI alertText;
    public Color normalColor = Color.green;
    public Color warningColor = Color.yellow;
    public Color brokenColor = Color.red;

    private void Start() => UpdateWeaponUI();

    public float CalculateCurrentDamage()
    {
        float durabilityPercent = maxDurability > 0f ? currentDurability / maxDurability * 100f : 0f;
        if (durabilityPercent >= 90f) return baseDamage * 1.1f;
        if (durabilityPercent > 30f) return baseDamage;
        if (durabilityPercent > 0f) return baseDamage * 0.5f;
        return 1f;
    }

    public void HandlePlayerDeath()
    {
        currentDurability = Mathf.Max(0f, currentDurability - 10f);
        UpdateWeaponUI();
    }

    public void ExecuteRepair(bool isSoulCrystalMaterial)
    {
        if (currentDurability <= 0f && !isSoulCrystalMaterial) return;
        currentDurability = maxDurability;
        UpdateWeaponUI();
    }

    private void UpdateWeaponUI()
    {
        maxDurability = Mathf.Max(1f, maxDurability);
        currentDurability = Mathf.Clamp(currentDurability, 0f, maxDurability);
        if (durabilitySlider == null) return;
        durabilitySlider.maxValue = maxDurability;
        durabilitySlider.value = currentDurability;
        if (sliderFillImage == null) return;
        float percent = currentDurability / maxDurability * 100f;
        sliderFillImage.color = percent > 30f ? normalColor : percent > 0f ? warningColor : brokenColor;
        if (alertText != null) alertText.text = percent > 30f ? "Weapon normal" : percent > 0f ? "Weapon damaged" : "Weapon broken";
    }
}
