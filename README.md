# Spor Salonu Yönetim Sistemi

Nesne Tabanlı Programlama (YMH219) dersi dönem projesi. Bir spor salonunun üye, paket, üyelik, ödeme, dondurma, turnike girişi, vücut ölçümü ve antrenman programı kayıtlarını tutan Windows Forms masaüstü uygulaması. Yönetici, resepsiyon ve antrenör olmak üzere üç rolle çalışır; her personel kendi 6 haneli PIN'iyle girer.

**Proje raporu:** [PDF](belgeler/rapor/NTP-Rapor-SporSalonu.pdf) · [Word](belgeler/rapor/NTP-Rapor-SporSalonu.docx)

![Pano](belgeler/ekran/02-pano.png)

## Özellikler

- **Giriş ve roller:** açılışta kişi kartları ve tuş takımı; PIN düz saklanmaz (tuzlu özet), dört yanlış denemede kısa bekletme. Yönetici her şeyi görür; Resepsiyon üye, üyelik satışı, ödeme ve turnikeyle çalışır, paketleri yalnız görür; Antrenör yalnız kendi üyelerini, ölçümlerini ve programlarını görür. Yetki menüde ve servislerde ayrı ayrı denetlenir.
- **Pano:** kaydırılabilir tek sayfa: aktif üye, bu hafta bitecek üyelikler, salonda şu an bulunan kişi sayısı, açık borç; son 12 ayın gelir grafiği (yalnız Yönetici) ve altında "Tahmini Olarak Üyelik Yenilemeyecek Üyeler" listesi.
- **Üyeler:** ekle, düzenle, ara, süz, pasife al; kalan gün çubuğu; listeyi A4 yatay PDF olarak kaydetme.
- **Paketler:** süre, fiyat, dondurma hakkı; satıştan kaldırma.
- **Üyelikler:** satış, yenileme zinciri (önceki üyelik bağlantısı), dondurma ve dondurmayı erken bitirme.
- **Ödemeler:** ödeme ve iade kaydı, A5 makbuz PDF'i.
- **Turnike:** üye numarasıyla giriş; süresi dolmuş ya da dondurulmuş üyeye ret, içerideki üye numarasını yeniden okutunca çıkış. Günün girişleri saatli büyük kartlarda listelenir.
- **Ölçümler:** kilo, boy, yağ oranı ve çevre ölçüleri. Seçili üyenin özeti: son ölçüm ve ilk ölçüme göre değişim; değişimin iyi mi kötü mü olduğu renkle, BMI Dünya Sağlık Örgütü sınıfıyla gösterilir. Kilo ve yağ oranı için ayrı iki grafik, altında geçmiş ölçümler.
- **Antrenman programı:** yapay zekâ ile taslak program (aşağıda); program baskı önizlemesiyle yazdırılır.
- **Personel:** kullanıcı ekleme, rol verme, PIN sıfırlama; son aktif yönetici pasife alınamaz.
- **Ayarlar:** dokuz vurgu rengi, açık ve koyu tema, yazı boyutu (%100–%140, onar onar). Seçim hemen uygulanır ve kalıcı saklanır; giriş ekranı herkes için aynı boyutta kalır.

## Ekran görüntüleri

| Giriş | Üyeler |
|---|---|
| ![Giriş](belgeler/ekran/01-giris.png) | ![Üyeler](belgeler/ekran/03-uyeler.png) |
| **Üyelikler** | **Turnike** |
| ![Üyelikler](belgeler/ekran/04-uyelikler.png) | ![Turnike](belgeler/ekran/05-turnike.png) |
| **Ölçümler** | **Antrenman programı** |
| ![Ölçümler](belgeler/ekran/06-olcumler.png) | ![Antrenman programı](belgeler/ekran/07-antrenman-programi.png) |

## Teknolojiler

