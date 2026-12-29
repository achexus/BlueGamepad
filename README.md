# Blue Gamepad 1.0.0 · Windows x64

[Windows x64 ZIP indir / Download](https://github.com/achexus/BlueGamepad/releases/download/v1.0.0/BlueGamepad-1.0.0-win-x64.zip) · [Türkçe](#türkçe) · [English](#english) · [Tuşlar / Controls](#controls)

## Türkçe

Blue Gamepad ile USB oyun kolunun tuşlarını eşleyebilir, iki kolu birlikte kullanabilir veya seçtiğin kolla masaüstünde ikinci bir imleci yönetebilirsin.

![Ana menü](docs/home-tr.png)

### Kurulum ve ilk kullanım

1. Windows x64 ZIP paketini indir. Tüm dosyaları aynı klasöre çıkar ve **BlueGamepad.exe** dosyasını çalıştır. DLL dosyalarını EXE ile birlikte tut.
2. **Fare modu** ekranında kolunu seç. **Doğrudan kullan** görünüyorsa bunu seçebilir veya kayıtlı bir eşlemeyi kullanabilirsin. Tanınmayan kol için **Yeni eşleme oluştur** seçeneğiyle ekrandaki adımları izle. Eşlemeyi kaydettikten sonra fare ekranına dön.
3. **Fare modunu aç** düğmesine bas. Sol analog mavi imleci hareket ettirir. A ile tıkla, sürüklemek için basılı tut. Start ile duraklatıp devam edebilirsin. Pencereyi küçültmek fare modunu açık tutar.
4. Yazmak için önce bir metin alanına tıkla. **Select / Back** ile klavyeyi aç. Sol analogla tuş seç, A ile yaz. B veya Select ile kapat ve analogu merkeze bırak.
5. **İki kol kullan** ekranında **USB + Xbox** veya **İki USB kolu** seç. USB + Xbox için USB koluna ait projeyi ve doğrudan kullanılacak Xbox kolunu seç. İki USB için ilk oyuncunun projesini açıp ikinci kolu eşleştir.

Fare modu ViGEmBus gerektirmez. Sanal Xbox çıkışı için bakımı sona ermiş ViGEmBus gerekir. [Sürücü bilgileri](DRIVER.md). Bağlantı sorunlarında **Yenile** düğmesini ve ana menüdeki **Hatalar** ekranını kullan.

**Sınırlar.** Windows klavye odağını paylaşır. İkinci imlecin tıklamaları bazı uygulamalarda çalışmayabilir. Görev çubuğu tıklamalarında sistem imleci kısa süreliğine taşınır. Bu sırada fiziksel fareyi hareket ettirirsen tıklama iptal edilebilir.

## English

Map USB gamepads, use two controllers together, or control a second desktop pointer with one selected gamepad.

![Main menu](docs/home-en.png)

### Setup and first use

1. Download the Windows x64 ZIP, extract the entire archive and run **BlueGamepad.exe**. Keep the DLL files beside the executable.
2. Open **Mouse mode** and select the controller. Choose **Use directly** when available, or pick a saved mapping. For an unidentified layout, choose **Create a mapping**, follow the prompts, save the profile and return to Mouse mode.
3. Select **Open mouse mode**. Move the blue pointer with the left stick. Press A to click or hold it to drag. Start pauses and resumes input. You can minimize the window while using the pointer.
4. Click a text field first. Press **Select / Back** to open the keyboard, use the left stick to highlight a key and press A to type. Close with B or Select and let the stick return to center.
5. Open **Use two controllers** and choose **USB + Xbox** or **Two USB pads**. For USB + Xbox, select a USB profile and the direct Xbox controller. For two USB pads, open the first player's project and pair the second controller.

Mouse mode works without ViGEmBus. Virtual Xbox output requires the discontinued [ViGEmBus driver](https://github.com/nefarius/ViGEmBus/releases/tag/v1.22.0). If a device is missing, select **Refresh** and check **Issues** on the main menu.

**Limitations.** Windows shares keyboard focus across both pointers. Some applications may ignore second-pointer clicks. Taskbar clicks briefly reposition the system pointer. Moving the physical mouse at the same time can cancel the click.

## Controls

| Tuş / Input | Fare / Mouse | Klavye / Keyboard |
|---|---|---|
| Sol analog / Left stick | İmleç / Move pointer | Tuş seç / Navigate keys |
| A | Tıkla, çift tıkla, sürükle / Click, double-click, drag | Yaz / Type |
| B | Geri al veya menüyü kapat / Undo or dismiss menu | Kapat / Close |
| X | Geri sil / Backspace | Geri sil / Backspace |
| Y | Tümünü seç / Select all | Boşluk / Space |
| LB / RB | Önceki / sonraki sekme · Previous / next tab | Shift / Enter |
| LT / RT | Kopyala / yapıştır · Copy / paste | — |
| Sağ analog / Right stick | ↕ Kaydır / Scroll · ↔ Yakınlaştır / Zoom | — |
| R3 | Sağ tık veya menüyü kapat / Right-click or dismiss menu | — |
| L3 | Ctrl | — |
| D-pad | Ok tuşları / Arrow keys | — |
| Select / Back | Klavyeyi aç / Open keyboard | Kapat / Close |
| Start | Duraklat veya sürdür / Pause or resume | Duraklat / Pause |

Sağ tık menüsünde sağ analogla gezin, A ile seç. B veya R3 ile kapat.

In a context menu, navigate with the right stick, select with A and dismiss with B or R3.

## Derleme / Build

Windows x64 · .NET Framework x64 · CMake 3.20+ · Ninja · MinGW-w64 (C++17)

```powershell
.\build.ps1
.\test.ps1
```

[Önceki sürümler / Previous versions](docs/history.md)
