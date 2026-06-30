using UnityEngine;

public class SerbestKamera : MonoBehaviour
{
    [Header("Ayarlar")]
    public float hareketHizi = 10f;        // gezme hızı
    public float hizliCarpan = 3f;         // Shift ile hızlan
    public float fareHassasiyeti = 3f;     // bakış hassasiyeti

    private float yaw;
    private float pitch;

    void Start()
    {
        Vector3 aci = transform.eulerAngles;
        yaw = aci.y;
        pitch = aci.x;
    }

    void Update()
    {
        // Sadece SAĞ fare tuşu basılıyken gez (diğer tuşlarla çakışmaz)
        if (Input.GetMouseButton(1))
        {
            // --- Fareyle bakış ---
            yaw   += Input.GetAxis("Mouse X") * fareHassasiyeti;
            pitch -= Input.GetAxis("Mouse Y") * fareHassasiyeti;
            pitch = Mathf.Clamp(pitch, -89f, 89f);
            transform.eulerAngles = new Vector3(pitch, yaw, 0f);

            // --- WASD ile hareket ---
            float hiz = hareketHizi * (Input.GetKey(KeyCode.LeftShift) ? hizliCarpan : 1f);
            Vector3 yon = new Vector3(
                Input.GetAxis("Horizontal"),  // A / D
                0f,
                Input.GetAxis("Vertical"));   // W / S

            // Yukarı / aşağı için E ve Q
            if (Input.GetKey(KeyCode.E)) yon.y += 1f;
            if (Input.GetKey(KeyCode.Q)) yon.y -= 1f;

            transform.Translate(yon * hiz * Time.deltaTime, Space.Self);
        }
    }
}