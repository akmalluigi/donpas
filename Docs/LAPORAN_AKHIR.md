# DON'T PASS — Laporan Akhir (Fase 1–6)

Proyek: `D:\echo\My project (1)` · Unity 6000.6.8f1 · URP 2D · Input System baru
Semua sistem ditulis dari nol (proyek awalnya template kosong, script lama tidak ditemukan di disk).

## Status verifikasi

| Cek | Hasil |
|---|---|
| Kompilasi C# | 0 error, 0 warning dari kode game |
| `DON'T PASS/Validate Project` | 236 objek di 7 scene + data, **0 missing script, 0 referensi rusak, 0 slot None** |
| Senter sorot-mouse (Play Mode, mouse sungguhan) | Titik cahaya mengikuti mouse, mata Kuro normal, mata Agnes (anomali) merah hanya di area tersorot |
| Playtest Play Mode via Unity MCP | Main Menu → Short Story → Gameplay → semua inspeksi → Accept/Reject → pistol & pisau → Pembersih → Laporan Harian → Hari 2 → Pause (Esc asli) → Settings/Credit |
| Autoplay 3 hari (tolak semua anomali) | Sampai **Good Ending**, 0 error console |
| Autoplay 3 hari (terima semua) | 6 anomali lolos → **Game Over** setelah laporan Hari 3 |

## Scene & cara membangun ulang

Semua scene tersimpan sebagai asset biasa di `Assets/Scenes/` dan bisa diedit langsung di Editor.
Tampilan scene Gameplay di Edit Mode sama dengan saat bermain: panel inspeksi, laporan, pause, intro hari, alarm, VFX, dan Pembersih disimpan dalam keadaan tersembunyi, dan rolling door dalam keadaan terbuka. Script tetap mengatur ulang semuanya saat Play.

Elemen yang di-spawn saat runtime memakai prefab di `Assets/Prefabs/`:
- `QuestionButton.prefab`: baris pertanyaan interogasi
- `BagItemSlot.prefab`: slot barang di tas

Menu **DON'T PASS**:
- **Update Data, Prefabs & Audio** (aman): memperbarui CharacterData/DayConfig/BagData, prefab, dan AudioManager **tanpa menyentuh scene**.
- **Rebuild All Scenes (overwrite)**: membuat ulang 7 scene dari kode. Ada dialog konfirmasi karena editan manual di scene akan hilang.
- **Validate Project**: cek missing script/referensi; laporan lengkap di `Logs/DontPassValidation.txt`.

## Senter (sorot dengan mouse)

Klik senter di meja untuk membuka tampilan mata dalam gelap. Senter langsung menyala, dan titik cahaya **mengikuti mouse**. Reaksi pupil (normal / anomali 1 / anomali 2) hanya terlihat di area yang tersorot. Senter (art `UI_Flashlight_Held`, potongan dari `UI_Flashlight_Up`) dipegang di bawah layar dan berputar mengarah ke titik cahaya. Kursor disembunyikan selama menyorot. Tombol MATIKAN/NYALAKAN SENTER, atau klik senter di meja lagi, untuk on/off. Sprite cahaya: `Assets/Art/VFX/VFX_LightCircle`, `VFX_LightEdge`, `VFX_LightGlow`.

## Gaya UI

- **Tombol teks** dicetak di pita label hitam (*label-maker tape*) dengan ujung sobek dan sedikit miring, seperti ditempel tangan. Saat hover pitanya berubah merah darah, sedikit terangkat, dan berbunyi tik halus. Saat ditekan, pitanya mengempis. Sprite: `Assets/Art/UI/Kit/UI_Tape.png` (9-slice).
- **Hover di semua tombol** (`HoverFx`): tombol menu, benda di meja (senter, tas, pistol, pisau, Accept/Reject), dan tombol teks. Efeknya membesar, miring sedikit, lalu mengempis saat ditekan. Memakai waktu unscaled, jadi tetap jalan di menu pause.
- **Panel senter**: judul di pita label, teks instruksi miring, dan tombol TUTUP. Ada saklar geser fisik dengan bingkai garis kuning-hitam, lampu indikator, dan tulisan ON/OFF (`ToggleSwitchView`, sprite di `UI/Kit`). Klik di mana saja dalam gelap juga menyalakan/mematikan senter. Kursor muncul kembali saat berada di atas TUTUP atau saklar. Mata memakai versi `_Soft` sehingga memudar ke gelap, dan seluruh panel terpotong rapi di dalam jendela.

## Script (Assets/script)

