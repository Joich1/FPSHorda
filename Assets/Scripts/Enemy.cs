using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float moveSpeed = 3f;

    private float currentHealth;
    private Transform playerTarget;

    private void Awake()
    {
        // ele precisa acordar com vida maxima
        currentHealth = maxHealth;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            // caso o player exista, ele vai pegar a referencia do transform do player
            playerTarget = playerObj.transform;
        }
    }
    void Update()
    {
        if (playerTarget == null) return;

        Vector3 direction = (playerTarget.position - transform.position);
        direction.y = 0f;

        if(direction.sqrMagnitude > 0.1f)
        {
            transform.position += direction.normalized * moveSpeed * Time.deltaTime;
            transform.LookAt(new Vector3(playerTarget.position.x, transform.position.y, playerTarget.position.z));
        }

    }


    public void TakeDamage(float amount)
    {
        if (amount <= 0f) return;

        currentHealth -= amount;
        Debug.Log(gameObject.name + " tomou dano: " + amount + ", vida atual: " + currentHealth);

        if(currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log(gameObject.name + "morreu");
        Destroy(gameObject);
    }


}

