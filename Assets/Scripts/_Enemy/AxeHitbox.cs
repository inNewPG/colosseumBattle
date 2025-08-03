using UnityEngine;
using System.Collections;

public class AxeHitbox : MonoBehaviour
{
    [Header("Damage Settings")]
    public int damageAmount = 10;
    public float cooldownAfterHit = 1f; // 피격 또는 방어 후 쿨타임 (1초)

    [Header("VFX / SFX")]
    public GameObject blockEffectPrefab;
    public AudioClip blockSound;

    private Collider axeCollider;

    private void Start()
    {
        axeCollider = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        SwordBlocker blocker = FindFirstObjectByType<SwordBlocker>();
        bool isBlocking = blocker != null && blocker.IsBlocking;

        if (isBlocking)
        {
            PlayBlockEffect(blocker.transform.position);
            PlayBlockSound(blocker.transform.position);

            StartCoroutine(ResetColliderAfterCooldown());
            return;
        }

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(damageAmount);
            StartCoroutine(ResetColliderAfterCooldown());
        }
    }

    private IEnumerator ResetColliderAfterCooldown()
    {
        if (axeCollider != null)
        {
            axeCollider.enabled = false;
            yield return new WaitForSeconds(cooldownAfterHit);
            axeCollider.enabled = true;
        }
    }

    // ───────────────────────── 이펙트 / 사운드 처리 ─────────────────────────
    private void PlayBlockEffect(Vector3 position)
    {
        if (blockEffectPrefab != null)
        {
            GameObject effect = Instantiate(blockEffectPrefab, position, Quaternion.identity);
            Destroy(effect, 1.0f);
        }
    }

    private void PlayBlockSound(Vector3 position)
    {
        if (blockSound != null)
        {
            AudioSource.PlayClipAtPoint(blockSound, position);
        }
    }
}
