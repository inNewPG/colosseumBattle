using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    [Header("HP UI Components")]
    public Slider hpSlider;
    public Text hpText;

    [Header("MP UI Components")]
    public Slider mpSlider;
    public Text mpText;

    [Header("MP Settings")]
    public float maxMP = 50f;
    public float currentMP = 50f;

    [Header("MP Recovery Settings")]
    public float mpRecoveryRate = 2f; // 초당 2 마나 회복

    private int maxHealth;

    private void Start()
    {
        mpSlider.maxValue = maxMP;
        mpSlider.value = currentMP;
    }

    private void Update()
    {
        RecoverMPOverTime();
    }

    private void RecoverMPOverTime()
    {
        if (currentMP < maxMP)
        {
            currentMP += mpRecoveryRate * Time.deltaTime;
            currentMP = Mathf.Clamp(currentMP, 0, maxMP);
            UpdateMPUI();
        }
    }

    // ───────────────────────── 체력 관련 함수 ─────────────────────────
    public void Setup(int maxHp)
    {
        maxHealth = maxHp;
        hpSlider.maxValue = maxHp;
        hpSlider.value = maxHp;
        UpdateHP(maxHp);
    }

    public void UpdateHP(int currentHp)
    {
        hpSlider.value = currentHp;
        hpText.text = $"{currentHp} / {maxHealth}";
    }

    // ───────────────────────── 마나 관련 함수 ─────────────────────────
    public void UpdateMPUI()
    {
        if (mpSlider != null)
            mpSlider.value = currentMP;

        if (mpText != null)
            mpText.text = $"{(int)currentMP} / {(int)maxMP}";
    }

    public bool UseMP(float amount)
    {
        if (currentMP >= amount)
        {
            currentMP -= amount;
            UpdateMPUI();
            return true;
        }
        else
        {
            return false;
        }
    }

    public void RecoverMP(float amount)
    {
        currentMP = Mathf.Clamp(currentMP + amount, 0, maxMP);
        UpdateMPUI();
    }
}
