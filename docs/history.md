# Blue Gamepad 0.11.0 · Windows x64

Party Animals bölünmüş ekran sorunu kullanıcı tarafından çözüldü olarak bildirildi. Bu sürümde Steam, oyun ayarları ve Windows sürücüleri değiştirilmedi.

## Kullanım
Eşlemeler ekranındaki 16 fiziksel düğmeden birini veya LX, LY, RX, RY eksenlerinden birini seç. Seçilen satır mavi halkayla gösterilir. Enter veya Seçili girişi yeniden öğret ile devam et. Seçmek tek başına atamayı değiştirmez. Liste güncellemelerinde satır ve kaydırma konumu korunur.

İkinci kol antrasit renkli ve asimetrik tasarımlıdır. İki oyuncunun çizimi Xbox raporlarını esas alır. Sarı ışık düğme basışını, turkuaz noktalar analog hareketi gösterir. Bağlantı koptuğunda son basışlar ekranda kalmaz. USB + Xbox ve İki USB kolu ayrı girişlerdir.

Ana menü → Hatalar veya F1. Bu oturumdaki son 30 kayıt, çizim hataları, kopmalar, kayıt uyarıları ve kısa çözüm önerileri. Kaydı kaydet ile yerel TXT oluştur. Oturum bittiğinde liste silinir. Form, düğme ve liste çiziminde hata yakalanırsa yedek metin gösterilir. Büyük kırmızı X'in gerçek nedeni yeniden üretilemedi. Kasıtlı çizim istisnası ile kayıt ve hata sınırı test edildi.

## Doğrulama
648 otomatik kontrol, CoreParity, SDL entegrasyonu, ViGEmBus ve bağımsız XInput okuyucu testleri geçti. 16 düğmenin iki resimdeki vurgusu, 20 seçim hedefi, 21 rapor komutu, üçüncü kaynak yalıtımı ve her iki ayrılma sırası denendi. Mevcut Xbox aygıtı bu turda simüle edildi. XInput.txt, render.txt ve cases.tsv test çıktılarıdır. Fiziksel oyun içi gecikme ölçülmedi.

## Eski sürüm notları

# Blue Gamepad 0.10.0 · Windows x64

Ana menüden USB + Xbox seç. Sol taraftan dönüştürülecek kolu, sağdan mevcut XInput kolunu seç. Proje listesi cihaz kimliğine uyan, temel kurulum adımları tamamlanmış kayıtları gösterir. 20/20, eşleme sayısıdır. Fiziksel test sonucu değildir. Yeni bağlantıdan sonra Yenile'yi kullan.

Girişleri sına → iki kolu bırak → USB kolunda bir tuşa basıp bırak → fiziksel Xbox'ta bir tuşa basıp bırak. Son hareketten sonra 250 ms beklenir. Test 25 saniyede sonlanır. Yuva kaybı, yanlış sıra, iki yuvada eşzamanlı hareket ve bırakma sonrasında hareket ayrı sonuç üretir. Raporu kaydet ile proje adını, 1'den başlayan yuva numaralarını ve testin ilk 60 hareket değişimini kaydet. Süreler testin başlangıcına göredir.

Bu test yalnız Windows XInput üzerinden görülen tepkileri karşılaştırır. Oyunun fiziksel USB cihazını da görmesini önlemez. Party Animals sorunu 0.11.0 öncesinde kullanıcı tarafından çözüldü olarak bildirildi. Brawlhalla gecikmesi uçtan uca ölçülmedi. Sürücü veya Steam ayarı değiştirilmedi.

## Teknik değerlendirme
Aynı altı ölçüte eşit ağırlık verildi. Puanlar test geçme oranı değil, ürün değerlendirmesidir.
- Arayüz 75 → 81. Doğrudan kurulum ekranı var. Dar alanda uzun aygıt adları hâlâ kısalabiliyor.
- Kurulum 68 → 80. Uyumlu profiller ve giriş sayısı görünür. Cihaz kimliği değişirse otomatik geçiş yok.
- Performans 84 → 84. Sınırlı örnekleme testi var, oyun içinde gecikme ölçümü yok.
- Hata teşhisi 60 → 79. Sıralı test ve hareket raporu var. Ham USB'yi okuyan oyunu belirleyemez.
- Çoklu kol 65 → 67. Mevcut fiziksel Xbox ile bir sanal kaynak doğrulandı. İki fiziksel koldan eşzamanlı oyun denemesi eksik.
- Oyun uyumluluğu 41 → 41. Party Animals ve Brawlhalla geri bildirimleri açık.
Toplam 65,5 → 72/100.


