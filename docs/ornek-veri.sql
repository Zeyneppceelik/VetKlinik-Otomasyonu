-- Demo için uydurma kayıtlar: 20 sahip, 20 hayvan, muayene, reçete, ödeme, randevu, aşı ve ilaç stoğu.
-- Önce uygulamayı bir kez çalıştırıp tabloları ve temel kayıtları (veteriner, aşı tanımları) oluşturun.
-- Çalıştırma (PowerShell):
--   docker cp docs/ornek-veri.sql vetklinik-postgres:/tmp/ornek-veri.sql
--   docker exec vetklinik-postgres psql -U postgres -d vetklinik -v ON_ERROR_STOP=1 -1 -f /tmp/ornek-veri.sql
-- Tarihler çalıştırıldığı güne göre hesaplanır.

DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM "Sahipler" WHERE "Telefon" = '05550001001') THEN
        RAISE EXCEPTION 'Bu örnek veriler daha önce yüklenmiş.';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM "Veterinerler" WHERE "AktifMi") THEN
        RAISE EXCEPTION 'Önce en az bir veteriner kaydı olmalı.';
    END IF;
END $$;

-- Sahipler ve hayvanları (aynı sıra numarası birbirine aittir).
CREATE TEMP TABLE kayit (
    n int, sahip_ad text, sahip_soyad text, eposta text, adres text,
    ad text, tur text, irk text, cinsiyet int, yas_ay int, kilo numeric, kisir boolean
) ON COMMIT DROP;

INSERT INTO kayit VALUES
( 1,'Alara','Yalçınkaya','alara.yalcinkaya','Çınar Mah. Lale Sok. No: 4, Kadıköy/İstanbul',      'Zıpzıp', 'Diger','Hollanda Lop Tavşanı',1, 18, 1.90,false),
( 2,'Doruk','Eymen',     'doruk.eymen',     'Yeşiltepe Mah. Akasya Cad. No: 12, Çankaya/Ankara',  'Ponçik', 'Kedi', 'British Shorthair',   0, 30, 4.60,true),
( 3,'Lalin','Karaca',    'lalin.karaca',    'Güneş Mah. Papatya Sok. No: 7, Bornova/İzmir',       'Misket', 'Kedi', 'Tekir',               1, 52, 5.10,true),
( 4,'Kuzey','Ardıç',     'kuzey.ardic',     'Kavaklı Mah. Menekşe Sok. No: 21, Nilüfer/Bursa',    'Tarçın', 'Kopek','Golden Retriever',    1, 40,31.50,false),
( 5,'İdil','Suveren',    'idil.suveren',    'Bahçeli Mah. Zambak Cad. No: 3, Tepebaşı/Eskişehir', 'Fındık', 'Diger','Suriye Hamsteri',     0,  9, 0.12,false),
( 6,'Aren','Gökdemir',   'aren.gokdemir',   'Deniz Mah. Martı Sok. No: 15, Konyaaltı/Antalya',    'Pofuduk','Kedi', 'İran Kedisi',         0, 64, 4.20,true),
( 7,'Nehir','Alaz',      'nehir.alaz',      'Ihlamur Mah. Defne Sok. No: 9, Kadıköy/İstanbul',    'Zeytin', 'Kedi', 'Bombay',              0, 22, 3.80,false),
( 8,'Pars','Erginsoy',   'pars.erginsoy',   'Fidanlık Mah. Selvi Cad. No: 30, Çankaya/Ankara',    'Çakıl',  'Kopek','Beagle',              1, 33,13.40,true),
( 9,'Mira','Özkanlı',    'mira.ozkanli',    'Çamlık Mah. Sardunya Sok. No: 2, Karşıyaka/İzmir',   'Köpük',  'Kopek','Maltese',             0, 27, 3.10,false),
(10,'Egehan','Sarpel',   'egehan.sarpel',   'Pınar Mah. Nergis Sok. No: 18, Osmangazi/Bursa',     'Badem',  'Kus',  'Sultan Papağanı',     1, 16, 0.09,false),
(11,'Derin','Aksoy',     'derin.aksoy',     'Kıyı Mah. Yosun Sok. No: 11, Muratpaşa/Antalya',     'Mırmır', 'Kedi', 'Sarman',              1, 75, 5.80,true),
(12,'Atlas','Koral',     'atlas.koral',     'Tepe Mah. Kestane Cad. No: 24, Üsküdar/İstanbul',    'Duman',  'Kopek','Sibirya Kurdu',       1, 46,24.00,false),
(13,'Selinay','Vardar',  'selinay.vardar',  'Bağlar Mah. Asma Sok. No: 6, Yenimahalle/Ankara',    'Limon',  'Kus',  'Kanarya',             0, 14, 0.02,false),
(14,'Rüzgar','Tanören',  'ruzgar.tanoren',  'Rüzgarlı Mah. Poyraz Sok. No: 17, Urla/İzmir',       'Şapşik', 'Kopek','Pug',                 1, 58, 8.70,true),
(15,'İlayda','Berkol',   'ilayda.berkol',   'Sümbül Mah. Leylak Sok. No: 5, Odunpazarı/Eskişehir','Boncuk', 'Kedi', 'Ankara Kedisi',       0, 36, 3.90,true),
(16,'Kayra','Demirhan',  'kayra.demirhan',  'Ormanlı Mah. Meşe Cad. No: 41, Sarıyer/İstanbul',    'Yumoş',  'Diger','Ankara Tavşanı',      0, 24, 2.60,false),
(17,'Asya','Noyan',      'asya.noyan',      'Yıldız Mah. Ay Sok. No: 8, Çankaya/Ankara',          'Karamel','Kopek','Cocker Spaniel',      0, 69,12.90,true),
(18,'Barın','Yüceer',    'barin.yuceer',    'Irmak Mah. Söğüt Sok. No: 13, Nilüfer/Bursa',        'Bıdık',  'Diger','Afrika Cüce Kirpisi', 1, 12, 0.45,false),
(19,'Melis','Arya',      'melis.arya',      'Sahil Mah. İnci Sok. No: 27, Bodrum/Muğla',          'Patiş',  'Kedi', 'Siyam',               0, 11, 3.00,false),
(20,'Toprak','Ersöz',    'toprak.ersoz',    'Cumhuriyet Mah. Gül Cad. No: 19, Kadıköy/İstanbul',  'Lokum',  'Kedi', 'Scottish Fold',       1, 20, 4.00,false);

