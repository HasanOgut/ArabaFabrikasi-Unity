using UnityEngine;

public class ParkHucresi : MonoBehaviour
{
    [Header("Hücre Durumu")]
    public bool doluMu = false;
    public bool rezerveMi = false;   // araç yolda mı?

    // Araba hücreye tamamen girdiğinde burası tetiklenir
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Sasi") || other.CompareTag("TutmaNoktasi"))
        {
            doluMu = true;
            // HATA BURADAYDI: Debug.String yerine Debug.Log olmalıydı
            Debug.Log($"{gameObject.name} hücresine araç park edildi. Hücre DOLU.");
        }
    }

    // İleride otoparktan araç çıkarma sistemi yaparsak diye hazır bırakıyoruz:
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Sasi") || other.CompareTag("TutmaNoktasi"))
        {
            doluMu = false;
            Debug.Log($"{gameObject.name} hücresindeki araç ayrıldı. Hücre BOŞ.");
        }
    }
}