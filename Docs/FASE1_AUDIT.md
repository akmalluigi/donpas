# DON'T PASS — Fase 1: Audit Proyek & Pemetaan Aset

## A. Kondisi proyek `D:\echo\My project (1)`

| Hal | Temuan |
|---|---|
| Unity | 6000.6.8f1, template **2D URP** (dibuat 2 Des 2026, belum dimodifikasi) |
| Script | **Tidak ada satu pun script game.** Hanya `Assets/Welcome/Welcome2DScript.cs` bawaan template. `Assets/script/` (Audio, Data, Gameplay, LampFlicker, SceneLoader, dll.) **tidak ada di proyek ini, juga tidak ada di drive C: maupun D:** |
| Scene | Hanya `Assets/Scenes/SampleScene.unity` (Main Camera + Global Light 2D). Build Settings hanya berisi scene ini |
| Aset game | Belum ada yang diimpor (sprite, audio, font, prefab, ScriptableObject = 0) |
| Input | `activeInputHandler: 1` → **hanya Input System baru**. Script harus memakai `Mouse.current` / `Keyboard.current` (Esc), dan EventSystem harus memakai `InputSystemUIInputModule`, bukan `StandaloneInputModule` |
| TextMesh Pro | TMP Essentials belum diimpor |
| Resolusi | Player default 1920x1080 (cocok dengan Canvas Scale With Screen Size 1920x1080) |
| Unity MCP | Paket `com.coplaydev.unity-mcp` v10.3.0 terpasang; server HTTP `127.0.0.1:8080/mcp` hidup dan terhubung ke instance `My project (1)` (editor idle, `ready_for_tools: true`). Terhubung ke MCP client lewat HTTP |
| Git | Bukan repository git (tidak ada riwayat/backup) |

**Kesimpulan:** "audit bug script eksisting" (mis. `currentIndex > day.characters.Length` di `GameplayController`) tidak bisa dilakukan karena script tersebut tidak ada di sini. Kalau script ada di tempat lain (PC lain / repo / zip), salin dulu ke `Assets/`. Kalau tidak, seluruh sistem ditulis dari nol mengikuti nama file & arsitektur yang disebut di brief (bug `>=` dan `OnReject` otomatis ditangani di penulisan baru).

## B. Arsitektur script yang akan dibuat (mengikuti brief)

```
Assets/script/
  Audio/     AudioManager (BGM+SFX, volume tersimpan di PlayerPrefs), ButtonSound, AutoButtonSound
  Data/      CharacterData (SO), DayConfig (SO), BagItemData (SO)
  Gameplay/  GameplayController, IdCardInspector, FlashlightInspector, BagDisplay,
             InterrogationInspector, RejectSequence (pistol/pisau + Pembersih),
             GateTransition, AlarmFlash, MonitorStatic
  UI/        DailyReportUI, GoodEndingUI, GameOverUI, PauseMenuController, SettingsUI, ShortStoryUI
  LampFlicker, SceneLoader, SceneHistory, OpenSettings, BackFromSettings, EventSystemGuard, GameSession
```

Scene: `MainMenu`, `Settings`, `Credit`, `ShortStory`, `Gameplay`, `GoodEnding`, `GameOver` (Laporan Harian & Pause sebagai panel di `Gameplay`).

## C. Pemetaan aset (dari zip ASET VISUAL & ASET AUDIO)

**Nama baru** adalah usulan rename saat impor ke `Assets/` agar wiring dan penggantian aset mudah.

Struktur folder impor yang diusulkan:

```
Assets/Art/Characters/{Human,Anomaly,Enraged,Cleaner}
Assets/Art/IdCards
Assets/Art/Items/{Desk,Bag}
Assets/Art/UI/{Backgrounds,Buttons,Eyes,Alert,Report}
Assets/Art/VFX
Assets/Audio/{BGM,SFX}
```

### C1. Karakter (KARAKTER/)

Ada 4 karakter yang punya ID card lengkap (Lizz, Kuro, Agnes, Kiara) plus 1 karakter tanpa ID (petani/Jurgen) dan 1 sosok jas hujan kuning.