- C#, .NET 10, Windows Forms
- DevExpress WinForms 26.1 (ItemsView + HTML/CSS şablonları, grafikler); deneme sürümü
- SQLite + Entity Framework Core 10 (Code First, göçler)
- ML.NET 6.0 (yenilememe tahmini)
- Ollama ya da OpenAI uyumlu bir API (antrenman programı)
- xUnit (birim testleri), CSharpier (kod biçimi), Inno Setup 7 (kurulum dosyası)

## Çalıştırma

Gerekenler: Windows 10/11 ve .NET 10 SDK. DevExpress paketleri nuget.org'dan iner (deneme sürümü; deneme süresi bitince lisans uyarısı çıkar).

```
git clone https://github.com/GurAyDemiroz/YMH219-SporSalonu.git
cd YMH219-SporSalonu
dotnet run --project YMH219-SporSalonu
```

Visual Studio ile `YMH219-SporSalonu.slnx` dosyasını açıp çalıştırmak da olur.

- İlk açılışta `sporsalonu.db` programın yanında oluşur ve örnek veriyle (300 üye, üyelikler, ödemeler, girişler) dolar. Örnek veri gerçek kişilere ait değildir.
- Örnek kullanıcılar: Güray Demiröz (Yönetici), Elif Yıldız (Resepsiyon), Deniz Acar (Antrenör). Depoda PIN yoktur: her kullanıcı ilk girişte 6 haneli PIN'ini iki kez yazıp kendisi belirler.
- Uygulama Windows ekran ölçeğine (%100, %125…) göre çizilir; yazılar bulanıklaşmaz, şeritlerdeki kutu ve düğmeler ölçekle büyür. Makbuz ve üye listesi PDF'i Windows'la gelen "Microsoft Print to PDF" yazıcısıyla yazılır (`PrintDocument`); bu yazıcı kaldırılmışsa uygulama Türkçe uyarı verir.
- Ayarlar `YMH219-SporSalonu/appsettings.ornek.json` dosyasından okunur. Değiştirmek için aynı klasöre `appsettings.json` adıyla kopyalayın (veritabanı yolu, örnek veri, salon adı, Ollama adresi ve modeli). `appsettings.json` depoya eklenmez.

## Yapay zekâ özellikleri

**Yenilememe tahmini (ML.NET).** Bitmiş üyeliklerin yenilenip yenilenmediği, yenileme zincirinden (`OncekiUyelikId`) çıkarılır ve bitiş gününe kadar bilinen bilgilerle ikili sınıflandırma modeli (`LbfgsLogisticRegression`) eğitilir. Model uygulama açılınca arka planda eğitilir; panodaki tahmin listesinde süren üyeliklerin bitince yenilenmeme olasılığı gösterilir (%60 ve üstü kırmızı, %35 ve üstü turuncu). Sınama değerleri, verinin %20'si ayrılarak ölçülür (ekranda gösterilmez); kurulum denemesindeki taze örnek veride 475 bitmiş üyelikle doğruluk 0,74, AUC 0,86, F1 0,57 çıktı. Veri sentetik olduğu için bu sayılar gerçek bir salonu göstermez.

**Antrenman programı (Ollama ya da API).** Antrenör üyeyi, seviyeyi ve haftalık gün sayısını seçer; program üyenin yaşı, hedefi ve son ölçümüyle istenir, kaydedilir ve satırlara ayrıştırılır (ayrıştırılamazsa düz metin kalır). Program taslaktır, antrenör denetler. Kaynak Ayarlar > Yapay zekâ bölümünden seçilir:

- **Ollama (varsayılan):** bilgi bilgisayardan çıkmaz. Ollama kurulu olmalı ve model indirilmiş olmalı: `ollama pull gemma4:e4b-it-qat`. Sanal makinede ekran kartsız (CPU) 3 günlük bir program yaklaşık 3 dakika sürdü. Sunucu kapalıysa uygulama çökmez, Türkçe hata gösterir.
- **API:** OpenAI uyumlu `/chat/completions` uç noktası (Google Gemini, OpenAI ya da özel adres). Anahtar Windows DPAPI ile şifrelenip kullanıcının klasöründe saklanır. API'ye üyenin adı, telefonu ve sağlık notu gönderilmez. Model listeden seçilir ya da elle yazılır; listedeki her modelin yanında program başına tahmini maliyeti görünür (22.12.2026 fiyatlarıyla).

