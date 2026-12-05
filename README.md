# YMH219-ImageClassifier

ML.NET ile eğitilmiş bir **görüntü sınıflandırma uygulaması**. Windows Forms arayüzünde seçilen çiçek fotoğrafının **papatya (daisy)**, **gül (roses)** ya da **ayçiçeği (sunflowers)** olduğunu tahmin eder; tahminin güven skorunu ve üç sınıfın olasılıklarını gösterir. Bir klasördeki bütün resimleri toplu olarak tahmin edip sonuçları CSV dosyasına kaydedebilir.

Fırat Üniversitesi, Nesne Tabanlı Programlama (YMH 219) dersi, ek uygulama ödevi 7.

## Ekran Görüntüleri

**Tek resim tahmini:** Seçilen resim, tahmin edilen sınıf, güven skoru ve tüm sınıfların olasılıkları

![Tek resim tahmini](docs/tek-tahmin.png)

**Toplu tahmin:** `Data\Test` klasöründeki 30 resmin sonuçları; listeden seçilen satırın resmi ve skorları gösterilir (listede yanlış bilinen iki gül de görünüyor)

![Toplu tahmin](docs/toplu-tahmin.png)

## Özellikler

### Tek Resim Tahmini
- **Resim Seç:** Seçilen resim PictureBox'ta gösterilir, ardından model tahmin yapar.
- Tahmin edilen sınıf ve **güven skoru** (o sınıfın olasılığı) yazılır.
- **Tüm sınıfların olasılıkları** büyükten küçüğe listelenir; toplamları %100'dür.
- Desteklenen biçimler: `.jpg`, `.jpeg`, `.png`, `.bmp`.

