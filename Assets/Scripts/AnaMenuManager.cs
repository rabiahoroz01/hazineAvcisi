using UnityEngine;
using UnityEngine.SceneManagement;

public class AnaMenuManager : MonoBehaviour
{
    // --- Deðiþkenler ---
    // YENÝ: Dýþarýdan Ayarlar Panelimizi atamak için
    public GameObject ayarlarPaneli;

    // YENÝ: Dýþarýdan Müziðin hoparlörünü (AudioSource) atamak için
    // Buraya Main Camera'yý sürükleyeceðiz
    public AudioSource arkaPlanMuzigi;


    // --- Ana Menü Butonlarý ---

    // "PLAY" BUTONU ÝÇÝN KOMUT
    public void PlayGame()
    {
        SceneManager.LoadScene("Level1");
    }

    // "ÇIKIÞ" BUTONU ÝÇÝN KOMUT
    public void QuitGame()
    {
        Debug.Log("Oyundan Çýkýlýyor...");
        Application.Quit();
    }

    // --- Ayarlar Paneli Komutlarý ---

    // GÜNCELLENDÝ: "AYARLAR" butonuna basýnca çalýþacak
    public void OpenSettings()
    {
        Debug.Log("Ayarlar paneli açýldý!");
        // Eski Debug.Log yerine, AyarlarPanelini "aktif" (görünür) yap
        ayarlarPaneli.SetActive(true);
    }

    // YENÝ: "GERÝ" butonuna basýnca çalýþacak
    public void CloseSettings()
    {
        Debug.Log("Ayarlar paneli kapandý!");
        // AyarlarPanelini "pasif" (görünmez) yap
        ayarlarPaneli.SetActive(false);
    }

    // YENÝ: "MÜZÝK AÇ/KAPAT" butonuna basýnca çalýþacak
    public void ToggleMusic()
    {
        // Müziðin sesini kýs/aç (mute)
        // Eðer müzik sessizdeyse, sessizden çýkar. Deðilse, sessize al.
        arkaPlanMuzigi.mute = !arkaPlanMuzigi.mute;

        if (arkaPlanMuzigi.mute)
        {
            Debug.Log("Müzik Kapatýldý");
        }
        else
        {
            Debug.Log("Müzik Açýldý");
        }
    }
}