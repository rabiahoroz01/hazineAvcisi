using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Zemin Kontrolü")]
    private Rigidbody2D rb;
    public float checkRadius = 0.2f;

    // YENİ EK: Karakter hareket edebilir mi?
    private bool canMove = true;

    void Start()
    {
        // Rigidbody 2D bileşenini al
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        
    }

    void FixedUpdate()
    {
        if (canMove) // Sadece hareket edebiliyorsa ilerle
        {
            // Yatay Hareket Girişi
            float moveInput = Input.GetAxisRaw("Horizontal"); // -1 (Sol) veya 1 (Sağ)

            // Karakteri hareket ettir
            // NOT: Yeni Unity versiyonlarında "velocity" veya "linearVelocity" kullanılır.
            rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        }
        else // Hareket edemiyorsa (engele çarpmışsa) dur
        {
            rb.linearVelocity = Vector2.zero; // Hızı sıfırla, karakteri durdur
        }
    }

    // YENİ EK: Bir engele çarptığımızda çalışır
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Çarptığı nesnenin Tag'i "Obstacle" mı diye kontrol et
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            canMove = false; // Hareketi durdur
            // Debug.Log("Engele Çarptı!"); // Kontrol için konsola yazdırabiliriz
        }
    }

    // YENİ EK: Engelden ayrıldığımızda çalışır (Zıplama vb.)
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            canMove = true; // Tekrar hareket etmesine izin ver
        }
    }
    // Karakter, Is Trigger olan bir Collider'ın içine girdiğinde çalışır
    // Karakter, Is Trigger olan bir Collider'ın içine girdiğinde çalışır
    // Karakter, Is Trigger olan bir Collider'ın içine girdiğinde çalışır
}