INSERT INTO "Sahipler" ("Ad","Soyad","Telefon","Eposta","Adres","KayitTarihi","OlusturmaTarihi","AktifMi")
SELECT sahip_ad, sahip_soyad, '055500010' || lpad(n::text, 2, '0'), eposta || '@example.com', adres,
       now() - ((21 - n) * 16 || ' days')::interval, now(), true
FROM kayit ORDER BY n;

INSERT INTO "Hayvanlar" ("SahipId","Ad","Irk","Cinsiyet","DogumTarihi","Kilo","CipNo","KisirlastirildiMi","HayvanTuru","OlusturmaTarihi","AktifMi")
SELECT s."SahipId", k.ad, k.irk, k.cinsiyet, (current_date - (k.yas_ay || ' months')::interval)::date, k.kilo,
       CASE WHEN k.tur IN ('Kedi','Kopek') THEN '9000000001' || lpad(k.n::text, 5, '0') END,
       k.kisir, k.tur, now(), true
FROM kayit k JOIN "Sahipler" s ON s."Telefon" = '055500010' || lpad(k.n::text, 2, '0')
ORDER BY k.n;

CREATE TEMP TABLE hayvan_no ON COMMIT DROP AS
SELECT k.n, h."HayvanId" AS id
FROM kayit k
JOIN "Sahipler" s ON s."Telefon" = '055500010' || lpad(k.n::text, 2, '0')
JOIN "Hayvanlar" h ON h."SahipId" = s."SahipId" AND h."Ad" = k.ad;

-- Veterinerler sırayla dağıtılır.
CREATE TEMP TABLE vet_no ON COMMIT DROP AS
SELECT row_number() OVER (ORDER BY "VeterinerId") - 1 AS sira, "VeterinerId" AS id
FROM "Veterinerler" WHERE "AktifMi";

