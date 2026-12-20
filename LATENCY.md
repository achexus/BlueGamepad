# Blue Gamepad 0.8.0 · İki oyuncu ve gecikme planı

Her kol için bir eşleme kaydet. Aynı modelde tek eşleme de kullanılabilir. İki kolu bağla ve ilk kolun projesini aç. Sonuç → Diğer işlemler → İki oyuncu → ikinci fiziksel kol ve eşleme → İkisini başlat. Tekli Xbox çıkışı açıksa önce kapat. Oyunda iki sanal Xbox aygıtını seç. Gerçek aygıtlar gizlenmez. Ana pencereyi açık tut. İkinci kol ayrılırsa birinci sürer. Birinci ayrılırsa oturum kapanır. Arka plan modu hâlâ tek oyunculu. İkinci oyuncu kayıtlı eşlemeyi kullanır, birincinin oturumluk kalibrasyonunu devralmaz.

## Uygulanan değişiklikler
* Bir oturum kilidi altında iki SDL kaynak kimliği, iki eşleme ve iki ayrı Xbox hedefi. Aynı kaynağın iki kez atanması engellenir.
* Yüksek çözünürlüklü bekleme zamanlayıcısı. Ekran çiziminden bağımsız zamanlanan örnekler SDL sahibi iş parçacığında işlenir. Aynı anda en çok bir örnek bekler. Yoğun arayüz hâlâ gecikme yaratabilir.
* Giriş anahtarlarını ve hızlı örnekleme tamponunu yeniden kullan. Aynı Xbox raporunu tekrar gönderme. 500 değişmeyen çift okumada sıfır ek gönderim.
* --test --verify-bus ile iki sanal SDL kaynağı, iki ViGEm hedefi ve bağımsız XInput okuyucusu. Aynı testte 1,5 saniyelik iki pencere. Eski zamanlama medyan 15,501 ms ve p95 16,514 ms (94 aralık). Yeni medyan 1,551 ms ve p95 1,908 ms (960 aralık). Bu bir örnekleme ölçümü. Donanım ve görüntü süresi dahil değil.

## Sonraki doğrulama ve optimizasyon sırası
1. İki gerçek kol üzerinde USB ve Bluetooth ayrı ayrı. 10 dakika, ön plan, küçültülmüş pencere ve oyun yükü. P50/P95/P99, CPU, atlanan kenarlar ve çapraz oyuncu komutlarını kaydet. Hedef p95 < 3 ms ve sıfır çapraz komut. Kısa sentetik test yeterli değildir.
2. Windows yüksek çözünürlüklü sayaçla kaynak okuma, normalleştirme, gönderme ve ayrı XInput okuma anlarını işaretle. Geciken aşamayı belirle. Fiziksel uçtan uca ölçüm için LED ile eşzamanlı tuş ve yüksek hızlı video kullan.
3. Yük altında hedef tutmazsa SDL sahipliğini ayrı giriş iş parçacığına taşı. Arayüz yalnızca son durumu okusun. Hızlı bas-bırak olaylarını sırala. Her adımda CPU ve güç tüketimini karşılaştır.
4. İki kolun bağlantı kaybını simetrik yönet, bağımsız kalibrasyon ve çift oyunculu arka plan ekle.
5. Ayrı bir Windows test makinesinde WDK ile iki VHF HID aygıtı prototiple. Önce HID ve oyun uyumluluğunu, sonra XInputGetState görünürlüğünü sınayarak karar ver. Genel HID, XUSB uyumluluğu sağlamaz. Xbox zorunluysa özel XUSB uyumlu imzalı sürücü ayrı bir proje. Üretimde imzalı sürücü gerekir. Yeni altyapı doğrulanana kadar mevcut ViGEmBus korunur.

Microsoft belgeleri
* https://learn.microsoft.com/en-us/windows-hardware/drivers/hid/virtual-hid-framework--vhf-
* https://learn.microsoft.com/en-us/windows/win32/xinput/xinput-and-directinput
* https://learn.microsoft.com/en-us/windows-hardware/drivers/install/kernel-mode-code-signing-policy--windows-vista-and-later-
