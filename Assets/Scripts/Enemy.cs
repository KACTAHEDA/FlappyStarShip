using UnityEngine;
using System;
using System.Collections;

public class Enemy : MonoBehaviour, IDamageable , IDamageDealer
{
    [SerializeField] private float _shootInterval = 2f;
    [SerializeField] private Shooter _shooter;

    private Coroutine _shootCoroutine;

    public event Action<Enemy> Died;

    private void Awake()
    {
        _shooter.Init();
    }

    private void OnEnable()
    {
        StartShooting();
    }

    public void TakeDamage()
    {
        Died?.Invoke(this);
    }

    private void StartShooting()
    {
        if(_shootCoroutine != null)
        {
            StopCoroutine(_shootCoroutine);
        }

        _shootCoroutine = StartCoroutine(ShootCoroutine());
    }

    private IEnumerator ShootCoroutine()
    {
        WaitForSeconds interval = new WaitForSeconds(_shootInterval);

        while (gameObject.activeInHierarchy)
        {
            yield return interval;

            _shooter.Shoot();
        }
    }

    public void DealDamage(IDamageable target)
    {
        target.TakeDamage();
    }
}
