using UnityEngine;
using TMPro;
public class Score : MonoBehaviour
{
    private Transform player; 
    public TextMeshPro skorYazisi;
    public TextMeshPro rekorYazisi;

    private int mevcutSkor;
    private int yuksekSkor;

    void Start()
    {
        // Oyun baþladýðýnda eski rekoru hafýzadan çekiyoruz. 
        // Eðer daha önce hiç rekor yoksa varsayýlan olarak 0 getirir.
        yuksekSkor = PlayerPrefs.GetInt("HighScore", 0);

        // Ekrandaki rekor yazýsýný güncelle
        rekorYazisi.text = "Rekor: " + yuksekSkor;
    }

    public void scorePlayer(Transform transform)
    {
        player = transform;
    }
    void Update()
    {
        // Senin dediðin gibi Z eksenini 3 ile çarpýyoruz
        mevcutSkor = (int)(player.position.z * 3);
        skorYazisi.text = "Skor: " + mevcutSkor;

        // Eðer mevcut skor, hafýzadaki rekoru geçerse...
        if (mevcutSkor > yuksekSkor)
        {
            yuksekSkor = mevcutSkor; // Yeni rekoru deðiþkene ata
            rekorYazisi.text = "Rekor: " + yuksekSkor; // Yazýyý güncelle

            // ÝÞTE KAYIT BURADA: "HighScore" anahtarýna yeni rekoru yaz ve kaydet.
            PlayerPrefs.SetInt("HighScore", yuksekSkor);
            PlayerPrefs.Save(); // Veriyi fiziksel olarak diske yazdýrýr
        }
    }
}
