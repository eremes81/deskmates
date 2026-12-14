# 작은 작업실 · DeskMates 0.3

**🌐 Bahasa:** [한국어 — Asli](README.md) · [English](README.en.md) · [日本語](README.ja.md) · [ไทย](README.th.md) · **Bahasa Indonesia** · [简体中文](README.zh-Hans.md) · [繁體中文](README.zh-Hant.md)

<!-- translator-note -->
> **Catatan penerjemah** — Panduan ini diterjemahkan dari [README.md](README.md) berbahasa Korea dengan bantuan AI. Naskah asli berbahasa Korea tetap tersimpan di repositori ini, dan kode, jalur (*path*), serta angka tidak diubah.
>
> - **Antarmuka aplikasi berbahasa Korea.** Tombol, pesan, dan entri menu Start tampil dalam bahasa Korea. Halaman ini menuliskan label berbahasa Korea persis seperti di layar, lalu menambahkan artinya dalam tanda kurung, misalnya “동작 미리보기” (Pratinjau). Nama aplikasi dalam bahasa Korea, “작은 작업실”, berarti “Ruang Kerja Kecil”.
> - Jika halaman ini berbeda dengan naskah asli berbahasa Korea, ikuti naskah asli berbahasa Korea.
<!-- /translator-note -->

![Layar DeskMates](docs/screenshot.png)

