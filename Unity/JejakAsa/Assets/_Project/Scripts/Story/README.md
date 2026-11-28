# File story P01–P05

| Adegan | File | Yang diatur |
| --- | --- | --- |
| P01 / SB-01 | `P01_VickyPulang.cs` | Pembukaan rumah, dialog Vicky–Ibu, kamera dan akhir prolog rumah |
| P02 / SB-02 | `P02_MendengarkanWarga.cs` | Dialog Bu Rina dan kebutuhan warga |
| P03 / SB-03 | `P03_SponsorDanPosko.cs` | Dialog sponsor, montage penyiapan posko, urutan interaksi P02–P05 |
| P04 / SB-04 | `P04_PertemuanOphelia.cs` | Dialog pertemuan kembali dan penanda P04 selesai; dipanggil pengatur posko |
| P05 / SB-05 | `P05_BayanganAncaman.cs` | Dialog villain, kamera sinematik, lampu, audio, fade dan pemulihan kontrol |

P01 dipasang di scene `Rumah`. P02–P05 memakai scene `Posko`. Teks yang dimainkan diambil dari aset naskah dan naskah acuan ada di `docs/storyboard-dialog-jejak-asa.md`.

## Edit dialog lewat Inspector

1. Di jendela **Project**, buka `Assets/_Project/Resources/NaskahCerita`.
2. Pilih **Prolog** untuk P01–P05, **Hari 1** sampai **Hari 5** untuk naskah setiap hari, atau **Dialog Umum** untuk sapaan dan dialog berulang.
3. Buka **Sequences**, pilih urutan berdasarkan nama dan ID, lalu buka **Lines**. Ubah **Speaker** dan **Text**. Baris bisa ditambah, dikurangi, atau diurutkan ulang di array ini.

Pertahankan **ID** dan sisakan minimal satu baris di setiap urutan yang dipakai. Pada dialog umum Pak Jonathan, `{hari}` dan `{paket}` diisi dari progres saat dialog dibuka. P05A berisi dialog di gang Deddy dan P05B berisi dialog di ruang Gas Oke. Kamera berpindah ketika dialog P05B dimulai.

Pada dialog pengantaran, tandai **Handover** di baris saat Vicky menyerahkan paket. Penghitung paket bergerak setelah baris itu dilanjutkan. Titik pertemuan Level 3 dan 5 ada di `Storyboard_AdeganLapangan` pada Hierarchy. Komponen **Story Lapangan Adegan** pada Player menghubungkan setiap titik dengan ID urutan dialog di aset.

Di Hierarchy Posko, buka `P03-P05_PrologPosko`:

- `P03_DaftarWarga`: properti daftar penerima.
- `P05_DialogVillain`: komponen dialog villain.
- `P05_BayanganAncaman_Set`: set sinematik yang aktif saat P05, berisi `P05A_GangDeddy` dan `P05B_RuangGasOke`.

Utility pembangun set ada di `Assets/_Project/Editor/Story/Editor_P03P05_IntegrasiStory.cs`.

## Script pengatur story bersama

Folder `Story/System/` berisi pengatur alur, data progres dan interaksi NPC yang dipakai bersama oleh P01–P05 serta alur harian berikutnya. Presentasi dialog dan HUD berada di `UI/`.

| Nama lama | Nama sekarang | Yang diatur |
| --- | --- | --- |
| `GameFlowManager.cs` | [StoryFlow_PengaturAlur.cs](System/StoryFlow_PengaturAlur.cs) | Fase campaign, hari, syarat transisi, briefing/laporan, save/load |
| `GameFlowState.cs` | [StoryState_DataProgres.cs](System/StoryState_DataProgres.cs) | Data progres, flag story, fase harian dan metadata save |
| `StoryNpcController.cs` | [StoryDialog_InteraksiNPC.cs](System/StoryDialog_InteraksiNPC.cs) | Interaksi NPC, menjalankan urutan dialog dan menandai percakapan selesai |
| `DialoguePresentation.cs` | [UI_DialogDanPotret.cs](../UI/Dialogue/UI_DialogDanPotret.cs) | Potret dan penyajian dialog bersama |
| `ObjectiveHud.cs` | [UI_TujuanDanProgres.cs](../UI/HUD/UI_TujuanDanProgres.cs) | Tujuan aktif serta HUD hari/fase sesuai progres |

Nama class komponen mengikuti nama file baru. GUID `.meta`, nama field save, `GameProgressData`, `DayPhase`, dan nilai enum dipertahankan agar data campaign serta referensi scene tetap terhubung.

`Data/StoryData_BarisDialog.cs` menyimpan struct `DialogueLine`, yaitu pasangan pembicara dan teks yang dipakai dialog story maupun penerima bantuan. Ini merupakan data, bukan komponen untuk dipasang di GameObject.
