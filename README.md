# Unity Araba Fabrikası Simülasyonu ve Dijital İkiz Projesi

Bu proje, bir endüstriyel üretim hattının dijital ikizini (digital twin) oluşturmak amacıyla başlamış, süreç içerisinde hiçbir hazır otomasyon paketi kullanılmadan tamamen sıfırdan (C# ve temel fizik kuralları ile) inşa edilmiş uçtan uca otonom bir araba fabrikası simülasyonuna dönüşmüştür[cite: 1, 2].

## 🚀 Geliştirme Yolculuğu

### Faz 1: Araştırma ve Prototipleme
Projenin ilk aşamasında endüstri standartlarındaki dijital ikiz araçları incelenmiştir.
* NVIDIA Omniverse ile testler yapılmış, ancak yüksek VRAM ve donanım kısıtlamaları nedeniyle bu platformdan vazgeçilmiştir[cite: 1].
* Ardından Unity üzerinde `realvirtual.io` platformu kullanılarak bir konveyör sistemi, boyut algılama sensörleri ve FANUC CRX-10iA/L robot kol entegrasyonu başarıyla prototiplenmiştir[cite: 1].

### Faz 2: Sıfırdan Özel Geliştirme (Final Sürümü)
Hazır kütüphanelerin temel oyun motoru mantığını öğrenmeyi kısıtladığı fark edilerek projenin tamamı yeniden ele alınmıştır. Final sürümünde **hiçbir hazır asset kullanılmamış**, tüm sistem Unity'nin temel özellikleri ve özgün C# scriptleri ile sıfırdan tasarlanmıştır[cite: 2].

## ⚙️ Temel Özellikler (Final Sistemi)

* **Fizik Tabanlı Taşıma (Konveyörler):** Konveyör bantların, üzerine düşen fizik objelerini (araç şasisi vb.) gerçekçi biçimde taşıması sağlanmıştır[cite: 2].
* **Kinematik Zincir ile Robotik Otomasyon:** Çok eklemli (bel, omuz, dirsek) robot kollar, durum makineleri (State Machine) kullanılarak insan müdahalesi olmadan parça alıp monte edecek şekilde sıfırdan kodlanmıştır[cite: 2].
* **Hat Senkronizasyonu (Line Stop):** Gerçek fabrikalardaki gibi, hassas montaj sırasında araçların kilitlenip bandın durdurulduğu senkronizasyon mantığı kurulmuştur[cite: 2].
* **Shader Graph ile Boya İstasyonu:** Aracın üst gövdesine (kaportasına) animasyonlu "akan renk" boya efekti Shader Graph kullanılarak uygulanmıştır[cite: 2].
* **Akıllı Lojistik ve Otopark:** Tamamlanan araçlar asansörlü palet sistemiyle çok gözlü akıllı otoparka istiflenmekte ve doluluk yönetimi otonom yapılmaktadır[cite: 2].
* **Canlı Raporlama (Dijital İkiz Arayüzü):** Üretim verimliliği (throughput), otopark doluluk oranı ve toplam üretilen araç sayısı gerçek zamanlı bir UI paneli üzerinden raporlanmaktadır[cite: 2].
* **Serbest Gezinme Kamerası:** Fabrikanın istenilen açıdan incelenebilmesi için fare ve klavye (W/A/S/D) ile kontrol edilebilen uçan kamera (free-fly camera) sistemi eklenmiştir[cite: 2].

## 🔗 Bağlantılar ve Demolar
* **Oynanabilir Web Sürümü (Itch.io):** [Car Factory Simulation](https://hasanceo.itch.io/car-factory-simulation)[cite: 2]
* **Oynanış ve Tanıtım Videosu:** [YouTube Demo](https://youtu.be/FbF7WwJYSnE)[cite: 2]
* **Prototip Aşaması Videosu:** [YouTube Demo 1](https://www.youtube.com/watch?v=GVkZtoLN7yl)[cite: 1]

## 🛠️ Kullanılan Teknolojiler
* Unity (Fizik motoru, Rigidbody, Collider)
* C# (Durum makineleri, Singleton deseni, Olay tabanlı haberleşme)
* Shader Graph (Animasyonlu materyaller)
* TextMeshPro (Canlı istatistik paneli)

*(Not: Sadece şasi, motor ve kaporta gibi statik görsel 3B modeller Sketchfab üzerinden CC BY 4.0 lisanslı kaynaklardan temin edilmiştir[cite: 2].)*