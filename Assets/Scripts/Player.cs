using System;
using UnityEngine;

[RequireComponent(typeof(PlayerMover))]
[RequireComponent(typeof(ScoreCounter))]
[RequireComponent(typeof(Shooter))]
public class Player : MonoBehaviour, IDamageable
{
    private PlayerMover _mover;
    private ScoreCounter _scoreCounter;
    private Shooter _shooter;

    public event Action GameOver;

    private void Awake()
    {
        _scoreCounter = GetComponent<ScoreCounter>();
        _mover = GetComponent<PlayerMover>();
        _shooter = GetComponent<Shooter>();
        _shooter.Init();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            _shooter.Shoot();
        }
    }

    public void Reset()
    {
        _scoreCounter.Reset();
        _mover.Reset();
    }

    public void TakeDamage()
    {
        GameOver?.Invoke();
    }
}
