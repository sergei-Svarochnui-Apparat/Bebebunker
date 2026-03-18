using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHealth;
    public float currentHealth;
    
    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            IsDead();
        }
    }
    
    public void IsDead()
    {
        Destroy(gameObject);
        print("мёртв");
    }
    void Update()
    {
        
    }
}
