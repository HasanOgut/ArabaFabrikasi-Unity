using UnityEngine;

public class Durak3Govde : MonoBehaviour
{
    [Header("Gövde Montaj Robotu (Robot 7)")]
    public GovdeRobotOtomasyon robot7;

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

                iceridekiSasi.velocity = Vector3.zero;
                iceridekiSasi.isKinematic = true;

                if (robot7 != null) robot7.IslemeBasla();
            }
        }
    }

    public void GovdeyiSasiyeKilitle(GameObject govde)
    {
        if (govde != null && iceridekiSasi != null)
        {
            govde.transform.SetParent(iceridekiSasi.transform);
            
            // 1. Ağırlığı sil
            Destroy(govde.GetComponent<Rigidbody>()); 
            
            // 2. FİZİK PATLAMASINI ÖNLEYEN KOD: Çarpışma alanını (Collider) sil!
            // Böylece motorla iç içe geçse bile şasiyi fırlatmaz.
            Collider govdeCollider = govde.GetComponent<Collider>();
            if (govdeCollider != null) Destroy(govdeCollider);
            
            Debug.Log("ÜST GÖVDE (KAPORTA) ŞASİYE MONTE EDİLDİ! Araç tamamlandı.");
            MontajTamamlandi();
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