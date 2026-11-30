# YMH219-FlappyBird

Windows Forms (C#) ile geliştirilmiş Flappy Bird benzeri bir masaüstü oyunudur. Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi kapsamında hazırlanmıştır. Kuş, borular, bulutlar, çalılar ve zemin dahil tüm görseller kod ile (GDI+) çizilmiştir, harici resim dosyası gerekmez.

## Kullanılan Teknolojiler

- C# / .NET, Windows Forms
- System.Windows.Forms.Timer ile oyun döngüsü
- System.Drawing (GDI+) ile çizim
- Dosya işlemleri (`File.ReadAllText` / `File.WriteAllText`) ile en yüksek skorun saklanması

## Kurulum ve Çalıştırma

1. Repoyu klonlayın: `git clone https://github.com/250541132-cloud/YMH219-FlappyBird.git`
2. `FlappyBird` klasöründeki `.sln` dosyasını Visual Studio ile açın.
3. **F5** ile uygulamayı çalıştırın.

## Nasıl Oynanır?

- **SPACE**, **yukarı ok** veya **fare tıklaması:** kuşu zıplatır, ilk basışta oyun başlar.
- Kuş yer çekimi ile aşağı iner.
- **R** tuşu veya Game Over ekranında tıklama: oyunu yeniden başlatır.

## Temel Özellikler

- Klavye ve fare ile kuş kontrolü, yer çekimi etkisi
- Sağdan sola hareket eden borular; ekran dışına çıkan borular yeniden konumlandırılır
- Boru veya zemine çarpınca oyun durur ve Game Over bilgisi gösterilir
- Her boru geçişinde skor artar
- Her 5 skorda seviye artar; borular hızlanır, boşluk biraz daralır
- En yüksek skor `highscore.txt` dosyasında saklanır, yeni rekor kırılınca bilgi gösterilir
- Yeniden başlatma (R veya tıklama)
- Nesne tabanlı yapı: `Bird`, `Pipe`, `Cloud` sınıfları ve `GameState` enum'u ile oyun durumu yönetimi

## Ekran Görüntüleri

### Başlangıç Ekranı

Oyun başlamadan önce kuş havada bekler, skor ve en yüksek skor üstte görünür.

![Başlangıç ekranı]
(screenshots/baslangic.png)

### Oyun Sırası

Borular sağdan sola hareket eder; skor ve seviye sol üstte, en yüksek skor sağ üstte görünür.

![Oyun sırası](screenshots/oyun.png)

### Game Over

Çarpışma sonrası oyun durur; skor, seviye, en yüksek skor ve varsa yeni rekor bilgisi gösterilir.

![Game Over](screenshots/gameover.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- En yüksek skor, uygulamanın çalıştığı klasördeki `highscore.txt` dosyasında tutulur ve repoya dahil değildir.
- Ses efekti bulunmamaktadır.
- Pencere boyutu sabittir (yeniden boyutlandırılamaz).

## Öğrenci

**Ad Soyad:** ....................

**Öğrenci No:** ....................
