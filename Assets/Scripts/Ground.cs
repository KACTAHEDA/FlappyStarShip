using UnityEngine;

public class Ground : MonoBehaviour, IDamageDealer
{
    public void DealDamage(IDamageable target)
    {
        target.TakeDamage();
    }
}