| File | Fungsi |
|---|---|
| `Audio/AudioManager.cs` | Singleton persisten (auto-load dari `Resources/AudioManager.prefab`): BGM crossfade, SFX, loop alarm, suara bicara, volume tersimpan di PlayerPrefs |
| `Audio/ButtonSound.cs`, `AutoButtonSound.cs`, `SceneBgm.cs` | Bunyi klik per tombol / otomatis per Canvas; BGM per scene |
| `Data/CharacterData.cs`, `DayConfig.cs`, `BagData.cs`, `GameSession.cs` | Data karakter (portrait, sprite murka, ID card, data ID, kondisi mata, tas, interogasi, pitch suara), hari, tas meja, counter sesi |
| `Gameplay/GameplayController.cs` | Alur hari, pengecekan indeks `>=`, Accept/Reject, counter `anomalyPassed`/`humanRejected`, evaluasi Good Ending/Game Over |
| `Gameplay/IdCardInspector.cs`, `FlashlightInspector.cs`, `BagDisplay.cs`, `InterrogationInspector.cs` | Empat alat pemeriksaan |
| `Gameplay/RejectSequence.cs` | Anomali murka → jumpscare + alarm → pilih pistol/pisau → VFX → darah → Karakter Pembersih |
| `Gameplay/GateTransition.cs`, `AlarmFlash.cs`, `MonitorStatic.cs` | Rolling door jendela, overlay alarm 3 frame, statis CRT prosedural |
| `UI/DailyReportUI.cs`, `GoodEndingUI.cs`, `GameOverUI.cs`, `PauseMenuController.cs`, `SettingsUI.cs`, `ShortStoryUI.cs`, `HintBar.cs`, `HoverHint.cs` | Layar & panel UI |
| `LampFlicker.cs`, `SceneLoader.cs`, `SceneFader.cs`, `SceneHistory.cs`, `OpenSettings.cs`, `BackFromSettings.cs`, `EventSystemGuard.cs`, `MenuActions.cs`, `UiFx.cs` | Utilitas |
| `Editor/DontPassBuilder*.cs`, `DontPassValidator.cs`, `DontPassAssetImport.cs`, `ArtLayout.cs` | Builder (menu aman + rebuild scene), validator, setting impor aset, tabel posisi aset (hasil generate) |

## Desain permainan yang diisi

- **3 hari, 15 pendatang** (Hari 1: 4, Hari 2: 5, Hari 3: 6), total 6 anomali. Batas kalah: > 3 anomali lolos atau > 3 manusia ditolak (dicek di akhir hari, tampil di laporan).
- Setiap anomali punya ≥ 2 petunjuk: beda wajah vs foto ID, reaksi mata saat disenter, barang mencurigakan di tas, jawaban interogasi yang salah. Daftarnya ada di field **Designer notes → tells** di tiap `Assets/Data/Characters/*.asset`.
- Kontrol: klik kiri untuk semua interaksi, **Esc** untuk Pause (memakai InputAction, jadi tap cepat pun tertangkap).

## Aset terpasang

Semua 97 gambar dan 13 audio dari zip sudah dipakai (lihat pemetaan di `Docs/FASE1_AUDIT.md`). Tombol dan item meja dipotong (trim) dengan posisi asli tersimpan, jadi area klik pas dengan gambar. Background 4K diperkecil ke 1920x1080, karakter ke tinggi 1600 px.

## Placeholder (perlu diganti bila aset asli tersedia)

| Item | Placeholder sekarang | File/lokasi |
|---|---|---|
| ID card Jurgen | Dibuat dari kartu Kuro + foto Jurgen | `Assets/Art/IdCards/IdCard_Jurgen_PLACEHOLDER.png` |
| SFX tebasan pisau | Disintesis (whoosh noise) | `Assets/Audio/SFX/SFX_Slash_PLACEHOLDER.wav` |
| SFX alat ID/tas/interogasi | Memakai `SFX_ClickInGame` | `Resources/AudioManager.prefab` |
| SFX Pembersih | Memakai `SFX_Gate` | `Resources/AudioManager.prefab` |
| Layar Good Ending | BG menu + overlay gelap + teks | scene `GoodEnding` |
| Layar Credit | BG menu + teks `[Nama Tim]` dsb. | scene `Credit` (isi nama di `DontPassBuilder.Scenes.cs` → `BuildCredit`) |
| Panel Pause | Memakai art kertas Settings | scene `Gameplay` → `PausePanel` |
| Gambar Short Story | 1 storyboard + 3 background yang dipakai ulang | `ShortStoryUI.pages` |
| Statis monitor CRT | Prosedural (tanpa aset) | `MonitorStatic.cs` |
| Font | LiberationSans SDF (TMP default) | — |
| Kuro anomali/murka | Tidak ada, jadi Kuro selalu manusia | — |

`SFX_Gunshot.ogg` berasal dari `cz.ogg`, diasumsikan suara tembakan (belum dicek dengan didengar).

## Perubahan Project Settings

- **Player → Run In Background = ON**: supaya Play Mode tetap berjalan saat Editor tidak fokus (dibutuhkan untuk tes via MCP). Boleh dimatikan lagi bila tidak diinginkan.
- TMP Essential Resources diimpor ke `Assets/TextMesh Pro`.
- Build Settings: MainMenu, ShortStory, Gameplay, Settings, Credit, GoodEnding, GameOver (SampleScene dikeluarkan dari build, filenya tetap ada).

## Catatan

- Proyek ini **bukan repo git**, jadi belum ada titik backup. Disarankan `git init` + commit sekarang.
- Unity MCP sudah terdaftar untuk folder ini (`unityMCP`, scope local, `http://127.0.0.1:8080/mcp`).
