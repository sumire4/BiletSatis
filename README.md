# Otobüs Bilet Satış Otomasyonu

**Nesne Tabanlı Programlama** dersi dönem projesi
** ** Mete Eren Gedik - 225541040

Otobüs seferlerinin, otobüslerin ve bilet satışlarının yönetildiği, veritabanı destekli bir Windows masaüstü uygulamasıdır. Personel giriş yapıp sefer arar, koltuk seçerek bilet satar ve iptal eder. Yönetici seferleri yönetir. Bir yapay zeka özelliği, "yarın Ankara'dan İzmir'e en ucuz bilet" gibi cümleleri anlayıp aramayı kendisi yapar.

## Özellikler

- Personel girişi / oturum kapatma (parolalar tuzlanıp özetlenerek saklanır)
- Kalkış, varış ve tarihe göre sefer arama; **yapay zeka ile doğal dilde arama**
- Otobüs krokisinde koltuk seçimi, tam / öğrenci / 65 yaş üstü ücret hesaplama
- Bilet satışı, listeleme ve iptal (kalkışı geçmiş seferin bileti iptal edilemez)
- Satılan biletleri Excel'e (`.xlsx`) aktarma
- Sefer yönetimi (ekle, güncelle, sil): yalnızca Yönetici rolü
- Girdi doğrulama ve anlamlı hata mesajları

## Ekran Görüntüleri

Görüntülerdeki yolcu adları örnek veridir.

| Personel girişi | Ana ekran ve sefer arama |
|---|---|
| ![Personel giriş ekranı](docs/ekran/giris.png) | ![Ana ekran ve arama sonuçları](docs/ekran/ana-ekran.png) |

| Bilet satışı (2+2) | VIP otobüs (1+2) |
|---|---|
| ![Koltuk seçimi ve bilet satışı](docs/ekran/bilet-satis.png) | ![VIP otobüsün koltuk düzeni](docs/ekran/vip-koltuk.png) |

| Satılan biletler | Sefer yönetimi |
|---|---|
| ![Satılan biletler listesi](docs/ekran/satilan-biletler.png) | ![Sefer yönetimi ekranı](docs/ekran/sefer-yonetimi.png) |

## Teknolojiler

C# / .NET 8 / Windows Forms, Visual Studio 2026, **DevExpress WinForms**, **SQLite (Entity Framework Core 8)**, Google Gemini API (`HttpClient` ile), Git / GitHub.

## Mimari

Üç katmanlı yapı: `BiletSatis.UI` (arayüz) -> `BiletSatis.Business` (iş mantığı) -> `BiletSatis.Data` (veri erişimi).

**Kullanılan OOP kavramları:** kalıtım ve çok biçimlilik (`Kisi` -> `Yolcu`, `Personel`; `Otobus` -> `StandartOtobus`, `VipOtobus`), arayüzler (`IRepository<T>`, `IFiyatHesaplayici`, `IYapayZekaServisi`), soyut sınıflar, generic `Repository<T>`, kapsülleme ve doğrulama (`Yolcu.TcNo`), koleksiyonlar, özel istisna (`KoltukDoluException`), Strateji deseni (ücret hesaplama).

## Veritabanı

Tablolar: `Firmalar`, `Sehirler`, `Otobusler`, `Seferler`, `Yolcular`, `Personeller`, `Biletler`.

```mermaid
erDiagram
    FIRMA ||--o{ OTOBUS : sahiptir
    OTOBUS ||--o{ SEFER : yapar
    SEHIR ||--o{ SEFER : kalkis_varis
    SEFER ||--o{ BILET : icerir
    YOLCU ||--o{ BILET : satin_alir
    PERSONEL ||--o{ BILET : satar
```

## Kurulum

1. Visual Studio 2026, .NET 8 SDK ve [DevExpress WinForms](https://www.devexpress.com/products/try) (30 gün ücretsiz deneme) kurulu olmalı.
2. Depoyu klonlayıp `BiletSatis.slnx` dosyasını açın, **Rebuild Solution** yapın.
3. `BiletSatis.UI` projesini F5 ile çalıştırın. Veritabanı ve örnek veri ilk çalıştırmada otomatik oluşur.

**Demo giriş:** kullanıcı adı `admin`, parola `admin123`

**Yapay zeka özelliği (isteğe bağlı):** [Google AI Studio](https://aistudio.google.com)'dan ücretsiz bir API anahtarı alıp yalnızca anahtarı `%APPDATA%\BiletSatis\gemini.key` dosyasına yazın (veya `GEMINI_API_KEY` ortam değişkenini tanımlayın). Anahtar repoya konmaz; yoksa uygulamanın geri kalanı normal çalışır. Yapay zekaya yalnızca arama cümlesi gönderilir, yolcu bilgisi gönderilmez.

## Yapay Zeka Kullanım Beyanı

Kod geliştirme sürecinde yapay zeka asistanından (Claude) yardım alınmıştır. Uygulama içinde ayrıca Google Gemini API'si bir özellik olarak kullanılmaktadır.