using UnityEngine;

public class SasiFabrikasi : MonoBehaviour
{
    [Header("Üretilecek Kalıp (Prefab)")]
    public GameObject uretilecekPrefab;

    void Start()
    {
        // Oyun başlar başlamaz ilk objeyi doğur
        Uret(); 
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Sasi") || other.CompareTag("TutmaNoktasi"))
        {
            // Hafızadaki eski üretim emirlerini iptal et
            CancelInvoke("Uret"); 
            
            // --- UI BAĞLANTISI 1: DİNAMİK ÜRETİM SÜRESİ ---
            // Yöneticimiz varsa süreyi oradan al, yoksa güvenlik için 10 saniye kullan
            float dinamikSure = 10f;
            if (OtoparkYonetici.Instance != null)
            {
                dinamikSure = OtoparkYonetici.Instance.aracDogmaSuresi;
            }
            
            // Üretim emrini UI'dan gelen canlı süre ile ver
            Invoke("Uret", dinamikSure); 
        }
    }

    void Uret()
    {
        Instantiate(uretilecekPrefab, transform.position, transform.rotation);

        // --- UI BAĞLANTISI 2: GİREN ARAÇ SAYACI ---
        // Yeni bir şasi bantta belirdiği an toplam giren araç sayısını artırıyoruz
        if (OtoparkYonetici.Instance != null)
        {
            OtoparkYonetici.Instance.toplamGirenAracSayisi++;
        }
    }
}