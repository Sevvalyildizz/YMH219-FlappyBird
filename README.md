# YMH219 - Flappy Bird

YMH219 dersi için C# ve Windows Forms ile geliştirdiğim Flappy Bird benzeri masaüstü oyunu. Oyun içindeki kuş, borular, bulutlar ve zemin tamamen GDI+ ile çizildiği için proje indirildiğinde ek resim dosyasına ihtiyaç duymadan çalışır.

## Kullanılan Teknolojiler

- C# / .NET (`net8.0-windows`)
- Windows Forms ve GDI+ (`System.Drawing`)
- Harici NuGet paketi kullanılmadı

## Kurulum ve Çalıştırma

```bash
git clone https://github.com/Sevvalyildizz/YMH219-FlappyBird.git
cd YMH219-FlappyBird
dotnet run
```

`YMH219-FlappyBird.sln` dosyasını Visual Studio üzerinden açıp F5 ile de başlatabilirsiniz.

## Özellikler

- `Space` tuşuna basıldıkça kuş yukarı zıplar, bırakıldığında yer çekimiyle aşağı iner. Tuşa basılı tutarak sürekli uçmayı engellemek için `KeyDown` ve `KeyUp` birlikte kullanılır.
- Sağdan sola hareket eden boru çiftleri ekran dışına çıktıkça rastgele boşluk yüksekliğiyle tekrar sağdan gelir.
- Kuş borulara veya zemine çarptığında oyun durur ve ekranda Game Over bilgisi çıkar.
- Geçilen her boru çiftinde skor artar; her 5 puanda seviye yükselir ve borular biraz daha hızlanır.
- Üstteki Yeni Oyun butonu veya Game Over ekranında `R` tuşuyla oyun sıfırlanıp yeniden başlatılabilir.
- En yüksek skor yerel `highscore.txt` dosyasında saklanır.
- Kuş, engel, oyun durumu ve çarpışma mantığı ayrı sınıflara (`Player`, `Obstacle`, `GameState`, `GameEngine`, `GameRenderer`) bölünmüştür.

## Ekran Görüntüleri

![Oyun içi görünüm](screenshots/gameplay.png)

![Game Over ekranı](screenshots/gameover.png)

## Notlar ve Sınırlamalar

- Oyun penceresi sabit boyutta (`FixedSingle`) tasarlanmıştır ki boru aralıkları ve zıplama dengesi bozulmasın.
- En yüksek skorun tutulduğu `highscore.txt` dosyası çalışma klasöründe otomatik oluşur ve `.gitignore` ile repo dışında bırakılmıştır.

---

Ad-Soyad: Şevval Yıldız - Öğrenci No: 250541025
