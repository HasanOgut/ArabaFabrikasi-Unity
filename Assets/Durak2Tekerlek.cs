using UnityEngine;

public class Durak2Tekerlek : MonoBehaviour
{
    [Header("Montaj Robotları (4 Kol Senkronize)")]
    public TekerlekRobotOtomasyon robot3;
    public TekerlekRobotOtomasyon robot4;
    public TekerlekRobotOtomasyon robot5;
    public TekerlekRobotOtomasyon robot6;

    private Rigidbody iceridekiSasi;
    private bool mesgulMu = false;
    
    // Kaç tekerlek takıldığını sayacak
    private int takilanTekerlekSayisi = 0;

    void OnTriggerEnter(Collider other)
    {
        if ((other.CompareTag("Sasi") || other.CompareTag("TutmaNoktasi")) && other.attachedRigidbody != null)
        {
            if (mesgulMu == false)
            {
                mesgulMu = true;
                takilanTekerlekSayisi = 0; // Sayacı sıfırla
                iceridekiSasi = other.attachedRigidbody;

                // Şasiyi o anki çarptığı yerde dondur
                iceridekiSasi.velocity = Vector3.zero;
                iceridekiSasi.isKinematic = true;

                // 4 ROBOTA AYNI ANDA İŞE BAŞLA EMRİ VER!
                if (robot3 != null) robot3.IslemeBasla();
                if (robot4 != null) robot4.IslemeBasla();
                if (robot5 != null) robot5.IslemeBasla();
                if (robot6 != null) robot6.IslemeBasla();
            }
        }
    }

    // Robotlar tekerleği getirdikçe bu metodu tetikleyecekler
    public void TekerlegiSasiyeKilitle(GameObject tekerlek)
    {
        if (tekerlek != null && iceridekiSasi != null)
        {
            tekerlek.transform.SetParent(iceridekiSasi.transform);
            Destroy(tekerlek.GetComponent<Rigidbody>()); // Ağırlığını sil
            
            takilanTekerlekSayisi++; // Takılan tekerlek sayısını 1 artır
            Debug.Log(takilanTekerlekSayisi + ". Tekerlek takıldı!");
            
            // Eğer 4 tekerlek de takıldıysa hattı tekrar çalıştır
            if (takilanTekerlekSayisi >= 4)
            {
                Debug.Log("Tüm tekerlekler takıldı! Şasi yola devam ediyor.");
                MontajTamamlandi();
            }
        }
    }

    public void MontajTamamlandi()
    {
        iceridekiSasi.isKinematic = false; 
        iceridekiSasi = null;
        Invoke("IstasyonuBosalt", 2.0f); 
    }

    void IstasyonuBosalt()
    {
        mesgulMu = false;
    }
}