using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CollisionHandler : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (TryGetComponent(out IDamageDealer damageDealer) && other.TryGetComponent(out IDamageable damageable))
        {
            damageDealer.DealDamage(damageable);
        }
    }
}
