using UnityEngine;

public class Gun : MonoBehaviour
{
    [Header("Tiro e Dano")]
    [SerializeField] private float range = 100f;
    [SerializeField] private float damage = 25f;
    [SerializeField] private float fireCooldown = 0.25f;
    [SerializeField] private Transform FireOrigin;

    [Header("Animação")]
    [SerializeField] private Animator armAnimator;
    [SerializeField] private float reloadDuration = 1.0f;

    [Header("Munição")]
    // Quantidade de balas; quando chega a 0, não atira mais
    [SerializeField] private int ammunition = 15;

    private int maxAmmunition = 15;
    private float nextfireTime = 0f;
    private float reloadFinishTime = 0f;

    private void Awake()
    {
        // Guarda o valor inicial da munição para usar na recarga
        maxAmmunition = ammunition;
    }

    public int GetAmmo()
    {
        return ammunition;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Reload();
        }

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    private void Reload()
    {
        // Evita recarregar de novo enquanto já está recarregando ou se já está cheio
        if (Time.time < reloadFinishTime || ammunition == maxAmmunition)
        {
            return;
        }

        ammunition = maxAmmunition;
        reloadFinishTime = Time.time + reloadDuration;

        // Dispara a animação de recarregar no Animator
        if (armAnimator != null)
        {
            armAnimator.SetTrigger("Reload");
        }

        Debug.Log("Recarregou, agora tem " + ammunition + " balas");
    }

    private void Shoot()
    {
        // Bloqueia o tiro enquanto a recarga não termina
        if (Time.time < reloadFinishTime)
        {
            Debug.Log("Recarregando...");
            return;
        }

        // Respeita o tempo mínimo entre um tiro e outro
        if (Time.time < nextfireTime)
        {
            Debug.Log("não da pra atirar otario");
            return;
        }

        // Se não tem bala, já avisa e sai da função antes de atirar
        if (ammunition <= 0)
        {
            Debug.Log("Sem balas");
            return;
        }

        nextfireTime = Time.time + fireCooldown;
        // Gasta 1 bala
        ammunition--;

        if (armAnimator != null)
        {
            armAnimator.SetTrigger("Shoot");
        }

        RaycastHit hit;
        Vector3 origin = FireOrigin != null ? FireOrigin.position : transform.position;
        Vector3 direction = FireOrigin != null ? FireOrigin.forward : transform.forward;

        Debug.DrawRay(origin, direction * range, Color.red, 1f);

        if (Physics.Raycast(origin, direction, out hit, range))
        {
            Enemy enemy = hit.collider.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Debug.Log("Acertou inimigo! Faltam " + ammunition + " balas");
            }
            else
            {
                Debug.Log("acertou: " + hit.collider.name + " mas não é inimigo, faltam " + ammunition + " balas");
            }
        }
        else
        {
            Debug.Log("Errou o tiro, faltam " + ammunition + " balas");
        }
    }
}