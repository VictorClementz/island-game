using UnityEngine;

public interface IDeathHandler
{
    void OnDeath(GameObject killer); // Pass the entity responsible for the death
}
