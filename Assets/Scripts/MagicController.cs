using UnityEngine;
using UnityEngine.InputSystem;

public class MagicController : MonoBehaviour
{
    [Header("Teleport Effects / Sounds")]
    public GameObject teleportEffectPrefab;  // 순간이동 이펙트
    public AudioClip teleportSound;           // 순간이동 사운드

    [Header("References")]
    public HUDManager hudManager;             // HUDManager 참조

    [Header("Input Actions")]
    public InputActionReference triggerButton;    // 트리거 버튼 (텔레포트)
    public InputActionReference joystickMove;     // 조이스틱 이동

    [Header("Controller References")]
    public Transform leftControllerTransform;     // 왼손 컨트롤러 Transform
    public Transform xrOriginTransform;           // XR Origin Transform

    [Header("Teleport Settings")]
    public float teleportDistance = 2f;            // 이동 거리
    public float teleportCooldown = 1f;            // 쿨다운
    private float lastTeleportTime = -Mathf.Infinity;

    private void Update()
    {
        Flash();
    }

    // ───────────────────────── 텔레포트 로직 ─────────────────────────
    private void Flash()
    {
        if (triggerButton == null || joystickMove == null || xrOriginTransform == null || hudManager == null)
            return;

        Vector2 moveInput = joystickMove.action.ReadValue<Vector2>();
        float triggerValue = triggerButton.action.ReadValue<float>();

        if (triggerValue > 0.5f &&
            moveInput.magnitude > 0.1f &&
            Time.time > lastTeleportTime + teleportCooldown)
        {
            if (hudManager.UseMP(15f)) // MP 15 소모
            {
                // 1) 컨트롤러 기준 이동 방향 (Y=0)
                Vector3 moveDir = new Vector3(moveInput.x, 0f, moveInput.y).normalized;
                Vector3 worldDir = leftControllerTransform.TransformDirection(moveDir);

                // Y축 보정
                worldDir.y = 0f;
                worldDir = worldDir.sqrMagnitude > 0 ? worldDir.normalized : Vector3.zero;

                Vector3 teleportTarget = xrOriginTransform.position + worldDir * teleportDistance;

                // 순간이동 이펙트 재생
                if (teleportEffectPrefab != null)
                {
                    GameObject effect = Instantiate(teleportEffectPrefab, xrOriginTransform.position, Quaternion.identity);
                    Destroy(effect, 2.0f);
                }

                // 순간이동 사운드 재생
                if (teleportSound != null)
                {
                    AudioSource.PlayClipAtPoint(teleportSound, xrOriginTransform.position);
                }

                xrOriginTransform.position = teleportTarget;
                lastTeleportTime = Time.time;
            }
        }
    }
}
