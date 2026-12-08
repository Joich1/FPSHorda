using UnityEngine;

public class PlayerHealth : MonoBehaviour
{

    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    private bool isDead = false;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    // metodo publico chamado pelo inimigo quando ele acerta um ataque
    private void takeDamage(float amount)
    {
        if(isDead == true || amount <= 0f)
        {
            currentHealth -= amount;
            currentHealth = Mathf.Max(0f, currentHealth);
            Debug.Log(amount + " dano. " + "vida: " + currentHealth);

            if (currentHealth <= 0f)
            {
                Die();
            }
        }
    }

    private void Die()
    {
         if(isDead) return;

         isDead = true;
         Debug.Log("morreu");

         Cursor.lockState = CursorLockMode.None;
         Cursor.visible = true;

         Time.timeScale = 0f;

    }

}