-- İlaç stoğu (bir kısmı bilerek kritik seviyede).
INSERT INTO "Ilaclar" ("Ad","Birim","StokMiktari","KritikStok","BirimFiyat","OlusturmaTarihi","AktifMi")
SELECT v.ad, v.birim, v.stok, v.kritik, v.fiyat, now(), true
FROM (VALUES
    ('Enrofloksasin Damla',        'Şişe',  24,  6, 165.00),
    ('Dış Parazit Damlası',        'Tüp',   55, 15, 210.00),
    ('Kulak Temizleme Solüsyonu',  'Şişe',   4,  5,  95.00),
    ('Göz Damlası',                'Şişe',  18,  6, 110.00),
    ('Probiyotik Macun',           'Tüp',    3,  8, 140.00),
    ('Multivitamin Şurubu',        'Şişe',  32, 10, 130.00),
    ('Antiseptik Sprey',           'Şişe',  21,  7,  85.00),
    ('Mide Koruyucu Süspansiyon',  'Şişe',   7,  7, 150.00)
) AS v(ad, birim, stok, kritik, fiyat)
WHERE NOT EXISTS (SELECT 1 FROM "Ilaclar" i WHERE i."Ad" = v.ad);

-- Muayeneler: hayvan no, kaç gün önce, saat, ücret, ödenen, ödeme tipi, ilaç, doz, gün.
CREATE TEMP TABLE m (
    n int, gun int, saat int, sikayet text, bulgu text, teshis text,
    ucret numeric, odenen numeric, tip text, ilac text, doz text, sure int
) ON COMMIT DROP;

INSERT INTO m VALUES
( 3,345,10,'Yıllık kontrol','Genel durum iyi','Sağlıklı',600,600,'Kart',NULL,NULL,0),
(12,330,11,'Deride kaşıntı','Sırtta kızarıklık','Alerjik dermatit',900,900,'Nakit','Antiseptik Sprey','Günde 2 kez',7),
(17,312,14,'Kulak kaşıma','Sağ kulakta akıntı','Dış kulak iltihabı',850,850,'Kart','Kulak Temizleme Solüsyonu','Günde 1 kez',10),
( 6,296, 9,'Gözde akıntı','Konjonktivada kızarıklık','Konjonktivit',700,700,'Kart','Göz Damlası','Günde 3 kez 1 damla',7),
(11,281,16,'Kilo artışı','Vücut kondisyonu yüksek','Obezite',550,550,'Nakit',NULL,NULL,0),
( 4,263,13,'İshal','Hafif dehidrasyon','Gastroenterit',950,950,'Kart','Probiyotik Macun','Günde 2 kez',5),
( 1,247,10,'Tırnak ve diş kontrolü','Kesici dişlerde uzama','Diş uzaması',650,650,'Nakit',NULL,NULL,0),
( 8,229,15,'Kusma','Karında hassasiyet','Mide tahrişi',1100,1100,'Kart','Mide Koruyucu Süspansiyon','Günde 2 kez 2 ml',5),
(15,214,11,'Tüy dökülmesi','Deride kuruluk','Beslenme eksikliği',600,600,'Nakit','Multivitamin Şurubu','Günde 1 kez 1 ml',21),
(14,198,12,'Hırıltılı solunum','Burun deliklerinde darlık','Brakisefalik sendrom',1300,1000,'Kart',NULL,NULL,0),
( 2,183,14,'İştahsızlık','Diş etlerinde kızarıklık','Diş eti iltihabı',800,800,'Kart','Amoksisilin 250 mg','Günde 2 kez yarım tablet',7),
(17,167,10,'Kontrol muayenesi','Kulak temiz','İyileşme tamamlandı',400,400,'Nakit',NULL,NULL,0),
(10,151,16,'Tüy kabartma','Halsizlik, hafif burun akıntısı','Solunum yolu enfeksiyonu',750,750,'Kart','Enrofloksasin Damla','Günde 2 kez 1 damla',7),
(12,136, 9,'Topallama','Sol arka bacakta hassasiyet','Kas zorlanması',1000,1000,'Kart','Meloksikam','Günde 1 kez',5),
(19,121,13,'İlk muayene','Genel durum iyi','Sağlıklı',600,600,'Nakit','İç Parazit Tableti','Tek doz',1),
( 4,105,11,'Pati yalama','Parmak aralarında kızarıklık','Mantar şüphesi',900,600,'Nakit','Antiseptik Sprey','Günde 2 kez',10),
(20, 92,15,'Kulak kaşıma','Kulakta koyu kir','Kulak uyuzu',850,850,'Kart','Kulak Temizleme Solüsyonu','Günde 1 kez',14),
( 7, 80,10,'Kusma','Tüy yumağı bulguları','Tüy yumağı',500,500,'Nakit','Probiyotik Macun','Günde 1 kez',5),
(16, 68,14,'Dışkılamada azalma','Bağırsak sesleri zayıf','Sindirim yavaşlaması',1150,1150,'Kart','Probiyotik Macun','Günde 2 kez',4),
( 9, 57,12,'Göz yaşarması','Gözyaşı kanalında tıkanıklık','Epifora',700,700,'Kart','Göz Damlası','Günde 2 kez 1 damla',10),
(11, 46,16,'Sık idrara çıkma','İdrarda kristal','Alt idrar yolu hastalığı',1400,1400,'Kart','Amoksisilin 250 mg','Günde 2 kez yarım tablet',7),
( 5, 38,11,'Yanakta şişlik','Yanak kesesinde birikim','Kese tıkanması',450,450,'Nakit',NULL,NULL,0),
(13, 31,10,'Ötmeme','Gaga çevresinde kabuklanma','Uyuz şüphesi',500,500,'Nakit','Multivitamin Şurubu','Suya 2 damla',14),
( 8, 24,15,'Deride yara','Boyunda yüzeysel sıyrık','Travmatik yara',800,800,'Kart','Antiseptik Sprey','Günde 2 kez',7),
(18, 17,13,'Diken dökülmesi','Deride pullanma','Dış parazit',650,650,'Nakit','Dış Parazit Damlası','Tek uygulama',1),
( 3, 14, 9,'İştahsızlık','Ateş 39,5 °C','Viral enfeksiyon',900,900,'Kart','Multivitamin Şurubu','Günde 1 kez 1 ml',10),
(12, 11,14,'Kulak kızarıklığı','Sol kulakta kızarıklık','Dış kulak iltihabı',850,500,'Nakit','Kulak Temizleme Solüsyonu','Günde 1 kez',7),
( 6,  9,11,'Tüy keçeleşmesi','Deride tahriş','Hafif dermatit',600,600,'Kart','Antiseptik Sprey','Günde 1 kez',5),
(14,  6,16,'Kaşıntı','Yüz kıvrımlarında kızarıklık','Kıvrım dermatiti',750,750,'Kart','Antiseptik Sprey','Günde 2 kez',7),
( 2,  4,10,'Aşı öncesi kontrol','Genel durum iyi','Sağlıklı',400,400,'Nakit',NULL,NULL,0),
(20,  2,12,'Arka bacakta sertlik','Eklemde hassasiyet','Eklem ağrısı',1050,400,'Kart','Meloksikam','Günde 1 kez',5),
( 4,  1,15,'Kusma ve halsizlik','Karında gaz','Besin dokunması',950,0,'Nakit','Mide Koruyucu Süspansiyon','Günde 2 kez 5 ml',3);

