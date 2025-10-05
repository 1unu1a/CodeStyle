using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BulletShooter : MonoBehaviour
{
    [Header("Shooting Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform target;
    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private float shootInterval = 1f;

    private Coroutine _shootingRoutine;

    private void Start()
    {
        if (bulletPrefab == null || target == null)
        {
            Debug.LogError($"{nameof(BulletShooter)}: No bullet prefab or target assigned");
            enabled = false;
            return;
        }

        _shootingRoutine = StartCoroutine(ShootingRoutine());
    }

    private IEnumerator ShootingRoutine()
    {
        while (enabled)
        {
            Shoot();
            yield return new WaitForSeconds(shootInterval);
        }
    }

    private void Shoot()
    {
        Vector3 direction = (target.position - transform.position).normalized;
        GameObject bullet = Instantiate(bulletPrefab, transform.position + direction, Quaternion.LookRotation(direction));

        if (bullet.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.linearVelocity = direction * bulletSpeed;
        }
        else
        {
            Debug.LogWarning("The bullet has no");
        }
    }
}