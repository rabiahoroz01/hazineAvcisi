using UnityEngine;
using System.Collections;

public class ItemSpawner : MonoBehaviour
{
    // Inspector'da atayacaðýmýz tüm Prefab'lar (Havuç, Bomba, Portakal, vb.)
    public GameObject[] collectiblePrefabs;

    // Düþürme aralýðý (Rastgelelik)
    public float minSpawnDelay = 1.0f;
    public float maxSpawnDelay = 3.0f;

    // Öðelerin düþeceði X koordinat aralýðý
    public float minX = -8f;
    public float maxX = 8f;

    public float spawnY = 6f; // Öðelerin nereden düþeceði (Ekranýn üst kýsmý)

    void Start()
    {
        // Düþürme döngüsünü baþlat
        StartCoroutine(SpawnItemsRoutine());
    }

    IEnumerator SpawnItemsRoutine()
    {
        while (true)
        {
            // Rastgele bekleme süresi
            float spawnDelay = Random.Range(minSpawnDelay, maxSpawnDelay);
            yield return new WaitForSeconds(spawnDelay);

            SpawnItem();
        }
    }

    void SpawnItem()
    {
        // 1. Düþürülecek rastgele bir Prefab seç
        if (collectiblePrefabs.Length == 0) return; // Liste boþsa dur

        int randomIndex = Random.Range(0, collectiblePrefabs.Length);
        GameObject itemToSpawn = collectiblePrefabs[randomIndex];

        // 2. Rastgele X pozisyonu seç
        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition = new Vector3(randomX, spawnY, 0);

        // 3. Öðeyi oluþtur!
        Instantiate(itemToSpawn, spawnPosition, Quaternion.identity);
    }
}