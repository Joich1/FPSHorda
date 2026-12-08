using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida do Jogador")]
    [SerializeField] private float maxHealth = 100f;

    // Vida atual do jogador; quando chega a 0, ele morre
    private float currentHealth;
    private bool isDead = false;

    private void Awake()
    {
        // Começa com a vida cheia ao iniciar o jogo
        currentHealth = maxHealth;
    }

    // Método público chamado pelo inimigo quando ele acerta um ataque
    public void TakeDamage(float amount)
    {
        // Se já morreu ou o dano for inválido, não faz nada
        if (isDead || amount <= 0f)
        {
            return;
        }

        currentHealth -= amount;
        currentHealth = Mathf.Max(0f, currentHealth);
        Debug.Log("Jogador levou " + amount + " de dano. Vida restante: " + currentHealth);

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
        Debug.Log("GAME OVER! O jogador morreu.");

        // Solta o mouse para facilitar mexer na tela/editor se precisar
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Pausa o tempo do jogo no Game Over
        Time.timeScale = 0f;
    }
}