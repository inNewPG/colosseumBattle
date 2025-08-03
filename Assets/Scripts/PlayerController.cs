using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Effects / Sounds")]
    public GameObject hitEffectPrefab; // 피격 이펙트
    public AudioClip hitSound;         // 피격 사운드
    private AudioSource audioSource;   // 사운드 소스

    [Header("Health Settings")]
    public int maxHealth = 100;        // 최대 체력
    private int currentHealth;         // 현재 체력

    private HUDManager hudInfo;        // HUD 정보

    private void Start()
    {
        currentHealth = maxHealth;
        hudInfo = FindFirstObjectByType<HUDManager>();
        audioSource = GetComponent<AudioSource>();

        if (hudInfo != null)
            hudInfo.Setup(maxHealth);
    }

    // ───────────────────────── 피격 처리 ─────────────────────────
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0);

        if (hudInfo != null)
            hudInfo.UpdateHP(currentHealth);

        PlayHitEffect();
        PlayHitSound();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void PlayHitEffect()
    {
        if (hitEffectPrefab != null)
        {
            GameObject effect = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            Destroy(effect, 2.0f);
        }
    }

    private void PlayHitSound()
    {
        if (audioSource != null && hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
        }
    }

    private void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
