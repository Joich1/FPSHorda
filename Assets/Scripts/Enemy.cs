using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public event Action<Enemy> OnEnemyDied;

    [Header("vida inimigo")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float moveSpeed = 3f;

    [Header("Dano")]
    [SerializeField] private float attackDamage = 15f;
    [SerializeField] private float attackRangeX = 1.5f;
    [SerializeField] private float attackRangeZ = 1.5f;
    [SerializeField] private float attackCooldown = 1.5f;

    private float currentHealth;
    private float nextAttackTime = 0f;
    private Transform playerTarget;
    private PlayerHealth playerHealth;

    private void Awake()
    {
        currentHealth = maxHealth;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTarget = playerObj.transform;
            playerHealth = playerObj.GetComponent<PlayerHealth>();
        }
    }

    private void Update()
    {
        if (playerTarget == null) return;

        Vector3 toPlayer = playerTarget.position - transform.position;
        Vector3 flatDirection = new Vector3(toPlayer.x, 0f, toPlayer.z);
        float distance = flatDirection.magnitude;
        float heightDifference = Mathf.Abs(toPlayer.y);

        if (distance > 0.01f)
        {
            transform.LookAt(new Vector3(playerTarget.position.x, transform.position.y, playerTarget.position.z));
        }

        bool horizontalRange = distance <= attackRangeX;
        bool verticalRange = heightDifference <= attackRangeZ;

        // Se estiver longe, anda até o jogador; se já chegou no alcance, ataca
        if (verticalRange && horizontalRange)
        {
            TryAttackPlayer();
        }
        else if( distance > attackRangeX)
        {
            if (distance > 0.01f)
            {
                transform.position += flatDirection.normalized * moveSpeed * Time.deltaTime;
            }
        }
    }

    private void TryAttackPlayer()
    {
        if (Time.time < nextAttackTime || playerHealth == null)
        {
            return;
        }

        nextAttackTime = Time.time + attackCooldown;
        playerHealth.TakeDamage(attackDamage);
    }

    public void TakeDamage(float amount)
    {
        if (amount <= 0f) return;

        currentHealth -= amount;
        Debug.Log(gameObject.name + " recebeu " + amount + " de dano. Vida restante: " + currentHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log(gameObject.name + " morreu");
        OnEnemyDied?.Invoke(this);
        Destroy(gameObject);
    }
}