| File asli | Isi | Nama baru | Dipakai di |
|---|---|---|---|
| `LIZZ ch m.png` (1792x2390) | Lizz normal | `Char_Lizz_Human` | `CharacterData.portrait` (manusia) |
| `Tak berjudul178_20260814234025 (1).png` | Kuro Kent normal | `Char_Kuro_Human` | `CharacterData.portrait` (manusia) |
| `Tak berjudul186_20260827173505.png` | Agnes normal | `Char_Agnes_Human` | `CharacterData.portrait` (manusia) |
| `Tak berjudul193_20261004183801.png` | Kiara normal | `Char_Kiara_Human` | `CharacterData.portrait` (manusia) |
| `Tak berjudul210_20261004155114.png` | Petani/Jurgen normal (lengan hijau) | `Char_Jurgen_Human` | `CharacterData.portrait` (manusia) |
| `Tak berjudul247_20261124174145.png` (4096x4096) | Sosok jas hujan kuning, wajah hitam | `Char_Cleaner` | **Karakter Pembersih** |
| `ANOMALI/.../Tak berjudul166_20260920184659.png` | Lizz anomali (rambut sedikit beda) | `Char_Lizz_Anomaly` | portrait anomali |
| `ANOMALI/.../Tak berjudul186_20260920183205.png` | Agnes anomali (telinga kuda) | `Char_Agnes_Anomaly` | portrait anomali |
| `ANOMALI/.../Tak berjudul193_20260919174704.png` | Kiara anomali (anting kuning) | `Char_Kiara_Anomaly_A` | portrait anomali |
| `ANOMALI/.../Tak berjudul193_20260919175411.png` | Kiara anomali (rambut beruban, plester) | `Char_Kiara_Anomaly_B` | portrait anomali |
| `ANOMALI/.../Tak berjudul210_20261011020446.png` | Jurgen anomali (lengan merah) | `Char_Jurgen_Anomaly_A` | portrait anomali |
| `ANOMALI/.../Tak berjudul210_20261011020749.png` | Jurgen anomali (pensil di saku) | `Char_Jurgen_Anomaly_B` | portrait anomali |
| `agnes ngamuk.png` | Agnes murka (kepala kuda) | `Char_Agnes_Enraged` | `CharacterData.enragedSprite` |
| `jurgen ngamuk.png` | Jurgen murka (wajah hitam) | `Char_Jurgen_Enraged` | `enragedSprite` |
| `kiara ngamukk.png` | Kiara murka | `Char_Kiara_Enraged` | `enragedSprite` |
| `lizz ngamuk.png` | Lizz murka | `Char_Lizz_Enraged` | `enragedSprite` |

Catatan: **Kuro tidak punya versi anomali maupun murka** — Kuro hanya bisa dipakai sebagai manusia.
Ukuran sprite karakter 3–7k px; saat impor set Max Size 2048 dan kompresi agar build tidak membengkak.

### C2. ID Card (ID CARD/)

| File | Isi | Nama baru |
|---|---|---|
| `Frame 15 (1).png` | Elizabeth Immergreen, JKT SOUTH 1348, 17/11/2047, F, O, mata GREEN, berlaku 17/11/2066 | `IdCard_Lizz` |
| `Frame 16.png` | Kuro Kent, BGR WEST 7849, 09/12/2045, M, O, mata BROWN, 06/07/2065 | `IdCard_Kuro` |
| `Frame 17.png` | Agnes Ayon, TAG SOUTH 6784, 19/01/2040, F, AB, mata RED, 07/12/2065 | `IdCard_Agnes` |
| `Frame 22 (5).png` | Naya Kiara, BDG SOUTH 3489, 15/11/2047, F, O, mata RED, 15/11/2066 | `IdCard_Kiara` |

Semua 1920x1080 dengan kartu di kiri-atas (perlu crop/sprite rect saat impor). **Tidak ada ID card untuk Jurgen** → placeholder diperlukan, atau Jurgen datang tanpa ID (bisa jadi mekanik sendiri).

### C3. UI & Background (UI/)

