# VetKlinik - Veteriner Kliniği Otomasyonu

Küçük ve orta ölçekli veteriner klinikleri için masaüstü uygulaması. Nesne Tabanlı Programlama dönem projesidir.

## Özellikler

- Sahip, hayvan, veteriner, ilaç ve aşı kayıtları (ekle, listele, güncelle, sil) ve Excel'e aktarma
- Sürükle-bırak destekli randevu takvimi ve çakışma kontrolü
- Muayene, reçete (stoktan otomatik düşüm) ve ödeme takibi
- Geciken ve yaklaşan aşı uyarıları, kritik stok uyarısı
- Muayene raporu/fatura ve aylık rapor (PDF)
- Yapay zeka: muayene özeti, doğal dille arama, hayvan geçmişine dayalı soru-cevap
- Kullanıcı girişi ve roller (Admin, Veteriner, Sekreter)

## Ekran görüntüleri

Görüntülerdeki kayıtlar uydurma örnek verilerdir.

### Gösterge paneli

![Gösterge paneli](docs/gosterge-paneli.png)

### Randevu takvimi

![Randevu takvimi](docs/randevu-takvimi.png)

### Hayvan sahipleri

![Hayvan sahipleri](docs/sahipler.png)

### Hayvanlar

![Hayvanlar](docs/hayvanlar.png)

### Muayeneler

![Muayeneler](docs/muayeneler.png)

### Muayene ve reçete

![Muayene ve reçete](docs/form-muayene.png)

### Aşı takibi

![Aşı takibi](docs/asi-takibi.png)

### İlaç stok

![İlaç stok](docs/ilac-stok.png)

### Aylık rapor

![Aylık rapor](docs/raporlar.png)

### Akıllı arama

![Akıllı arama](docs/ai-akilli-arama.png)

### Yapay zeka taslağı

![Yapay zeka taslağı](docs/form-ai-taslak.png)

## Teknolojiler

- C#, .NET 8, Windows Forms, DevExpress
- PostgreSQL, Entity Framework Core (Npgsql)
- Yapay zeka: Gemini API veya Ollama

## Kurulum

1. PostgreSQL'i Docker ile başlatın:

   ```
   docker run -d --name vetklinik-postgres -e POSTGRES_PASSWORD=SIFRENIZ -e POSTGRES_DB=vetklinik -p 127.0.0.1:5432:5432 -v vetklinik-veri:/var/lib/postgresql/data postgres:16
   ```

2. `VetKlinik.UI/appsettings.example.json` dosyasını aynı klasöre `appsettings.json` adıyla kopyalayın ve şifrenizi yazın. Bu dosya repoya yüklenmez.

3. Visual Studio'da `VetKlinik.sln` dosyasını açın, başlangıç projesini `VetKlinik.UI` yapıp çalıştırın. Tablolar ilk açılışta otomatik oluşturulur. İsterseniz Package Manager Console'da (varsayılan proje `VetKlinik.DataAccess`) `Update-Database` komutunu da kullanabilirsiniz.

4. İlk açılışta yönetici hesabını oluşturun. "Örnek kayıtları yükle" seçeneği uygulamayı demo verisiyle doldurur.

5. İsteğe bağlı: daha kalabalık bir demo (20 sahip, 20 hayvan, muayene, randevu, aşı, stok) için `docs/ornek-veri.sql` betiğini çalıştırın. Komutlar dosyanın başındadır.

DevExpress WinForms 25.1 kurulu olmalıdır. Lisans yoksa raporlarda deneme sürümü uyarısı görünür.

## Kurulum dosyası (setup) üretme

[Inno Setup](https://jrsoftware.org/isinfo.php) gerekir. Komutlar `installer/VetKlinik.iss` dosyasının başındadır. Kurulum dosyası .NET çalışma zamanını içerir, PostgreSQL'i içermez.

## Diyagramlar

UML, ER ve GANT diyagramlarının PlantUML kaynakları [docs/uml](docs/uml) klasöründedir.

## Yapay zeka ayarı

`appsettings.json` içindeki `AiAyarlari` bölümü:

- **Gemini:** [Google AI Studio](https://aistudio.google.com/)'dan aldığınız anahtarı `Gemini:ApiAnahtari` alanına yazın.
- **Model:** Varsayılan Gemini modeli yavaş cevap verirse `Gemini:Model` alanına `gemini-flash-lite-latest` yazın.
- **Ollama (isteğe bağlı, internetsiz):** [ollama.com](https://ollama.com/download) adresinden kurun, `ollama pull llama3.1` ile modeli indirin, `Saglayici` değerini `Ollama` yapın ve uygulamayı yeniden başlatın.

Üretilen metinler taslaktır; veteriner onaylamadan kaydedilmez. Akıllı aramada model SQL üretmez, yalnızca sınırlı alanlı bir filtre döndürür. Muayene ve hayvan geçmişi bilgileri seçilen sağlayıcıya gönderilir.

## Veritabanı şeması

```mermaid
erDiagram
    Sahipler ||--o{ Hayvanlar : sahiptir
    Hayvanlar ||--o{ Randevular : alir
    Veterinerler ||--o{ Randevular : bakar
    Hayvanlar ||--o{ Muayeneler : gecirir
    Veterinerler ||--o{ Muayeneler : yapar
    Randevular |o--o| Muayeneler : donusur
    Muayeneler ||--o{ ReceteKalemleri : icerir
    Ilaclar ||--o{ ReceteKalemleri : yazilir
    Muayeneler ||--o{ Odemeler : odenir
    Hayvanlar ||--o{ AsiKayitlari : olur
    Asilar ||--o{ AsiKayitlari : uygulanir
    Veterinerler ||--o{ AsiKayitlari : uygular
    Kullanicilar {
        int KullaniciId
        string KullaniciAdi
        string Rol
    }
```

Hayvan türleri (`Kedi`, `Kopek`, `Kus`, `DigerHayvan`) tek tabloda (TPH) tutulur.

## Katmanlar

```
VetKlinik.sln
├── VetKlinik.Entities      Varlık sınıfları ve enum'lar
├── VetKlinik.DataAccess    DbContext, repository'ler, migration'lar
├── VetKlinik.Business      Servisler, iş kuralları, doğrulama
├── VetKlinik.AI            Yapay zeka servisleri
└── VetKlinik.UI            Windows Forms arayüzü
```
