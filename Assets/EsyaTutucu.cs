using UnityEngine;

public class EsyaTutucu : MonoBehaviour
{
    [Tooltip("Tekerlekleri dikleştirmek için X veya Z'yi 90 yapın. Şasi ve Motor için KESİNLİKLE 0,0,0 kalmalı!")]
    public Vector3 tutmaAcisi = new Vector3(0, 0, 0); 

    private GameObject temasEdenEsya;
    private GameObject elimdekiEsya;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("TutmaNoktasi") && other.attachedRigidbody != null)
            temasEdenEsya = other.attachedRigidbody.gameObject;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("TutmaNoktasi") && other.attachedRigidbody != null)
        {
            if (temasEdenEsya == other.attachedRigidbody.gameObject)
                temasEdenEsya = null;
        }
    }

    public bool OtomatikTut()
    {
        if (elimdekiEsya == null && temasEdenEsya != null)
        {
            elimdekiEsya = temasEdenEsya;
            elimdekiEsya.GetComponent<Rigidbody>().isKinematic = true; 
            return true; 
        }
        return false; 
    }

    public void OtomatikBirak()
    {
        if (elimdekiEsya != null)
        {
            elimdekiEsya.GetComponent<Rigidbody>().isKinematic = false; 
            elimdekiEsya = null; 
        }
    }

    public GameObject ElimdekiEsyayiVer()
    {
        if (elimdekiEsya != null)
        {
            GameObject verilenEsya = elimdekiEsya;
            elimdekiEsya = null; 
            return verilenEsya; 
        }
        return null;
    }

    void Update()
    {
        if (elimdekiEsya != null)
        {
            // ESKİ KUSURSUZ SİSTEME DÖNÜŞ: Pozisyon kaydırması (offset) TAMAMEN SİLİNDİ!
            elimdekiEsya.transform.position = transform.position;
            
            // Sadece açı değiştirilebilir
            elimdekiEsya.transform.rotation = Quaternion.Euler(tutmaAcisi);
        }
    }
}