Uygulamada sessiz geçiş yoktur: seçilen kaynak çalışmazsa öbürüne kendiliğinden geçilmez.

## Testleri çalıştırma

`YMH219-SporSalonu.Testler` ayrı bir xUnit projesidir: giriş kuralları, dondurma denetimi, doğrulayıcılar, yapay zekâ cevabını ayrıştırma, yetki, yazı boyutu, ölçüm özeti ve veritabanıyla servis testleri (112 test). Windows'ta depo kökünde:

```
dotnet test
```

Veritabanlı testler test klasöründe ayrı bir `testler.db` kullanır, her koşuda sıfırdan oluşturur; uygulamanın veritabanına dokunmaz.

## Kurulum dosyası (setup.exe)

`kurulum/SporSalonu.iss` bir Inno Setup 7 betiğidir. Depo kökünde:

```
dotnet publish YMH219-SporSalonu -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none -o kurulum\yayim
"C:\Program Files\Inno Setup 7\ISCC.exe" kurulum\SporSalonu.iss
```

Kurulum dosyası `kurulum\cikti\SporSalonu-Kurulum-1.0.0.exe` olarak oluşur. .NET çalışma ortamı içindedir, hedef bilgisayara ayrıca bir şey kurmak gerekmez. Kurulum kullanıcı başınadır (`%LOCALAPPDATA%\Programs`, yönetici izni istemez), çünkü veritabanı programın yanında tutulur. Kaldırınca program dosyaları ve kısayollar silinir, veritabanı kullanıcı verisi olarak kalır.

Hazır setup.exe, boyutu (120,6 MB) nedeniyle depoda değil, [GitHub Releases v1.0.0](https://github.com/GurAyDemiroz/YMH219-SporSalonu/releases/tag/v1.0.0) sayfasındadır. İçindeki DevExpress bileşenleri deneme sürümü olduğu için yalnız dönem projesi sunumu için yayımlandı, sunumdan sonra kaldırılacaktır.

## Proje yapısı

- `YMH219-SporSalonu/Varliklar` — varlık sınıfları (Kisi, Uye, Antrenor, Kullanici, Paket, Uyelik, Odeme, Dondurma, Giris, VucutOlcumu, AntrenmanProgrami…)
- `YMH219-SporSalonu/Veri` — EF Core bağlamı ve örnek veri; `Migrations` — veritabanı göçleri
- `YMH219-SporSalonu/Servisler` — iş kuralları, doğrulayıcılar, PDF, yapay zekâ istemcileri, tahmin
- `YMH219-SporSalonu/Moduller` — ekranlar ve formlar
- `YMH219-SporSalonu/Arayuz` — tema, vurgu rengi, HTML/CSS şablonları, logo
- `YMH219-SporSalonu.Testler` — birim testleri
- `kurulum` — Inno Setup betiği

## Yapay zekâ beyanı

Bu projenin kodu, testleri ve belgeleri (bu README dahil) Anthropic'in Claude yapay zekâ asistanıyla birlikte yazıldı. Özellik, tasarım ve kapsam kararlarını Güray Demiröz verdi; kodun büyük bölümünü Claude yazdı. Raporun ve bazı diyagramların güncellenmesinde, ayrıca logonun ilk çiziminde Google Gemini kullanıldı. Her parça derlendi ve Windows sanal makinesinde denendi. Uygulamanın kendi yapay zekâ özellikleri ise ML.NET (yenilememe tahmini) ve Ollama ya da kullanıcının seçtiği OpenAI uyumlu API'dir (antrenman programı).
