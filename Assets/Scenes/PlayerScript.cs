using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float playerSpeed = 5f;
    private TransferItems transferItems;
    public float attackDamage = 20f;
    public float interactionRange;
 public RandomObjectSpawn gameController;
     public Inventory inventory;
private InventoryUIManager inventoryUI;
     public ResourceType resourceType;
     public MainBuilding mainBuilding;
    void Start()
    {
          transferItems = GetComponent<TransferItems>();
      inventory = GetComponent<Inventory>(); 


   inventoryUI = GetComponent<InventoryUIManager>();
    if (inventoryUI != null)
    {
        inventoryUI.Initialize(inventory);
    }
    }

    // Update is called once per frame
    void Update()
    {
    MovePlayer();

     if (Input.GetKeyDown(KeyCode.Alpha1)) // Press "1" to spawn using the first config
        {
           gameController.Spawn(0);
          
        }

        if (Input.GetKeyDown(KeyCode.Alpha2)) // Press "2" to spawn using the second config
        {
             gameController.Spawn(1);
        }

          if (Input.GetKeyDown(KeyCode.Alpha3)) // Press "2" to spawn using the second config
        {
             inventory.PrintInventory();
        }
         if (Input.GetKeyDown(KeyCode.Alpha4)) // Press "2" to spawn using the second config
        {
             InteractWithStorage();
        }

         if (Input.GetKeyDown(KeyCode.Space)) // Example: Left-click for attack
        {
            AttemptDamage();
             
        }
         if (Input.GetKeyDown(KeyCode.I))
        {
        inventoryUI.ToggleInventory();
        }

         if (Input.GetKeyDown(KeyCode.Escape)) // Example: Left-click for attack
        {
            inventoryUI.CloseStorageInventory();
            inventoryUI.ToggleInventory();
             
        }

    }


   public void MovePlayer()
   {
    
        float horizontal = Input.GetAxis("Horizontal"); 
        float vertical = Input.GetAxis("Vertical");  

        
        Vector3 movement = new Vector3(horizontal, 0, vertical);

       
        transform.Translate(movement * playerSpeed * Time.deltaTime, Space.World);

   }

 private void AttemptDamage()
{
    // Find all colliders in range
    Collider[] hitColliders = Physics.OverlapSphere(transform.position, interactionRange);

    // Variables to track the nearest damageable object
    Health nearestHealth = null;
    float closestDistance = float.MaxValue;

    foreach (var hitCollider in hitColliders)
    {
        // Look for the Health component on the collider
        Health health = hitCollider.GetComponent<Health>();
        if (health != null && health.currentHealth > 0) // Ensure it's alive
        {
            float distance = Vector3.Distance(transform.position, hitCollider.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearestHealth = health;
            }
        }
    }



    // Apply damage to the nearest target, if any
    if (nearestHealth != null)
    {
        nearestHealth.TakeDamage(attackDamage, this.gameObject); // Pass the player as the instigator
        Debug.Log("Damaged: " + nearestHealth.name);
    }
    else
    {
        Debug.Log("No valid target in range.");
    }
}
   private void InteractWithStorage()
{
    // Find all colliders within range
    Collider[] hitColliders = Physics.OverlapSphere(transform.position, interactionRange);
    
    // Variables to track the nearest storage object
    Storage nearestStorage = null;
    float closestDistance = float.MaxValue;
    
    foreach (var hitCollider in hitColliders)
    {
        Storage storage = hitCollider.GetComponent<Storage>();
        if (storage != null)
        {
            float distance = Vector3.Distance(transform.position, hitCollider.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearestStorage = storage;
            }
        }
    }
    
    if (nearestStorage != null)
    {
        // Pass the storage's inventory to the UI manager
        inventoryUI.OpenStorageInventory(nearestStorage.inventory);
    }
    else
    {
        Debug.LogWarning("No storage found within range.");
    }
}
   //Test
private void OnDrawGizmosSelected()
{
    Gizmos.color = Color.yellow;
    Gizmos.DrawWireSphere(transform.position, interactionRange);

    Collider[] hitColliders = Physics.OverlapSphere(transform.position, interactionRange);
    foreach (var hitCollider in hitColliders)
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(hitCollider.transform.position, 0.2f); // Mark each detected object
    }
}
}

