# Blue Gamepad 0.6.0 · Windows x64
Yerel C++ çekirdek sürümü. BlueGamepad.exe, GamepadTester.exe, BlueGamepadCore.dll, SDL3.dll ve Nefarius.ViGEm.Client.dll aynı klasörde kalmalıdır. Çalışan önceki sürüm [v0.5.0](https://github.com/achexus/BlueGamepad/tree/v0.5.0) etiketinde.
## Arka plan
Kol testi → Diğer işlemler → Arka planda çalıştır. Önce açık Xbox çıkışını durdur. Bildirim alanındaki Blue Gamepad simgesinden çıkışı durdurabilirsin. Başarı mesajından sonra ana pencere kapanabilir. Profilin ve kalibrasyonun başlangıçtaki kopyası kullanılır. Düzenledikten sonra arka planı durdurup yeniden başlat.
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



