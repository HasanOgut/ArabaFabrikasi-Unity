using UnityEngine;

public class PlaneUstBant : MonoBehaviour
{
    [Header("Plane İçi Bant Ayarları")]
    public float bantHizi = 3f;
    public Transform hedefDurak; // PaletDurak küpünü buraya bağlayacağız

    // Araba fiziksel olarak Plane'in üstünde (yüzeyinde) durduğu sürece çalışır
    void OnCollisionStay(Collision collision)
    {
        Rigidbody rb = collision.rigidbody;

        if (rb != null && rb.gameObject.CompareTag("Sasi") && !rb.isKinematic)
        {
            // Hızı artık yöneticiden CANLI olarak çekiyoruz!
            float guncelHiz = OtoparkYonetici.Instance != null ? OtoparkYonetici.Instance.konveyorBantHizi : 3f;

            Vector3 hedefPozisyon = new Vector3(hedefDurak.position.x, rb.position.y, hedefDurak.position.z);
            rb.MovePosition(Vector3.MoveTowards(rb.position, hedefPozisyon, guncelHiz * Time.fixedDeltaTime));
        }
    }
}