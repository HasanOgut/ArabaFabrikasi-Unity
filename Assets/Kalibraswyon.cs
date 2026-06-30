using UnityEngine;

public class KalibrasyonDurak : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Sasi") || other.CompareTag("TutmaNoktasi"))
        {
            Debug.Log("TEKERLEK İSTASYONU ÇARPIŞMA ANI YAKALANDI! Şasinin konumu bozulmadı, oyun duraklatıldı.");
            Debug.Break(); // Unity'yi anında Pause moduna alır
        }
    }
}