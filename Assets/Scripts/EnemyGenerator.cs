using UnityEngine;
using System.Collections;
using System;

public class EnemyGenerator : MonoBehaviour
{
    [SerializeField] private float _delay;
    [SerializeField] private float _lowerBound;
    [SerializeField] private float _upperBound;
    [SerializeField] private ObjectPool _pool;

    public event Action ForceDespawned;

    private void Start()
    {
        StartCoroutine(GenerateEnemys());
    }

    public void Despawn(Enemy enemy)
    {
        enemy.Died -= ForceDespawn;
        _pool.PutObject(enemy);
    }

    private IEnumerator GenerateEnemys()
    {
        var wait = new WaitForSeconds(_delay);

        while (enabled) 
        {
            yield return wait;
            Spawn();
        }
    }

    private void Spawn()
    {
        float spawnPositionY = UnityEngine.Random.Range(_upperBound, _lowerBound);
        Vector3 spawnPoint = new Vector3(transform.position.x, spawnPositionY, transform.position.z);

        var enemy = _pool.GetObject();
        enemy.Died += ForceDespawn;
        enemy.gameObject.SetActive(true);
        enemy.transform.position = spawnPoint;
    }

    private void ForceDespawn(Enemy enemy)
    {
        ForceDespawned?.Invoke();       
        Despawn(enemy);
    }
}