**Unduh:** Ambil `DeskMates-Setup-0.3.0.exe` dari [Releases](https://github.com/eremes81/deskmates/releases), lalu jalankan. Aplikasi ini berjalan di Windows 10 · 11 (.NET Framework 4.x sudah tersedia bawaan).

Widget Windows yang menampilkan status sesi Claude Code dan Codex sebagai karakter SD yang duduk di meja. Saat sesi bekerja, karakternya menatap laptop; saat selesai, ia mengangkat tangan; saat beristirahat, ia memejamkan mata. Berangkat dari prototipe pertama 0.1 yang dibuat dengan Codex, ada empat hal yang diubah. 0.2 mencakup tiga hal pertama, dan 0.3 menambahkan 12 karakter serta penempatan acak.

| Perubahan | Isi |
| --- | --- |
| Aplikasi yang dapat diinstal | Cukup satu file `dist\DeskMates-Setup-0.3.0.exe` untuk menginstal. Gambar sudah tertanam di dalam file program, jadi folder `assets` tidak diperlukan. |
| Seret tepi kiri atau kanan untuk mengatur jumlah kursi | Seret tepi kiri atau kanan jendela untuk menambah atau mengurangi meja satu per satu. Minimal 3, maksimal sebanyak yang muat di lebar layar (8 di Full HD, 10 di tampilan kecil). `Ctrl` + `+` / `-` juga bisa dipakai. |
| Klik untuk pindah ke sesi | Di tampilan sesi nyata (“실제 세션 보기”), klik karakter untuk pindah ke sesinya. Rinciannya ada di tabel di bawah. |
| 12 karakter · penempatan acak (0.3) | Ditambah dari 4 menjadi 12. Saat sesi baru muncul, satu karakter dipilih secara acak dari karakter yang sedang tidak tampil di layar. Karakter hanya berulang jika ke-12 karakter sudah terpakai semua, dan karakter yang sudah dipilih tetap sama selama aplikasi berjalan. Pratinjau (“동작 미리보기”) juga diacak ulang setiap kali dinyalakan. Catatan pembuatan gambarnya ada di `ART_PROMPTS.md`. |

## Tampilan

Semua tangkapan layar diambil di “동작 미리보기” (Pratinjau, dengan sesi contoh). Di tampilan sesi nyata, sesi Claude Code · Codex yang sedang terbuka akan duduk di kursi-kursi ini.

| Tampilan kecil | Lebar 3 kursi · ganti halaman |
| --- | --- |
| ![Tampilan kecil](docs/screenshot-compact.png) | ![Lebar 3 kursi](docs/screenshot-3desks.png) |

12 karakter dan tiga posenya (bekerja · mengangkat tangan saat selesai · beristirahat):

![12 karakter](docs/characters.png)

## Instal dan hapus instalan

- Jalankan `DeskMates-Setup-0.3.0.exe` lalu tekan “설치” (Instal). Aplikasi diinstal hanya untuk akun pengguna ini, tanpa hak administrator.
  - Lokasi instalasi: `%LOCALAPPDATA%\Programs\DeskMates`
  - Pintasan menu Start “작은 작업실” selalu dibuat. Pintasan desktop dan “Windows를 시작할 때 자동으로 실행” (Jalankan otomatis saat Windows dimulai) bisa dipilih.
  - Jika 작은 작업실 (termasuk 0.1 · 0.2) sedang berjalan, penginstal bertanya dulu apakah ingin menutupnya. Dua versi tidak pernah berjalan bersamaan.
- Hapus instalan: Pengaturan Windows → Aplikasi → Aplikasi yang diinstal → “작은 작업실 (DeskMates)” → Hapus instalan. Pintasan, folder program, dan pengaturan (`HKCU\Software\DeskMates`) dihapus semuanya.
- Jika 0.2 sudah terinstal, penginstal menimpa folder yang sama dan meningkatkannya ke 0.3. Instal ulang juga menimpa, dan pilihan pintasan desktop · jalankan otomatis memakai keadaan saat ini sebagai nilai bawaan.
- File program tidak ditandatangani, jadi Windows SmartScreen bisa memberi peringatan untuk file yang diterima lewat internet atau aplikasi pesan. Lanjutkan dengan “Info selengkapnya → Tetap jalankan”.

## Klik membawa ke mana?

| Sesi | Tindakan |
| --- | --- |
| Claude Code · Windows Terminal | Membawa jendela terminal itu ke depan dan memilih tab yang judulnya cocok dengan nama sesi. |
| Claude Code · VS Code · Cursor | Membawa jendela editor yang menjalankan sesi itu ke depan. Jika ada beberapa jendela, dipilih jendela yang judulnya memuat nama folder kerja. |
| Aplikasi desktop Claude | Membawa jendela aplikasi Claude ke depan. |
| Codex | Membuka utas itu di aplikasi desktop Codex dengan `codex://threads/<스레드 번호>`. Jika aplikasinya tertutup, aplikasi dijalankan dulu lalu utasnya dibuka. |

Hasilnya tampil di panel bawah (di tampilan kecil, di tempat jumlah sesi di bagian atas) selama 6 detik. Jika jendela tidak ditemukan, widget tidak berpindah dan menampilkan folder kerjanya. Dengan papan ketik, pilih dengan `←` / `→` dan pindah dengan `Enter`. Di Pratinjau, klik hanya mengubah pose tanpa berpindah.

## Pengaturan yang diingat

Jumlah kursi, posisi jendela, tampilan kecil, dan selalu di atas (“위 고정”) disimpan di `HKCU\Software\DeskMates` dan dipulihkan apa adanya saat aplikasi dibuka berikutnya. Jika posisi yang disimpan berada di luar monitor yang sedang terhubung, jendela dipindahkan ke kanan bawah. Jika aplikasi dijalankan lagi dari menu Start saat sudah berjalan, aplikasi tidak dibuka baru, melainkan jendela yang sedang tampil dibawa ke depan.

## Cakupan deteksi sebenarnya (sama dengan 0.1)

| Sasaran | Data yang dibaca | Status yang dapat ditampilkan |
| --- | --- | --- |
| Claude Code | `~/.claude/sessions/*.json`, log proyek sesi tersebut | Mencocokkan proses yang sedang berjalan dengan waktu mulainya, lalu menampilkan bekerja / selesai / menunggu. |
| Codex | `~/.codex/sessions/**/*.jsonl`, `session_index.jsonl` | Membaca mulai tugas / selesai / dihentikan / permintaan masukan dari paling banyak 48 log yang berubah dalam 48 jam terakhir. |

Widget ini hanya membaca file lokal, tidak mengirim apa pun lewat jaringan, dan tidak mengubah pengaturan maupun log Claude · Codex. Fitur pindah pun hanya membawa jendela ke depan atau membuka alamat Codex, dan tidak pernah mengirim masukan ke sesi. Status menunggu persetujuan masih hanya ditampilkan di Pratinjau.

## File dan pengembangan

- `src/Monitor.cs`: penentuan status dan pengumpulan log hanya-baca. Versi 0.2 menambahkan nomor proses · nama sesi · lokasi peluncuran sesi Claude.
- `src/Window.cs`: layar widget. Seret kedua tepi (dipaskan per meja dengan pesan jendela `WM_NCHITTEST` · `WM_SIZING`), penyambungan latar hutan yang dicerminkan kiri-kanan, klik untuk pindah, uji jendela (`--ui-test`).
- `src/Navigator.cs`: mencari jendela sesi lalu pindah ke sana, dengan urutan jendela pemilik konsol → jendela proses induk → jendela terminal yang judulnya cocok.
- `src/Settings.cs`: menyimpan pengaturan jendela.
- `src/Tests.cs`: 40 uji regresi (22 dari 0.1 + 13 dari 0.2 untuk perhitungan kursi · alamat Codex · data sesi + 5 dari 0.3 untuk penempatan acak).
- `installer/Setup.cs`, `installer/app.manifest`: program instal dan hapus instalan. Manifes mencegah Windows meminta hak administrator gara-gara kata “Setup” di nama file.
- `tools/make_icon.ps1`: membuat `assets/app.ico` dari petak karakter berambut perak yang mengangkat tangan (jalankan dengan Windows PowerShell 5.1).
- `tools/compose_atlas.py`: menggabungkan lembar 4 karakter asli (`assets/characters_base4.png`) dan lembar baru 4 × 3 menjadi satu lembar (`assets/characters.png`), disejajarkan menurut posisi meja. Aplikasi menghitung jumlah karakter dari lebar lembar.
- `tools/check_translations.py`: memeriksa apakah 6 README terjemahan mempertahankan struktur naskah asli (kode sebaris · tautan · tabel · daftar · angka). Saat README diubah, ubah juga terjemahannya lalu jalankan pemeriksaan ini.

Jalankan `pwsh -File .\build.ps1` untuk membuat aplikasi dan file instalasi di `dist\`. Tambahkan `-Test` untuk sekaligus menjalankan uji regresi dan uji jendela. Perintah diagnostiknya adalah `DeskMates.exe --diagnose <파일>`, `--locate <pid> <파일> [세션 이름]`, dan `--snapshot <파일> [책상 수]`.

## Lisensi

MIT. Lihat [LICENSE](LICENSE). Gambar karakter dan latar dibuat dengan alat pembuat gambar AI, dan catatan pembuatannya ada di [ART_PROMPTS.md](ART_PROMPTS.md).
