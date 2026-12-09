using TMPro;
using UnityEngine;


public class GameHud : MonoBehaviour
{

    [Header("UI elements")] 
    [SerializeField] private Gun gun;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private WaveSpawner waveSpawner;
    
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text waveText;

    private void Update()
    {
        if(gun != null && ammoText != null)
        {
            ammoText.text = gun.GetAmmo().ToString();
        }
        if(playerHealth != null && healthText != null)
        {
            healthText.text = playerHealth.GetHealth().ToString();
        }
        if(waveSpawner != null && waveText != null)
        {
            waveText.text = waveSpawner.GetWave().ToString();
        }
    }
}