| File | Isi | Nama baru | Dipakai di |
|---|---|---|---|
| `Main menu (lampu nyala)_.png` / `(lampu mati)_.png` | BG main menu, pagar seng + kertas "DON'T PASS" | `BG_MainMenu_On/Off` | MainMenu BG + `LampFlicker` (swap on/off) |
| `UI Settings (lampu nyala)_.png` / `(lampu mati)_.png` | BG Settings | `BG_Settings_On/Off` | Settings BG + `LampFlicker` |
| `In game (layer bawah)_.png` | Pagar kawat + lampu sorot (background belakang karakter) | `BG_Gameplay_Back` | Gameplay, di belakang karakter |
| `In game (layer atas)_.png` | Meja pos, monitor CRT, sticky notes (foreground) | `BG_Gameplay_Front` | Gameplay, di depan karakter |
| `Penutup jendela.png` | Rolling door bertulis "ANOMALY" | `UI_Shutter` | transisi gerbang tutup antar karakter |
| `Tak berjudul213_20261019154949.png` | "GAME OVER" + coretan merah | `UI_GameOver_A` | GameOver |
| `Tak berjudul213_20261019155028.png` | "GAME OVER" | `UI_GameOver_B` | GameOver (frame kedua/flicker) |
| `BG Berdarah.png` | Pagar kawat berlumur darah | `BG_Gameplay_Bloody` | setelah tembak/tebas |
| `ANOMALY ALERT (REDUP/PERTENGAHAN/TERANG)_.png` | Overlay merah 3 intensitas | `UI_Alert_0/1/2` | flash alarm darurat (loop 3 frame) |
| `IMG_20261026_141953.png` | Senter menyala ke atas | `UI_Flashlight_Up` | senter aktif |
| `Tak berjudul229_20261026141640.png` | Senter menyala ke kiri | `UI_Flashlight_Side` | senter aktif (pose lain) |
| `sebelum di senter.png` | Close-up mata, belum disorot | `UI_Eyes_Before` | Flashlight overlay awal |
| `Setelah di senter (normal)_.png` | Pupil normal | `UI_Eyes_Normal` | hasil senter manusia |
| `Setelah di senter (anomali 1)_.png` | Mata merah | `UI_Eyes_Anomaly1` | hasil senter anomali |
| `Setelah di senter (anomali 2)_.png` | Pupil tak bereaksi/urat | `UI_Eyes_Anomaly2` | hasil senter anomali |
| `UI tas.png` (1080x1920) | Grid inventori tas | `UI_BagGrid` | panel BagDisplay |
| `daily report.png` | Kertas laporan kosong | `UI_DailyReport` | panel Laporan Harian |
| `Storyboard awal.png` | Foto kota hancur | `UI_Story_01` | ShortStory |

**Tidak ada aset**: layar Good Ending, layar Credit, panel Pause, panel interogasi/dialog box. → perlu placeholder.

### C4. Tombol (TOMBOL/)

| File | Nama baru | Dipakai di |
|---|---|---|
| `Play (main menu)_.png` | `Btn_Play` | MainMenu |
| `Settings (main menu)_.png` | `Btn_Settings` | MainMenu |
| `Credit (main menu)_.png` | `Btn_Credit` | MainMenu |
| `Settings (in game)_.png` (ikon gear kanan atas) | `Btn_SettingsInGame` | Gameplay → buka Pause |
| `ID CARD.png` / `INT ID CARD.png` | `Btn_IdCard` / `Btn_IdCard_Active` | tombol ID Card (normal / highlighted) |
| `INTEROGATION.png` / `INT INTEROGATION.png` | `Btn_Interrogation` / `_Active` | tombol interogasi |
| `Tombol accept.png` / `Tombol reject.png` | `Btn_Accept` / `Btn_Reject` | tombol hijau/merah di kiri |

Semua tombol diekspor full-frame 1920x1080 dengan area kecil terisi → saat impor wajib di-crop (Sprite Editor / trim) supaya hitbox tombol presisi, bukan seluas layar.

### C5. Item (Items/)

Item di meja (1920x1080, posisinya sudah sesuai layout meja):

| File | Isi | Nama baru |
|---|---|---|
| `...210929.png` | Kertas/dokumen | `Desk_Papers` |
| `...210943.png` | Pistol | `Desk_Pistol` |
| `...210952.png` | Senter | `Desk_Flashlight` |
| `...211001.png` | Tas jinjing krem | `Bag_Tote` |
| `...211141.png` | Tas kecil abu (koper mini) | `Bag_Small` |
| `...211211.png` | Koper kulit coklat | `Bag_Briefcase` |
| `...211301.png` | Tas duffel hitam | `Bag_Duffel` |
| `...211417.png` | Tas sekolah navy | `Bag_School` |
| `...215433.png` | Pisau (tipis, kanan) | `Desk_Knife` |

