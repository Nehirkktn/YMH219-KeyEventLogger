# YMH219-KeyEventLogger — Eğitsel Key Event Logger

Windows Forms'ta klavye olaylarının nasıl yakalandığını gösteren eğitsel bir uygulama. **Yalnızca kendi penceresi aktifken** basılan tuşları zaman bilgisiyle listeler ve istenirse `.txt` dosyasına kaydeder.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak hazırlanmıştır.

> **Kapsam ve güvenlik:** Bu uygulama gerçek bir keylogger değildir. Global keyboard hook, arka planda/gizli çalışma, başlangıçta otomatik çalışma, başka uygulamalardan veri toplama ve ağ üzerinden gönderme **yoktur**. Olaylar yalnızca formun `KeyDown` olayından alınır.

## Kullanılan Teknolojiler

- C# / .NET 8 (`net8.0-windows`)
- Windows Forms (`KeyDown`, `KeyPreview`, `ListBox`, `SaveFileDialog`)
- `System.IO.StreamWriter`
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. `git clone https://github.com/Nehirkktn/YMH219-KeyEventLogger.git`
2. `KeyEventLogger/KeyEventLogger.csproj` dosyasını Visual Studio 2022 ile açın.
3. `F5` ile çalıştırın, **Başlat**'a basıp deneme alanına yazın.

## Temel Özellikler

- Form aktifken basılan tuş adı (Ctrl/Alt/Shift kombinasyonlarıyla) ve milisaniyeli zaman bilgisi listede gösterilir
- **Başlat / Durdur** ile kayıt kontrolü
- Kırmızı **● KAYIT AÇIK** / gri **■ KAYIT KAPALI** göstergesi
- **Temizle** ile ekrandaki kayıtları silme
- **.txt Kaydet** ile kayıtları dosyaya yazma (hata durumunda mesaj)
- Toplam tuş sayısı ve en sık basılan tuş istatistiği

## Sınıf Yapısı

| Sınıf | Görevi |
|---|---|
| `TusKaydi` | Tek bir olay: zaman, tuş adı, olay türü |
| `KayitYoneticisi` | Kayıt listesi, başlat/durdur durumu, istatistik, dosyaya yazma |
| `Form1` | Arayüz ve klavye olayları |

## Ekran Görüntüleri

![Kayıt açık](screenshots/kayit-acik.png)

![Dosyaya kaydetme](screenshots/kaydet.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Bir buton odaktayken `Tab` ve yön tuşları Windows tarafından odak değiştirmek için kullanıldığından listeye düşmeyebilir; deneme alanı odaktayken yazılması önerilir.
- Tarih/saat aralığına göre filtreleme yoktur.

## Öğrenci

- **Ad Soyad:** Nehir Kökten
- **Öğrenci No:** 250541039
