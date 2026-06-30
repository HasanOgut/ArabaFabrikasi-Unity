using UnityEngine;

public class TekerlekRobotOtomasyon : MonoBehaviour
{
    [Header("Robot Eklemleri")]
    public Transform belEklem;
    public Transform omuzEklem;
    public Transform dirsekEklem;
    public EsyaTutucu tutucuEl;

    [Header("Haberleşme")]
    public Durak2Tekerlek bagliIstasyon; 

    [Header("Ayarlar")]
    public float donusHizi = 60f;

    [Header("1. Alma Pozisyonu")]
    public float almaBelY = -89.693f;
    public float almaOmuzX = 64.54f;
    public float almaDirsekX = 87.008f;

    [Header("2. Havaya Kaldırma (Güvenli Yükseklik)")]
    public float havaOmuzX = 46.114f;

    [Header("3. Havada Çevirme (Manevra)")]
    public float cevirmeBelY = 91.55f;

    [Header("4. Montaj Pozisyonu (Aksa Takma)")]
    public float montajBelY = 90.869f;
    public float montajOmuzX = 74.45f;
    public float montajDirsekX = 36.201f;

    private enum Durum { Beklemede, TekerlegeGit, TekerlegiTut, HavayaKalk, HavadaCevir, AksaGit, MontajYap, GeriDon }
    private Durum mevcutDurum = Durum.Beklemede;

    private float beklemeSayaci = 0f;

    void Update()
    {
        switch (mevcutDurum)
        {
            case Durum.Beklemede:
                EklemleriDondur(almaBelY, havaOmuzX, almaDirsekX);
                break;

            case Durum.TekerlegeGit:
                if (EklemleriDondur(almaBelY, almaOmuzX, almaDirsekX))
                    mevcutDurum = Durum.TekerlegiTut;
                break;

            case Durum.TekerlegiTut:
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
                    if (EklemleriDondur(almaBelY, havaOmuzX, almaDirsekX))
                        mevcutDurum = Durum.HavadaCevir;
                }
                break;

            case Durum.HavadaCevir:
                if (EklemleriDondur(cevirmeBelY, havaOmuzX, almaDirsekX))
                    mevcutDurum = Durum.AksaGit;
                break;

            case Durum.AksaGit:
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
                        bagliIstasyon.TekerlegiSasiyeKilitle(tutucuEl.ElimdekiEsyayiVer());
                    
                    mevcutDurum = Durum.GeriDon;
                }
                break;

            case Durum.GeriDon:
                if (EklemleriDondur(cevirmeBelY, havaOmuzX, almaDirsekX)) 
                    mevcutDurum = Durum.Beklemede;
                break;
        }
    }

    public void IslemeBasla()
    {
        if (mevcutDurum == Durum.Beklemede) mevcutDurum = Durum.TekerlegeGit;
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