# Blue Gamepad 0.9.1 · USB + Xbox
Ana menü → İki oyuncu → USB Gamepad projesi → XInput (doğrudan) → USB + Xbox. Mevcut Xbox koluna ikinci bir profil gerekmez. CLI ile hızlı başlatma örneği: BlueGamepad.exe --mixed "Rampage". Yalnız tek eşleşen USB cihazı ve tek mevcut XInput yuvası varsa başlatılır. SDL XInput# yolları yeniden sanallaştırılmaz. Başka bir yazılımdan gelen XInput yuvası da doğrudan kabul edilir. Kullanılmayan sanal çıkışları önce kapat.

USB + Xbox ekranında iki yuva Windows XInput üzerinden okunur. Raporu kaydet o anki değerleri içerir. Ayrı ayrı tek tuşa basarak sütunları kontrol et. Sürücü yüklenmez, USB cihazı gizlenmez. Oyunda sadece iki Xbox yuvasını kullan. Steam Girdisi için oyun bazında kapalı ve varsayılanı karşılaştır. Aynı anda iki oyun kolunu dönüştüren eski yol, iki XInput dışı kaynak için sürer.

Tekli arka plan modunda sabit 4 ms uyku yerine yüksek çözünürlüklü bekleme ve yeniden kullanılan giriş tamponu var. Çiftli ekranda çizim sıklığı ile örnekleme ayrıdır. 545 kontrol, CoreParity ve XInput doğrulaması geçti. XInput.txt içinde koşu sonuçları bulunur. USB simülasyonu A, sağ yön, LX komutlarını sanal yuvaya gönderirken mevcut fiziksel XInput yuvasında belirgin değişim görülmedi. Oyun ve fiziksel düğmeden görüntüye gecikme test edilmedi.


# Blue Gamepad 0.9.0 · Windows x64

İki oyuncu için önce her modelin eşlemesini kaydet. Aynı modelde iki kol aynı profili kullanabilir. Ana menü → İki oyuncu → ilk proje ve fiziksel kol → ikinci kol ve profil → İkisini başlat. Her sütunda proje, Xbox yuvası, canlı düğme ve çubuk hareketi görünür. Arka plana al ile pencere gizlenir, çıkışlar aynı süreçte sürer. Bildirim simgesine çift tıklayarak geri dön. Pencereyi kapatmak iki çıkışı durdurur. Bir kol ayrılırsa diğer oyuncu devam eder. Yeniden eklemek için oturumu bitirip aç. İkinci oyuncu kendi kayıtlı eşlemesini kullanır, oturumluk kalibrasyon paylaşılmaz.

## Harici kumanda testi
1. İki kaynak kol ile Blue Gamepad dışında kullanacağın üçüncü kolu oturumdan önce bağla. Başka sanal kumanda yazılımlarını kapat. İki boş Xbox yuvası gerekir.
2. İki oyuncu ekranında iki Xbox bağlantısının hazır olmasını bekle. İki oyuncunun kumandalarını bırak.
3. Çakışma testi'ne bas. Altı saniye boyunca yalnızca üçüncü kolun yönlerine, düğmelerine bas ve çubuklarını hareket ettir.
4. Program, çıkışlar açılmadan önce mevcut olan seçilmemiş SDL cihazlarında hareket arar. İki XInput yuvasını örnekler. Eşikler eksen için 3000, tetik için 12, düğme için herhangi bir değişimdir. Dış eksen hareketi eşiği 9000. Çok kısa darbeler kaçabilir. Sinyal gelmemesi başarı sayılmaz. Değişim görüldüğünde iki oyuncunun kendi çubukları da sapmış olabilir.
5. Oyunda üçüncü kolu doğrudan kullan. Windows fiziksel girişleri gizlemez. Oyunun fiziksel ve sanal kolu birlikte eşlemesi bu testin kapsamı dışındadır.

## Test kaydı
545 yönetilen kontrol, CoreParity, SDL ve ViGEmBus ile bağımsız XInput doğrulaması geçti. İki sanal SDL kaynak ve seçilmemiş üçüncü SDL cihazıyla 256 değişim, kasıtlı çakışma, hareketsiz kontrol, her iki ayrılma sırası ve tepsiye geçiş sınandı. Otomatik testte altı saniyelik gözlem sonlandırma işlemi hızlandırıldı. Gerçek üçüncü kol bağlı değildi. Örnekleme medyanı 1,550 ms, p95 1,871 ms. Bu uçtan uca gecikme değildir.


