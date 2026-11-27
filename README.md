# YMH219 — Flappy Bird Benzeri Masaüstü Oyunu

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. **Windows Forms** üzerinde
`Timer` ile oyun döngüsü ve klavye olaylarıyla kontrol edilen, Flappy Bird benzeri basit bir
masaüstü oyunudur. Kuş **Space** tuşuyla zıplar, yer çekimiyle aşağı düşer; sağdan gelen
boruların arasındaki boşluktan geçtikçe skor artar. Kuş boruya veya zemine çarparsa oyun biter.

## Kullanılan Teknolojiler

- **C# / .NET 8** (`net8.0-windows`)
- **Windows Forms** (masaüstü arayüz, `Timer`, `KeyDown`, `Paint`)
- **GDI+** (`System.Drawing`) ile çizim; görseller `Assets` klasöründeki PNG dosyalarından yüklenir
- Ek **NuGet paketi kullanılmamıştır** (yalnızca .NET'in yerleşik kütüphaneleri)

## Temel Özellikler

- Kuş **Space / ↑** tuşuyla (veya fareyle tıklayarak) zıplar, **yer çekimi** etkisiyle aşağı iner
- **3 boru** sağdan sola hareket eder; ekrandan çıkan boru **yeniden konumlandırılır** (yeni nesne oluşturulmaz)
- Boşluk yüksekliği her boruda **rastgele** belirlenir
- Kuşun ortası borunun ortasını geçtiğinde **skor** artar
- Boruya veya zemine çarpınca oyun durur ve **GAME OVER** ekranı gösterilir
- **Yeni Oyun** butonu, **R** tuşu veya oyun bitince **Enter** ile yeniden başlatma
- **Seviye ve hız artışı:** her 5 skorda bir seviye atlanır, borular hızlanır (en fazla 300)
- **En yüksek skor (rekor)** dosyada saklanır; rekor kırılınca "YENİ REKOR!" yazısı çıkar
- Üst bilgi çubuğunda **skor, rekor, hız ve oyun durumu** (● HAZIR / ● OYUNDA / ● OYUN BİTTİ)
- Rekor dosyası okunamaz/yazılamazsa oyun çökmez, kullanıcıya **uyarı mesajı** gösterilir

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows ve [.NET 8 SDK](https://dotnet.microsoft.com/download) (veya Visual Studio 2022).

**Visual Studio ile:**
1. `FlappyBird.sln` dosyasını Visual Studio 2022 ile açın.
2. **F5** ile çalıştırın.

**Komut satırı ile:**
```bash
dotnet run --project FlappyBird
```

## Nasıl Oynanır

| Tuş | İşlev |
|-----|-------|
| **Space** / **↑** / sol tık | Zıpla (ilk basışta oyun başlar) |
| **R** | Yeni oyun |
| **Enter** | Oyun bittiyse yeniden başlat |

## Ekran Görüntüleri

**Başlangıç ekranı**
![Başlangıç](screenshots/1_baslangic.png)

**Oyun sırasında (seviye 2)**
![Oyun](screenshots/2_oyun.png)

**Game Over ve yeni rekor**
![Game Over](screenshots/3_game_over.png)

## Proje Yapısı (Nesne Tabanlı Tasarım)

Oyun kuralları, çizim ve arayüz ayrı sınıflara bölünmüştür:

| Dosya | Sorumluluk |
|-------|------------|
| `Bird.cs` | Kuşun konumu, dikey hızı, yer çekimi (`Update`), zıplama (`Flap`) ve çarpışma kutusu |
| `PipePair.cs` | Üst + alt borudan oluşan engel: konum, boşluk, hareket (`Move`), yeniden konumlanma (`Reposition`) |
| `GameState.cs` | Oyun durumu: `Ready`, `Playing`, `GameOver` |
| `GameEngine.cs` | Oyunun kuralları: hız, skor, seviye, boru döngüsü, çarpışma kontrolü; değişiklikleri event'lerle bildirir |
| `GameRenderer.cs` | Görselleri `Assets` klasöründen yükler ve ekranı çizer (arka plan, borular, zemin, kuş, yazılar) |
| `HighScoreStore.cs` | En yüksek skoru `rekor.txt` dosyasından okur ve dosyaya yazar |
| `GamePanel.cs` | Titremeyi önleyen (çift tamponlu) ve klavye odağı alabilen çizim paneli |
| `MainForm.cs` | Arayüz: `Timer` ile oyun döngüsü, klavye olayları, bilgi çubuğu ve Yeni Oyun butonu |

## Bilinen Sınırlamalar / Notlar

- Windows Forms kullandığı için yalnızca **Windows**'ta çalışır.
- Rekor dosyası `%AppData%\YMH219-FlappyBird\rekor.txt` konumunda tutulur; yalnızca en yüksek skor saklanır.
- Hız 300'e ulaştıktan sonra daha fazla artmaz; boşluk yüksekliği ve borular arası mesafe sabittir.
- Ses efekti yoktur.
- `Assets` klasöründeki bir resim bulunamazsa oyun çökmez; o nesne düz renkli bir şekil olarak çizilir.

## Öğrenci

- **Ad Soyad:** Emirhan LEVENTER
- **Öğrenci No:** 250542004
