using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

[RequireComponent(typeof(NavMeshAgent))]
public class ResourceNPCScript : MonoBehaviour
{
    [Header("Configuration")]
    public float collectionRange = 2f;
    [SerializeField] private float attackCooldown = 1f;

    private NavMeshAgent agent;
    private ResourceBuildingScript building;
    private GameObject currentTarget;
    private Entity entity;
    private float nextAttackTime;
    
    // Track claimed resources per building instead of globally
    private static Dictionary<ResourceBuildingScript, HashSet<GameObject>> buildingClaimedResources 
        = new Dictionary<ResourceBuildingScript, HashSet<GameObject>>();
    
    private enum State { Searching, MovingToResource, Collecting, ReturningToBuilding }
    private State currentState;
    
    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        entity = GetComponent<Entity>();
        currentState = State.Searching;
    }

    private void OnDestroy()
    {
        if (currentTarget != null && building != null)
        {
            buildingClaimedResources[building].Remove(currentTarget);
        }
    }
    
    public void Initialize(ResourceBuildingScript parentBuilding)
    {
        building = parentBuilding;
        if (!buildingClaimedResources.ContainsKey(building))
        {
            buildingClaimedResources[building] = new HashSet<GameObject>();
        }
    }
    
    private void Update()
    {
        switch (currentState)
        {
            case State.Searching:
                FindNearestResource();
                break;
                
            case State.MovingToResource:
                HandleMovingToResource();
                break;
                
            case State.Collecting:
                HandleCollecting();
                break;
                
            case State.ReturningToBuilding:
                HandleReturningToBuilding();
                break;
        }
    }

    private void HandleMovingToResource()
    {
        if (currentTarget == null)
        {
            currentState = State.Searching;
            return;
        }
        
        if (Vector3.Distance(transform.position, currentTarget.transform.position) <= collectionRange)
        {
            currentState = State.Collecting;
        }
    }

    private void HandleCollecting()
    {
        if (currentTarget == null)
        {
            currentState = State.Searching;
            return;
        }

        if (Time.time < nextAttackTime)
        {
            return;
        }

        var health = currentTarget.GetComponent<Health>();
        if (health != null)
        {
            health.TakeDamage(20, gameObject);
            nextAttackTime = Time.time + attackCooldown;
            if (health.currentHealth <= 0) {
            buildingClaimedResources[building].Remove(currentTarget);
            currentTarget = null;
            currentState = State.ReturningToBuilding;
            }
        }
    }

    private void HandleReturningToBuilding()
    {
        if (Vector3.Distance(transform.position, building.transform.position) <= collectionRange)
        {
            if (entity != null && building.storage != null)
            {
                entity.CollectResource(building.resourceType, 1);
                entity.GetComponent<TransferItems>()?.DepositToStorage(building.storage, building.resourceType, 1);
            }
            currentState = State.Searching;
        }
        else
        {
            agent.SetDestination(building.transform.position);
        }
    }
    
    private void FindNearestResource()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, building.collectionRadius);
        float nearestDistance = float.MaxValue;
        GameObject nearestResource = null;
        
        foreach (var collider in colliders)
        {
            if (collider.GetComponent<DeathHandler>() != null && 
                !buildingClaimedResources[building].Contains(collider.gameObject))
            {
                float distance = Vector3.Distance(transform.position, collider.transform.position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestResource = collider.gameObject;
                }
            }
        }
        
        if (nearestResource != null)
        {
            buildingClaimedResources[building].Add(nearestResource);
            currentTarget = nearestResource;
            agent.SetDestination(currentTarget.transform.position);
            currentState = State.MovingToResource;
        }
    }
}