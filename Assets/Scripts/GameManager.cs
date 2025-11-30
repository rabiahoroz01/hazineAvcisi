using UnityEngine;
using TMPro; // TextMeshPro (UI Metinleri) kütüphanesi
using UnityEngine.SceneManagement; // Sahne yönetimi için

public class GameManager : MonoBehaviour
{
    // Singleton (Tekil Örnek): Diðer script'lerin bu script'e kolayca eriþmesini saðlar
    public static GameManager Instance;

    [Header("Skor ve Oyun Ayarlarý")]
    private int score = 0; // Mevcut puaný saklar
    public int maxMissedItems = 5; // Kaç meyve kaçýrýlýrsa oyun biter
    private int missedItems = 0; // Kaçýrýlan meyveleri sayar

    [Header("UI Elementleri (Arayüz)")]
    public TextMeshProUGUI scoreText;    // Skoru gösteren metin (Inspector'da atanacak)
    public TextMeshProUGUI gameOverText; // Oyun Bitti metni (Inspector'da atanacak)
    public GameObject pauseMenuPanel;    // Durdurma Menüsü Paneli (Inspector'da atanacak)

    [Header("Oyun Durumu")]
    private bool isPaused = false;   // Oyun duraklatýldý mý?
    private bool isGameOver = false; // Oyun bitti mi?


    // Awake, Start'tan önce çalýþýr ve Instance'ý ayarlar
    void Awake()
    {
        // Singleton (Tekil Örnek) deseni
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        // Oyun baþladýðýnda arayüzü sýfýrla
        if (scoreText != null)
        {
            scoreText.text = "Puan: " + score;
        }

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }

        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }

        // Zamaný normale döndür
        Time.timeScale = 1f;
    }

    // Update fonksiyonu (Tuþ basýmýný algýlamak için)
    void Update()
    {
        // Eðer "Escape" tuþuna basýldýysa VE oyun bitmediyse
        if (Input.GetKeyDown(KeyCode.Escape) && !isGameOver)
        {
            if (isPaused)
            {
                ResumeGame(); // Oyun zaten durmuþsa, devam ettir
            }
            else
            {
                PauseGame(); // Oyun çalýþýyorsa, durdur
            }
        }
    }

    // Puan Ekleme Fonksiyonu
    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Güncel Puan: " + score);

        if (scoreText != null)
        {
            scoreText.text = "Puan: " + score;
        }
    }

    // Meyve Kaçýrýldýðýnda Çaðrýlýr
    public void HandleMissedItem()
    {
        missedItems++;
        Debug.Log("Meyve kaçýrýldý! Sayý: " + missedItems);

        if (missedItems >= maxMissedItems)
        {
            GameOver();
        }
    }

    // --- BUTONLAR ÝÇÝN GEREKLÝ PUBLIC FONKSÝYONLAR ---

    // Oyunu Durdurma Fonksiyonu
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        pauseMenuPanel.SetActive(true);
    }

    // Oyunu Devam Ettirme Fonksiyonu (Devam Et Butonu için)
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        pauseMenuPanel.SetActive(false);
    }

    // Ana Menüye Dönme Fonksiyonu (Ana Menü Butonu için)
    public void LoadAnaMenu()
    {
        Time.timeScale = 1f;
        // NOT: Sahnenizin adýnýn "MainMenu" (veya "AnaMenu") olduðundan emin olun.
        SceneManager.LoadScene("AnaMenu");
    }

    // --- OYUN BÝTTÝ FONKSÝYONU ---

    void GameOver()
    {
        isGameOver = true;

        Debug.Log("OYUN BÝTTÝ! Çok fazla meyve kaçýrdýn.");

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
        }

        Time.timeScale = 0;
    }
}