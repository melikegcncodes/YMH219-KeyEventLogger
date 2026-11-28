# Melike’nin Tuş Günlüğü

Windows Forms ile geliştirilmiş bir klavye olayları uygulamasıdır.
Kendi penceresi odaktayken basılan tuşların adını ve zamanını gösterir.

## Kullanılan teknolojiler ve bağımlılıklar

- C#
- Windows Forms
- .NET Framework 4.7.2
- Visual Studio
- Dosya işlemleri için System.IO

Gerekli kütüphaneler .NET Framework ile birlikte gelir.

## Kurulum ve çalıştırma

1. Depoyu indir veya klonla.
2. Windows üzerinde Visual Studio ile KeyEventLogger.slnx dosyasını aç.
3. .NET masaüstü geliştirme iş yükünün ve .NET Framework 4.7.2
   geliştirme araçlarının kurulu olduğundan emin ol.
4. Visual Studio'daki Start düğmesine bas.
5. Uygulamada Başlat düğmesine tıklayıp klavyeden tuşlara bas.
6. Kaydı bitirmek için Durdur düğmesine tıkla.
7. TXT Olarak Kaydet ile kayıtları seçtiğin konuma kaydet.

## Temel özellikler

- Tuş adı ve tarih-saat bilgisi listelenir.
- Başlat ve Durdur düğmeleriyle kayıt yönetilir.
- Temizle düğmesi kayıt listesini boşaltır.
- Kayıt durumu ekranda gösterilir.
- Kayıtlar UTF-8 metin dosyasına aktarılır.
- Boş liste ve dosya yazma hatalarında kullanıcı bilgilendirilir.

TusKaydi sınıfı tuş adını ve zamanını tutar.
Form1 sınıfı arayüz olaylarını ve kayıt işlemlerini yönetir.

## Ekran görüntüleri

![Tuş kaydı sırasında](docs/kayit.png)

![TXT kaydetme sonucu](docs/txt-kaydi.png)

## Kullanım notları ve sınırlamalar

- Uygulama Windows üzerinde çalışır.
- Kayıt, uygulamanın kendi penceresi odaktayken yapılır.
- Kayıt açıkken düğmeler fareyle kullanılır.
- Tuşa basılı tutulduğunda otomatik tekrar kayıtları oluşabilir.
- Kayıtlar uygulama açıkken bellekte tutulur.
  Kalıcı saklama için TXT olarak kaydetme özelliği kullanılır.

## Öğrenci bilgileri

- Ad soyad — Melike Gücin
- Öğrenci numarası — 240541081