INSERT INTO "Muayeneler" ("HayvanId","VeterinerId","Tarih","Sikayet","Bulgular","Teshis","Ucret","OlusturmaTarihi","AktifMi")
SELECT h.id, v.id, (current_date - m.gun) + make_time(m.saat, 0, 0), m.sikayet, m.bulgu, m.teshis, m.ucret, now(), true
FROM m
JOIN hayvan_no h ON h.n = m.n
JOIN vet_no v ON v.sira = m.gun % (SELECT count(*) FROM vet_no);

CREATE TEMP TABLE muayene_no ON COMMIT DROP AS
SELECT m.*, x."MuayeneId" AS id, x."Tarih" AS tarih
FROM m
JOIN hayvan_no h ON h.n = m.n
JOIN "Muayeneler" x ON x."HayvanId" = h.id AND x."Tarih" = (current_date - m.gun) + make_time(m.saat, 0, 0);

INSERT INTO "ReceteKalemleri" ("MuayeneId","IlacId","Miktar","Doz","KullanimSuresi","OlusturmaTarihi","AktifMi")
SELECT y.id, i."IlacId", 1, y.doz, y.sure, now(), true
FROM muayene_no y JOIN "Ilaclar" i ON i."Ad" = y.ilac;

INSERT INTO "Odemeler" ("MuayeneId","Tutar","OdemeTipi","Tarih","OlusturmaTarihi","AktifMi")
SELECT id, odenen, tip, tarih + interval '45 minutes', now(), true
FROM muayene_no WHERE odenen > 0;

-- Randevular: hayvan no, bugüne göre gün, saat, sebep, durum. Saatler çakışmayacak şekilde seçildi.
INSERT INTO "Randevular" ("HayvanId","VeterinerId","BaslangicZamani","BitisZamani","Sebep","Durum","OlusturmaTarihi","AktifMi")
SELECT h.id, v.id, (current_date + r.gun) + r.saat::time, (current_date + r.gun) + r.saat::time + interval '30 minutes',
       r.sebep, r.durum, now(), true
