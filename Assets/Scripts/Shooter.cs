using System.Collections;
using UnityEngine;

public class Shooter : MonoBehaviour
{
    [Header("Base Variables")]
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] float projectileSpeed = 10f;
    [SerializeField] float projectileLifeTime = 5f;
    [SerializeField] float projectileFireRate = 0.3f;
    
    [Header("Ai Variables")]
    [SerializeField] bool useAi;
    [SerializeField] float projectileSpawnVariance = 0f;
    [SerializeField] float projectileMinimumSpawn = 0.3f;

    [HideInInspector] public bool isFiring;
    Coroutine fireCoroutine;
    AudioManager audioManager;

    void Start()
    {
        audioManager = FindFirstObjectByType<AudioManager>();

        if (useAi)
        {
            isFiring = true;
        }
    }

    void Update()
    {
        Fire();
    }

    void Fire()
    {
        if (isFiring && fireCoroutine == null)
        {
            // repeat firing projectile
            fireCoroutine = StartCoroutine(FireContinuesly());
        }
        else if (!isFiring && fireCoroutine != null)
        {
            // stop firing projectile
            StopCoroutine(fireCoroutine);
            fireCoroutine = null;
        }
    }

    IEnumerator FireContinuesly()
    {
        while(true)
        {
            GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

            projectile.transform.rotation = transform.rotation; // posisi hadap projectile = posisi hadap objek yg punya script ini

            Rigidbody2D prjoectileMovement = projectile.GetComponent<Rigidbody2D>();
            prjoectileMovement.linearVelocity = transform.up * projectileSpeed; // jalur maju projectile = move tool up(hijau) objek

            Destroy(projectile, projectileLifeTime);
            
            float projectileSpawn = Random.Range(projectileFireRate - projectileSpawnVariance, projectileFireRate + projectileSpawnVariance);
            projectileSpawn = Mathf.Clamp(projectileSpawn, projectileMinimumSpawn, float.MaxValue);

            audioManager.PlayShootSFX();

            yield return new WaitForSeconds(projectileSpawn);
        } 
    }
}
