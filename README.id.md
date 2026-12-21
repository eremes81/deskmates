# 작은 작업실 · DeskMates 0.3.7

**🌐 Bahasa:** [한국어 — Asli](README.md) · [English](README.en.md) · [日本語](README.ja.md) · [ไทย](README.th.md) · **Bahasa Indonesia** · [简体中文](README.zh-Hans.md) · [繁體中文](README.zh-Hant.md)

<!-- translator-note -->
> **Catatan penerjemah** — Panduan ini diterjemahkan dari [README.md](README.md) berbahasa Korea dengan bantuan AI. Naskah asli berbahasa Korea tetap tersimpan di repositori ini, dan kode, jalur (*path*), serta angka tidak diubah.
>
> - **Tentang tangkapan layar.** Gambar widget di halaman ini menampilkan antarmuka berbahasa Korea. Aplikasi tampil dalam bahasa yang Anda pilih saat instalasi, dan label yang dikutip di halaman ini adalah label versi bahasa Indonesia. “작은 작업실” adalah nama aplikasi dalam bahasa Korea, artinya “Ruang Kerja Kecil”.
> - Jika halaman ini berbeda dengan naskah asli berbahasa Korea, ikuti naskah asli berbahasa Korea.
<!-- /translator-note -->

![Layar DeskMates](docs/screenshot.png)

