using UnityEngine;
using UnityEngine.InputSystem;

public class SwordController : MonoBehaviour
{
    [Header("References")]
    public GameObject swordObject;                  // 활성화/비활성화할 검 오브젝트
    public Transform rightControllerTransform;      // 검이 따라다닐 XR 오른손

    [Header("Input Action")]
    public InputActionReference gripButton;         // Grip 버튼 (Input System)

    [Header("Rotation Offset")]
    public Vector3 rotationOffset = new Vector3(0f, 90f, 45f);

    private bool isSwordSummoned = false;

    private void OnEnable()
    {
        if (gripButton != null)
        {
            gripButton.action.Enable();
            gripButton.action.started += OnGripPressed;
            gripButton.action.canceled += OnGripReleased;
        }
    }

    private void OnDisable()
    {
        if (gripButton != null)
        {
            gripButton.action.started -= OnGripPressed;
            gripButton.action.canceled -= OnGripReleased;
            gripButton.action.Disable();
        }
    }

    private void Update()
    {
        UpdateSwordPosition();
    }

    // ───────────────────────── 소환 상태 업데이트 ─────────────────────────
    private void UpdateSwordPosition()
    {
        if (isSwordSummoned && rightControllerTransform != null && swordObject != null)
        {
            swordObject.transform.position = rightControllerTransform.position;
            swordObject.transform.rotation = rightControllerTransform.rotation * Quaternion.Euler(rotationOffset);
        }
    }

    // ───────────────────────── Input 이벤트 ─────────────────────────
    private void OnGripPressed(InputAction.CallbackContext context)
    {
        if (swordObject != null)
        {
            swordObject.SetActive(true);
            isSwordSummoned = true;
        }
    }

    private void OnGripReleased(InputAction.CallbackContext context)
    {
        if (swordObject != null)
        {
            swordObject.SetActive(false);
            isSwordSummoned = false;
        }
    }
}
