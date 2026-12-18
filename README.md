# VetKlinik - Veteriner Kliniği Otomasyonu

Küçük ve orta ölçekli veteriner klinikleri için masaüstü uygulaması. Nesne Tabanlı Programlama dönem projesidir.

> Geliştirme sürüyor: veritabanı ve iş kuralları hazır; arayüz, yapay zeka ve raporlar üzerinde çalışılıyor.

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

3. Visual Studio'da başlangıç projesi `VetKlinik.UI` iken Package Manager Console'u açın, varsayılan projeyi `VetKlinik.DataAccess` seçin ve tabloları oluşturun:

   ```
   Update-Database
   ```

## Katmanlar

```
VetKlinik.sln
├── VetKlinik.Entities      Varlık sınıfları ve enum'lar
├── VetKlinik.DataAccess    DbContext, repository'ler, migration'lar
├── VetKlinik.Business      Servisler, iş kuralları, doğrulama
├── VetKlinik.AI            Yapay zeka servisleri
└── VetKlinik.UI            Windows Forms arayüzü
```
