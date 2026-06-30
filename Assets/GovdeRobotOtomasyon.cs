using UnityEngine;

public class GovdeRobotOtomasyon : MonoBehaviour
{
    [Header("Robot Eklemleri")]
    public Transform belEklem;
    public Transform omuzEklem;
    public Transform dirsekEklem;
    public EsyaTutucu tutucuEl;

    [Header("Haberleşme")]
    public Durak3Govde bagliIstasyon; 

    [Header("Ayarlar")]
    public float donusHizi = 60f;

    [Header("1. Gövdeyi Alma Pozisyonu")]
    public float almaBelY = 0f;
    public float almaOmuzX = 0f;
    public float almaDirsekX = 0f;

    [Header("2. Havaya Kaldırma (SADECE DİRSEK)")]
    public float havaDirsekX = 0f; // Omuz yerine dirsek değişkeni eklendi

    [Header("3. Havada Çevirme (Manevra)")]
    public float cevirmeBelY = 0f;

    [Header("4. Montaj Pozisyonu (Şasinin Üstü)")]
    public float montajBelY = 0f;
    public float montajOmuzX = 0f;
    public float montajDirsekX = 0f;

    private enum Durum { Beklemede, GovdeyeGit, GovdeyiTut, HavayaKalk, HavadaCevir, SasiyeGit, MontajYap, GeriDon }
    private Durum mevcutDurum = Durum.Beklemede;
    private float beklemeSayaci = 0f;

    void Update()
    {
        switch (mevcutDurum)
        {
            case Durum.Beklemede:
                // Beklerken omuz alma pozisyonunda sabit kalır, sadece dirsek havadadır
                EklemleriDondur(almaBelY, almaOmuzX, havaDirsekX);
                break;

            case Durum.GovdeyeGit:
                // Almaya giderken dirsek de iniyor
                if (EklemleriDondur(almaBelY, almaOmuzX, almaDirsekX))
                    mevcutDurum = Durum.GovdeyiTut;
                break;

            case Durum.GovdeyiTut:
                if (tutucuEl.OtomatikTut())
                {
                    beklemeSayaci = 0.5f;
                    mevcutDurum = Durum.HavayaKalk;
                }
                break;

            case Durum.HavayaKalk:
                beklemeSayaci -= Time.deltaTime;
                if (beklemeSayaci <= 0)
                {
                    // Havaya kalkarken omuz hiç kıpırdamıyor, sadece dirsek havaDirsekX açısına geçiyor
                    if (EklemleriDondur(almaBelY, almaOmuzX, havaDirsekX))
                        mevcutDurum = Durum.HavadaCevir;
                }
                break;

            case Durum.HavadaCevir:
                // Dönerken de omuz sabit, dirsek havada
                if (EklemleriDondur(cevirmeBelY, almaOmuzX, havaDirsekX))
                    mevcutDurum = Durum.SasiyeGit;
                break;

            case Durum.SasiyeGit:
                // Montaj için tüm eklemler yeni açılara geçiyor
                if (EklemleriDondur(montajBelY, montajOmuzX, montajDirsekX))
                {
                    beklemeSayaci = 0.5f;
                    mevcutDurum = Durum.MontajYap;
                }
                break;

            case Durum.MontajYap:
                beklemeSayaci -= Time.deltaTime;
                if (beklemeSayaci <= 0)
                {
                    if (bagliIstasyon != null)
                        bagliIstasyon.GovdeyiSasiyeKilitle(tutucuEl.ElimdekiEsyayiVer());
                    
                    mevcutDurum = Durum.GeriDon;
                }
                break;

            case Durum.GeriDon:
                // Geri dönerken tekrar omuz alma pozisyonunda, dirsek havada
                if (EklemleriDondur(cevirmeBelY, almaOmuzX, havaDirsekX)) 
                    mevcutDurum = Durum.Beklemede;
                break;
        }
    }

    public void IslemeBasla()
    {
        if (mevcutDurum == Durum.Beklemede) mevcutDurum = Durum.GovdeyeGit;
    }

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