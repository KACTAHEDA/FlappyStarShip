using UnityEngine;

public class ObjectRemover : MonoBehaviour
{
    [SerializeField] private EnemyGenerator _enemyGenerator;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Enemy enemy))
        {
            _enemyGenerator.Despawn(enemy);
        }
    }
}
