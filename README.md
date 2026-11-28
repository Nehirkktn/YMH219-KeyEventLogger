# ⌨️ Key Event Logger — Klavye Olaylarının Röntgeni

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET%208-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![Eğitsel](https://img.shields.io/badge/Kapsam-Eğitsel-2EA44F?style=for-the-badge)

> Bir tuşa bastığında Windows Forms içinde tam olarak ne oluyor? Bu uygulama onu milisaniyesine kadar gösteriyor. 🔍

Klavye olaylarının (`KeyDown`) nasıl yakalandığını, bir sınıfta nasıl tutulduğunu ve dosyaya nasıl yazıldığını gösteren bir uygulama. YMH 219 Nesne Tabanlı Programlama dersi için **Claude (yapay zekâ) ile birlikte** geliştirdim.

> 🔒 **Bu gerçek bir keylogger değil.** Uygulama yalnızca **kendi penceresi aktifken** tuşları görür. Global hook, arka planda gizli çalışma, açılışta otomatik başlama, başka uygulamalardan veri toplama ve ağa veri gönderme **yok**. Kırmızı gösterge kayıt açıkken her zaman ekranda.

![Kayıt açık](screenshots/kayit-acik.png)

## ✨ Neler yapabiliyor?

- ▶️ **Başlat / ⏹ Durdur** ile kaydı kontrol et
- 🔴 Göze batan durum göstergesi: **● KAYIT AÇIK** / **■ KAYIT KAPALI**
- 🕒 Her tuş `[HH:mm:ss.fff]` zaman damgasıyla listede
- 🎹 Kombinasyonlar da tanınıyor: `Ctrl+Shift+S` gibi
- 🧹 **Temizle** ile ekranı sıfırla
- 💾 **.txt Kaydet** ile tüm kayıtları dosyaya yaz
- 📊 Canlı istatistik: **toplam tuş** ve **en sık basılan tuş**

![Dosyaya kaydetme](screenshots/kaydet.png)

## 🧠 Bir tuşun yolculuğu

```mermaid
sequenceDiagram
    actor K as Kullanıcı
    participant F as Form1 (KeyPreview)
    participant Y as KayitYoneticisi
    participant L as ListBox
    K->>F: Tuşa basar
    F->>F: KeyDown → tuş adı + Ctrl/Alt/Shift
    F->>Y: Ekle(tusAdi, "KeyDown")
    alt Kayıt açık
        Y-->>F: yeni TusKaydi
        F->>L: Listeye ekle + en alta kaydır
        F->>F: İstatistiği güncelle
    else Kayıt kapalı
        Y-->>F: null (kaydedilmez)
    end
```

`KeyPreview = true` sayesinde hangi kontrol odakta olursa olsun tuş önce forma uğruyor. Böylece tek bir olay işleyicisi her şeyi yakalıyor.

## 🏗️ Sınıf yapısı

| Sınıf | Görevi |
|---|---|
| `TusKaydi` | Tek bir olay: zaman, tuş adı, olay türü |
| `KayitYoneticisi` | Kayıt listesi, açık/kapalı durumu, istatistik, `.txt`'ye yazma |
| `Form1` | Arayüz ve klavye olayı |

## 🚀 Çalıştır

```bash
git clone https://github.com/Nehirkktn/YMH219-KeyEventLogger.git
```

1. `KeyEventLogger/KeyEventLogger.csproj` dosyasını **Visual Studio 2022** ile aç
2. `F5` → **Başlat** → deneme alanına yaz ve listenin dolmasını izle ✍️

## ⚠️ Bilinen sınırlamalar

- Bir buton odaktayken `Tab` ve yön tuşları Windows tarafından odak değiştirmek için kullanılıyor, bu yüzden listeye düşmeyebilir. Deneme alanına yazman yeterli.
- Tarih/saat aralığına göre filtreleme henüz yok.

## 🤖 Geliştirme notu

Bu projeyi geliştirirken **Claude (yapay zekâ)** ile birlikte çalıştım; commit'lerde ortak yazar olarak görünmesinin sebebi bu.

## 👩‍💻 Geliştirici

**Nehir Kökten** · 250541039 · [@Nehirkktn](https://github.com/Nehirkktn)
Fırat Üniversitesi Teknoloji Fakültesi — Yazılım Mühendisliği
