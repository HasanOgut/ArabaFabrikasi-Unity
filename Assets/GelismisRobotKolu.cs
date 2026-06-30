using UnityEngine;

public class GelismisRobotKolu : MonoBehaviour
{
    [Header("Eklemleri Buraya Sürükleyin")]
    public Transform belEklem;
    public Transform omuzEklem;
    public Transform dirsekEklem;

    [Header("Motor Hızı")]
    public float hiz = 60f;

    void Update()
    {
        // 1. BEL KONTROLÜ (Sağa ve Sola Dönüş) -> Q ve E tuşları
        if (Input.GetKey(KeyCode.Q))
            belEklem.Rotate(Vector3.up * hiz * Time.deltaTime);
        else if (Input.GetKey(KeyCode.E))
            belEklem.Rotate(Vector3.down * hiz * Time.deltaTime);

        // 2. OMUZ KONTROLÜ (Aşağı ve Yukarı) -> W ve S tuşları
        if (Input.GetKey(KeyCode.W))
            omuzEklem.Rotate(Vector3.right * hiz * Time.deltaTime);
        else if (Input.GetKey(KeyCode.S))
            omuzEklem.Rotate(Vector3.left * hiz * Time.deltaTime);

        // 3. DİRSEK KONTROLÜ (Aşağı ve Yukarı) -> R ve F tuşları
        if (Input.GetKey(KeyCode.R))
            dirsekEklem.Rotate(Vector3.right * hiz * Time.deltaTime);
        else if (Input.GetKey(KeyCode.F))
            dirsekEklem.Rotate(Vector3.left * hiz * Time.deltaTime);
    }
}