using UnityEngine;

public class Robot2Otomasyon : MonoBehaviour
{
    [Header("Robot Eklemleri")]
    public Transform belEklem;
    public Transform omuzEklem;
    public Transform dirsekEklem;
    public EsyaTutucu tutucuEl;

    [Header("Haberleşme")]
    public IstasyonDurak bagliIstasyon; 

    [Header("Ayarlar")]
    public float donusHizi = 60f;

    // GERÇEKÇİ GEÇİŞ (VİA) NOKTALARI
    // 1. Motoru Alma
    private float almaBelY = -90.971f;
    private float almaOmuzX = 72.316f;
    private float almaDirsekX = 96.708f;

    // 2. Havaya Kaldırma
    private float havaOmuzX = -2.234f;
    private float havaDirsekX = 96.708f;

    // 3. Havada Çevirme (Güvenli Manevra)
    private float cevirmeBelY = -268.968f;
    private float cevirmeOmuzX = -0.722f;
    private float cevirmeDirsekX = 94.417f;

    // 4. Montaj
    private float montajBelY = 90.382f;
    private float montajOmuzX = 54.554f;
    private float montajDirsekX = 125.083f;

    private enum Durum { Beklemede, MotoraGit, MotoruTut, HavayaKalk, HavadaCevir, SasiyeGit, MontajYap, GeriDon }
    private Durum mevcutDurum = Durum.Beklemede;

    private float beklemeSayaci = 0f;

    void Update()
    {
        switch (mevcutDurum)
        {
            case Durum.Beklemede:
                EklemleriDondur(almaBelY, havaOmuzX, havaDirsekX);
                break;

            case Durum.MotoraGit:
                if (EklemleriDondur(almaBelY, almaOmuzX, almaDirsekX))
                {
                    mevcutDurum = Durum.MotoruTut;
                }
                break;

            case Durum.MotoruTut:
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
                    if (EklemleriDondur(almaBelY, havaOmuzX, havaDirsekX))
                    {
                        mevcutDurum = Durum.HavadaCevir;
                    }
                }
                break;

            case Durum.HavadaCevir:
                // Güvenli noktadan dönerek çarpışmaları önle
                if (EklemleriDondur(cevirmeBelY, cevirmeOmuzX, cevirmeDirsekX))
                {
                    mevcutDurum = Durum.SasiyeGit;
                }
                break;

            case Durum.SasiyeGit:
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
                    // İŞTE BÜYÜ: Motoru elimizden alıp şasiye kilitliyoruz!
                    if (bagliIstasyon != null)
                    {
                        bagliIstasyon.MotoruSasiyeKilitle(tutucuEl.ElimdekiEsyayiVer());
                    }
                    
                    mevcutDurum = Durum.GeriDon;
                }
                break;

            case Durum.GeriDon:
                // Eski güvenli yoldan tekrar başa dön
                if (EklemleriDondur(cevirmeBelY, cevirmeOmuzX, cevirmeDirsekX)) // Geri dönerken de havadan geç
                {
                    mevcutDurum = Durum.Beklemede;
                }
                break;
        }
    }

    public void IslemeBasla()
    {
        if (mevcutDurum == Durum.Beklemede) mevcutDurum = Durum.MotoraGit;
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