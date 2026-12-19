# Blue Gamepad 0.5.0 · Windows x64
1. Paketi bir klasöre çıkar. BlueGamepad.exe, GamepadTester.exe ve iki DLL aynı klasörde kalmalı.
2. BlueGamepad.exe aç. Yeni proje ile kolunu tanıt ya da Proje aç ile kayıtlı profili seç. İncele çevrimdışıdır.
3. Kol testi ekranında Sanal Xbox kolu → Başlat. Windows'a ek bir Xbox 360 kolu sunulur. Başlatmadan önce oyunu kapat. XInput destekli oyunu daha sonra aç ve gerekiyorsa sanal kolu seç. Uygulama açık kalmalı, simge durumuna küçültülebilir.
4. Oyunda dene ile yerel test oyununu aç. Yön veya sol çubukla iki kez sağa git, arada bırak. A ile hedefi al. Esc ile çık. Bunun için sağ yön veya sol çubuk ve A eşlemesi gerekir. Windows'tan gelen sinyaller kullanılır.
5. Bittiğinde Xbox çıkışını kapat. Ana sayfaya dönmek, yeniden öğretmek, bağlantının kesilmesi veya uygulamayı kapatmak da çıkışı durdurur. İki kez hareket oluyorsa oyunda yalnız tek kolu seç. Blue Gamepad fiziksel kolu gizlemez. Aynı sinyali gönderen tuşları bağımsız algılayamaz.
6. Sapma ölçümü ve merkez düzeltmesi isteğe bağlıdır. İki ölçüm arasında çubukları itip bırak, ardından Diğer işlemler menüsünden düzeltmeyi uygula. Bu düzeltme oturumluk.
7. ViGEmBus kurulu değilse Sanal Xbox kolu ekranında Resmî paketi indir ve Paketi kur seçeneklerini kullan. Kaldırma ayarları Windows'un uygulama listesine gider. Sürücü başka uygulamalar tarafından da kullanılabilir. Sürücü kurulumu ve kaldırılması yönetici onayı gerektirebilir.
8. Profil dosyası sürücü değildir. İçe aktarma Hazır modeller menüsünde. DRIVER.md ve Score.md teknik ayrıntıları içerir.
Sürüm 0.5.0 — DRIVER.md dosyalarına bakın.


[Windows x64 indir](https://github.com/achexus/BlueGamepad/releases/tag/v0.5.0)

![Kol testi](docs/controller-test.png)

## Geliştirme
Windows PowerShell ile depo kökünde önce `.\build.ps1`, sonra `.\test.ps1` çalıştırın. [Sürücü bilgileri](DRIVER.md). Eski profillerle uyumluluk için PadLab veri klasörü korunur.