**Unduh:** Ambil `DeskMates-Setup-0.3.7.exe` dari [Releases](https://github.com/eremes81/deskmates/releases), lalu jalankan. Aplikasi ini berjalan di Windows 10 · 11 (.NET Framework 4.x sudah tersedia bawaan).

**📚 Buku penulis:** [*AI Workflow for Game Designers*](https://www.amazon.com/dp/B0H421TWBM) (Amazon Kindle, edisi bahasa Inggris) · [『직장인을 위한 AI 업무 설계의 기술』](https://www.yes24.com/product/goods/196815993) (Hanbit Media, YES24, bahasa Korea). Rinciannya ada di “Buku penulis” di bawah.

Widget Windows yang menampilkan status sesi Claude Code dan Codex sebagai karakter SD yang duduk di meja. Saat sesi bekerja, karakternya menatap laptop; saat selesai, ia mengangkat tangan; saat beristirahat, ia memejamkan mata. Saat Claude Code bertanya apakah boleh memakai alat, ia mengangkat dokumen dan melambaikannya. Berangkat dari prototipe pertama 0.1 yang dibuat dengan Codex, ada sembilan hal yang diubah. 0.2 mencakup tiga hal pertama, 0.3 menambahkan 12 karakter serta penempatan acak, 0.3.1 menambahkan pilihan bahasa, 0.3.2 menambahkan pose minta izin, 0.3.6 menambahkan sesi mengobrol, dan 0.3.7 menambahkan 20 karakter, baris meja tambahan, serta pembersihan sesi Codex yang sudah selesai. 0.3.3 memperbaiki tampilan sesi latar belakang Claude Code yang keliru.

| Perubahan | Isi |
| --- | --- |
| Aplikasi yang dapat diinstal | Cukup satu file `dist\DeskMates-Setup-0.3.7.exe` untuk menginstal. Gambar sudah tertanam di dalam file program, jadi folder `assets` tidak diperlukan. |
| Seret tepi kiri atau kanan untuk mengatur jumlah kursi | Seret tepi kiri atau kanan jendela untuk menambah atau mengurangi meja satu per satu. Minimal 3, maksimal sebanyak yang muat di lebar layar (8 di Full HD, 10 di tampilan kecil). Batas 12 yang berlaku sampai 0.3.6 dihapus di 0.3.7. `Ctrl` + `+` / `-` juga bisa dipakai. |
| Klik untuk pindah ke sesi | Di “Sesi nyata”, klik karakter untuk pindah ke sesinya. Rinciannya ada di tabel di bawah. |
| 20 karakter · penempatan acak (0.3 · 0.3.7) | 0.3 menambah dari 4 menjadi 12, dan 0.3.7 menambahkan 8 karakter perempuan menjadi 20. Saat sesi baru muncul, satu karakter dipilih secara acak dari karakter yang sedang tidak tampil di layar. Karakter hanya berulang jika ke-20 karakter sudah terpakai semua, dan karakter yang sudah dipilih tetap sama selama aplikasi berjalan. “Pratinjau” juga diacak ulang setiap kali dinyalakan. Catatan pembuatan gambarnya ada di `ART_PROMPTS.md`. |
| Pilihan bahasa (0.3.1) | Pilih salah satu dari 7 bahasa (한국어 · English · 日本語 · ไทย · Bahasa Indonesia · 简体中文 · 繁體中文) saat instalasi. Awalnya bahasa tampilan Windows yang terpilih. Setelah terinstal, klik kanan jendela → “Bahasa (Language)” untuk menggantinya. Nama di menu Start juga mengikuti bahasa: “작은 작업실” untuk bahasa Korea, “DeskMates” untuk semua bahasa lain. |
| Pose minta izin (0.3.2) | Saat Claude Code membuka jendela izin yang menanyakan boleh tidaknya memakai alat, karakter sesi itu mengangkat dokumen dengan kedua tangan dan melambaikannya, dan balon kata berubah menjadi “Minta izin”. Untuk jendela pertanyaan, karakter mengangkat tangan dengan tanda “?”. Kedua status ini duduk di kursi depan, mendahului sesi lain. |
| Sesi mengobrol (0.3.6) | Saat sesi Claude Code saling berkirim pesan, atau sesi Claude menyerahkan pekerjaan ke Codex (`codex exec`), kedua karakter saling menoleh dan mengobrol, dengan gelembung “…” di samping kepala. Gelembung statusnya diberi garis tepi oranye dan dihubungkan dengan garis putus-putus oranye. Ini bertahan 2 menit setelah pesan terakhir (untuk pekerjaan yang diserahkan, selama dikerjakan), dan pose minta izin · menunggu jawaban tetap didahulukan. |
| Baris meja tambahan (0.3.7) | Jika sesi tidak muat dalam satu baris, meja bertambah satu baris. Jendela membesar ke atas dengan tepi bawah tetap di tempatnya, lalu mengecil lagi saat sesi berkurang. Bawaannya paling banyak 2 baris; seret tepi atas atau bawah jendela untuk mengatur jumlah baris terbanyak (1 ~ 6 baris, sampai setinggi layar). Jika diatur 1 baris, tampilan berganti halaman seperti 0.3.6. Jika dua meja yang mengobrol duduk di baris berbeda, keduanya saling menoleh tanpa garis putus-putus oranye. |
| Bersihkan sesi Codex yang selesai (0.3.7) | Jika ada sesi Codex yang sudah selesai dan berstatus “Siaga”, dua tombol muncul di sebelah kanan jumlah sesi. “Hapus dari daftar” (oranye) hanya mengeluarkannya dari daftar widget; catatan Codex tetap ada, dan sesi yang bekerja lagi akan duduk kembali. “Tutup sesinya juga” (merah) mengeluarkannya dari daftar sekaligus mengarsipkannya di Codex dengan perintah arsip milik Codex sendiri (`codex archive`). Untuk membatalkan, gunakan `codex unarchive <세션 번호>`. Jika jendela terlalu sempit untuk tombolnya, menu klik kanan melakukan hal yang sama. |

## Tampilan

Semua tangkapan layar widget diambil di “Pratinjau” (dengan sesi contoh). Di “Sesi nyata”, sesi Claude Code · Codex yang sedang terbuka akan duduk di kursi-kursi ini.

| Tampilan kecil | Lebar 3 kursi · ganti halaman |
| --- | --- |
| ![Tampilan kecil](docs/screenshot-compact.png) | ![Lebar 3 kursi](docs/screenshot-3desks.png) |

Baris meja tambahan (6 sesi di 4 meja, 0.3.7):

![Dua baris](docs/screenshot-2rows.png)

20 karakter dan tujuh selnya (bekerja · mengangkat tangan saat selesai · beristirahat · dua adegan minta izin · mengobrol menoleh ke kiri · ke kanan):

![20 karakter](docs/characters.png)

Pose minta izin berganti antara dua adegan setiap 0.54 detik:

![Minta izin](docs/permission.gif)

Dua sesi mengobrol (meja 5 · 6 di pratinjau gerakan):

![Sesi mengobrol](docs/talk.png)

Jendela instalasi (pilih bahasa di bagian atas):

![Jendela instalasi](docs/setup-id.png)

## Instal dan hapus instalan

- Jalankan `DeskMates-Setup-0.3.7.exe` lalu tekan “Instal”. Aplikasi diinstal hanya untuk akun pengguna ini, tanpa hak administrator.
  - Pilih bahasa di bagian atas. Jendela instalasi langsung berganti ke bahasa itu, dan widget juga terbuka dalam bahasa tersebut.
  - Lokasi instalasi: `%LOCALAPPDATA%\Programs\DeskMates`
  - Pintasan menu Start “DeskMates” (dalam bahasa Korea “작은 작업실”) selalu dibuat. Pintasan desktop dan “Jalankan otomatis saat Windows dimulai” bisa dipilih.
  - Jika DeskMates (termasuk versi sebelumnya) sedang berjalan, penginstal bertanya dulu apakah ingin menutupnya. Dua versi tidak pernah berjalan bersamaan.
- Hapus instalan: Pengaturan Windows → Aplikasi → Aplikasi yang diinstal → “DeskMates” (dalam bahasa Korea “작은 작업실 (DeskMates)”) → Hapus instalan. Pintasan, folder program, dan pengaturan (`HKCU\Software\DeskMates`) dihapus semuanya.
- Jika versi sebelumnya sudah terinstal, penginstal menimpa folder yang sama dan meningkatkannya ke 0.3.7. Instal ulang juga menimpa, dan pilihan pintasan desktop · jalankan otomatis memakai keadaan saat ini sebagai nilai bawaan.
- File program tidak ditandatangani, jadi Windows SmartScreen bisa memberi peringatan untuk file yang diterima lewat internet atau aplikasi pesan. Lanjutkan dengan “Info selengkapnya → Tetap jalankan”.

## Klik membawa ke mana?

| Sesi | Tindakan |
| --- | --- |
| Claude Code · Windows Terminal | Membawa jendela terminal itu ke depan dan memilih tab yang judulnya cocok dengan nama sesi. |
| Claude Code · VS Code · Cursor | Membawa jendela editor yang menjalankan sesi itu ke depan. Jika ada beberapa jendela, dipilih jendela yang judulnya memuat nama folder kerja. |
| Aplikasi desktop Claude | Membawa jendela aplikasi Claude ke depan. |
| Claude Code · sesi latar belakang (0.3.4) | Sesi ini tidak punya jendela, jadi dibuka di tab terminal baru dengan `claude attach <작업 번호>`. Judul tabnya “judul sesi · nomor tugas”. Jika sudah ada terminal yang membuka sesi itu, widget pindah ke tab tersebut alih-alih membuka yang baru. |
| Codex | Membuka utas itu di aplikasi desktop Codex dengan `codex://threads/<스레드 번호>`. Jika aplikasinya tertutup, aplikasi dijalankan dulu lalu utasnya dibuka. |

Hasilnya tampil di panel bawah (di tampilan kecil, di tempat jumlah sesi di bagian atas) selama 6 detik. Jika jendela tidak ditemukan, widget tidak berpindah dan menampilkan folder kerjanya. Dengan papan ketik, pilih dengan `←` / `→` (juga `↑` / `↓` jika ada beberapa baris) dan pindah dengan `Enter`. Di “Pratinjau”, klik hanya mengubah pose tanpa berpindah.

## Pengaturan yang diingat

Jumlah kursi, jumlah baris terbanyak, sesi yang dihapus dari daftar, posisi jendela, tampilan kecil, “Di atas”, dan bahasa disimpan di `HKCU\Software\DeskMates` dan dipulihkan apa adanya saat aplikasi dibuka berikutnya. Jika posisi yang disimpan berada di luar monitor yang sedang terhubung, jendela dipindahkan ke kanan bawah. Jika aplikasi dijalankan lagi dari menu Start saat sudah berjalan, aplikasi tidak dibuka baru, melainkan jendela yang sedang tampil dibawa ke depan.

## Cakupan deteksi sebenarnya

| Sasaran | Data yang dibaca | Status yang dapat ditampilkan |
| --- | --- | --- |
| Claude Code | `~/.claude/sessions/*.json`, log proyek sesi tersebut | Mencocokkan proses yang sedang berjalan dengan waktu mulainya, lalu menampilkan bekerja / selesai / menunggu. Sejak 0.3.2, jendela izin ditampilkan sebagai “Minta izin” dan jendela pertanyaan sebagai “Butuh input”. Sejak 0.3.3, sesi yang dipindahkan ke latar belakang digabung dalam satu meja dengan terminal asalnya (status dari tugas latar belakang, klik membuka tab terminal asal), dan proses kosong yang disiapkan untuk tugas berikutnya tidak dihitung. Mulai 0.3.4, sesi latar belakang yang tidak sedang dibuka siapa pun (`unwatched`) meninggalkan mejanya selama menunggu, lalu duduk lagi saat bekerja atau ada permintaan izin · pertanyaan (tepat setelah selesai, sesi tetap tampil mengangkat tangan selama 3 menit). Mulai 0.3.5, keadaan ketika Claude sudah selesai membalas tetapi perintah latar belakang yang dijalankannya masih berjalan (`shell`) dianggap sedang bekerja (Claude melanjutkan setelah perintah selesai). Mulai 0.3.6, dua meja yang sedang mengobrol dicari dari lawan dan waktu pesan antarsesi (isi pesan tidak dibaca), serta dari waktu sesi Claude menjalankan perintah penyerahan kerja ke Codex dan waktu mulai sesi tersebut (`source: exec`). |
| Codex | `~/.codex/sessions/**/*.jsonl`, `session_index.jsonl` | Membaca mulai tugas / selesai / dihentikan / permintaan masukan dari paling banyak 48 log yang berubah dalam 48 jam terakhir. |

Widget ini hanya membaca file lokal, tidak mengirim apa pun lewat jaringan, dan tidak mengubah pengaturan maupun log Claude · Codex. Fitur pindah pun hanya membawa jendela ke depan, membuka alamat Codex, atau membuka sesi latar belakang dengan `claude attach`, dan tidak pernah mengirim masukan ke sesi. Satu-satunya pengecualian adalah “Tutup sesinya juga” di 0.3.7, yang menjalankan perintah arsip milik Codex sendiri (`codex archive`); aplikasi ini tidak pernah memindahkan atau mengubah file Codex sendiri. Permintaan persetujuan dari Codex belum dideteksi.

## File dan pengembangan

- `src/Monitor.cs`: penentuan status dan pengumpulan log hanya-baca. Versi 0.2 menambahkan nomor proses · nama sesi · lokasi peluncuran sesi Claude. Versi 0.3.2 menambahkan permintaan izin dan pertanyaan dari Claude. Versi 0.3.3 menambahkan penggabungan sesi latar belakang Claude.
- `src/Window.cs`: layar widget. Seret kedua tepi (dipaskan per meja dengan pesan jendela `WM_NCHITTEST` · `WM_SIZING`), seret tepi atas · bawah dari 0.3.7 (dipaskan per baris) dan tata letak beberapa baris, penyambungan latar hutan yang dicerminkan kiri-kanan, klik untuk pindah, uji jendela (`--ui-test`).
- `src/Navigator.cs`: mencari jendela sesi lalu pindah ke sana, dengan urutan jendela pemilik konsol → jendela proses induk → jendela terminal yang judulnya cocok. Versi 0.3.4 menambahkan cara membuka sesi latar belakang yang tidak punya jendela dengan `claude attach`.
- `src/Settings.cs`: menyimpan pengaturan jendela.
- `src/L10n.cs`, `assets/strings.json`: teks antarmuka dalam 7 bahasa. Semua teks dikumpulkan dalam satu file, `assets/strings.json`, yang dimasukkan ke aplikasi sekaligus penginstal. Untuk menambah bahasa, isi entri bahasa itu di file ini.
- `src/Tests.cs`: 108 uji regresi (22 dari 0.1 + 13 dari 0.2 untuk perhitungan kursi · alamat Codex · data sesi + 5 dari 0.3 untuk penempatan acak + 10 dari 0.3.1 untuk terjemahan + 10 dari 0.3.2 untuk pose minta izin + 6 dari 0.3.3 untuk penentuan sesi + 10 dari 0.3.4 untuk membuka dan menyembunyikan sesi latar belakang + 2 dari 0.3.5 untuk status shell + 20 dari 0.3.6 untuk sesi mengobrol + 6 dari 0.3.7 untuk baris meja · jumlah kursi + 4 dari 0.3.7 untuk membersihkan sesi Codex yang selesai).
- `installer/Setup.cs`, `installer/app.manifest`: program instal dan hapus instalan. Manifes mencegah Windows meminta hak administrator gara-gara kata “Setup” di nama file.
- `tools/make_icon.ps1`: membuat `assets/app.ico` dari petak karakter berambut perak yang mengangkat tangan (jalankan dengan Windows PowerShell 5.1).
- `tools/compose_atlas.py`: menggabungkan lembar 4 karakter asli (`assets/characters_base4.png`) dan lembar baru 4 × 3 menjadi satu lembar (`assets/characters.png`), disejajarkan menurut posisi meja. Aplikasi menghitung jumlah karakter dari lebar lembar.
- `tools/add_rows.py`: menambahkan baris pilihan dari lembar baru 4 × 3 ke lembar sebagai baris 4 · 5 (dua adegan minta izin). Setiap karakter disamakan dengan ukuran dan posisi meja di tiga selnya yang sudah ada, sehingga meja tidak bergeser saat pose berganti. Versi 0.3.6 memakai `--keep 5` untuk menambahkan baris 6 · 7 (mengobrol ke dua arah).
- `tools/add_characters.py`: menambahkan karakter baru sebagai kolom di sebelah kanan lembar (0.3.7, 12 → 20). Lembar dasar (bekerja · mengangkat tangan · beristirahat) disamakan dengan meja rata-rata lembar, sedangkan lembar minta izin dan mengobrol disamakan dengan meja di tiga sel dasar karakter itu sendiri. Alat ini memeriksa bahwa kolom yang sudah ada tetap sama persis per bita.
- `tools/make_docs_pictures.py`: membuat `docs/characters.png` (semua pose) dan `docs/permission.gif` (gerakan minta izin) dari lembar.
- `tools/check_translations.py`: memeriksa apakah 6 README terjemahan mempertahankan struktur naskah asli (kode sebaris · tautan · tabel · daftar · angka). Saat README diubah, ubah juga terjemahannya lalu jalankan pemeriksaan ini.

Jalankan `pwsh -File .\build.ps1` untuk membuat aplikasi dan file instalasi di `dist\`. Tambahkan `-Test` untuk sekaligus menjalankan uji regresi dan uji jendela. Perintah diagnostiknya adalah `DeskMates.exe --diagnose <파일>`, `--locate <pid> <파일> [세션 이름]`, `--snapshot <파일> [책상 수] [줄 수]`, dan `--archive-codex <세션 번호> <파일>` (satu pengarsipan seperti “Tutup sesinya juga”).

## Buku penulis

| Buku | Isi |
| --- | --- |
| 📖 *AI dan Claude Code untuk Praktik Game Design* (naskah asli bahasa Korea 『게임 기획 실무에서 바로 쓰는 AI·클로드 코드 활용법』, BOOKK, 2026) | Buku tentang cara memakai AI dan Claude Code dalam pekerjaan desain game sehari-hari, disusun dari kasus kerja nyata. Edisi bahasa Indonesia dapat dibaca gratis di [GitHub](https://github.com/eremes81/game-design-ai-practice-id). Beli: [Amazon Kindle (edisi bahasa Inggris)](https://www.amazon.com/dp/B0H421TWBM) |
| 📕 『직장인을 위한 AI 업무 설계의 기술』 (Hanbit Media, 2026, bahasa Korea) | Buku tentang merancang pekerjaan dengan bantuan AI untuk pekerja kantoran yang bukan pengembang. Beli: [YES24](https://www.yes24.com/product/goods/196815993) |

## Lisensi

MIT. Lihat [LICENSE](LICENSE). Gambar karakter dan latar dibuat dengan alat pembuat gambar AI, dan catatan pembuatannya ada di [ART_PROMPTS.md](ART_PROMPTS.md).
