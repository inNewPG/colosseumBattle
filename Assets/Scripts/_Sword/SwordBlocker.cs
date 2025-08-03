using UnityEngine;

public class SwordBlocker : MonoBehaviour
{
    [Header("Blocking Settings")]
    public float allowedDeviationAngle = 15f;

    [Header("References")]
    public Transform swordTipTransform;    // 검의 끝
    public Transform playerTransform;      // 플레이어 본체 (검 부착 대상)

    public bool IsBlocking { get; private set; } = false;

    private void Update()
    {
        UpdateBlockState();
    }

    // ───────────────────────── 블로킹 상태 업데이트 ─────────────────────────
    private void UpdateBlockState()
    {
        if (swordTipTransform == null || playerTransform == null)
        {
            IsBlocking = false;
            return;
        }

        // 검의 끝 방향
        Vector3 swordForward = (swordTipTransform.position - transform.position).normalized;

        // 플레이어 기준 왼쪽 (-right)
        Vector3 playerLeft = -playerTransform.right;

        float angleToLeft = Vector3.Angle(swordForward, playerLeft);

        IsBlocking = angleToLeft <= allowedDeviationAngle;
    }
}