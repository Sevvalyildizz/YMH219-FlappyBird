# YMH219 - Flappy Bird (Windows Forms)

C# ve Windows Forms ile geliştirilmiş, tamamen GDI+ çizimlerini kullanan (harici resim dosyası gerektirmeyen) Flappy Bird benzeri masaüstü oyunudur.

## Kullanılan Teknolojiler

- C# / .NET (`net8.0-windows`)
- Windows Forms (`UseWindowsForms`) ve GDI+ (`System.Drawing`)
- Ek harici NuGet paketi gerektirmez

## Proje Yapısı

- `Models/Player.cs`: Kuşun konum, hız, yer çekimi ve zıplama davranışlarını yöneten sınıf.
- `Models/Obstacle.cs`: Üst ve alt boru dikdörtgenlerini, boşluk yüksekliğini ve geçiş durumunu yöneten engel sınıfı.
- `Models/GameState.cs`: Skor, en yüksek skor, seviye, hız ve oyun durumunu (`Ready`, `Running`, `GameOver`) tutan sınıf.
- `Services/GameEngine.cs`: Oyun döngüsü güncellemesi, engel yeniden konumlandırma, skor hesaplama ve çarpışma kontrolü.
- `Services/GameRenderer.cs`: Gökyüzü, bulutlar, borular, zemin, kuş ve durum ekranlarının GDI+ çizimi.
- `Services/HighScoreService.cs`: En yüksek skorun `highscore.txt` dosyasına kaydedilmesi ve okunması.
- `Controls/GameCanvas.cs`: Titremeyi önlemek için çift tamponlamalı (`DoubleBuffered`) oyun paneli.

## Kurulum ve Çalıştırma

1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/<KULLANICI_ADINIZ>/YMH219-FlappyBird.git
   cd YMH219-FlappyBird
   ```
2. `YMH219-FlappyBird.sln` dosyasını Visual Studio ile açıp **F5** ile çalıştırın veya terminalden:
   ```bash
   dotnet build
   dotnet run
   ```

## Temel Özellikler

- `Space` tuşu ile kuşu yukarı zıplatma (`KeyDown`/`KeyUp` kontrolü ile tuşa basılı tutarak sürekli uçmayı önleme) ve yer çekimi fiziği
- Sağdan sola hareket eden 3 boru çifti; ekran dışına çıkınca rastgele boşluk yüksekliğiyle yeniden konumlanma
- Engele veya zemine çarpınca oyunun durması ve **Game Over** ekranının gösterilmesi
- Engeller geçildikçe skorun artması ve her 5 puanda bir seviye ile boru hızının artması
- **Yeni Oyun / Yeniden Başlat** butonu (veya Game Over durumunda `R` tuşu)
- En yüksek skorun yerel dosyada (`highscore.txt`) saklanması
- Harici görsel dosyası gerektirmeden tamamen GDI+ ile çizim

## Ekran Görüntüleri

![Oyun İçi Görünüm](screenshots/gameplay.png)

![Game Over Ekranı](screenshots/gameover.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- `README.md` içindeki ekran görüntüsü bağlantıları `screenshots/` klasörüne referans vermektedir; uygulamayı çalıştırıp kendi ekran görüntülerinizi `screenshots/gameplay.png` ve `screenshots/gameover.png` adlarıyla eklemeniz gerekir.
- `.csproj` dosyasında `<RollForward>Major</RollForward>` ayarı bulunduğu için .NET 8 veya daha yeni .NET masaüstü çalışma zamanlarında doğrudan çalışır.

---

**Ad-Soyad:** Şevval Yıldız - **Öğrenci No:** 250541025
