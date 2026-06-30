using UnityEngine;

public class PaletDurakSensoru : MonoBehaviour
{
    public OtoparkPaleti bagliOlduguPalet;
    private bool tetiklendi = false;

    void OnTriggerEnter(Collider other)
    {
        if (tetiklendi) return;

        if (other.CompareTag("Sasi") || other.CompareTag("TutmaNoktasi"))
        {
            tetiklendi = true;
            Debug.Log("Sensör aracı gördü, palete teslim ediliyor...");
            
            // Arabayı paletin çocuğu yapıp palet kodunu uyandırıyoruz
            Transform tamArac = other.attachedRigidbody != null ? other.attachedRigidbody.transform : other.transform;
            tamArac.SetParent(bagliOlduguPalet.transform);
            bagliOlduguPalet.AracDuragaGirdi(tamArac.gameObject);
        }
    }

    public void Resetle()
    {
        tetiklendi = false;
    }
}