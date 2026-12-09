using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{

    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    private bool isDead = false;

    public int GetHealth()
    {
        return (int)currentHealth;
    }


    private void Awake()
    {
        currentHealth = maxHealth;
    }

    // metodo publico chamado pelo inimigo quando ele acerta um ataque
    public void TakeDamage(float amount)
    {
        if(isDead || amount <= 0f)
        {
            return;
        }

        currentHealth -= amount;
        currentHealth = Mathf.Max(0f, currentHealth);
        Debug.Log(amount + " dano. " + "vida: " + currentHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }
    private void Die()
    {
        if (isDead)
        {
             return;
        }

         isDead = true;
         Debug.Log("player morreu");

         Cursor.lockState = CursorLockMode.None;
         Cursor.visible = true;

         Time.timeScale = 0f;

    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        isDead = false;
        currentHealth = maxHealth;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}
