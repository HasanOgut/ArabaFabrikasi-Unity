using UnityEngine;

public class RobotOtomasyon : MonoBehaviour
{
    [Header("Robot Eklemleri")]
    public Transform belEklem;
    public Transform omuzEklem;
    public Transform dirsekEklem;
    public EsyaTutucu tutucuEl;

    [Header("Ayarlar")]
    public float donusHizi = 60f; // Robotun motor hızı (Saniyede kaç derece dönecek)

    // SENİN VERDİĞİN KUSURSUZ KOORDİNATLAR
    private float almaBelY = 91f; 
    private float almaOmuzX = -82.4f; 
    private float almaDirsekX = -73.35f; 

    private float havaOmuzX = -56f; 
    
    private float birakmaBelY = -39f; 
    private float birakmaOmuzX = -71.65f; 
    private float birakmaDirsekX = -75.85f; 

    // ROBOTUN DURUM MAKİNESİ (Sırayla yapacağı işler)
    private enum Durum { AlmaNoktasinaGit, SasiBekle, HavayaKalk, BandaGit, BirakVeGeriKalk }
    private Durum mevcutDurum = Durum.AlmaNoktasinaGit;

    private float beklemeSayaci = 0f;

    void Update()
    {
        switch (mevcutDurum)
        {
            case Durum.AlmaNoktasinaGit:
                // 1. Alma pozisyonuna eğil
                if (EklemleriDondur(almaBelY, almaOmuzX, almaDirsekX))
                {
                    mevcutDurum = Durum.SasiBekle;
                }
                break;

            case Durum.SasiBekle:
                // 2. Sensör şasiyi görene kadar bekle ve TUT!
                if (tutucuEl.OtomatikTut())
                {
                    beklemeSayaci = 0.5f; // Tuttuktan sonra gerçekçilik için yarım saniye bekle
                    mevcutDurum = Durum.HavayaKalk;
                }
                break;

            case Durum.HavayaKalk:
                // 3. Şasiyi güvenli yüksekliğe kaldır (Yerde sürüklememek için)
                beklemeSayaci -= Time.deltaTime;
                if (beklemeSayaci <= 0)
                {
                    if (EklemleriDondur(almaBelY, havaOmuzX, almaDirsekX))
                    {
                        mevcutDurum = Durum.BandaGit;
                    }
                }
                break;

            case Durum.BandaGit:
                // 4. Belini banda döndür ve bırakma pozisyonuna eğil
                if (EklemleriDondur(birakmaBelY, birakmaOmuzX, birakmaDirsekX))
                {
                    tutucuEl.OtomatikBirak(); // Şasiyi bantta bırak!
                    beklemeSayaci = 0.5f; // Bıraktıktan sonra yarım saniye bekle
                    mevcutDurum = Durum.BirakVeGeriKalk;
                }
                break;

            case Durum.BirakVeGeriKalk:
                // 5. Bandın üzerinden güvenlice havaya kalk ve sistemi başa sar!
                beklemeSayaci -= Time.deltaTime;
                if (beklemeSayaci <= 0)
                {
                    if (EklemleriDondur(birakmaBelY, havaOmuzX, almaDirsekX))
                    {
                        mevcutDurum = Durum.AlmaNoktasinaGit; // Sonsuz döngü başlar!
                    }
                }
                break;
        }
    }

    // Robotun motorlarını pürüzsüzce çalıştıran matematik fonksiyonu
    bool EklemleriDondur(float hedefBelY, float hedefOmuzX, float hedefDirsekX)
    {
        bool belTamam = AciyiAyarla(belEklem, 0, hedefBelY, 0);
        bool omuzTamam = AciyiAyarla(omuzEklem, hedefOmuzX, 0, 0);
        bool dirsekTamam = AciyiAyarla(dirsekEklem, hedefDirsekX, 0, 0);

        return belTamam && omuzTamam && dirsekTamam;
    }

    bool AciyiAyarla(Transform eklem, float hedefX, float hedefY, float hedefZ)
    {
        Quaternion hedefRotation = Quaternion.Euler(hedefX, hedefY, hedefZ);
        eklem.localRotation = Quaternion.RotateTowards(eklem.localRotation, hedefRotation, donusHizi * Time.deltaTime);
        return Quaternion.Angle(eklem.localRotation, hedefRotation) < 0.1f;
    }
}