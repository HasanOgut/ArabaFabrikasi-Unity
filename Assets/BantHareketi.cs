using UnityEngine;

public class BantHareketi : MonoBehaviour
{
    [Header("Bant Ayarları")]
    public float bantHizi = 2.0f; // Bandın taşıma hızı

    [Header("Hareket Yönü (Okların Rengine Göre)")]
    [Tooltip("Kırmızı ok için X:1, Mavi ok için Z:1 yapın (Ters yön için -1)")]
    public Vector3 hareketYonu = new Vector3(0, 0, 1); 

    // Üzerine bir fizik objesi temas ettiği sürece çalışır (Trigger DEĞİL)
    void OnCollisionStay(Collision collision)
    {
        // Eğer banta değen objenin ağırlığı (Rigidbody) varsa
        // VE obje kinematik DEĞİLSE (Yani robot tutmuyorsa veya istasyonda kilitli değilse)
        if (collision.rigidbody != null && collision.rigidbody.isKinematic == false)
        {
            // Şasiyi belirlediğimiz yöne doğru fiziksel olarak milim milim it
            Vector3 itmeGucu = hareketYonu.normalized * bantHizi * Time.fixedDeltaTime;
            collision.rigidbody.MovePosition(collision.transform.position + itmeGucu);
        }
    }
}