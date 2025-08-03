using UnityEngine;
using System.Collections.Generic;

public class SwordHitbox : MonoBehaviour
{
    [Header("Damage Settings")]
    public int damageAmount = 2;

    private HashSet<Collider> hitTargets = new HashSet<Collider>();

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy"))
            return;

        if (hitTargets.Contains(other))
            return;

        hitTargets.Add(other);

        var enemy = other.GetComponentInParent<EnemyController>();
        if (enemy != null)
        {
            enemy.TakeDamage(damageAmount);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (hitTargets.Contains(other))
        {
            hitTargets.Remove(other);
        }
    }
}
