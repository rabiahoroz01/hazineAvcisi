using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    // YENÝ EK: Buraya Unity'den "Meyve Toplama" (Para) sesini sürükle
    public AudioClip positiveSound;

    // YENÝ EK: Buraya "Bomba" (Hata) sesini sürükle (Ýsteðe baðlý)
    public AudioClip negativeSound;

    // YENÝ EK: Bu Y pozisyonunun altýna düþerse yok ol
    // Karakterinizin ayaðý -4.5 civarýndaysa, -6 iyi bir sýnýrdýr.
    public float killYPosition = -6.0f;

    // Karakter (Player) bu nesneye çarptýðýnda (Toplama)
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                string itemType = gameObject.tag;

                if (itemType == "PositiveItem")
                {
                    GameManager.Instance.AddScore(10);

                    // --- YENÝ EKLENEN KOD BURADA ---
                    // Pozitif sesi çal (Eðer atanmýþsa)
                    if (positiveSound != null)
                    {
                        // PlayClipAtPoint: Sesi o noktada çalar ve obje yok olsa bile ses devam eder.
                        AudioSource.PlayClipAtPoint(positiveSound, transform.position);
                    }
                    // --- YENÝ KOD BÝTÝÞÝ ---
                }
                else if (itemType == "NegativeItem")
                {
                    GameManager.Instance.AddScore(-15);

                    // --- YENÝ EKLENEN KOD BURADA ---
                    // Negatif sesi çal (Eðer atanmýþsa)
                    if (negativeSound != null)
                    {
                        AudioSource.PlayClipAtPoint(negativeSound, transform.position);
                    }
                    // --- YENÝ KOD BÝTÝÞÝ ---
                }
            }
            Destroy(gameObject);
        }
    }

    // YENÝ EK: Her frame pozisyonu kontrol et (Yere Düþme)
    void Update()
    {
        // Obje, belirlenen 'killYPosition' sýnýrýnýn altýna düþtü mü?
        if (transform.position.y < killYPosition)
        {
            // SADECE "PositiveItem" (Meyve/Havuç) kaçýrýlýrsa oyunu etkile
            if (gameObject.CompareTag("PositiveItem"))
            {
                // GameManager'a meyveyi kaçýrdýðýmýzý haber ver
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.HandleMissedItem();
                }
            }

            // Obje ister pozitif ister negatif olsun, sýnýrý geçtiyse yok et
            Destroy(gameObject);
        }
    }
}