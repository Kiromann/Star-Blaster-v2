using UnityEngine;

// Membuat template konfigurasi wave yang bisa dibuat melalui Assets > Create
[CreateAssetMenu(fileName = "WaveConfig", menuName = "New WaveConfig")]
public class WaveConfigSO : ScriptableObject
{
    // Daftar prefab musuh yang akan digunakan dalam wave
    [SerializeField] GameObject[] enemyPrefabs;

    // Prefab jalur yang berisi titik-titik waypoint musuh
    [SerializeField] Transform pathPrefab;

    // Kecepatan pergerakan musuh
    [SerializeField] float enemyMoveSpeed = 5f;
    [SerializeField] float timeBetweenSpawn = 1f;
    [SerializeField] float enemySpawnVariance = 0f;
    [SerializeField] float minimumSpawnTime = 0.2f;

    // [SerializeField] float timeBetweenWaves = 1f;
    // [SerializeField] float waveSpawnVariance = 0f;

    // Mengambil jumlah prefab musuh
    public int GetEnemyCount()
    {
        return enemyPrefabs.Length;
    }

    // Mengambil prefab musuh berdasarkan indeks
    public GameObject GetEnemyPrefab(int index)
    {
        return enemyPrefabs[index];
    }

    // Mengambil titik waypoint pertama sebagai titik awal musuh
    public Transform GetStartingWaypoint()
    {
        return pathPrefab.GetChild(0);
    }

    // Mengambil kecepatan pergerakan musuh
    public float GetEnemyMoveSpeed()
    {
        return enemyMoveSpeed;
    }

    // Mengambil semua waypoint dan menyimpannya dalam array
    public Transform[] GetWaypoints()
    {
        Transform[] wayPoints = new Transform[pathPrefab.childCount];

        // Memasukkan setiap Transform child ke dalam array
        for (int i = 0; i < pathPrefab.childCount; i++)
        {
            wayPoints[i] = pathPrefab.GetChild(i);
        }

        // Mengembalikan seluruh daftar waypoint
        return wayPoints;
    }

    public float GetRandomSpawnTime()
    {
        float spawnTime = Random.Range(timeBetweenSpawn - enemySpawnVariance, timeBetweenSpawn + enemySpawnVariance);
        spawnTime = Mathf.Clamp(spawnTime, minimumSpawnTime, float.MaxValue);

        return spawnTime;
    }

    // public float GetTimeBetweenWaves()
    // {
    //     float spawnTime = Random.Range(timeBetweenWaves - waveSpawnVariance, timeBetweenWaves + waveSpawnVariance);
    //     spawnTime = Mathf.Clamp(spawnTime, minimumSpawnTime, float.MaxValue);

    //     return spawnTime;
    // }
}