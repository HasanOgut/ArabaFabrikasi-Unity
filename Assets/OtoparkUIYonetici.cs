using UnityEngine;
using TMPro;

public class OtoparkUIYonetici : MonoBehaviour
{
    [Header("İstatistik Metinleri (TMP)")]
    public TextMeshProUGUI txtToplamGiris;
    public TextMeshProUGUI txtDolulukOrani;
    public TextMeshProUGUI txtToplamUretilen;   // Üretilen araç sayısı metni
    public TextMeshProUGUI txtVerimlilik;       // Birim zaman ve verimlilik metni

    void Update()
    {
        if (OtoparkYonetici.Instance == null) return;

        // 1. Banda giren şasi sayısı
        if (txtToplamGiris != null) 
        {
            txtToplamGiris.text = "Banda Giren Toplam Sasi: " + OtoparkYonetici.Instance.toplamGirenAracSayisi;
        }

        // 2. Anlık otopark raf doluluğu
        if (txtDolulukOrani != null) 
        {
            txtDolulukOrani.text = "Otopark Raf Dolulugu: %" + OtoparkYonetici.Instance.DolulukOraniAl().ToString("F0");
        }

        // 3. Piyasaya sürülen / Kullanıma hazır toplam araç sayısı
        if (txtToplamUretilen != null) 
        {
            txtToplamUretilen.text = "Kullanima Hazir Toplam Arac: " + OtoparkYonetici.Instance.toplamHazirAracSayisi;
        }

        // 4. İSTEDİĞİNİZ: Birim zamandaki üretim performansı raporu
        if (txtVerimlilik != null)
        {
            float ortalamaSure = OtoparkYonetici.Instance.AracBasinaOrtalamaSureAl();
float uretimHizi   = OtoparkYonetici.Instance.DakikaBasinaUretimHiziAl();
txtVerimlilik.text = $"Ort. Uretim Hizi: {ortalamaSure.ToString("F1")} sn/arac\n" +
                     $"Birim Zamanda Uretim: {uretimHizi.ToString("F1")} arac/dakika";
        }
    }
}