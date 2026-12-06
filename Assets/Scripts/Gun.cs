using Unity.VisualScripting;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] private float range = 100f;
    [SerializeField] private float damage = 25f;
    [SerializeField] private Transform FireOrigin;

    [SerializeField] private Animator armAnimator;

    


    // 10f é a quantidade de balas que o player tem, quando chegar a 0 ele não vai mais atirar
    [SerializeField] private int ammunition = 10;


    void Update()
    {
        if(Input.GetKeyDown(KeyCode.R))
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

        if (armAnimator != null)
        {
            armAnimator.SetTrigger("Shoot");
        }


        // Se não tem bala, já avisa e sai da função antes de atirar
        if (ammunition <= 0)
        {
            Debug.Log("Sem balas");
            return;
        }

        // Gasta 1 bala
        ammunition--;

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
            }
            else
            {
                Debug.Log("acertou: " + hit.collider.name + " mas não é inimigo, " + "faltam " + ammunition + " balas");
            }
        }


        
    }

}

