using UnityEngine;

public class ScoreSystem : MonoBehaviour
{
    [SerializeField] private ScoreCounter _counter;
    [SerializeField] private ScoreView _scoreView;
    [SerializeField] private EnemyGenerator _enemyGenerator;

    private void OnEnable()
    {
        _enemyGenerator.ForceDespawned += ChangeScore;
        _counter.ScoreChanged += ShowCurentScore;
    }

    private void OnDisable()
    {
        _enemyGenerator.ForceDespawned -= ChangeScore;
        _counter.ScoreChanged -= ShowCurentScore;
    }

    private void ChangeScore()
    {
        _counter.Add();
    }

    private void ShowCurentScore(int score)
    {
        _scoreView.ShowChangedScore(_counter.Score);
    }
}
