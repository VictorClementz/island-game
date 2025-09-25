using UnityEngine;
using UnityEngine.UI;
using System;

public class Health : MonoBehaviour
{
    [Header("Health/Durability Settings")]
    public float maxHealth = 100f;      // Maximum health or durability
    public float currentHealth;         // Current health or durability
    public bool isDurabilityBased = false; // If true, this represents durability instead of health
     public bool destroyOnDeath = true;

    [Header("Health/Durability Thresholds")]
    public float criticalHealthThreshold = 20f; // Threshold for critical health
    public float damageMultiplier = 1f; // Multiplier for damage taken (can be used for special conditions)

    public Action<float> OnHealthChanged; // Event for health change (if you want to subscribe to it)
    public Action OnHealthDepleted;       // Event for health depleted (object destroyed or health = 0)
    public Action OnCriticalHealth;       // Event for entering critical health status

    [Header("Health Bar Settings")]
    public bool showHealthBar = false;  // Toggle to show or hide health bar
    public float healthBarOffset = 1f; // Offset of the health bar from the object
    public Vector3 healthBarScale = new Vector3(1f, 0.05f, 1f); // Health bar size (thin and oval shaped)
    public Color healthBarColor = Color.red; // Color of the health bar

    private GameObject healthBarObject;
    private RectTransform healthBarFill;

     public GameObject killer;
    private void Start()
    {
        currentHealth = maxHealth; // Initialize the current health to max health

        // Initialize health bar if enabled
        if (showHealthBar)
        {
            CreateHealthBar();
        }
    }

    private void CreateHealthBar()
    {
        // Check if the health bar already exists before creating a new one
        if (healthBarObject != null)
            return;

        // Create the health bar object as a child of this GameObject
        healthBarObject = new GameObject("HealthBar");
        healthBarObject.transform.SetParent(transform);
        healthBarObject.transform.localPosition = new Vector3(0, healthBarOffset, 0);

        // Add a canvas to the health bar (so it can be rendered in 3D space)
        Canvas canvas = healthBarObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace; // Ensure it's in world space
        canvas.sortingOrder = 10; // Optional: Controls the render layer

        // Add a RectTransform to the health bar object
       RectTransform rectTransform = healthBarObject.AddComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(2f, 0.1f); // Thin oval shape (you can adjust this)
       rectTransform.localScale = healthBarScale;

        // Create the fill bar
        GameObject fillBar = new GameObject("HealthBarFill");
        fillBar.transform.SetParent(healthBarObject.transform);

        // Add an image component to represent the health fill
        Image fillImage = fillBar.AddComponent<Image>();
        fillImage.color = healthBarColor; // Set the color of the health bar
        fillBar.GetComponent<RectTransform>().sizeDelta = new Vector2(2f, 0.1f); // Same size as the bar

        // Create a RectTransform for the health bar fill and set its initial size
        healthBarFill = fillBar.GetComponent<RectTransform>();
        healthBarFill.localScale = Vector3.one;

        // Ensure we update the health bar with the current health value
        UpdateHealthBar();
    }
      public interface IDamageable
    {
        void TakeDamage(float damage);
      //  void OnDeath();
    }

   public void TakeDamage(float damage, GameObject killer)
{
    if (currentHealth <= 0) return; // Do nothing if already dead/destroyed

    // Apply damage
    currentHealth -= damage * damageMultiplier;

    // Ensure health does not drop below 0
    if (currentHealth < 0) currentHealth = 0;

    // Trigger health change event
    OnHealthChanged?.Invoke(currentHealth);

    // Update the health bar
    UpdateHealthBar();

    if (currentHealth <= 0)
    {
        // Find and invoke death handler
        IDeathHandler deathHandler = GetComponent<IDeathHandler>();
        if (deathHandler != null)
        {
            Debug.Log(killer);
            deathHandler.OnDeath(killer);
            Debug.Log("Test deathhander");
        }

        if (destroyOnDeath)
        {
            Destroy(gameObject);
        }
    }
}
    

    public void Heal(float amount)
    {
        if (currentHealth <= 0) return; // Cannot heal if already dead/destroyed

        // Apply healing
        currentHealth += amount;

        // Ensure health does not exceed max health
        if (currentHealth > maxHealth) currentHealth = maxHealth;

        // Trigger health change event
        OnHealthChanged?.Invoke(currentHealth);

        // Update the health bar
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (healthBarFill != null)
        {
            float fillAmount = currentHealth / maxHealth;
            healthBarFill.localScale = new Vector3(fillAmount, 1f, 1f); // Adjust width based on health
        }
    }

    private void HandleDepletion()
    {
        // Call the depletion event (e.g., destroy the object or trigger effects)
        OnHealthDepleted?.Invoke();

        // Optionally destroy the GameObject when health is depleted
        if (isDurabilityBased)
        {
            Destroy(gameObject); // Destroy the object when durability reaches 0
        }
        else
        {
            // For health, you could play a death animation or something similar.
            // Destroy the player or object
            Destroy(gameObject);
        }
    }

    // You can optionally call this method to reset health to full value
    public void ResetHealth()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth);

        // Update the health bar
        UpdateHealthBar();
    }

   

    private void OnDrawGizmos()
    {
        // Visualize health in the editor (if you want)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 1f); // Example: Draw a sphere around the object
    }
}
