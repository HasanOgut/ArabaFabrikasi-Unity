using UnityEngine;
using System.Collections.Generic;

public class OtoparkYonetici : MonoBehaviour
{
    public static OtoparkYonetici Instance;

    [Header("Yerdeki Peron Noktaları")]
    public List<Transform> yerdekiPeronlar;
    [Header("Otopark Hücreleri")]
    public List<Transform> tumParkNoktalari; 
    [Header("Sahnedeki Paletler")]
    public List<OtoparkPaleti> paletKuyrugu; 

    [Header("UI Dinamik Kontrol Parametreleri")]
    public float aracDogmaSuresi = 5f;
    public float robotCalismaHizi = 1f;
    public float konveyorBantHizi = 3f;
    public float paletAsansorHizi = 4f;

    [Header("UI Canlı İstatistik Sayaçları")]
    public int toplamGirenAracSayisi = 0;
    public int toplamHazirAracSayisi = 0; // İSTEDİĞİNİZ: Sıfırlama yerine toplam üretilen araç sayısı
    
    private float baslangicZamani;

    private bool ilkAracKaydedildi = false;
    private float ilkAracZamani = 0f;

    void Awake()
    {
        Instance = this;
    }

   void Start()
{
    baslangicZamani = Time.time;

    // Oyun her başladığında Inspector'da takılı kalan eski değerleri temizle
    toplamGirenAracSayisi = 0;
    toplamHazirAracSayisi = 0;
}

    public Transform SiradakiBosYeriVer()
{
    foreach (Transform nokta in tumParkNoktalari)
    {
        ParkHucresi h = nokta.GetComponent<ParkHucresi>();
        if (h != null && !h.doluMu && !h.rezerveMi)
        {
            h.rezerveMi = true;
            return nokta;
        }
    }
    Debug.Log("<color=red>OTOPARK DOLDU!</color> Boşaltılıyor...");
    OtoparkiKompleTemizle();
    return tumParkNoktalari[0];
}
    public void OtoparkiKompleTemizle()
    {
        foreach (Transform nokta in tumParkNoktalari)
        {
            foreach (Transform cocukArac in nokta)
            {
                Destroy(cocukArac.gameObject);
            }
            ParkHucresi h = nokta.GetComponent<ParkHucresi>();
if (h != null) { h.doluMu = false; h.rezerveMi = false; }
        }
    }

    // İSTEDİĞİNİZ: Birim zamanda (1 dakikada) ne kadar araç üretildiğini hesaplar (Üretim Hızı)
    // Ortalama üretim süresi (sn/araç) — ilk araçtan itibaren ölçer
    public float AracBasinaOrtalamaSureAl()
    {
        if (toplamHazirAracSayisi <= 1) return 0f;
        float gecenSure = Time.time - ilkAracZamani;
        return gecenSure / (toplamHazirAracSayisi - 1);
    }

    // Üretim hızı (araç/dakika)
    public float DakikaBasinaUretimHiziAl()
    {
        if (toplamHazirAracSayisi <= 1) return 0f;
        float gecenSure = Time.time - ilkAracZamani;
        if (gecenSure <= 0f) return 0f;
        return ((toplamHazirAracSayisi - 1) / gecenSure) * 60f;
    }

    public float DolulukOraniAl()
{
    if (tumParkNoktalari.Count == 0) return 0f;
    int doluAdet = 0;
    foreach (Transform nokta in tumParkNoktalari)
    {
        ParkHucresi h = nokta.GetComponent<ParkHucresi>();
        if (h != null && h.doluMu) doluAdet++;   // SADECE doluMu, rezerveMi DEĞİL
    }
    return ((float)doluAdet / tumParkNoktalari.Count) * 100f;
}

    public void SistemiKaydirVeAsansoruBaslat(OtoparkPaleti asansoreCikanPalet)
    {
        paletKuyrugu.Remove(asansoreCikanPalet);
        paletKuyrugu.Add(asansoreCikanPalet); 

        for (int i = 0; i < paletKuyrugu.Count; i++)
        {
            paletKuyrugu[i].YerdekiDuragaKay(yerdekiPeronlar[i].position);
        }
    }

    void Update()
{
    if (!ilkAracKaydedildi && toplamHazirAracSayisi > 0)
    {
        ilkAracKaydedildi = true;
        ilkAracZamani = Time.time;   // ilk araç çıktığı an saat başlasın
    }
}

    public Vector3 KuyrukSonuKoordinati()
    {
        return yerdekiPeronlar[3].position;
    }
}