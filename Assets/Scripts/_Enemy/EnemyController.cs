using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    [Header("Basic Settings")]
    public int HP = 100;

    [Header("Special Effects / Sounds")]
    public GameObject hitEffectPrefab;
    public AudioClip hitSound;
    public GameObject teleportEffectPrefab;
    public AudioClip teleportSound;
    public GameObject buffEffectPrefab;
    public AudioClip rushSound;

    [Header("Player References")]
    public MagicController magicController;
    public GameObject swordObject;

    [Header("Axe Attack Collider")]
    public Collider axeCollider;

    [Header("UI 연결")]
    public GameObject victoryText;
    public Slider hpSlider;

    [Header("Pattern Settings")]
    public float rushSpeed = 8.0f;
    public float buffAnimLength = 1.5f;
    public float rushDuration = 1.0f;
    public float rushTriggerDist = 5.0f;

    private GameObject player;
    private Animator ani;
    private NavMeshAgent navMesh;
    private AudioSource audioSource;

    private Vector3 originalPosition;
    private bool[] patternTriggered = new bool[2];
    private bool isPatternMode = false;
    private bool isAttack = false;
    private bool isRushing = false;
    private bool isInvincible = false;

    private void Start()
    {
        player = GameObject.Find("XR Origin (XR Rig)");
        navMesh = GetComponent<NavMeshAgent>();
        ani = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        if (player != null)
            navMesh.destination = player.transform.position;

        originalPosition = transform.position;

        if (victoryText != null)
            victoryText.SetActive(false);

        if (hpSlider != null)
        {
            hpSlider.maxValue = HP;
            hpSlider.value = HP;
        }
    }

    private void Update()
    {
        if (player == null || isPatternMode || isRushing)
            return;

        CheckPatternTrigger();
        UpdateMovement();
    }

    // ───────────────────────── 이동 및 공격 업데이트 ─────────────────────────
    private void UpdateMovement()
    {
        bool isMoving = navMesh.velocity.sqrMagnitude > 0.05f && !navMesh.isStopped;
        ani.SetBool("Idle", !isMoving);

        float dist = Vector3.Distance(player.transform.position, transform.position);

        if (!isAttack)
        {
            navMesh.isStopped = false;
            navMesh.destination = player.transform.position;

            if (dist <= 3f)
            {
                navMesh.isStopped = true;
                ani.SetBool("Attack", true);
                StartCoroutine(Attack());
            }
            else
            {
                ani.SetBool("Attack", false);
            }
        }
    }

    private IEnumerator Attack()
    {
        isAttack = true;
        yield return new WaitForSeconds(0.5f);
        ani.SetBool("Attack", false);
        isAttack = false;
    }

    // ───────────────────────── 패턴 트리거 체크 ─────────────────────────
    private void CheckPatternTrigger()
    {
        if (!patternTriggered[0] && HP <= 70)
        {
            patternTriggered[0] = true;
            StartRushInvincible();
            StartCoroutine(PatternRush());
        }
        else if (!patternTriggered[1] && HP <= 30)
        {
            patternTriggered[1] = true;
            StartRushInvincible();
            StartCoroutine(PatternRush());
        }
    }

    // ───────────────────────── 러시 패턴 ─────────────────────────
    private IEnumerator PatternRush()
    {
        isPatternMode = true;

        navMesh.isStopped = true;

        PlayTeleportEffect(transform.position);
        PlayTeleportSound(transform.position);

        transform.position = originalPosition;
        transform.rotation = Quaternion.Euler(0, 180, 0);
        navMesh.Warp(originalPosition);

        yield return new WaitUntil(() => ani.GetBool("Attack") == false);

        PlayBuffEffect(transform.position);
        ani.SetTrigger("Buff");
        yield return new WaitForSeconds(buffAnimLength);

        ani.SetBool("Idle", false);
        navMesh.ResetPath();
        navMesh.isStopped = false;
        navMesh.speed = rushSpeed;
        navMesh.SetDestination(player.transform.position);

        for (int i = 0; i < 3; i++)
        {
            while (Vector3.Distance(transform.position, player.transform.position) > rushTriggerDist)
            {
                navMesh.SetDestination(player.transform.position);
                yield return null;
            }

            Vector3 dir = (player.transform.position - transform.position).normalized;

            navMesh.isStopped = true;
            navMesh.enabled = false;
            StartRushInvincible();
            yield return StartCoroutine(RushMove(dir));
            StopRushInvincible();

            navMesh.enabled = true;
            navMesh.Warp(transform.position);
            navMesh.ResetPath();
            navMesh.isStopped = false;
            navMesh.speed = rushSpeed;
            navMesh.SetDestination(player.transform.position);

            yield return StartCoroutine(EnsureRunStarts());
        }

        navMesh.speed = 3.5f;
        isPatternMode = false;
    }

    private IEnumerator EnsureRunStarts()
    {
        ani.SetBool("Idle", false);

        float wait = 0f, maxWait = 0.5f;
        while (wait < maxWait && navMesh.velocity.sqrMagnitude < 0.05f)
        {
            wait += Time.deltaTime;
            yield return null;
        }
    }

    private IEnumerator RushMove(Vector3 dir)
    {
        isRushing = true;
        ani.SetBool("Idle", false);

        PlayRushSound(transform.position);

        float t = 0f;
        while (t < rushDuration)
        {
            transform.position += dir * rushSpeed * Time.deltaTime;
            t += Time.deltaTime;
            yield return null;
        }

        ani.SetBool("Idle", true);
        isRushing = false;
    }

    // ───────────────────────── 이펙트 / 사운드 처리 ─────────────────────────
    private void PlayTeleportEffect(Vector3 position)
    {
        if (teleportEffectPrefab != null)
        {
            GameObject effect = Instantiate(teleportEffectPrefab, position, Quaternion.identity);
            Destroy(effect, 2.0f);
        }
    }

    private void PlayBuffEffect(Vector3 position)
    {
        if (buffEffectPrefab != null)
        {
            GameObject effect = Instantiate(buffEffectPrefab, position, Quaternion.identity);
            Destroy(effect, 2.5f);
        }
    }

    private void PlayTeleportSound(Vector3 position)
    {
        if (teleportSound != null)
            AudioSource.PlayClipAtPoint(teleportSound, position);
    }

    private void PlayRushSound(Vector3 position)
    {
        if (rushSound != null)
            AudioSource.PlayClipAtPoint(rushSound, position);
    }

    // ───────────────────────── 무적 상태 관리 ─────────────────────────
    private void StartRushInvincible() => isInvincible = true;
    private void StopRushInvincible() => isInvincible = false;

    // ───────────────────────── 데미지 처리 ─────────────────────────
    public void TakeDamage(int dmg)
    {
        if (isInvincible)
            return;

        HP -= dmg;

        if (hpSlider != null)
            hpSlider.value = HP;

        PlayHitEffect();
        PlayHitSound();

        if (HP <= 0)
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
            audioSource.PlayOneShot(hitSound);
    }

    private void Die()
    {
        ani.SetTrigger("Die");
        StartCoroutine(DieSequence());

        if (magicController != null)
            magicController.enabled = false;

        if (swordObject != null)
            Destroy(swordObject);
    }

    private IEnumerator DieSequence()
    {
        yield return new WaitForSeconds(2.0f);

        if (victoryText != null)
            victoryText.SetActive(true);
    }
}
