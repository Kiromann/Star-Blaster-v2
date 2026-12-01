using UnityEngine;

public class PathFinding : MonoBehaviour
{
    // Referensi ke EnemySpawner untuk mengambil konfigurasi wave
    EnemySpawner enemySpawner;

    // Menyimpan konfigurasi wave yang sedang digunakan
    WaveConfigSO waveConfig;

    // Menyimpan seluruh waypoint yang akan dilewati enemy
    Transform[] wayPoints;

    // Indeks waypoint yang sedang dituju, dimulai dari 0
    int wayPointsIndex = 0;

    void Start()
    {
        // Mencari EnemySpawner yang ada di scene
        enemySpawner = FindFirstObjectByType<EnemySpawner>();

        // Mengambil konfigurasi wave dari EnemySpawner
        waveConfig = enemySpawner.GetCurrentWave();

        // Mengambil seluruh waypoint dari konfigurasi wave
        wayPoints = waveConfig.GetWaypoints();

        // Menempatkan enemy di posisi waypoint awal
        transform.position = waveConfig.GetStartingWaypoint().position;
    }

    void Update()
    {
        // Memanggil fungsi untuk menggerakkan enemy mengikuti jalur
        FollowPath();
    }

    void FollowPath()
    {
        // Mengecek apakah masih ada waypoint yang harus dituju
        if (wayPointsIndex < wayPoints.Length)
        {
            // Mengambil posisi waypoint yang sedang dituju
            Vector3 targetPosition = wayPoints[wayPointsIndex].position;

            // Menghitung jarak pergerakan enemy setiap frame
            float moveDelta = waveConfig.GetEnemyMoveSpeed() * Time.deltaTime;

            // Menggerakkan enemy menuju waypoint
            transform.position = Vector2.MoveTowards(
                transform.position,
                targetPosition,
                moveDelta
            );

            // Mengecek apakah enemy sudah sampai di waypoint
            if (transform.position == targetPosition)
            {
                // Beralih ke waypoint berikutnya
                wayPointsIndex++;
            }
        }
        else
        {
            // Menghancurkan enemy setelah seluruh waypoint dilewati
            Destroy(gameObject);
        }
    }
}