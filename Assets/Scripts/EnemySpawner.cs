using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] WaveConfigSO[] waveConfigs;
    [SerializeField] float timeBetweenWaves = 1f;
    [SerializeField] bool isLooping;
    // Menentukan konfigurasi wave melalui Inspector
    WaveConfigSO currentWave;

    void Start()
    {
        // Memanggil fungsi untuk membuat semua enemy
        StartCoroutine(SpawnEnemy());
    }

    IEnumerator SpawnEnemy()
    {
        do{
            foreach (WaveConfigSO wave in waveConfigs)
            {
                currentWave = wave;
            // Melakukan perulangan sesuai jumlah prefab enemy dalam wave
                for (int i = 0; i < currentWave.GetEnemyCount(); i++)
                    {
                        // Membuat enemy di posisi waypoint awal
                        // Quaternion.identity = rotasi default (0, 0, 0)
                        // transform = menjadikan spawner sebagai parent enemy
                        Instantiate(currentWave.GetEnemyPrefab(i),
                        currentWave.GetStartingWaypoint().position,
                        Quaternion.identity, transform);

                        yield return new WaitForSeconds(currentWave.GetRandomSpawnTime());
                    }  
                yield return new WaitForSeconds(timeBetweenWaves);   
            }
        } while(isLooping);
    }

    // Mengembalikan konfigurasi wave yang sedang digunakan
    public WaveConfigSO GetCurrentWave()
    {
        return currentWave;
    }
}