Isi tas (2048x2048, untuk `BagDisplay`):

Uang, HP, headphone, buku, pensil, **tangan manusia** (mencurigakan), **pisau berdarah** (mencurigakan), kunci, bola, krim, mangkuk/rantang, kacamata, gelas, kartu remi, laptop, kamera, **kantong darah** (mencurigakan), kemeja, **kaki manusia** (mencurigakan), penyiram tanaman.
→ Nama baru `BagItem_Money`, `BagItem_Phone`, `BagItem_Headphones`, `BagItem_Books`, `BagItem_Pencil`, `BagItem_Hand`, `BagItem_BloodyKnife`, `BagItem_Key`, `BagItem_Ball`, `BagItem_Cream`, `BagItem_Pot`, `BagItem_Glasses`, `BagItem_Glass`, `BagItem_Cards`, `BagItem_Laptop`, `BagItem_Camera`, `BagItem_BloodBag`, `BagItem_Shirt`, `BagItem_Foot`, `BagItem_WateringCan`.

### C6. VFX (VFX/)

| File | Isi | Nama baru | Dipakai di |
|---|---|---|---|
| `IMG_20261020_181027.png` | Flash oranye (muzzle flash layar) | `VFX_GunFlash` | efek tembakan |
| `IMG_20261020_181036.png` | Tebasan tunggal | `VFX_Slash_1` | efek pisau |
| `IMG_20261020_181046.png` | Tebasan ganda | `VFX_Slash_2` | efek pisau (frame 2) |
| `Tak berjudul211_20261124174414.png` | Asap | `VFX_Smoke` | asap tembakan / kemunculan Pembersih |

**Tidak ada aset**: noise statis monitor CRT → dibuat prosedural (shader/UV-scroll noise) atau placeholder.

### C7. Audio

| File | Nama baru | Event |
|---|---|---|
| `BGM/BGM Menu.ogg` | `BGM_Menu` | MainMenu, Settings, Credit, ShortStory |
| `BGM/BGM InGame.ogg` | `BGM_Gameplay` | Gameplay |
| `SFX/Button.ogg` | `SFX_ButtonMenu` | klik tombol menu (`AutoButtonSound` di menu) |
| `SFX/Click.ogg` | `SFX_ClickInGame` | klik tombol in-game / ID card / tas |
| `SFX/Talk.ogg` | `SFX_Talk` | typewriter interogasi (per huruf, pitch random) |
| `SFX/pintu atau apa itu namanya aku lupa.ogg` | `SFX_Gate` | buka/tutup gerbang (Accept & pergantian karakter) |
| `SFX/senter.wav` | `SFX_Flashlight` | senter on/off |
| `SFX/suara alarm.ogg` | `SFX_Alarm` | alarm darurat (karakter murka) |
| `SFX/jumpscare.ogg` | `SFX_Jumpscare` | karakter berubah murka |
| `SFX/cz.ogg` | `SFX_Gunshot` *(perlu konfirmasi)* | tembakan pistol |
| `SFX/ganti hari.ogg` | `SFX_DayChange` | transisi hari |
| `SFX/menang.ogg` | `SFX_Win` | Good Ending |
| `SFX/defeat.ogg` | `SFX_Lose` | Game Over |

**Tidak ada / belum pasti**: SFX tebasan pisau, SFX alat ID card & tas (bisa pakai `Click`), SFX Karakter Pembersih.
`cz.ogg` kemungkinan tembakan (CZ = merk pistol), belum diverifikasi dengan didengar.

### C8. Daftar aset yang belum ada (perlu placeholder)

1. Layar **Good Ending**
2. Layar **Credit** (isi kredit)
3. Panel **Pause** & panel **Settings in-game** (bisa reuse `BG_Settings`)
4. **Dialog box interogasi** dan portrait close-up untuk interogasi
5. **ID card Jurgen**
6. **Kuro** versi anomali / murka
7. Gambar **ShortStory** selain 1 storyboard
8. **Noise statis monitor CRT**
9. **SFX tebasan pisau**, SFX khusus Pembersih
10. Font (tidak ada di zip; TMP default dipakai bila proyek tidak punya)