FROM (VALUES
    ( 5,-5,'09:30','Genel kontrol',        'Geldi'),
    ( 9,-4,'11:30','Göz kontrolü',         'Gelmedi'),
    (15,-3,'14:30','Tırnak kesimi',        'Iptal'),
    ( 6,-2,'15:30','Deri kontrolü',        'Geldi'),
    ( 2, 0,'09:00','Karma aşı',            'Planlandi'),
    (12, 0,'11:30','Kulak kontrolü',       'Planlandi'),
    (19, 0,'15:00','Kısırlaştırma görüşmesi','Planlandi'),
    (20, 1,'09:30','Eklem kontrolü',       'Planlandi'),
    ( 4, 1,'13:00','Mide şikayeti kontrolü','Planlandi'),
    ( 7, 2,'10:00','Kuduz aşısı',          'Planlandi'),
    (16, 2,'14:00','Sindirim kontrolü',    'Planlandi'),
    (10, 3,'11:00','Gaga bakımı',          'Planlandi'),
    (17, 4,'16:00','Yıllık kontrol',       'Planlandi'),
    ( 1, 5,'10:30','Diş kontrolü',         'Planlandi'),
    (13, 6,'15:30','Kontrol',              'Planlandi'),
    ( 8, 7,'09:00','Parazit uygulaması',   'Planlandi')
) AS r(n, gun, saat, sebep, durum)
JOIN hayvan_no h ON h.n = r.n
JOIN vet_no v ON v.sira = r.n % (SELECT count(*) FROM vet_no);

-- Aşı takibi: sonraki tarih geçmişte kalanlar "geciken", 30 gün içindekiler "yaklaşan" görünür.
INSERT INTO "AsiKayitlari" ("HayvanId","AsiId","VeterinerId","UygulamaTarihi","SonrakiTarih","OlusturmaTarihi","AktifMi")
SELECT h.id, a."AsiId", v.id, current_date - t.gun, current_date - t.gun + a."TekrarAraligiGun", now(), true
FROM (VALUES
    ( 2,'Kedi Karma', 361), ( 2,'Kuduz', 120),
    ( 3,'Kuduz',      390), ( 3,'Kedi Karma', 200),
    ( 4,'Köpek Karma',350), ( 4,'Kuduz', 345),
    ( 6,'Kedi Lösemi',150),
    ( 7,'Kuduz',      363),
    ( 8,'Bronchine',  195), ( 8,'Kuduz',  60),
    ( 9,'Köpek Karma',372),
    (10,'Kuş Çiçeği', 340),
    (11,'Kedi Karma',  90),
    (12,'Bronchine',  160), (12,'Köpek Karma', 75),
    (13,'Kuş Çiçeği',  45),
    (14,'Kuduz',      410),
    (15,'Kedi Karma', 355),
    (17,'Köpek Karma',220),
    (19,'Kedi Karma',  30), (19,'Kedi Lösemi', 30),
    (20,'Kuduz',      368)
) AS t(n, asi, gun)
JOIN hayvan_no h ON h.n = t.n
JOIN "Asilar" a ON a."Ad" = t.asi
JOIN vet_no v ON v.sira = t.n % (SELECT count(*) FROM vet_no);

-- Muayene notu ve kayıt özeti (rapor ekranları boş kalmasın diye).
UPDATE "Muayeneler" x
SET "Notlar" = CASE
        WHEN x."Teshis" IN ('Sağlıklı', 'İyileşme tamamlandı') THEN 'Rutin takip önerildi.'
        WHEN EXISTS (SELECT 1 FROM "ReceteKalemleri" r WHERE r."MuayeneId" = x."MuayeneId")
            THEN 'İlaç kullanımı sahibine anlatıldı, şikayet sürerse kontrole gelinecek.'
        ELSE 'Evde takip önerildi, gerekirse kontrole gelinecek.'
    END,
    "AiOzet" = h."Ad" || ', "' || x."Sikayet" || '" şikayetiyle muayene edildi. Bulgu: ' || x."Bulgular" ||
               '. Teşhis: ' || x."Teshis" || '.'
FROM "Hayvanlar" h
WHERE h."HayvanId" = x."HayvanId" AND x."Notlar" IS NULL
  AND h."SahipId" IN (SELECT "SahipId" FROM "Sahipler" WHERE "Telefon" LIKE '055500010%');