## Önceki sürüm notları
# Blue Gamepad 0.8.0 · Windows x64
İki oyuncu için Sonuç → Diğer işlemler → İki oyuncu. Ayrıntılar [LATENCY.md](LATENCY.md) içinde.
Yerel C++ çekirdek sürümü. BlueGamepad.exe, GamepadTester.exe, BlueGamepadCore.dll, SDL3.dll ve Nefarius.ViGEm.Client.dll aynı klasörde kalmalıdır. Çalışan önceki sürüm [v0.5.0](https://github.com/achexus/BlueGamepad/tree/v0.5.0) etiketinde.
## Arka plan
Sonuç → Diğer işlemler → Arka planda çalıştır. Önce açık Xbox çıkışını durdur. Bildirim alanındaki Blue Gamepad simgesinden çıkışı durdurabilirsin. Başarı mesajından sonra ana pencere kapanabilir. Profilin ve kalibrasyonun başlangıçtaki kopyası kullanılır. Düzenledikten sonra arka planı durdurup yeniden başlat.
## Derleme ve test
CMake 3.20+, Ninja, MinGW-w64 g++, .NET Framework x64 gerekir. PowerShell ile depo kökünde build.ps1 ve test.ps1 çalıştır. CLion araçları PATH üzerinde yoksa betik standart kurulum klasörüne bakar. Oyunlar kapalıyken isteğe bağlı gerçek sürücü testleri: BlueGamepad.exe --test --verify-bus ve python tests/background.py. Testler geçici sanal Xbox düğme komutları gönderir.

1. Paketi bir klasöre çıkar. BlueGamepad.exe, GamepadTester.exe ve iki DLL aynı klasörde kalmalı.
2. BlueGamepad.exe aç. Yeni proje ile kolunu tanıt ya da Proje aç ile kayıtlı profili seç. İncele çevrimdışıdır.
3. Kol testi ekranında Sanal Xbox kolu → Başlat. Windows'a ek bir Xbox 360 kolu sunulur. Başlatmadan önce oyunu kapat. XInput destekli oyunu daha sonra aç ve gerekiyorsa sanal kolu seç. Uygulama açık kalmalı, simge durumuna küçültülebilir.
4. Oyunda dene ile yerel test oyununu aç. Yön veya sol çubukla iki kez sağa git, arada bırak. A ile hedefi al. Esc ile çık. Bunun için sağ yön veya sol çubuk ve A eşlemesi gerekir. Windows'tan gelen sinyaller kullanılır.
5. Bittiğinde Xbox çıkışını kapat. Ana sayfaya dönmek, yeniden öğretmek, bağlantının kesilmesi veya uygulamayı kapatmak da çıkışı durdurur. İki kez hareket oluyorsa oyunda yalnız tek kolu seç. Blue Gamepad fiziksel kolu gizlemez. Aynı sinyali gönderen tuşları bağımsız algılayamaz.
6. Sapma ölçümü ve merkez düzeltmesi isteğe bağlıdır. İki ölçüm arasında çubukları itip bırak, ardından Diğer işlemler menüsünden düzeltmeyi uygula. Bu düzeltme oturumluk.
7. ViGEmBus kurulu değilse Sanal Xbox kolu ekranında Resmî paketi indir ve Paketi kur seçeneklerini kullan. Kaldırma ayarları Windows'un uygulama listesine gider. Sürücü başka uygulamalar tarafından da kullanılabilir. Sürücü kurulumu ve kaldırılması yönetici onayı gerektirebilir.
8. Profil dosyası sürücü değildir. İçe aktarma Hazır modeller menüsünde. DRIVER.md ve Score.md teknik ayrıntıları içerir.
Sürüm 0.5.0 — DRIVER.md dosyalarına bakın.




## 0.7.0 kullanım ve doğrulama
Yeni proje → Eşleme → Giriş testi → Çubuk sapması → Merkez ayarı → Sonuç. Kayıtlı tamamlanmış projeler doğrudan sonuçtan açılır. Giriş testi ve Sapma ve ayar ile adımları tekrarlayabilirsin. Çıkış açıksa bu adımlara dönünce durur.

Yön adımında eksen gelirse çubuk için ayırmak istediğinde atla. Eski ortak eksenlerde yön komutu sessize alınır. Yeniden öğretirken aynı ekseni diğer gruba taşırsan çakışan atama kaldırılır. Donanım iki hareketi birebir aynı bildiriyorsa ikisini bağımsız kullanamazsın.

Merkez ayarı için iki ölçüm arasında çubukları oynatıp bırak. Ölçümler tutarlıysa oturumluk düzeltmeyi aç. Ham fiziksel giriş değişmez.

İki kol denemesi için önce seçilmeyen kolu hareket ettir. Giriş testinde tepki olmamalı. Seçilen kolda yön tuşlarını ve çubuğu ayrı ayrı dene. Sonuçtan sanal Xbox çıkışını aç. Oyun hem fiziksel hem sanal aygıtı dinliyorsa yalnızca sanal kolu seç. Blue Gamepad fiziksel aygıtı Windows'tan gizlemez.

Yerel doğrulama: 545 yönetilen test, CoreParity ve SDL entegrasyonu geçti. İki SDL sanal kaynakla ikinci kaynak etkin durumdayken ayrı süreçten XInput nötr okundu. Seçili kaynakta yalnız X hareketi yön biti üretmedi. Arka planda ikinci çıkış reddedildi. İki gerçek kol ve gerçek oyunla doğrulama bekliyor.
