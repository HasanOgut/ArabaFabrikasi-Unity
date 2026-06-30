using UnityEngine;

public class IstasyonDurak : MonoBehaviour
{
    [Header("Montaj Robotu (Haberleşme)")]
    public Robot2Otomasyon robot2;

    private Rigidbody iceridekiSasi;
    private bool mesgulMu = false;

    void OnTriggerEnter(Collider other)
    {
        if ((other.CompareTag("Sasi") || other.CompareTag("TutmaNoktasi")) && other.attachedRigidbody != null)
        {
            if (mesgulMu == false)
            {
                mesgulMu = true;
                iceridekiSasi = other.attachedRigidbody;

                // Şasiyi milimetrik kilitle
                iceridekiSasi.velocity = Vector3.zero;
                iceridekiSasi.isKinematic = true;
                iceridekiSasi.transform.position = new Vector3(-0.7837f, 0.7f, 10.0202f);
                iceridekiSasi.transform.rotation = Quaternion.Euler(0, 0, 0);

                // Robot 2'ye işe başla emri ver
                if (robot2 != null) robot2.IslemeBasla();
            }
        }
    }

    // YENİ: Robot 2 motoru getirdiğinde bu komut çalışır
    public void MotoruSasiyeKilitle(GameObject motor)
    {
        if (motor != null && iceridekiSasi != null)
        {
            // 1. Motoru şasinin kalıcı bir parçası (çocuğu) yap
            motor.transform.SetParent(iceridekiSasi.transform);
            
            // 2. Motorun kendi ağırlığını tamamen sil! Artık tüm fiziksel yük şasiye ait.
            // Bu sayede oyun motoru iki objeyi iç içe geçirip hata yaratmaz.
            Destroy(motor.GetComponent<Rigidbody>()); 
            
            Debug.Log("Motor şasiye KİLİTLENDİ!");
            
            // İşlem bitti, hattı çalıştır
            MontajTamamlandi();
        }
    }

    public void MontajTamamlandi()
    {
        iceridekiSasi.isKinematic = false; // Bant tekrar itmeye başlasın
        iceridekiSasi = null;
        
        Invoke("IstasyonuBosalt", 2.0f); 
    }

    void IstasyonuBosalt()
    {
        mesgulMu = false;
    }
}