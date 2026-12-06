using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] private float range = 100f;
    [SerializeField] private float damage = 25f;
    [SerializeField] private float fireCooldwn = 0.25f;
    [SerializeField] private Transform FireOrigin;
    [SerializeField] private Animator armAnimator;

    // Quantidade de balas; quando chega a 0, não atira mais
    [SerializeField] private int ammunition = 10;

    private int maxAmmunition = 10;
    private float nextfireTime = 0f;


    private void Awake()
    {
        maxAmmunition = ammunition;
    }


    private void Start()
    {
        armAnimator = gameObject.GetComponentInChildren<Animator>();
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
        ammunition = 10;
        Debug.Log("Recarregou, agora tem " + ammunition + " balas");
    }

    private void Shoot()
    {

        if( Time.time < nextfireTime)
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

        nextfireTime = Time.time + fireCooldwn;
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