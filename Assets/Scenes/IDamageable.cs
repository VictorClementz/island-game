using UnityEngine;

public interface IDamageable
{
    void TakeDamage(float damage); // Method to handle damage
    void OnDeath();               // Method to handle death
}