### Toplu Tahmin ve CSV
- **Klasördeki Tüm Resimleri Tahmin Et:** Seçilen klasör ve alt klasörlerindeki bütün resimler tahmin edilir. İlerleme durum çubuğunda gösterilir ("12/30 resim işlendi...").
- Bozuk ya da geçersiz bir dosya işlemi durdurmaz; o satır "hata" olarak işaretlenir ve diğer dosyalarla devam edilir.
- Listeden bir satır seçilince o resim ve tüm sınıf skorları sağda gösterilir.
- **Sonuçları CSV Olarak Kaydet:** Her resim için dosya yolu, tahmin, güven, her sınıfın olasılığı ve varsa hata mesajı yazılır. Ayraç `;`, dosya UTF-8 (BOM'lu) kaydedilir; Türkçe Excel'de çift tıklayınca sütunlar doğru açılır.

### Hata Yönetimi
Aşağıdaki durumlarda uygulama kapanmaz, kullanıcıya anlaşılır bir mesaj gösterir:

| Durum | Davranış |
|---|---|
| Model dosyası (`Models\FlowerModel.zip`) yok | "Model dosyası bulunamadı." mesajı ve aranan yol; butonlar kapalı kalır |
| Model dosyası bozuk | "Model dosyası okunamadı veya bozuk." mesajı |
| Seçilen dosya bulunamıyor | "Görüntü dosyası bulunamadı." uyarısı |
| Desteklenmeyen uzantı (ör. `.txt`) | "Desteklenmeyen dosya türü" uyarısı |
| Uzantısı `.jpg` ama içi resim değil | "Seçilen dosya bir resim olarak açılamadı. Dosya bozuk ya da resim değil." uyarısı; toplu tahminde o satıra "Dosya geçerli bir resim değil veya okunamıyor." yazılır |
| Toplu tahminde klasör yok ya da erişilemiyor | "Klasör hatası" uyarısı |
| Klasörde hiç resim yok | Bilgi mesajı |
| CSV kaydedilemiyor (ör. dosya Excel'de açık) | "Dosya kaydedilemedi." mesajı |

Model yükleme ve tahminler arka planda (`Task.Run`) yapıldığı için arayüz donmaz.

## Veri Seti

- **Kaynak:** TensorFlow'un [flower_photos](http://download.tensorflow.org/example_images/flower_photos.tgz) arşivi (5 çiçek türü, 3.670 fotoğraf).
- **Lisans:** Tüm görüntüler [Creative Commons Attribution 2.0 (CC BY 2.0)](https://creativecommons.org/licenses/by/2.0/) lisanslıdır. Repodaki her görüntünün fotoğrafçısı ve Flickr bağlantısı [Data/ATTRIBUTION.txt](Data/ATTRIBUTION.txt) dosyasında yazılıdır.
- **Kullanılan alt küme:** Görsel olarak birbirinden en ayrık 3 tür seçildi (lale–gül ve karahindiba–ayçiçeği birbirine çok benziyor). Her türden sabit tohumla (219) rastgele 110 fotoğraf alındı:
  - `Data/Train/<sınıf>/`: sınıf başına 100 fotoğraf, toplam 300 (eğitim)
  - `Data/Test/<sınıf>/`: sınıf başına 10 fotoğraf, toplam 30 (modelin hiç görmediği, uygulamayı denemek için)
- Klasör adı sınıfın etiketidir.

## Model ve Eğitim

Model, **aktarım öğrenmesi** (transfer learning) ile eğitildi: ImageNet üzerinde önceden eğitilmiş **ResNet V2 50** ağı her resimden bir özellik vektörü çıkarır, yalnız son sınıflandırma katmanı bizim 3 sınıfımız için yeniden eğitilir. Bunu ML.NET'in `ImageClassificationTrainer` sınıfı yapar.

Eğitim [FlowerTrainer](FlowerTrainer/Program.cs) konsol projesindedir:
1. `Data/Train` altındaki resimler okunur, karıştırılır ve **%80 eğitim / %20 doğrulama** olarak ayrılır.
2. İşlem hattı: etiket → sayısal anahtar (`MapValueToKey`), resim → byte dizisi (`LoadRawImageBytes`), `ImageClassification` eğiticisi, tahmin edilen anahtar → etiket (`MapKeyToValue`).
3. Eğitim bitince doğrulama verisinde doğruluk ve karışıklık tablosu yazılır, model `Models/FlowerModel.zip` olarak kaydedilir.

### Eğitim Ortamı ve Sonuçlar

| | |
|---|---|
| Donanım | **CPU** (AMD Ryzen AI 7 350, 8 çekirdek), 32 GB RAM. GPU kullanılmadı. |
| Kategori sayısı | **3** (daisy, roses, sunflowers) |
| Eğitim verisi | 300 resim (239 eğitim + 61 doğrulama) |
| Eğitim süresi | **26 saniye** (programın tamamı 34 saniye; ResNet dosyası önceden indirilmiş olarak) |
| Epoch | 20 (doğruluk artmayınca kendiliğinden durdu) |
| Doğrulama doğruluğu | **%93,4** (micro), %93,5 (macro) |
| `Data/Test` (hiç görülmemiş 30 resim) | **27/30 doğru** (%90) |
| Model dosyası | 91 MB (ResNet ağı modelin içinde) |

Doğrulama verisindeki karışıklık tablosu:

| Gerçek \ Tahmin | roses | sunflowers | daisy |
|---|---|---|---|
| **roses** | 18 | 1 | 0 |
| **sunflowers** | 0 | 20 | 1 |
| **daisy** | 0 | 2 | 19 |

### Geliştirirken Karşılaşılan Sorunlar ve Çözümleri
- **ML.NET Model Builder eğitim yapamadı.** Visual Studio 2026 ile gelen Model Builder (18.0.0.2615401), görüntü sınıflandırma eğitimini başlatır başlatmaz `Could not load file or assembly 'Microsoft.CodeAnalysis.CSharp, Version=4.9.0.0'` hatası veriyor ve ilerleme ekranı boşuna sayıyordu. Model Builder'ın klasöründe bu DLL yok, Visual Studio'da ise yalnız 5.12 sürümü var; yani bir paketleme hatası. Föy "Model Builder ya da kod" dediği için eğitim kodla (`FlowerTrainer`) yapıldı.
- **ResNet dosyası indirilemedi.** ML.NET, ilk eğitimde `resnet_v2_50_299.meta` dosyasını (98 MB) kendisi indirmeye çalışıyor; bu indirme .NET 10'da `The wait completed due to an abandoned mutex` hatasıyla düştü. Hata mesajının önerdiği gibi dosya elle indirilip `%TEMP%\MLNET` klasörüne konunca eğitim çalıştı (aşağıdaki "Modeli yeniden eğitmek" bölümüne bakın).
- **Sahte resim dosyası hata vermiyordu.** İçi metin olan ama adı `.jpg` biten bir dosya TensorFlow tarafından sessizce işlenip bir tahmin üretiyordu. Sınıflandırıcı artık tahminden önce dosyayı `Image.FromStream` ile resim olarak açmayı deniyor; açılamazsa `InvalidImageException` fırlatıyor.

## Kullanılan Teknolojiler

- **Dil:** C#
- **Platform:** .NET 10 (`net10.0-windows`, eğitim projesi `net10.0`)
- **Arayüz:** Windows Forms
- **Geliştirme ortamı:** Visual Studio 2026
- **Makine öğrenmesi:** ML.NET 6.0 (arka planda TensorFlow 2.10, TensorFlow.NET üzerinden)

### NuGet Paketleri

Uygulama ve `FlowerTrainer` aynı paketleri kullanır:

| Paket | Sürüm | Ne için |
|---|---|---|
| [Microsoft.ML](https://www.nuget.org/packages/Microsoft.ML) | 6.0.0 | ML.NET çekirdeği: `MLContext`, veri yükleme, model kaydetme/yükleme, `PredictionEngine` |
| [Microsoft.ML.Vision](https://www.nuget.org/packages/Microsoft.ML.Vision) | 6.0.0 | `ImageClassificationTrainer` (ResNet ile aktarım öğrenmesi) |
| [Microsoft.ML.ImageAnalytics](https://www.nuget.org/packages/Microsoft.ML.ImageAnalytics) | 6.0.0 | `LoadRawImageBytes` (resmi byte dizisi olarak okuma) |
| [SciSharp.TensorFlow.Redist](https://www.nuget.org/packages/SciSharp.TensorFlow.Redist) | 2.10.0 | TensorFlow'un CPU yerel kütüphanesi (Windows x64) |

## Proje Yapısı

```
YMH219-ImageClassifier/
├── Program.cs                  Uygulamanın giriş noktası
├── MainForm.cs                 Arayüz mantığı: resim seçme, tahmin, toplu tahmin, CSV kaydetme
├── MainForm.Designer.cs        Kontrollerin yerleşimi
├── IImageClassifier.cs         Sınıflandırıcı arayüzü (Labels, Classify)
├── MlNetImageClassifier.cs     Arayüzün ML.NET ile uygulaması: modeli yükler, dosyayı doğrular, tahmin yapar
├── BatchClassifier.cs          Bir klasördeki tüm resimleri IImageClassifier ile tahmin eder
├── CsvResultWriter.cs          Toplu sonuçları CSV dosyasına yazar
├── ImageFiles.cs               Desteklenen resim uzantıları
├── ModelInput.cs               Modelin giriş sütunları (ImagePath, Label)
├── ModelOutput.cs              Modelin çıkış sütunları (PredictedLabel, Score)
├── ClassificationResult.cs     Sonuç record'ları: ClassificationResult, LabelScore
├── BatchItem.cs                Toplu tahminde bir dosyanın sonucu ya da hatası
├── InvalidImageException.cs    Geçersiz resim için özel hata sınıfı
├── Models/
│   └── FlowerModel.zip         Eğitilmiş model (çıktı klasörüne kopyalanır)
├── Data/
│   ├── Train/<sınıf>/          Eğitim resimleri (3 × 100)
│   ├── Test/<sınıf>/           Deneme resimleri (3 × 10)
│   └── ATTRIBUTION.txt         Görüntülerin lisans ve fotoğrafçı bilgileri
├── FlowerTrainer/              Modeli eğiten konsol projesi
│   ├── Program.cs              Eğitim, değerlendirme ve kaydetme
│   └── ImageData.cs            Klasörden etiketli resim listesini okur
└── docs/                       README ekran görüntüleri
```

**Nesne yönelimli tasarım:**
- **Arayüz ve soyutlama:** Form ve `BatchClassifier`, ML.NET'i bilmez; yalnız `IImageClassifier` arayüzünü kullanır. Başka bir model ya da kütüphane kullanılmak istense yalnız yeni bir sınıf yazmak yeterli olur.
- **Bağımlılığı dışarıdan alma:** `BatchClassifier`, kullanacağı sınıflandırıcıyı kurucusunda (constructor) alır.
- **Tek sorumluluk:** Tahmin (`MlNetImageClassifier`), toplu işlem (`BatchClassifier`), dosyaya yazma (`CsvResultWriter`) ve arayüz (`MainForm`) ayrı sınıflardadır.
- **Kapsülleme:** `MLContext` ve `PredictionEngine` sınıflandırıcının içinde gizlidir; dışarıya yalnız `Labels` ve `Classify` açılır.
- **Özel hata sınıfı:** Geçersiz resim `InvalidImageException` ile bildirilir; form hata türüne göre farklı mesaj gösterir.
- **Kaynak yönetimi:** `IImageClassifier`, `IDisposable`'dan türer; `PredictionEngine` form kapanınca serbest bırakılır.
- **Record:** Sonuçlar değişmez (immutable) `record` tipleriyle döner.

## Çalıştırma Adımları

### Gereksinimler
- Windows 10 veya üstü, **64 bit** (TensorFlow yerel kütüphanesi yalnız x64)
- .NET 10 SDK, ya da .NET masaüstü geliştirme iş yükü kurulu Visual Studio 2026

### 1. Projeyi indir
```powershell
git clone https://github.com/mhmdcngz/YMH219-ImageClassifier.git
cd YMH219-ImageClassifier
```

### 2. Çalıştır
Visual Studio'da `YMH219-ImageClassifier.slnx` dosyasını açıp başlangıç projesi `YMH219-ImageClassifier` iken **F5**'e bas, ya da komut satırından çalıştır:
```powershell
dotnet run --project YMH219-ImageClassifier.csproj
```
NuGet paketleri ilk derlemede kendiliğinden indirilir; model dosyası exe'nin yanındaki `Models` klasörüne kopyalanır. Eğitilmiş model repoda olduğu için yeniden eğitim gerekmez.

### 3. Kullan
1. **Resim Seç** ile `Data\Test` klasöründen bir resim seç.
2. Ya da **Klasördeki Tüm Resimleri Tahmin Et** ile `Data\Test` klasörünü seç, sonra **Sonuçları CSV Olarak Kaydet** ile sonuçları kaydet.

### Modeli yeniden eğitmek (isteğe bağlı)
1. ResNet dosyasını ML.NET'in aradığı klasöre indir (ML.NET'in kendi indirmesi .NET 10'da hata veriyor, yukarıya bakın):
   ```powershell
   New-Item -ItemType Directory -Force "$env:TEMP\MLNET"
   Invoke-WebRequest "https://aka.ms/mlnet-resources/meta/resnet_v2_50_299.meta" -OutFile "$env:TEMP\MLNET\resnet_v2_50_299.meta"
   ```
2. Repo kök klasöründen eğitimi çalıştır:
   ```powershell
   dotnet run --project FlowerTrainer
   ```
   Varsayılan olarak `Data\Train` okunur ve `Models\FlowerModel.zip` üzerine yazılır. Farklı yollar argümanla verilebilir: `dotnet run --project FlowerTrainer -- <veri klasörü> <model yolu>`.

## Sınırlamalar

- **Gül ile ayçiçeği karışabiliyor.** `Data\Test`'teki 10 gülden 3'ü %58–64 güvenle ayçiçeği tahmin edildi; doğrulamada da papatya–ayçiçeği karışmaları var. Sınıf başına 100 resim az; daha fazla ve çeşitli resimle doğruluk artar.
- **"Bilinmiyor" sınıfı yok.** Model yalnız 3 sınıfı tanır; bir kedi ya da lale fotoğrafı da bu üçünden birine atanır. Bu durumda güven skoru genelde düşük çıkar, ama uygulama bir eşikle reddetmez.
- **Model dosyası büyük (91 MB).** ResNet ağı modelin içinde olduğu için; GitHub 50 MB üstü dosyalar için uyarı verir.
- **İlk yükleme birkaç saniye sürer.** TensorFlow ve model ilk açılışta yaklaşık 5 saniyede yüklenir; sonraki tahminler hızlıdır.
- **Yalnız Windows x64.** Kullanılan TensorFlow yerel paketi yalnız bu platform için.
- **Yeniden eğitim için ResNet dosyasının elle indirilmesi gerekir** (yukarıda anlatıldı).
- Eğitim ve testler tek bir geliştirme bilgisayarında, yalnız CPU ile yapıldı.

## Geliştirici

- **Ad Soyad:** Muhammed Cengiz
- **Öğrenci Numarası:** 250541037
