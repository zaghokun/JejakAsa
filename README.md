# Jejak Asa

**Bantuan sampai, harapan tumbuh.**

Kredit aset: [daftar aset dan sumber](#daftar-aset-dan-sumber).

Game tugas akhir Grafika Komputer: game eksplorasi 3D low-poly tentang lulusan baru yang kembali ke kampung fiktif di Jakarta Utara untuk membantu distribusi bantuan sosial. Pemain mengatur rute dan mengantar bantuan kepada warga sebelum waktu habis.

Tema utama adalah SDG 1 — Tanpa Kemiskinan, didukung SDG 11 — Kota dan Permukiman Berkelanjutan serta SDG 16 — Perdamaian, Keadilan, dan Kelembagaan yang Tangguh. Game tidak mengklaim bahwa bantuan sesaat menyelesaikan kemiskinan atau bahwa warga adalah penerima pasif.

## Sumber progres aktif

**README ini menjadi tempat pembaruan progres proyek mulai sekarang.** Dokumen pada `docs/` tetap menjadi acuan desain dan rencana kerja; catatan progres di dalam dokumen lama adalah snapshot, bukan tracker yang terus diperbarui. Pembaruan progres berikutnya tidak perlu mengubah DOCX/PDF tersebut.

Checkbox U adalah kriteria penerimaan game, bukan nomor hari atau checklist yang harus dikerjakan setiap role. D adalah target hari pada rencana. Milestone `AB-M` melacak pekerjaan kolaboratif A/B; `C-M` melacak hasil kerja C. Satu U atau milestone yang lulus tidak otomatis menyelesaikan seluruh hari, role, atau produk.

## Teknologi dan cakupan

| Bagian | Pilihan proyek |
| --- | --- |
| Editor | Unity 6.3 LTS **6000.3.27f1**, sama untuk semua anggota |
| Rendering | Universal Render Pipeline / URP |
| Platform | Windows, single-player, keyboard dan mouse |
| Kamera | Isometrik dengan orientasi tetap |
| Kontrol | Input System resmi; CharacterController untuk gerak, tahan Shift kiri/kanan untuk lari |
| Antarmuka | Unity UI / uGUI dan TextMeshPro; prompt/dialog U03 sudah tersedia |
| Cakupan saat ini | Posko, rumah, lima map level, 3–7 penerima per level, timer, dialog cerita, hasil, retry, preman dan rintangan medan |
| Integrasi berikutnya | Penyempurnaan visual dan kalibrasi rintangan |
| Waktu | Rencana awal 21 hari dan cadangan hingga 28 hari; estimasi untuk cakupan revisi perlu disusun ulang |

Urutan development **gameplay-first**: loop pengantaran, progres harian, preman dan genangan tersedia sebagai graybox; integrasi cerita, aset final dan pengujian akhir menyusul.

Tidak termasuk rancangan saat ini: sistem battle, item, weapon dan reward pertempuran; juga multiplayer, akun/backend, database server, crafting, serta chapter di luar lima level.

## Status saat ini

### Ringkasan revisi

| Kode | Kebutuhan | Status |
| --- | --- | --- |
| R01, R03–R06 | Alur harian, rumah, posko, lima map, pengantaran, timer, hasil dan retry | Core graybox tersedia; rancangan diferensiasi 5 level terdokumentasi di [docs/desain-gameplay-5-level.md](docs/desain-gameplay-5-level.md) |
| R02, R07 | Prolog dan dialog cerita berurutan | SB-01 sampai SB-15 dapat dimainkan dari menu utama hingga tamat |
| R08–R12 | Reward, item/weapon, boss battle, encounter pilihan dan bantuan warga untuk membuka jalan | Dikeluarkan dari cakupan revisi |
| R13–R14 | Save/load tiga slot, menu utama dan menu ingame | Core tersedia; verifikasi ulang setelah revisi |
| R15 | Regresi dan build | Uji ulang dan build revisi diperlukan |

**Rintangan graybox:** setiap level memiliki satu preman dan satu genangan. Preman mendeteksi dalam radius 7 m, mengejar dengan kecepatan 2,8 m/detik, mengurangi timer 10 detik saat kontak, lalu memiliki cooldown 2 detik. Setelah tiga kontak yang terkena penalti, preman menghilang sampai misi diulang. Pemain dapat melewati preman agar tidak terjebak, sementara preman tetap tertahan collider lingkungan. Genangan mengurangi kecepatan jalan dan lari menjadi 50% selama berada di dalamnya. Nilai dan penempatan ini sementara; perlu playtest dan kalibrasi.

**Perbaikan rumah P01:** collider tak terlihat menutup sisi lantai yang terbuka tanpa menghalangi interaksi pintu. Sampling animasi karakter dilakukan setelah gerak pada frame yang sama; klip jalan dan lari memakai loop pose. Pengujian Play Mode rumah lulus 5/5, termasuk jalur keluar dan kontinuitas state animasi pada simulasi 30/144 fps. Build `Builds/Windows-HouseFix/JejakAsa.exe` berhasil dibuat dan dibuka hingga Vicky bergerak di rumah; kelancaran visual tetap perlu ditinjau langsung.

**Penataan rumah P02 (19 November 2026):** rumah mendapat 17 tambahan furnitur/dekorasi dari katalog lokal `AssetLibrary_Staging`, termasuk area belajar, rak sepatu, kipas, tanaman dan perlengkapan meja/dapur. Tambahan visual dan delapan BoxCollider terpisah di `P02_Home_Dressing`; dekorasi kecil tidak menghalangi gerak. Sumber Blender baru `ArtSource/P01/P02_Rumah_Dressed.blend`, integrasi di `Rumah.unity`. Enam tes Play Mode lulus, mencakup jalur ke Ibu/tempat tidur/pintu, batas lantai, animasi dan alur rumah. Pratinjau: [Blender](Previews/HouseRedesign/rumah-blender.png), [Unity](Previews/HouseRedesign/rumah-unity.png).

**Story P02 dan lingkungan Posko (19 November 2026):** percakapan lima baris “Mendengarkan warga” bersama Bu Rina tersedia pada kunjungan pertama setelah P01 dalam permainan baru. Briefing/pengambilan paket dan keberangkatan menunggu percakapan selesai; pembatalan melalui unload tidak menyelesaikan adegan. Penanda P02 bertahan pada data campaign dan serialisasi. Scene Posko mendapat lingkungan kampung, area warga, naungan, papan, bangku, pepohonan, lima visual karakter dan collider terpisah. Stok bantuan visual disembunyikan saat P02 masih berlangsung. Delapan belas tes Play Mode lulus; dua tes P02 juga diulang untuk bukti visual. [Catatan P02](docs/p02-posko.md).

**Story P03–P05 / SB-03–SB-05 (21 November 2026):** setelah Bu Rina, Jonathan mengenalkan sponsor dan warga menyiapkan posko lewat montage singkat. Persediaan dan daftar warga muncul setelah tahap ini; berikutnya Vicky bertemu kembali dengan Ophelia. P05 otomatis memperlihatkan Mr. Deddy bersama anak buah di gang gelap, lalu Mr. Gas Oke di meja peta rute: kamera mendekat perlahan, cahaya dingin/hangat, jeda dialog, fade dan suara rendah membangun ancaman. Naskah mengikuti storyboard. Setelah selesai, kamera, pencahayaan, volume lingkungan dan gerak dipulihkan untuk briefing harian yang sudah tersedia. Flag campaign terserialisasi dan tidak terhapus oleh reset harian; save lama yang sudah mengantar serta hari berikutnya tidak dipaksa mengulang. Total 28 tes unik Play Mode terkait lulus (24 tes alur, lalu 10 tes pemeriksaan ulang dengan enam tes yang beririsan). Build Windows baru belum dibuat. [Cara mencoba, sumber dan bukti visual](docs/p03-p05-posko.md).

**Tantangan Level 1 (23 November 2026):** tiga penerima tetap, dengan dua preman berpatroli, dua gang pendek berlumpur dan rute kering yang memutar lewat belakang rumah. Preman berputar mengikuti arah gerak, berlari saat mengejar, memerlukan pandangan tanpa penghalang, dan tetap hadir setelah kontak; jeda kontak bersama mencegah penalti ganda. Timer Level 1 dikalibrasi awal ke 50 detik. Genangan memakai material photogrammetry Ground025 2K dari ambientCG (CC0), mesh organik dan batas perlambatan mengikuti tepinya. Sumber, lisensi, hash dan library Blender terpisah sudah didaftarkan. Penerapan layout otomatis saat reload dimatikan. [Detail, cara mengedit dan verifikasi](docs/level1-challenge.md). Build Windows baru belum dibuat.

**GUI revisi:** menu utama memakai latar dari referensi desain, tombol dan teks interaktif; menu jeda memakai clipboard dan catatan misi. Dialog menampilkan potret karakter, sementara HUD menunjukkan tujuan serta hari dan fase. Panel dan pilihan menu memiliki animasi singkat. Penerima graybox tanpa identitas khusus memakai potret warga sementara; penetapan potret sesuai cerita menyusul. Build lama belum memuat revisi GUI ini.

Save lama tetap mempertahankan field inventori/reward untuk kompatibilitas data, tanpa fungsi gameplay. Aset dan visual final belum menjadi bagian penerimaan revisi ini.

**Perbaikan entry level dan HUD (23 November 2026):** Play langsung dari scene Kampung memulai sesi pengantaran sesuai nomor level, sehingga HUD menampilkan paket, jumlah terantar dan timer. Campaign aktif atau progres yang dimuat tetap dipertahankan. Kedua papan petunjuk Level 1 dihapus dari scene dan generator layout.

**Penataan script (23 November 2026):** runtime dikelompokkan ke `Story`, `Player`, `Characters`, `Camera`, `Interaction`, `Mission`, `Obstacles` dan `UI`. Nama komponen memakai awalan sesuai fungsi. Alat Editor dipisah ke `Environment`, `Levels`, `Story` dan `UI`; tes Play Mode juga dikelompokkan. Metadata asli, field Inspector, callback tombol dan format save dipertahankan. 92 kasus tes unik terverifikasi lulus melalui run penuh dan pengujian ulang dua acuan tes lama; 0 Missing Script pada delapan scene. [Peta nama lama–baru, fungsi file dan bahan laporan progres](docs/peta-script-dan-progres.md), [rincian verifikasi](docs/reviews/2026-11-23-script-refactor.md). Build Windows baru belum dibuat.

### Distribusi dan cerita hingga tamat

| Level | Penerima | Waktu | Penempatan penerima tambahan |
| --- | ---: | ---: | --- |
| 1 | 3 | 46 detik | Rute awal |
| 2 | 4 | 62 detik | Bu Yuni di cabang kering sebelah utara |
| 3 | 5 | 88 detik | Pak Idris sebelum blokade, Bu Mira di jalur alternatif |
| 4 | 6 | 90 detik | Pak Hasan di sisi barat, Bu Rini setelah persimpangan, Mas Aldi di jalur timur |
| 5 | 7 | 98 detik | Bu Aminah dan Pak Yusuf di barat, Bu Sinta di tengah, Pak Fajar di timur |

Jumlah paket di posko, HUD, syarat keberhasilan, dan layar hasil mengikuti jumlah penerima. Penerima tambahan memakai model warga dari Posko P02. Untuk menemukan atau memindahkan mereka di Unity, buka `Penerima_Tambahan` pada Hierarchy scene `Kampung_L2` hingga `Kampung_L5`.

Mulai lewat **Permainan Baru** untuk mengikuti prolog dan pengantaran hingga penutup. Briefing membuka pengambilan paket. Setelah misi, selesaikan laporan Jonathan dan dialog Ophelia sebelum pulang. Percakapan keluarga membuka pilihan **Simpan dan istirahat** pada hari 1–4. Hari 5 diakhiri dengan pertemuan, perpisahan di posko, dan percakapan terakhir di rumah. [Storyboard dan naskah dialog](docs/storyboard-dialog-jejak-asa.md).

- **SB-10–SB-11, Hari 3.** Setelah lima paket terantar, ikuti penanda ke Deddy, Pak Jaya, jalan samping, dan titik keterangan warga sebelum kembali ke posko.
- **SB-12–SB-13, Hari 4.** Pesan Pak Jonathan memanggil Vicky kembali untuk mencocokkan catatan bersama Pak Arif dan warga di posko.
- **SB-14–SB-15, Hari 5.** Temui Gas Oke di timur setelah tujuh paket sampai, lalu ikuti pertemuan warga, laporan terakhir, dialog Ophelia, dan perpisahan. Setelah berbicara dengan Ibu dan Ayah di rumah, pilih **Lanjutkan** untuk membuka epilog atau **Belum** untuk kembali ke rumah.
- **Cabang bersama.** Waktu habis membuka dialog dan hasil gagal/parsial. Pemain bisa mengulang dari awal misi atau kembali ke menu lewat konfirmasi. Waktu misi berhenti saat dialog dan setelah seluruh paket terantar.

Verifikasi Play Mode mencakup 104 skenario, termasuk rute jalan kaki ke titik adegan Hari 3 dan 5, pilihan penutup, serta uji ulang sembilan tes menu sesuai storyboard. Tes `FiveDaysDeliverAndFinish` juga lulus dari **Permainan Baru**, melewati P01–P05 dan kelima hari, lalu kembali ke menu dari epilog dalam satu sesi.

Dialog P01–P05 dan Hari 1–5 bisa diedit lewat array **Sequences → Lines** pada aset di `Assets/_Project/Resources/NaskahCerita`. [Panduan edit di Inspector](Unity/JejakAsa/Assets/_Project/Scripts/Story/README.md#edit-dialog-lewat-inspector).

### Finishing lingkungan Level 1–5

Ukuran ortografis berubah dari 10,5 menjadi 7,0 / 6,75 / 6,5 / 6,3 / 6,3. Kamera mengarah ke bawah pada sudut 32° dan berada sekitar 9 m di atas titik player. Dinding dan atap terpilih bisa menyembunyikan permukaannya saat menutupi siluet Vicky. Bayangan dan collider tetap berfungsi.

Jalan masuk dan beberapa lintasan memakai paving bertekstur. Tanah padat dipakai di gang samping dan halaman, dengan rumpun rumput, jemuran, bangku, pot, dan kotak peralatan di sekelilingnya. Detail ini dikelompokkan di `Kampung_DetailLingkungan` pada Hierarchy setiap level. Menu **Jejak Asa → Level 1–5 → Terapkan finishing kampung** menerapkan ulang konfigurasi setelah regenerasi map.

Kalibrasi timer memakai rute pengantaran yang ditelusuri dengan keyboard. Level 3 mendapat tambahan waktu karena patroli dan blokade menghabiskan paling banyak waktu pada percobaan awal. Batas waktu level lain diperketat bertahap agar pemain masih punya ruang mencari jalur dengan bidang pandang yang lebih sempit.

Pada pengujian rute yang sudah diketahui, kelima misi selesai dengan sisa waktu sekitar 30, 44, 34, 69, dan 63 detik. Angka ini mengukur rute uji, termasuk penalti yang terjadi selama percobaan.

Setelah perubahan ini, seluruh 105 tes Unity Play Mode lulus, termasuk rute kelima level, kamera saat Vicky tertutup rumah, visibilitas gerbang Posko, dan campaign dari menu utama hingga epilog.

## Pembagian tiga role

Dua anggota berkolaborasi pada A/B, satu anggota menangani C. Tidak ada penetapan nama di README. Setiap tugas/file tetap memiliki satu pemilik untuk mencegah konflik edit.

| Role | Tanggung jawab | Batas progres saat ini |
| --- | --- | --- |
| A — Gameplay dan integrasi | Gerak, interaksi, misi/timer/trust, integrasi scene dan build | Loop misi dan menu graybox tersedia; revisi perlu diuji. |
| B — Verifikasi dan rintangan | Regresi alur, timer, retry dan save/load; rintangan graybox | Pengejaran dan genangan tersedia; kalibrasi dan integrasi visual final menyusul. |
| C — Visual, level, UI, audio | Aset low-poly, layout, prefab visual/UI, animasi, suara, serta keterbacaan | Integrasi final dan pengujian bersama A/B masih diperlukan. |

## Tracking penerimaan dan revisi core

Hasil uji graybox lama tidak otomatis membuktikan revisi ini. Kriteria battle, boss, item/weapon, encounter pilihan, dan reward sebelumnya tidak berlaku lagi.

- [ ] **R01, R03–R06 — Siklus dan misi:** uji rumah → posko → level → laporan → rumah untuk lima hari, dengan 3–7 penerima per map, timer, hasil dan retry.
- [ ] **R02, R07 — Cerita:** hubungkan prolog dan dialog sesuai [storyboard](docs/storyboard-dialog-jejak-asa.md); jaga urutan dialog setelah retry dan load.
- [ ] **Preman pengejar — graybox:** uji radius, pengejaran, pengurangan waktu, pause dan retry; kalibrasi kesulitan setelah integrasi.
- [ ] **Genangan — graybox:** uji perlambatan dan pemulihan kecepatan; kalibrasi penempatan setelah integrasi.
- [ ] **R13–R14 — Save/load dan menu:** uji tiga slot, konfirmasi overwrite/load/keluar, serta menu ingame Lanjutkan, Pengaturan, Muat dan Keluar.
- [ ] **R15, U19–U21 — Integrasi dan build:** uji seluruh alur, kamera, audio, UI, build Windows dan komputer kedua setelah integrasi akhir.

Mr. Deddy dan Mr. Gas Oke tetap tokoh cerita, bukan boss battle. Detail penempatan rintangan, rancangan eskalasi 5 level ([docs/desain-gameplay-5-level.md](docs/desain-gameplay-5-level.md)), jumlah penerima final tiap level, aset dan dialog final masih perlu disepakati.

## Paket delivery revisi A/B

Paket **AB-D01–AB-D08** melacak pengerjaan core revisi secara terpisah dari U01–U21 dan AB-M lama. A dan B dikerjakan kolaboratif oleh dua anggota; pembagian berikut adalah **tanggung jawab role, bukan penetapan nama**. Tentukan satu pemilik file/scene untuk setiap pekerjaan agar perubahan tidak saling menimpa. Checklist `[ ]` ditutup hanya setelah hasilnya diuji dan bukti dicatat.

### AB-D01 — Kontrak alur dan pembagian kerja · R01

- [x] **A:** petakan transisi `rumah → posko → map level → posko → rumah`, state siang/istirahat, titik masuk/keluar, serta kondisi berhasil dan gagal; terdokumentasi di [docs/r01-kontrak-alur.md](docs/r01-kontrak-alur.md) dan diterapkan di `StoryFlow_PengaturAlur.cs`.
- [ ] **B:** verifikasi kontrak hasil misi, retry, dan save/load setelah revisi.
- [x] **A/B + C:** sepakati skala, penempatan gerbang, batas area interaksi, kebutuhan visual/animasi, dan kepemilikan scene/file berdasarkan [C-D01](docs/cd01-arah-visual.md).
- [x] **A/B:** tiga slot save manual di rumah; tidak ada autosave tengah level.
- [ ] **Bukti terima:** verifikasi ulang kontrak [R01](docs/r01-kontrak-alur.md) setelah revisi.

### AB-D02 — Posko, rumah, dan gerbang graybox · R03–R04

- [x] **A:** buat satu map posko berupa lapangan terbuka graybox (`Posko.unity`, 28×24 m); rumah tetap berupa map interior (`Rumah.unity`, 14×10 m), tanpa map luar rumah.
- [x] **A:** sediakan satu gerbang bersama di posko (`Interaction_GerbangPosko.cs`); saat didekati pemain dapat memilih `Pulang ke Rumah`, `Berangkat ke Level`, atau `Batal`. Tujuan yang belum tersedia menunjukkan alasan sesuai progres.
- [x] **A:** perpindahan rumah → posko memakai pintu/gerbang (`Interaction_Rumah.cs`); dari rumah tidak ada akses langsung ke level.
- [x] **A:** sediakan titik interaksi Jonathan, Ophelia, Ibu, tempat tidur (istirahat/save) dan titik transisi menggunakan graybox via `StoryDialog_InteraksiNPC.cs`.
- [x] **B:** uji kedua arah transisi, batal, tujuan terkunci, input/fokus, collision serta spawn agar tidak memicu perpindahan berulang atau kehilangan state.
- [x] **Bukti terima:** `Rumah.unity` dan `Posko.unity` terdaftar di Build Settings; transisi gerbang, dialog Pak Jonathan, Ophelia, dan Ibu berfungsi dengan kontrol WASD & E.
- **Pembaruan posko:** kontrol Shift kiri/kanan menggandakan kecepatan jalan; animasi karakter lari dari lab belum terhubung ke gameplay. Area interaksi memilih objek terdekat, dan briefing serta pengambilan paket diperlukan sebelum berangkat.
- **Uji terarah Play Mode:** `PoskoFlowIntegrationTests` membuktikan rumah → briefing dan ambil paket → tiga penyerahan → laporan Jonathan/Ophelia → rumah; uji alur memindahkan pemain ke titik interaksi. Uji rute terpisah memakai input gerak + Shift untuk mencapai semua titik posko; `U02MovementTests` memeriksa kecepatan kedua Shift dan kembali berjalan.

### AB-D03 — Progres, lima map, dan retry · R05–R06

- [ ] **A:** buat lima map level yang terpisah dari posko, rumah dan satu sama lain. Aset modular boleh digunakan ulang, tetapi tiap map memiliki layout dan penempatan sendiri.
- [ ] **A:** alirkan level aktif, progres, hari, spawn dan hasil antara posko, level dan rumah; level berikutnya mengikuti progres dan istirahat.
- [ ] **A/B:** uji penyerahan, timer, trust dan hasil pada setiap level. Tiga pengantaran tepat waktu menyelesaikan level.
- [ ] **B:** uji berhasil, waktu habis, retry berulang dan kembali ke posko tanpa menghapus progres sebelumnya.
- [ ] **Bukti terima:** lima map dapat diakses sesuai progres; transisi, hasil, timer, penerima, dan retry lulus pada map nyata. Layout final divalidasi ulang bersama C-D03.

### AB-D04 — Prolog dan dialog · R02, R07

- [ ] **A:** hubungkan prolog dan dialog mengikuti [storyboard](docs/storyboard-dialog-jejak-asa.md).
- [ ] **A/B:** uji briefing → level → laporan Jonathan → dialog Ophelia → pulang dan penutup level 5; pastikan tahap dialog tetap benar setelah retry/load.
- [ ] **A/B + C:** tentukan pemicu, pose/animasi dan handoff dialog.

### AB-D05 — Preman pengejar

- [ ] Uji pengejaran, kontak dan reset pada lima level; sesuaikan rute dan nilai setelah playtest bersama.

### AB-D06 — Rintangan permukaan

- [ ] Uji perlambatan jalan/lari dan keluar dari genangan; sesuaikan penempatan dan visual final bersama Role C.

### AB-D07 — Save/load dan main menu · R13–R14

- [ ] **A:** simpan dan muat hari, level terbuka/selesai dan tahap cerita, termasuk aturan istirahat di rumah.
- [ ] **A:** ubah Main Menu menjadi `Mulai`, `Lanjutkan`, `Load`, dan `Setting`; kondisi tanpa save, pemilihan slot, overwrite, dan setting mengikuti keputusan AB-D01.
- [ ] **B:** uji simpan → tutup → buka → lanjut, pemilihan save, game baru dan konfirmasi overwrite; gagal menyimpan/memuat tidak boleh diam-diam menghapus data lama atau membuka hari berikutnya.
- [ ] **A/B + C:** hubungkan menu/save UI C-D05 setelah state dan input-nya disepakati; periksa kamera/audio saat berganti scene.
- [ ] **Bukti terima:** progres yang disimpan pulih pada executable dan semua tombol yang ditampilkan berfungsi.

### AB-D08 — Integrasi, regresi, dan build · R15

- [ ] **A/B + C:** gabungkan aset C-D02–C-D07 secara bertahap; pertahankan controller/collider/trigger dan periksa jalur setiap map setelah penggantian visual.
- [ ] **B:** jalankan regresi terintegrasi dari prolog sampai akhir level 5, termasuk transisi map, pause, retry, save/load dan pergantian hari.
- [ ] **A/B + C:** periksa kamera/audio, keterbacaan dan fokus UI pada 1280×720 serta 1920×1080, performa dan daftar lisensi/aset yang benar-benar dipakai.
- [ ] **A/B:** buat build Windows dari source yang sama dan uji menu, misi, save/load, retry, keluar, serta offline pada komputer kedua; catat hasil dan masalah.
- [ ] **Bukti terima:** bukti uji dan build terintegrasi tersedia; tidak ada blocker. Kriteria final C-D08 dan U19–U21 tetap diperiksa ulang, bukan otomatis lulus.

**Cara melacak:** pada tiap handoff catat ID paket, perubahan/versi, file dan scene terdampak, dependensi C, hasil uji, bukti screenshot/video/log, serta masalah yang masih terbuka. Waktu pelaksanaan revisi perlu diestimasi ulang; label D pada milestone lama bukan jadwal pasti untuk delapan paket baru.


## Milestone awal graybox dan Role C

Tabel ini mempertahankan rencana dan bukti awal; status dan hari D tidak otomatis berlaku untuk revisi lima level. Gunakan **AB-D01–AB-D08** untuk delivery A/B revisi dan **C-D01–C-D08** untuk delivery aset C. Estimasi jadwal revisi perlu disusun ulang.

`Selesai` memerlukan bukti pada kolom kriteria. `Sebagian` berarti baru sebagian output milestone yang lulus; kriteria tersisa tetap harus dikerjakan. `Belum` pada A/B berarti hasilnya belum tersedia atau belum dinyatakan selesai. `Belum dilaporkan` pada C berarti belum ada bukti dari pemiliknya, **bukan klaim bahwa C belum bekerja**. Tidak ada nama anggota yang ditetapkan di tabel ini.

### Jalur A/B — Sistem gameplay dan verifikasi

| ID | Target | Output dan pembagian kerja | Kriteria selesai / bukti | Status |
| --- | --- | --- | --- | --- |
| AB-M01 | D1 | Setup proyek, repository, clone, dan build awal. Satu anggota menyiapkan; anggota lain memeriksa. | Proyek 6000.3.27f1 hasil clone dan build awal berjalan. Bukti U01 berdasarkan konfirmasi anggota A/B; tidak menunggu laporan C untuk menutup milestone A/B ini. | Selesai |
| AB-M02 | D2–D3 | A: graybox navigasi, gerak, collision, kamera. B: regresi dan uji jalur. | U02 lulus: lima tes Play Mode serta pengujian ulang jalur setelah perubahan pembatas. Tidak mencakup input lock state atau loop misi. | Selesai |
| AB-M03 | D2–D3 | Arena battle lama | Dihapus dari cakupan revisi. | Tidak berlaku |
| AB-M04 | D4–D7 | Interaksi, penerima, paket/trust, timer, hasil, pause, retry. | Uji ulang dengan aturan pengantaran revisi. | Sebagian |
| AB-M05–AB-M06 | D3–D10 | Battle dan encounter lama | Dihapus dari cakupan revisi; pengejaran dan perlambatan adalah rencana terpisah. | Tidak berlaku |
| AB-M07 | D11 | MainMenu, navigasi dan konfirmasi keluar sesi. | Uji ulang menu dan keluar pada build revisi. | Sebagian |
| AB-M08 | D12–D14 | Integrasi aset/UI/audio dari C, pengujian alpha, dan pembekuan fitur. | Semua fitur wajib tersambung; U19/U20 diuji bersama C pada build terintegrasi. Belum cukup jika hanya scene percobaan yang bekerja. | Belum |
| AB-M09 | D15–D18 | Playtest, perbaikan, kalibrasi angka, regresi, dan release candidate. | Catatan playtest nyata; tidak ada blocker atau tombol kosong; kandidat rilis cocok dengan source dan aturan terbaru. | Belum |
| AB-M10 | D19–D21 | Stabilisasi, build bersih, pengujian komputer kedua, dan pengumpulan source/build. | U21 lulus; build final, source, bukti uji, serta known issues non-blocking siap. | Belum |

**Batas status saat ini:** bukti Play Mode lama bukan bukti revisi terbaru. UI dan audio masih graybox; penerimaan visual/audio final serta uji komputer kedua belum dilakukan.

### Jalur C — Visual, level, UI, dan audio

**C-D01 dalam pengerjaan:** [arah visual dan hasil uji skala](docs/cd01-arah-visual.md) serta [checklist delivery Role C](docs/daftar-aset-role-c.md). Pengguna menyetujui arah visual dan model Meshy Vicky serta memberi referensi tokoh lain. Jalur map perlu diuji ulang setelah perubahan.

**Katalog lingkungan lokal:** `Blender/AssetLibrary_Staging/JejakAsa_Environment_Catalog.blend` berisi 340 entri sumber/variasi sebelumnya serta **20 objek rumah** yang di-append pengguna. Rumah `house_1`–`house_20` dikelompokkan dalam collection `House20`; tekstur rumah sudah dikemas. Sebagian parent aset lain disesuaikan untuk display katalog, **bukan skala final Unity**; 20 rumah mempertahankan skala dan posisi saat di-append. Model MC dan arsip asli tidak diubah.

**Vegetasi pilihan lokal:** `Blender/AssetLibrary_Staging/JejakAsa_Environment_Vegetasi.blend` adalah salinan katalog berisi collection `Vegetasi_Terpilih`: lima pohon (tiga berdaun dan dua pinus), satu semak, dan tiga rumpun rumput. Objek sumber forest tetap ada; salinan memakai mesh/material terpisah dan ukuran tampilan usulan. Aset belum diekspor/diuji di Unity, belum dinilai cocok sebagai spesies Jakarta, dan lisensi paket forest masih perlu diverifikasi.

Folder `Blender/` diabaikan Git; katalog dan arsip tersebut **tidak otomatis ikut push/clone**. Delapan FBX ASCII rumah suburban tidak didukung importer Blender, sehingga katalog memakai versi GLB dari [paket Kenney yang sama di Poly Pizza](https://poly.pizza/bundle/Suburban-Houses-Pack-dZQwy8vcDv), tercantum CC0. Lisensi aset lain, khususnya paket Urban City yang dokumennya menyebut pembelian, perlu diverifikasi sebelum dibagikan atau dipakai dalam build.

| ID | Target | Output yang diserahkan C | Kriteria selesai / bukti | Status |
| --- | --- | --- | --- | --- |
| C-M01 | D1–D2 | Setup proyek C, skala/palet, daftar kebutuhan aset, serta sumber/lisensi. | C dapat membuka proyek yang sama; daftar kebutuhan dan sumber aset dapat ditinjau. U01 A/B tidak otomatis membuktikan setup C. | Belum dilaporkan |
| C-M02 | D2 | Rancangan layout dan penempatan tujuan bersama A/B. | Pos awal, tujuan, gang dan rintangan yang direncanakan disepakati. | Belum dilaporkan |
| C-M03 | D3–D5 | Prefab visual pemain, warga dan tokoh cerita low-poly. | Preview karakter tersedia; integrasi dan penerimaan final masih diperlukan. | Sebagian |
| C-M04 | D4–D6 | Prefab briefing, HUD, dialog, pause dan hasil/retry. | Teks, anchor, fokus, tombol dan state lengkap; referensi pengikatan controller disertakan. | Belum dilaporkan |
| C-M05 | D5–D8 | Lingkungan modular, bangunan, jalan, paket, penanda penerima, dan dekor minimum. | Prefab diserahkan untuk mengganti graybox; A/B memasangnya dan memeriksa ulang jalur/collider. C tidak menimpa logika atau scene integrasi tanpa handoff. | Belum dilaporkan |
| C-M06 | D7–D10 | Idle/jalan/lari, berbicara, memberi/menerima bantuan dan animasi cerita. | Preview lokal memiliki klip bersama; integrasi animasi ke gameplay perlu diuji. | Sebagian |
| C-M07 | D11 | Prefab MainMenu, musik eksplorasi, SFX tindakan utama dan pencahayaan. | Prefab dan sumber/lisensi siap; suara tidak bertumpuk saat transisi. | Belum dilaporkan |
| C-M08 | D12–D14 | Pemeriksaan visual/UI/audio pada build terintegrasi. | U19/U20 diperiksa bersama A/B: tampilan 1920×1080 dan 1280×720, fokus UI, prompt, penanda, serta audio transisi benar. | Belum dilaporkan |
| C-M09 | D15–D18 | Perbaikan keterbacaan dan performa visual berdasarkan playtest. | Masalah yang ditemukan pengguna ditutup, tampilan tidak menghambat navigasi, dan hasil pemeriksaan dicatat pada kandidat rilis. | Belum dilaporkan |
| C-M10 | D19–D21 | Kredit aset, screenshot build aktual, dan materi demo final. | Kredit sesuai aset yang benar-benar dipakai; gambar/demo cocok dengan build rilis A/B, bukan hanya render konsep. | Belum dilaporkan |

**Preview animasi C-M06:** `Unity/JejakAsa/Assets/_Project/AnimationLab/RerigLocal/RerigPreview.unity` adalah scene preview final dengan tombol **Lari** untuk 10 karakter Humanoid menggunakan satu klip Mixamo *Running* in-place yang berulang. Shift kiri/kanan menggerakkan controller gameplay lebih cepat, tetapi animasi lari belum dihubungkan ke karakter gameplay. Folder `AnimationLab/` dan sumber `Blender/` diabaikan Git, sehingga aset preview ini belum ikut push/clone dan perlu handoff terpisah sebelum integrasi A/B.

**Handoff karakter lokal:** seluruh dependensi preview final berada di `Unity/JejakAsa/Assets/_Project/AnimationLab/RerigLocal/`, termasuk `Materials/`, `Textures/`, FBX, controller dan scene. Untuk berbagi di luar Git, sertakan seluruh folder tersebut bersama semua file `.meta`, termasuk `AnimationLab.meta` dan `RerigLocal.meta`, lalu ekstrak pada path yang sama. Versi preview dan rig lama yang tidak dipakai telah dihapus dari `AnimationLab`; sumber `Blender/` dan `ArtSource/` tidak diubah.

### Titik handoff dan penerimaan bersama

- **D2:** A/B dan C menyepakati layout, skala, penempatan penanda dan kontrak logika misi.
- **D6:** C menyerahkan prefab UI awal. A/B menghubungkannya ke logika nyata. Jika visual belum final, A/B tetap membuktikan loop dengan UI sederhana yang berfungsi; tidak menunggu semua aset selesai.
- **D10–D12:** visual, animasi, UI dan audio digabungkan dengan sistem misi. Perubahan layout atau collider memerlukan uji jalur kembali.
- **D14:** alpha dan pembekuan fitur diperiksa bersama. U19/U20 hanya dicentang sesudah hasil integrasi diuji, bukan ketika prefab diserahkan.
- **D21:** kedua jalur bertemu pada build/source final yang sama. Kebutuhan kontribusi C tidak dihapus hanya karena milestone A/B sudah selesai, dan sebaliknya.
- **D22–D28:** cadangan bersama hanya untuk pengujian, perbaikan bug dan latihan presentasi.

### Pekerjaan berikutnya

1. A/B dan C meninjau **AB-D01** bersama: kontrak level, gerbang, save, pembagian file, serta layout C-D01.
2. A/B menyiapkan posko/rumah dan progres dalam graybox melalui AB-D02–AB-D03; C menyiapkan aset secara paralel setelah kebutuhan tiap paket jelas.
3. Uji manual graybox sebelumnya tetap berguna sebagai baseline; ulangi skenario yang terdampak setelah revisi dan integrasi aset. U19–U21 final tidak otomatis lulus.

**Referensi karakter dari pengguna:** [Vicky](docs/visual/asset-guides/refs/Vicky.jpg), [Jonathan](docs/visual/asset-guides/refs/Jonathan.jpg), [Ophelia](docs/visual/asset-guides/refs/Ophelia.jpg), [Preman](docs/visual/asset-guides/refs/Preman.jpg), [Mr. Deddy](docs/visual/asset-guides/refs/Mr.Deddy.jpg), [Mr. Gas Oke](<docs/visual/asset-guides/refs/Mr. Gas Oke.jpg>), [Ibu](docs/visual/asset-guides/refs/Ibu.jpg), [Ayah](docs/visual/asset-guides/refs/Ayah.jpg), [warga perempuan](docs/visual/asset-guides/refs/Warga-Female.jpg), dan [warga laki-laki](docs/visual/asset-guides/refs/Warga-Male.jpg). Gambar memperlihatkan depan, tiga-perempat, dan belakang; bukan model 3D.

**Status produksi karakter:** pengguna memilih model MC Meshy yang sudah ada. Jonathan, Ophelia, Mr. Gas Oke, Mr. Deddy, Ayah, Ibu, Preman, warga perempuan, dan warga laki-laki telah digenerate dari potongan depan referensi masing-masing. GLB sumber di bawah masih mentah; salinan ber-rig dan animasi tersedia dalam preview Unity lokal, tetapi belum diintegrasikan ke scene gameplay atau diterima sebagai aset final.

### Sembilan karakter Meshy — sumber

| Karakter | File GLB sumber | Tinggi | Triangle |
| --- | --- | ---: | ---: |
| Jonathan | [Jonathan_Original.glb](ArtSource/Characters/Jonathan_Meshy/Jonathan_Original.glb) | 1,75 m | 307.837 |
| Ophelia | [Ophelia_Original.glb](ArtSource/Characters/Ophelia_Meshy/Ophelia_Original.glb) | 1,60 m | 576.285 |
| Mr. Gas Oke | [Mr_Gas_Oke_Original.glb](ArtSource/Characters/Mr_Gas_Oke_Meshy/Mr_Gas_Oke_Original.glb) | 1,70 m | 364.347 |
| Mr. Deddy | [Mr_Deddy_Original.glb](ArtSource/Characters/Mr_Deddy_Meshy/Mr_Deddy_Original.glb) | 1,75 m | 277.207 |
| Ayah | [Ayah_Original.glb](ArtSource/Characters/Ayah_Meshy/Ayah_Original.glb) | 1,70 m | 208.318 |
| Ibu | [Ibu_Original.glb](ArtSource/Characters/Ibu_Meshy/Ibu_Original.glb) | 1,65 m | 752.454 |
| Preman | [Preman_Original.glb](ArtSource/Characters/Preman_Meshy/Preman_Original.glb) | 1,75 m | 555.115 |
| Warga perempuan | [Warga_Perempuan_Original.glb](ArtSource/Characters/Warga_Perempuan_Meshy/Warga_Perempuan_Original.glb) | 1,65 m | 385.569 |
| Warga laki-laki | [Warga_Laki_Original.glb](ArtSource/Characters/Warga_Laki_Meshy/Warga_Laki_Original.glb) | 1,75 m | 481.975 |

Setiap GLB diperiksa mempunyai mesh dan tiga gambar tekstur tertanam. Blender menampilkan peringatan sampler tekstur saat ekspor; tampilan saat reimport atau di Unity masih harus diuji. Setiap model memiliki satu UV map, belum memiliki armature, dan memiliki boundary edges; kualitas deformasi dan performa belum dibuktikan. Angka triangle tersebut tinggi untuk penggunaan bersamaan, sehingga jangan menganggap file mentah otomatis siap untuk build.

Sembilan generasi Meshy selesai dalam tiga tahap (termasuk warga laki-laki yang dialihkan ke Meshy setelah percobaan Tripo terkendala saldo kredit); saldo dan biaya aktual tidak dilaporkan tool, sehingga harus dilihat di dashboard Meshy. Salinan scene Blender terbaru dengan sembilan karakter tersedia secara lokal di `Blender/Generated_Characters_03/JejakAsa_Character_Set_03.blend`, collection `JA_Karakter_Generasi`; salinan scene sebelumnya dan `Blender/MC.blend` asli tidak ditimpa. Folder `Blender/` diabaikan Git, sedangkan GLB di `ArtSource/` berada di luar folder tersebut.

### MC Meshy — hasil dan batasan

- [GLB sumber hasil ekspor Blender](ArtSource/Characters/MC_Meshy/JejakAsa_MC_Original.glb): tinggi sekitar 1,70 m, 653.749 triangle, satu UV map dan tiga tekstur tertanam. Ekspor GLB mengeluarkan peringatan tentang sampler tekstur; periksa ulang bila menggunakan format ini di pipeline lain.
- Salinan uji memakai Decimate non-destruktif di Blender dan diekspor sebagai [FBX preview Unity](Unity/JejakAsa/Assets/_Project/Art/Characters/MC/JejakAsa_MC_Unity_Test.fbx): 32.687 triangle; tinggi terukur 1,70 m setelah koreksi skala impor. Model asli tidak dikurangi.
- [Prefab preview Unity](Unity/JejakAsa/Assets/_Project/Art/Characters/MC/MC_Meshy_Preview.prefab) memakai material URP/Lit dan base-color 2048×2048. Normal serta metallic/roughness asli tetap ada di GLB sumber, tetapi **belum dipetakan pada material preview**.
- [Screenshot Play Mode Unity](docs/visual/meshy-mc-unity-preview.png): preview dipasang sementara sebagai child Player, collider asli dipertahankan, dan tidak ada collider baru pada visual. Pada smoke test terpisah, karakter bergerak dan satu penyerahan ke warga mengubah terkirim/trust dari 0 ke 1. Scene Kampung dikembalikan bersih dan Player tersimpan tetap capsule.
- FBX **preview MC pada bagian ini** belum ber-rig atau beranimasi. Rig dan animasi terpisah sudah dicoba di `AnimationLab` lokal, tetapi belum diintegrasikan ke gameplay dan folder tersebut diabaikan Git. Sumber memiliki 50.113 boundary edges; Decimate bukan retopology dan dapat merusak UV/deformasi. Preview 32.687 triangle masih di atas target karakter awal dan belum diprofilkan.
- Tidak ada job Meshy tambahan untuk optimasi atau rigging. Verifikasi biaya sebenarnya pada dashboard Meshy; jangan menyimpan API key dalam repository. Hak penggunaan aset generasi bergantung ketentuan akun yang digunakan.

## Membuka dan menjalankan proyek

1. Clone repository ini. Di Unity Hub pilih **Add project from disk**, lalu pilih `Unity/JejakAsa`, bukan root repository atau folder `Assets`.
2. Buka menggunakan Editor **6000.3.27f1**. Tunggu import dan pemulihan package dari `Packages/` selesai; pembukaan pertama dapat memerlukan internet.
3. Untuk menguji alur lengkap, buka [`MainMenu.unity`](Unity/JejakAsa/Assets/_Project/Scenes/MainMenu.unity), tekan **Play**, lalu klik tab **Game**. Memulai langsung dari Kampung tetap berguna untuk debugging.
4. Pilih **Permainan Baru**, lalu konfirmasi. Bergerak dengan WASD atau panah; tahan Shift kiri/kanan untuk berlari.
5. Keluar dari rumah dengan E. Di posko, bicara dengan Jonathan, ambil paket bantuan dengan E, lalu gunakan gerbang untuk berangkat ke level.
6. Dekati penerima dan tekan E. Gunakan Enter, Spasi, Esc, atau tombol dialog untuk maju atau menutup sesuai jumlah baris.
7. Setelah misi berhasil, konfirmasi hasil untuk kembali ke posko, lapor kepada Jonathan, bicara dengan Ophelia, lalu pulang. Di tempat tidur rumah, simpan pada salah satu dari tiga slot atau istirahat untuk memajukan hari; penimpaan slot meminta konfirmasi.
8. Esc saat eksplorasi membuka menu ingame: Lanjutkan, Pengaturan, Muat, atau Keluar. Memuat dan keluar meminta konfirmasi. Save disimpan lokal melalui PlayerPrefs, bukan dalam repository.

### Pengujian manual U02

- Coba arah lurus, diagonal, tombol searah bersamaan, dan arah berlawanan.
- Jalan menuju sisi rumah; pemain harus tertahan. Input diagonal ke dinding harus tetap memungkinkan bergerak menyusuri sisi dinding.
- Lewati celah tengah dan gang memutar di kiri pembatas, lalu dekati ketiga penanda warga.
- Pastikan pemain tidak jatuh menembus lantai dan kamera tidak berputar mengikuti arah hadap.

Visual masih sederhana. Kamera belum memiliki penanganan occlusion bangunan atau pembatas posisi di tepi peta.

### Pengujian manual U03

1. Dekati capsule warga berwarna jingga. Dalam radius horizontal 1,8 meter muncul prompt `[E] Serahkan Bansos ...` untuk penerima yang belum dibantu; di luar jarak prompt menghilang.
2. Tekan E sekali: nama dan pesan warga muncul pada satu panel dialog. Pemain tidak berjalan selama panel terbuka.
3. Tahan E: dialog tidak terbuka berulang dan tidak berpindah ke warga lain. Tombol baru dianggap penekanan berikutnya setelah E dilepas dan ditekan kembali.
4. Tutup dengan klik Tutup, Enter, atau Esc, lalu pastikan pemain bisa berjalan lagi. E yang masih ditahan ketika menutup dialog tidak langsung membukanya kembali.
5. Ulangi pada ketiga warga. Pada misi saat ini E juga menyerahkan satu paket kepada penerima yang belum mendapat bantuan.

Pemilihan target berdasarkan jarak pada bidang XZ dan status aktif, bukan arah hadap pemain. Skenario beberapa warga berdekatan, jarak tepat di batas, dan target yang hilang diuji otomatis; tidak perlu mengubah layout utama untuk mencobanya.

### Pengujian manual pada build revisi

Build lama tidak mencerminkan revisi. Buat build baru, lalu catat langkah, hasil, serta screenshot bila ada masalah:

1. Uji menu, jeda timer, dialog dan kembali ke sesi dengan mouse serta keyboard.
2. Antar bantuan pada lima level; periksa hasil dan pergantian hari.
3. Biarkan waktu habis setelah satu penyerahan, pilih ulang misi tiga kali, dan periksa paket, penerima, timer serta progres level sebelumnya.
4. Uji save/load dan konfirmasi penggantian slot, kamera, audio serta UI pada 1920×1080 dan 1280×720.
5. Salin seluruh folder build ke komputer Windows lain dan uji tanpa Editor atau internet, termasuk keluar aplikasi.

### Audio permainan

Musik dan ambience berganti sesuai lokasi dan fase cerita. Musik mengecil saat dialog dan tampilan hasil misi. Pengaturan volume utama mencakup musik, ambience, suara dialog, dan efek. [Daftar audio yang digunakan](#audio).


### Pengujian otomatis Play Mode

Di Unity buka **Window → General → Test Runner**, pilih **PlayMode**, lalu jalankan tes terkait perubahan. Regresi GUI terarah lulus **24/24**, lalu uji dialog warga dan klik mouse lulus **2/2** setelah penambahan potret warga sementara. Hasil ini belum membuktikan build baru atau pengujian komputer kedua.

Tes mengirim input keyboard sintetis ke controller sebenarnya. Tes integrasi memuat Kampung aktual untuk menelusuri rute atau membuka dialog dan mengklik Tutup dengan input mouse. Scene percobaan dibongkar dan input fixture dipulihkan setelah selesai. Jangan menghentikan runner atau mengubah scene di tengah tes.

Jika layout berubah, tinjau waypoint pada tes rute serta buktikan semua penerima tetap dapat dijangkau. Kelulusan lama bukan bukti bahwa perubahan baru sudah aman.

## Membuat build Windows terbaru

1. Keluar dari Play Mode dan simpan scene.
2. Buka **File → Build Profiles** dan aktifkan Windows.
3. Pastikan scene aktif meliputi `MainMenu`, `Rumah`, `Posko`, `Kampung`, dan `Kampung_L2`–`Kampung_L5`; scene contoh tidak perlu diaktifkan.
4. Build ke folder baru di `Unity/JejakAsa/Builds/`, bukan ke dalam `Assets`.
5. Jalankan executable di luar Editor dan bagikan seluruh folder hasil build jika diperlukan, bukan `.exe` saja.

Folder build dan cache Unity tidak di-commit. Build yang akan dibagikan harus dibuat dari source yang sama dengan commit rilisnya.

## Struktur penting

```text
README.md                         Deskripsi dan progres aktif
Unity/JejakAsa/
  Assets/_Project/
    Scenes/Kampung.unity           Scene gameplay awal
    Scripts/                      Gerak, kamera, target NPC, dan interaksi
    Materials/                    Material graybox
    Tests/PlayMode/               Regresi gerak, misi, alur dan menu
  Assets/TextMesh Pro/             Resource font/settings/shader bawaan TMP
  Packages/                       Manifest dan lock file package
  ProjectSettings/                Konfigurasi dan versi Editor
  Builds/                         Hasil build lokal; diabaikan Git
docs/                             Acuan desain, rencana, presentasi, bukti visual
```

- [Player_Gerak](Unity/JejakAsa/Assets/_Project/Scripts/Player/Player_Gerak.cs)
- [Camera_IsometrikTetap](Unity/JejakAsa/Assets/_Project/Scripts/Camera/Camera_IsometrikTetap.cs)
- [Tes gerak/collision](Unity/JejakAsa/Assets/_Project/Tests/PlayMode/Movement/U02MovementTests.cs)
- [Tes jalur Kampung](Unity/JejakAsa/Assets/_Project/Tests/PlayMode/Movement/U02KampungRouteTests.cs)
- [Mission_PengantaranBantuan](Unity/JejakAsa/Assets/_Project/Scripts/Mission/Mission_PengantaranBantuan.cs)
- [Mission_PenerimaBantuan](Unity/JejakAsa/Assets/_Project/Scripts/Mission/Mission_PenerimaBantuan.cs)
- [Tes interaksi](Unity/JejakAsa/Assets/_Project/Tests/PlayMode/Interaction/U03InteractionTests.cs)
- [Tes dialog dan mouse di Kampung](Unity/JejakAsa/Assets/_Project/Tests/PlayMode/Interaction/U03KampungInteractionTests.cs)
- [Desain game](docs/desain-game.md)
- [Rencana kerja awal (historis)](docs/rencana-development-jejak-asa.md) dan [presentasi awal](<docs/Kelompok Jejak Asa.pptx>); cakupan gameplay mengikuti revisi pada README dan storyboard.

## Daftar aset dan sumber

Inventaris dasar **23 November 2026** mencatat dependensi delapan scene build (`MainMenu`, `Rumah`, `Posko`, `Kampung`, `Kampung_L2`–`Kampung_L5`), folder `Resources`, source Blender/GLB dan registri staging. Inventaris audio diperbarui **29 November 2026**. [Inventaris per file, sumber, status pemakaian dan SHA-256](docs/asset-inventory.csv) mencakup aset Unity dan sumber art yang tercatat.

Status `scene_dependency` berarti file direferensikan scene, termasuk dependensi objek yang mungkin nonaktif. `resources_available_dynamic_or_fallback` berarti tersedia untuk pemuatan runtime/fallback, bukan bukti selalu tampil. `editable_source_only` merupakan sumber produksi; `stored_not_found_in_scene_dependencies` merupakan file tersimpan yang tidak ditemukan pada dependensi scene saat pemeriksaan. Geometri yang dibuat langsung di scene dicatat lewat alat pembuatnya di bawah.

### Karakter 3D, rig dan animasi

Model dasar berasal dari generasi **[Meshy](https://www.meshy.ai/)** menggunakan referensi tokoh proyek. Rig/skin dan gerak memakai **[Adobe Mixamo](https://www.mixamo.com/)** dari koleksi lokal `Blender/Animation_References/`. File tekstur `*_BaseColor.jpg` diekstrak dari GLB sumber. Material URP, controller dan penempatan merupakan penataan proyek.

| Aset / peran | Sumber model lokal | Salinan Unity / status |
| --- | --- | --- |
| Vicky / pemain | [JejakAsa_MC_Original.glb](ArtSource/Characters/MC_Meshy/JejakAsa_MC_Original.glb) | `Art/Characters/P01/Vicky.fbx` dan `Vicky_BaseColor.jpg`; rumah, posko dan Level 1 |
| Ibu / Ibu Nur | [Ibu_Original.glb](ArtSource/Characters/Ibu_Meshy/Ibu_Original.glb) | `Art/Characters/P01/Ibu.fbx` dan teksturnya; rumah serta penerima Level 1 |
| Pak Jonathan | [Jonathan_Original.glb](ArtSource/Characters/Jonathan_Meshy/Jonathan_Original.glb) | `Art/Characters/PoskoP02/Jonathan.fbx` dan teksturnya |
| Ophelia | [Ophelia_Original.glb](ArtSource/Characters/Ophelia_Meshy/Ophelia_Original.glb) | `Art/Characters/PoskoP02/Ophelia.fbx` dan teksturnya |
| Bu Rina / warga perempuan | [Warga_Perempuan_Original.glb](ArtSource/Characters/Warga_Perempuan_Meshy/Warga_Perempuan_Original.glb) | `Art/Characters/PoskoP02/BuRina.fbx` dan teksturnya; model warga digunakan ulang |
| Pak Arif / warga laki-laki | [Warga_Laki_Original.glb](ArtSource/Characters/Warga_Laki_Meshy/Warga_Laki_Original.glb) | `Art/Characters/PoskoP02/PakArif.fbx` dan teksturnya |
| Preman / anak buah | [Preman_Original.glb](ArtSource/Characters/Preman_Meshy/Preman_Original.glb) | `Art/Characters/PrologueVillains/Preman.fbx` dan teksturnya; P05 dan dua penjaga Level 1 |
| Mr. Deddy | [Mr_Deddy_Original.glb](ArtSource/Characters/Mr_Deddy_Meshy/Mr_Deddy_Original.glb) | `Art/Characters/PrologueVillains/Mr_Deddy.fbx` dan teksturnya; P05 |
| Mr. Gas Oke | [Mr_Gas_Oke_Original.glb](ArtSource/Characters/Mr_Gas_Oke_Meshy/Mr_Gas_Oke_Original.glb) | `Art/Characters/PrologueVillains/Mr_Gas_Oke.fbx` dan teksturnya; P05 |
| Ayah | [Ayah_Original.glb](ArtSource/Characters/Ayah_Meshy/Ayah_Original.glb) | Source model tersimpan; tidak ditemukan sebagai model pada dependensi delapan scene. Potret Ayah tersedia terpisah |
| Preview MC lama | Source Vicky/Meshy di atas | `Art/Characters/MC/JejakAsa_MC_Unity_Test.fbx`, tekstur, material dan `MC_Meshy_Preview.prefab`; preview tersimpan, tidak ditemukan pada dependensi scene |
| Animasi idle | Mixamo; koleksi lokal `Blender/Animation_References/Mixamo/` | `Art/Characters/P01/Idle.fbx` |
| Animasi berjalan | Mixamo; rig Vicky dari koleksi lokal `Mixamo_Rerig_2026/Rigged/` | Klip Walk tertanam pada `Art/Characters/P01/Vicky.fbx` |
| Animasi lari | Mixamo / koleksi animasi lokal | `Art/Characters/P01/Run.fbx`; ID unduhan klip asal belum dicatat |
| Animasi mulai bicara | Mixamo / koleksi animasi lokal | `Art/Characters/P01/TalkStart.fbx`; ID unduhan klip asal belum dicatat |
| Controller animasi dan material karakter | Penataan proyek | `Art/Characters/P01/P01Character.controller`, material karakter di P01/PoskoP02/Prologue dan `Preman_Level1_Daylight.mat` |

Path Unity pada tabel relatif terhadap `Unity/JejakAsa/Assets/_Project/`. [FAQ Adobe](https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html) menjelaskan penggunaan karakter/animasi Mixamo secara royalty free dalam game. Ketentuan tiap hasil Meshy mengikuti akun/job pembuatannya; bukti plan/job dan izin redistribusi file mentah belum dilampirkan. Model generatif dan Mixamo tidak ditandai sebagai CC0.

### Lingkungan, tanah dan material

| Aset | Sumber / pembuat | Lokasi dan pemakaian |
| --- | --- | --- |
| Rumah dasar P01: lantai, dinding, kusen, jendela, ranjang, lemari, sofa, meja, kursi, dapur, lampu dan tanaman sederhana | Geometri asli proyek, dibentuk dari primitive Blender | [P01_Rumah_Original.blend](ArtSource/P01/P01_Rumah_Original.blend) → `Art/Environment/P01/P01_Rumah_Original.fbx`; Rumah |
| Dekorasi tambahan rumah | Props paket lokal **InteriorModular / FreeLowPolyHouseInterior**; rincian di tabel berikut | [P02_Rumah_Dressed.blend](ArtSource/P01/P02_Rumah_Dressed.blend) → `Art/Environment/P02/P02_Home_Dressing.fbx`, atlas `P02_Home_Dressing.fbm/Main_Texture.png` dan `HomeDressingAtlas.mat` |
| Rumah kampung sekitar posko, naungan, gerbang, bangku, paving, planter, pohon dan tulisan 3D | Geometri proyek melalui [build_posko.py](ArtSource/P02/build_posko.py) | [P02_Posko.blend](ArtSource/P02/P02_Posko.blend) → `Art/Environment/PoskoP02/PoskoP02.fbx`; props/atlas yang ikut tergabung tetap mengikuti sumber InteriorModular |
| Meja/kursi posko, papan pengumuman, tanaman pot dan peti bantuan | Paket lokal InteriorModular | Digabung pada `PoskoP02.fbx`; `Textures/atlas_*.png` dan material `Textures.*.mat` merupakan turunannya |
| Pohon, cabang, daun pisang, semak, bunga, rumput, batu, pondasi dan mesh tanah Rumah/Posko | Geometri dan material proyek melalui [build_landscape.py](ArtSource/P02/build_landscape.py) | [P02_Landscape.blend](ArtSource/P02/P02_Landscape.blend) → `Art/Environment/Landscape/PoskoLandscape.fbx`, `RumahLandscape.fbx`, material `Landscape_*` dan shader `PackedEarth.shader` |
| Relief lapangan, jalur tanah padat, batu pijakan dan gundukan posko | Geometri proyek melalui [build_posko_surface.py](ArtSource/P02/build_posko_surface.py) | [P02_Posko_Surface.blend](ArtSource/P02/P02_Posko_Surface.blend) → `Art/Environment/PoskoSurface/PoskoSurface.fbx` dan material `Posko_*` |
| **Brown Mud Dry**, diffuse dan normal OpenGL 2K | **Rob Tuytel / [Poly Haven](https://polyhaven.com/a/brown_mud_dry)** — [CC0](https://polyhaven.com/license) | `Landscape/brown_mud_dry_diff_2k.jpg` dan `PoskoSurface/brown_mud_dry_nor_gl_2k.jpg`; tanah Rumah/Posko |
| **Ground025**, color, normal OpenGL dan roughness 2K | **Lennart Demes / [ambientCG](https://ambientcg.com/view?id=Ground025)** — [CC0-1.0](https://docs.ambientcg.com/license/) | `Level1Puddles/Ground025_Color.jpg`, `Ground025_NormalGL.jpg`, `Ground025_MetallicSmoothness.png`; roughness dikemas menjadi alpha smoothness. [Registri dan hash sumber](ArtSource/Level1/puddle-source.json) |
| **Park Dirt**, diffuse dan normal OpenGL 1K | **Christopher Melani / [Poly Haven](https://polyhaven.com/a/park_dirt)** — [CC0](https://polyhaven.com/license) | `KampungFinishing/Textures/park_dirt_*.jpg`, `Tanah_Padat.mat`, dan `Tanah_dan_Rumput.mat`. Dipakai untuk tanah dan gang samping Level 1–5. |
| **Herringbone Concrete Tile 03**, diffuse dan normal OpenGL 1K | **Charlotte Baglioni / [Poly Haven](https://polyhaven.com/a/herringbone_concrete_tile_03)** — [CC0](https://polyhaven.com/license) | `KampungFinishing/Textures/herringbone_concrete_tile_03_*.jpg` dan `Paving_Beton.mat`. Dipakai untuk jalan masuk dan beberapa lintasan Level 1–5. |
| **Leafy Grass**, diffuse 1K | **Charlotte Baglioni / [Poly Haven](https://polyhaven.com/a/leafy_grass)** — [CC0](https://polyhaven.com/license) | `KampungFinishing/Textures/leafy_grass_diff_1k.jpg` dan `Tanah_dan_Rumput.mat`. Tekstur dasar rumput di luar pagar dan petak hijau di halaman Level 1–5. |
| Permukaan jalur, semak, rumpun rumput, bangku, jemuran, pot, dan kotak peralatan | Geometri proyek melalui [Editor_Kampung_Finishing.cs](Unity/JejakAsa/Assets/_Project/Editor/Levels/Editor_Kampung_Finishing.cs). Memakai ulang material rumput dan daun Landscape serta kayu dan terakota Posko P02. | `KampungFinishing/Jalur_Level_*.asset`, `Semak_Luar_Level_*.asset`, `Rumput_Level_*.asset`, `Kain_*.mat`, dan root `Kampung_DetailLingkungan`. [Inventaris file dan SHA-256](docs/asset-inventory.csv) |
| Profil pencahayaan dan lampu fase waktu | Profil Unity dan geometri tiang lampu proyek melalui [Editor_Suasana_Waktu.cs](Unity/JejakAsa/Assets/_Project/Editor/Story/Editor_Suasana_Waktu.cs) | [Profil_Suasana_Waktu.asset](Unity/JejakAsa/Assets/_Project/Art/Environment/Landscape/Profil_Suasana_Waktu.asset) dapat disunting dari Inspector. Dipakai di Rumah, Posko, dan Kampung Level 1–5. |
| Bentuk tiga genangan, tepian lumpur, permukaan air, riak dan pagar rute Level 1 | Geometri proyek melalui [Editor_Level1_RuteDanRintangan.cs](Unity/JejakAsa/Assets/_Project/Editor/Levels/Editor_Level1_RuteDanRintangan.cs) | Dua belas mesh `Genangan_*.asset` serta material `Puddle_*`/`Route_*` di `Art/Environment/Level1Puddles/`; material papan `Route_Sign*` masih tersimpan tetapi papan telah dihapus dari map |
| Rumah, atap genteng, pagar, tiang, jalan dan dekorasi Level 1 | Geometri Unity proyek melalui [Editor_Level1_VisualLingkungan.cs](Unity/JejakAsa/Assets/_Project/Editor/Levels/Editor_Level1_VisualLingkungan.cs); beberapa mesh pohon/planter memakai hasil `build_posko.py` | Tersimpan dalam `Kampung.unity`; mempertahankan rute dan collider gameplay |
| Gang villain, ruangan Gas Oke, meja, peta rute dan daftar warga P03–P05 | Geometri/material Unity proyek melalui [Editor_P03P05_IntegrasiStory.cs](Unity/JejakAsa/Assets/_Project/Editor/Story/Editor_P03P05_IntegrasiStory.cs) | Root `P03-P05_PrologPosko` pada Posko; material `Threat_*`, `Register_*` dan material karakter di `Art/Environment/Prologue/` |
| Map graybox Level 2–5, lantai, jalan, dinding dan capsule karakter | Primitive Unity dan material warna proyek | Tersimpan dalam `Scenes/Kampung_L2`–`Kampung_L5`; material `Materials/Graybox_Citizen`, `Graybox_Encounter`, `Graybox_Ground`, `Graybox_House`, `Graybox_Player`, `Graybox_Road`, `Graybox_Wall` serta `Level1_WaterPuddle` dicatat per file/status pada CSV |
| Lantai, bangunan, pembatas dan capsule graybox; material air lama | Primitive Unity dan material proyek | Lima map Kampung; `Materials/Graybox_Citizen`, `Graybox_Encounter`, `Graybox_Ground`, `Graybox_House`, `Graybox_Player`, `Graybox_Road`, `Graybox_Wall` dan `Level1_WaterPuddle.mat` |

Material warna, variasi material dan atlas bukan paket aset baru. Sumber tekstur/model asalnya tetap berlaku. Geometri asli proyek belum diberi lisensi publik tersendiri melalui README ini.

### Rincian props dari katalog InteriorModular

Sumber lokal tercatat pada properti `source_asset` di Blender dan `source_path` pada katalog `Blender/AssetLibrary_Staging/JejakAsa_Environment_Catalog.blend`. Berkas sumber berada di `Blender/AssetLibrary_Staging/InteriorModular/`. Arsip lokal bernama `FreeLowPolyHouseInterior_Obj.rar` dan `FreeLowPolyHouseInterior_Tex.rar`.

| Props yang dipakai | Nama model sumber | Pemakaian |
| --- | --- | --- |
| Rak buku | `SM_Shelf_Book_Taller_1_01` | Rumah: `P02_Bookcase` |
| Meja belajar | `SM_Desk_1_01` | Rumah: `P02_Study_Desk` |
| Kursi belajar | `SM_Chair_Office_1_06` | Rumah: `P02_Study_Chair` |
| Rak sepatu | `SM_Shoes_Furniture_1_03` | Rumah: `P02_Shoe_Rack` |
| Sandal | `SM_Sandal_Double_1_02` | Rumah: `P02_Slippers` |
| Gantungan pakaian | `SM_Coat_Hanger_1_01` | Rumah: `P02_Coat_Stand` |
| Kipas berdiri | `SM_Fan_Standing_1_01` | Rumah: `P02_Living_Fan` |
| Tanaman pot | `SM_Plant_02` | Rumah dan tiga pot posko |
| Keranjang kamar | `SM_Basket_Laundry_1_04` | Rumah: `P02_Bedroom_Basket` |
| Teko | `SM_Tea_Pot_02` | Rumah: `P02_Table_Tea` |
| Mug | `SM_Coffee_Mug_04` | Dua mug meja makan dan satu mug meja tamu |
| Keranjang buah | `SM_Fruit_Basket_01` | Rumah: `P02_Kitchen_Fruit` |
| Panci | `SM_Pan_02` | Rumah: `P02_Stove_Pan` |
| Tanaman kecil | `SM_Plant_Small_02` | Rumah: `P02_Kitchen_Herb` |
| Buku terbuka | `SM_Book_Open_1_01` | Rumah: `P02_Coffee_Book` |
| Meja posko | `SM_Table_Dinning_1_06` | Posko: `P02_Community_Desk` |
| Kursi posko | `SM_Chair_Dining_1_01` | Posko: `P02_Desk_Chair` |
| Papan pengumuman | `SM_White_board_1_01` | Posko: `P02_Notice_Board` |
| Peti bantuan | `SM_Box_Closed_1_01` | Posko: empat peti bantuan |

**Asal penerbit/lisensi paket ini belum terverifikasi.** Ada [halaman CGTrader dengan nama paket yang sama](https://www.cgtrader.com/free-3d-models/interior/house-interior/free-low-poly-house-interior), diterbitkan akun lonemesh, tetapi kecocokan file dan penerbit asal belum terbukti. Tautan tersebut merupakan petunjuk penelusuran, bukan penetapan sumber asli. Salinan lokal belum menyertakan bukti lisensi yang ditemukan dalam pemeriksaan ini; label “free” tidak dipakai sebagai pengganti lisensi.

### GUI, logo, gambar latar dan potret

Path pada tabel relatif terhadap `Unity/JejakAsa/Assets/_Project/`. Nama `.png` yang dikelompokkan tetap mempunyai entri individual di CSV.

| Aset / nama file | Sumber dan pemakaian |
| --- | --- |
| `UI/MenuUtama/latar_menu.jpg` | Ilustrasi grafis asli 1920 × 1080 untuk MainMenu, dengan paket bantuan, motif rute, dan palet warna Jejak Asa |
| `UI/MenuUtama/logo_pixel.png` | Logo menu kontribusi tim/pengguna yang terikat pada MainMenu. Tautan publik, pembuat gambar asli dan lisensi belum dicatat |
| `UI/AnimeRounded.png` | Gambar UI proyek yang masih tersimpan; tidak ditemukan pada dependensi scene |
| `Resources/JejakAsaUI/MenuBackground.jpg` | Latar menu dari aset/referensi yang sudah disediakan untuk proyek; dipakai jalur menu OnGUI. Sumber eksternal asli belum tercatat |
| `Hybrid/kartu`, `pita_gelap`, `lencana`, `berlian` | Set GUI hybrid kontribusi tim/proyek; panel dialog, menu, label dan aksen. Pembuat individual/link publik belum dicatat |
| `Hybrid/tombol_krem`, `tombol_teal`, `tombol_tekan`, `tombol_abu`, `tombol_bata`, `tombol_e` | Set tombol dan prompt E GUI hybrid; sumber sama dengan set hybrid |
| `Hybrid/ikon_awas`, `ikon_balik`, `ikon_gear`, `ikon_hati`, `ikon_kunci`, `ikon_lanjut`, `ikon_layar`, `ikon_muat`, `ikon_paket`, `ikon_pintu`, `ikon_play`, `ikon_timer` | Dua belas ikon set hybrid; sumber sama dengan set hybrid |
| `Generated/JejakAsaLogo`, `InteractionKeyE`, `JournalPanel`, `MissionReport`, `PaperButton`, `VolunteerButton`, `VolunteerDialogPanel` | Aset dari sesi desain GUI proyek sebelumnya; beberapa dipakai jalur menu/hasil atau tetap tersedia di Resources. Tidak ada tautan katalog publik atau catatan job/prompt yang tersimpan |
| `Generated/Portraits/Vicky`, `Ibu`, `Ayah`, `Jonathan`, `Ophelia`, `Preman`, `Deddy`, `GasOke`, `WargaLaki`, `WargaPerempuan` | Sepuluh potret dari pengerjaan desain/generasi potret proyek; dipilih sesuai pembicara dialog. Catatan job/prompt dan penerbit eksternal tidak tersedia |
| `Portraits/Vicky`, `Ibu`, `Ayah`, `Jonathan`, `Ophelia`, `Preman`, `Deddy`, `GasOke`, `WargaLaki`, `WargaPerempuan` | Sepuluh potret versi sebelumnya, dipertahankan sebagai fallback ketika versi Generated tidak ditemukan |
| `Clipboard`, `DialogPanel`, `TitleBoard`, `MenuButton`, `MenuButtonSelected`, `MissionNote`, `NameRibbon`, `ObjectivePanel` | Delapan gambar GUI versi awal di akar `Resources/JejakAsaUI/`; masih tersedia pada Resources, bukan klaim semuanya tampil dalam GUI hybrid terbaru |
| Bentuk panel, tekstur rounded dan font atlas yang dibuat saat runtime | Dibuat kode proyek pada `UI_TemaVisual.cs` dan `UI_DialogDanPotret.cs`; tidak diunduh sebagai paket gambar terpisah |

Set hybrid dan gambar kiriman tidak diberi label CC0 tanpa bukti. Kontribusi integrasi UI tidak otomatis berarti pembuat integrasi adalah ilustrator setiap gambar sumber.

### Font

| Font / file | Sumber | Pemakaian dan lisensi lokal |
| --- | --- | --- |
| Sniglet Regular — `Sniglet-Regular.ttf` | [Google Fonts / Sniglet](https://github.com/google/fonts/tree/main/ofl/sniglet) | Font isi GUI hybrid; [OFL-Sniglet.txt](Unity/JejakAsa/Assets/_Project/Resources/JejakAsaUI/Hybrid/Font/OFL-Sniglet.txt), SIL OFL 1.1 |
| Lilita One — `LilitaOne-Regular.ttf` | [Google Fonts / Lilita One](https://github.com/google/fonts/tree/main/ofl/lilitaone) | Font judul GUI hybrid; [OFL-LilitaOne.txt](Unity/JejakAsa/Assets/_Project/Resources/JejakAsaUI/Hybrid/Font/OFL-LilitaOne.txt), SIL OFL 1.1 |
| Nunito — `Nunito-SemiBold.ttf`, `Nunito-Variable.ttf` | [The Nunito Project / Google Fonts](https://github.com/google/fonts/tree/main/ofl/nunito) | Semibold sebagai fallback isi; variable merupakan sumber font tersimpan; [OFL.txt](Unity/JejakAsa/Assets/_Project/Resources/JejakAsaUI/Fonts/OFL.txt), SIL OFL 1.1 |
| Bree Serif — `BreeSerif-Regular.ttf` | [TypeTogether / Google Fonts](https://github.com/google/fonts/tree/main/ofl/breeserif) | Fallback judul; [BreeSerif-OFL.txt](Unity/JejakAsa/Assets/_Project/Resources/JejakAsaUI/Fonts/BreeSerif-OFL.txt), SIL OFL 1.1 |
| Liberation Sans — `LiberationSans.ttf`, aset/material SDF | [Liberation Fonts](https://github.com/liberationfonts/liberation-fonts), dibundel TMP Essential Resources | Font default TextMeshPro; [LiberationSans - OFL.txt](<Unity/JejakAsa/Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt>), SIL OFL 1.1 |

Pertahankan file lisensi dan pemberitahuan hak cipta font ketika membagikan source/build. Shader, material SDF, style sheet, line-breaking rules dan TMP Settings dalam `Assets/TextMesh Pro` berasal dari **TMP Essential Resources** bawaan package Unity. Sprite/atlas **EmojiOne** juga ikut bundel sebagai default resource TMP; [pemberitahuan sumber bawaan](<Unity/JejakAsa/Assets/TextMesh Pro/Sprites/EmojiOne Attribution.txt>) tersedia, tetapi versi/lisensi artwork spesifik belum diidentifikasi. Keberadaannya sebagai dependensi pengaturan tidak berarti emoji dipakai pada dialog game.

### Audio

Seluruh audio aktif di `Assets/_Project/Resources/AudioJejakAsa` dibuat khusus untuk Jejak Asa melalui sintesis lokal. Komposisi, bunyi instrumen, suku kata dan efek berasal dari generator proyek tanpa sampel atau rekaman eksternal. [Sumber generator](ArtSource/Audio/compose_jejak_asa.py) · [Inventaris 40 berkas audio aktif beserta SHA-256](docs/asset-inventory.csv).

| Berkas aktif | Jenis | Pemakaian |
| --- | --- | --- |
| `Musik/LampuTeras.wav` | Musik | Menu utama dan Rumah pada pagi hari |
| `Musik/MejaPosko.wav` | Musik | Briefing, aktivitas dan laporan di Posko |
| `Musik/MenyusuriGang.wav` | Musik | Misi di wilayah 1, 2, 3 dan 5 |
| `Musik/GangSelepasSenja.wav` | Musik | Wilayah 4 dan Rumah malam |
| `Musik/DiBalikGang.wav` | Musik | Adegan ancaman P05 |
| `Musik/SetelahPamit.wav` | Musik | Penutup cerita |
| `Suasana/GangSiang.wav`, `Suasana/GangMalam.wav` | Ambience | Udara dan burung pada siang hari, udara dan serangga pada malam hari |
| `Dialog/Vicky1–3.wav`, `Dialog/Ophelia1–3.wav`, `Dialog/Ibu1–3.wav`, `Dialog/Jonathan1–3.wav`, `Dialog/Warga1–3.wav`, `Dialog/Preman1–3.wav` | Suara dialog | Enam profil suku kata pendek yang mengikuti teks berjalan. Tiap profil punya tiga variasi |
| `Efek/PilihMenu.wav`, `Efek/Konfirmasi.wav` | Efek | Sorotan dan pilihan menu |
| `Efek/Langkah1–3.wav`, `Efek/Ciprat1–3.wav` | Efek | Langkah di permukaan kering dan genangan |
| `Efek/AmbilPaket.wav`, `Efek/PaketDiserahkan.wav`, `Efek/Bahaya.wav` | Efek | Pengambilan paket, penyerahan bantuan dan penalti |
| `Efek/MisiBerhasil.wav`, `Efek/MisiBerakhir.wav`, `Efek/HariBaru.wav` | Efek | Hasil sukses, gagal atau parsial, dan pergantian hari |

`Audio/LoopTown.ogg` (Fupi, CC0), `Audio/UrbanBattle.ogg` (MintoDog, CC0), dan `Audio/Prologue/UnderWatch.wav` (sintesis proyek) tersimpan sebagai arsip. [Loop Town](https://opengameart.org/content/loop-town) · [Urban Battle](https://opengameart.org/content/urban-battle) · [Sumber UnderWatch](ArtSource/P03P05/prepare_assets.py).

### Library lokal dan kelengkapan sumber

Folder `Blender/`, `AnimationLab/` dan proyek referensi `JejakAsaMenus/` diabaikan Git. Salinan FBX/tekstur/material runtime berada di `Unity/JejakAsa/Assets/_Project/`; source `.blend`/`.glb` terlacak berada di `ArtSource/`. Jangan menganggap katalog lokal ikut clone hanya karena asetnya terdaftar di Blender.

Paket `House20`, `HousePoly`, `InteriorOBJ`, `ForestPack`, `ForestTerrain`, `UrbanCity`, `SuburbanHouses`, library animasi KayKit dan Quaternius berada di staging/referensi lokal; **tidak ditetapkan sebagai sumber aset aktif** pada pemeriksaan ini. Paket [Suburban Houses — Kenney](https://poly.pizza/bundle/Suburban-Houses-Pack-dZQwy8vcDv) memiliki catatan sumber CC0, tetapi tidak ditemukan sebagai ekspor pada dependensi scene saat ini. Lisensi/status paket staging lain tetap mengikuti catatan masing-masing.

Sumber yang masih perlu dilengkapi adalah penerbit/lisensi props InteriorModular, asal asli gambar menu dan set UI kiriman, bukti akun/job model Meshy, serta versi/lisensi artwork EmojiOne bawaan. Inventaris ini mencatat kekurangan tersebut secara terbuka dan **bukan** penetapan lisensi untuk seluruh repository maupun pernyataan bahwa seluruh aset mentah bebas didistribusikan ulang. Paket engine/tool seperti URP, Input System, uGUI/TMP dan MCP dicatat terpisah dalam [manifest package](Unity/JejakAsa/Packages/manifest.json).

## Aturan kolaborasi dan pembaruan tracker

- Pull sebelum mengedit; satu pemilik per scene/file. A/B membagi tugas dengan jelas meskipun saling membantu. C menyerahkan prefab visual/UI kepada pemilik scene integrasi.
- Commit `Assets` beserta `.meta`, `Packages`, dan `ProjectSettings`. Jangan commit `Library`, `Temp`, cache, kredensial, atau hasil build. Jangan mengabaikan seluruh file `.meta`.
- Update checkbox di README hanya setelah implementasi dan skenario terkait terbukti. Sebutkan apakah bukti berasal dari laporan anggota, tes Editor, atau build; jangan menyamakan ketiganya.
- Ketika perubahan mematahkan kriteria yang sebelumnya lulus, buka kembali status terkait sampai diperbaiki dan diuji. Gambar konsep, prefab kosong, atau tombol tanpa efek bukan fitur selesai.
- Catat batas yang belum diuji, terutama build terbaru, komputer kedua, aset/lisensi, dan kontribusi C yang belum dikonfirmasi. Jangan menetapkan nama atau persentase progres tanpa bukti.
- MCP for Unity dipakai untuk otomasi Editor lokal, bukan backend game. Jika digunakan, server tetap di localhost dan scene disimpan sebelum perubahan; jangan membuka endpoint ke internet.
