using UnityEngine;
using System.Collections;

public class OtoparkPaleti : MonoBehaviour
{
    [Header("Hız Ayarları")]
    public float dikeyAsansorHizi = 4f; 
    public float yerdekiKaymaHizi = 3f;

    [Header("Güvenli Şerit Ayarı")]
    [Tooltip("Paletin sıradan ayrılmak için Z ekseninde ne kadar ileri (koridora) çıkacağını belirler.")]
    public float koridorAyrilmaMesafesi = 6f; 

    private GameObject uzerindekiArac;
    private Coroutine kaymaCoroutinesi;
    private bool islemYapiyor = false;
    private Vector3 yerdekiHedefDurak;

    private OtoparkYonetici YoneticiBul()
    {
        if (OtoparkYonetici.Instance != null) return OtoparkYonetici.Instance;
        return FindObjectOfType<OtoparkYonetici>(); 
    }

    public void YerdekiDuragaKay(Vector3 yeniKoordinat)
    {
        yerdekiHedefDurak = yeniKoordinat;
        
        if (islemYapiyor) return; 

        if(kaymaCoroutinesi != null) StopCoroutine(kaymaCoroutinesi);
        kaymaCoroutinesi = StartCoroutine(YerdeKaymaIslemi());
    }

    IEnumerator YerdeKaymaIslemi()
    {
        while (Vector3.Distance(transform.position, yerdekiHedefDurak) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, yerdekiHedefDurak, yerdekiKaymaHizi * Time.deltaTime);
            yield return null;
        }
        transform.position = yerdekiHedefDurak;
    }

    public void AracDuragaGirdi(GameObject arac)
    {
        if (islemYapiyor) return; 
        islemYapiyor = true;
        
        uzerindekiArac = arac;
        
        uzerindekiArac.transform.SetParent(this.transform);
        uzerindekiArac.transform.localPosition = new Vector3(0f, uzerindekiArac.transform.localPosition.y, 0f);
        uzerindekiArac.transform.localRotation = Quaternion.identity; 

        Rigidbody[] tumRbler = arac.GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody r in tumRbler)
        {
            r.velocity = Vector3.zero;
            r.isKinematic = true; 
        }

        WheelCollider[] tekerlekler = arac.GetComponentsInChildren<WheelCollider>();
        foreach (WheelCollider w in tekerlekler)
        {
            w.enabled = false;
        }

        OtoparkYonetici yonetici = YoneticiBul();
        if (yonetici == null) return;

        // Yönetici otopark dolsa bile temizleyip bize ilk boş yeri vereceği için burası asla null dönmeyecek.
        Transform hedefPark = yonetici.SiradakiBosYeriVer();

        if (hedefPark != null)
        {
            Debug.Log($"{gameObject.name} aracı kilitledi. Hedef: {hedefPark.name}");
            
            yonetici.SistemiKaydirVeAsansoruBaslat(this);
            StartCoroutine(AsansorVeParkIslemi(hedefPark, yonetici));
        }
        else
        {
            islemYapiyor = false; // Güvenlik önlemi
        }
    }

    IEnumerator AsansorVeParkIslemi(Transform parkNoktasi, OtoparkYonetici yonetici)
    {
        float baslangicZ = yonetici.yerdekiPeronlar[0].position.z; 
        float guvenliKoridorZ = baslangicZ + koridorAyrilmaMesafesi; 

        // --- 0. AŞAMA: SIRADAN AYRILMA ---
        Vector3 siradanAyrilisHedefi = new Vector3(transform.position.x, transform.position.y, guvenliKoridorZ);
        while (Vector3.Distance(transform.position, siradanAyrilisHedefi) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, siradanAyrilisHedefi, yerdekiKaymaHizi * Time.deltaTime);
            yield return null;
        }
        transform.position = siradanAyrilisHedefi;

        // --- 1. AŞAMA: BOŞ KORİDORDA UÇUŞ ---
        Vector3 kapiHedefi = new Vector3(parkNoktasi.position.x, parkNoktasi.position.y, guvenliKoridorZ);
        while (Vector3.Distance(transform.position, kapiHedefi) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, kapiHedefi, dikeyAsansorHizi * Time.deltaTime);
            yield return null;
        }
        transform.position = kapiHedefi;

        // --- 2. AŞAMA: HÜCRENİN İÇİNE GİRİŞ ---
        Vector3 hucreIciHedef = parkNoktasi.position;
        while (Vector3.Distance(transform.position, hucreIciHedef) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, hucreIciHedef, dikeyAsansorHizi * Time.deltaTime);
            yield return null;
        }
        transform.position = hucreIciHedef;

        // --- 3. AŞAMA: ARACI RAFA BIRAKMA ---
        uzerindekiArac.transform.SetParent(parkNoktasi); 
        uzerindekiArac.transform.position = parkNoktasi.position;
        uzerindekiArac.transform.rotation = parkNoktasi.rotation;

        ParkHucresi hucreScripti = parkNoktasi.GetComponent<ParkHucresi>();
        if (hucreScripti != null)
        {
            hucreScripti.doluMu = true; 
            
            // --- YENİ EKLEDİĞİMİZ SATIRLAR: SAYACI TETİKLE ---
            if (OtoparkYonetici.Instance != null)
            {
                OtoparkYonetici.Instance.toplamHazirAracSayisi++; // Hazır araç sayısını 1 artırdık
            }

            Debug.Log($"<color=green>BAŞARILI:</color> {parkNoktasi.name} artık DOLU olarak işaretlendi.");
        }
        

        uzerindekiArac = null;

        // --- 4. AŞAMA: KORIDORA GERİ ÇIKMASI ---
        Vector3 koridoraGeriCikis = new Vector3(transform.position.x, transform.position.y, guvenliKoridorZ);
        while (Vector3.Distance(transform.position, koridoraGeriCikis) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, koridoraGeriCikis, OtoparkYonetici.Instance.paletAsansorHizi * Time.deltaTime);
            yield return null;
        }
        transform.position = koridoraGeriCikis;

        // --- 5. AŞAMA: KENDİ PERONUNA SÜZÜLME ---
        Vector3 inisNoktasi = yerdekiHedefDurak;
        
        Vector3 guvenliHavadaKayma = new Vector3(inisNoktasi.x, transform.position.y, guvenliKoridorZ);
        while (Vector3.Distance(transform.position, guvenliHavadaKayma) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, guvenliHavadaKayma, dikeyAsansorHizi * Time.deltaTime);
            yield return null;
        }

        while (Vector3.Distance(transform.position, inisNoktasi) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, inisNoktasi, dikeyAsansorHizi * Time.deltaTime);
            yield return null;
        }

        transform.position = inisNoktasi;
        islemYapiyor = false; 

        PaletDurakSensoru sensor = GetComponentInChildren<PaletDurakSensoru>();
        if (sensor != null) sensor.Resetle();
        
        Debug.Log($"{gameObject.name} başarıyla {inisNoktasi} peronuna indi ve sensör sıfırlandı.");
    }
}