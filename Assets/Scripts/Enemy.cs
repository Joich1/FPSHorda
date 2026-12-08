using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public event Action<Enemy> OnEnemyDied;

    [Header("vida inimigo")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float moveSpeed = 3f;

    [Header("Dano")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackRange = 1.6f;
    [SerializeField] private float attackCooldown = 1.5f;

    private float currentHealth;
    private Transform playerTarget;

    private void Awake()
    {
        currentHealth = maxHealth;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTarget = playerObj.transform;
        }
    }

    private void Update()
    {
        if (playerTarget == null) return;

        Vector3 direction = (playerTarget.position - transform.position);
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            transform.position += direction.normalized * moveSpeed * Time.deltaTime;
            transform.LookAt(new Vector3(playerTarget.position.x, transform.position.y, playerTarget.position.z));
        }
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
        Debug.Log(gameObject.name + " foi derrotado!");
        OnEnemyDied?.Invoke(this);
        Destroy(gameObject);
    }
}