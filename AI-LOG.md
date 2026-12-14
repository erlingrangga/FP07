# AI-LOG

Satu bagian per anggota. Catat setiap penggunaan AI, termasuk untuk memikirkan ide: prompt (ringkas), bagian yang dipakai, dan apa yang diubah dari hasil AI. Tulis "tidak memakai AI" bila memang tidak. Log yang jujur tidak mengurangi nilai.

## Anggota 1 (akun GitHub: erlingrangga )

# AI Usage Log

## 1. Penyusunan Proposal
- AI: ChatGPT
- Tujuan: Membantu menyusun dan merapikan kalimat dalam proposal proyek AljaLearn.
- Bentuk bantuan:
  - Membantu menyusun latar belakang dan deskripsi ide aplikasi.
  - Membantu merapikan rumusan masalah dan tujuan pembelajaran.
  - Membantu menyusun rencana fitur dan alur penggunaan aplikasi.
  - Membantu merapikan pembagian tugas dan timeline pengerjaan.
- Verifikasi: Seluruh hasil bantuan AI ditinjau dan disesuaikan kembali oleh anggota kelompok.

## 2. Pengolahan Hasil Wawancara
- AI: ChatGPT
- Tujuan: Membantu mengelompokkan hasil wawancara menjadi temuan dan kebutuhan pengguna.
- Catatan: Data wawancara berasal dari wawancara nyata. AI tidak digunakan untuk membuat atau mengarang jawaban narasumber.

## 3. Implementasi Integrasi Logika Latihan
- AI: ChatGPT
- Tujuan: Membantu menganalisis dan mengintegrasikan proses latihan dengan sistem penyimpanan progres belajar AljaLearn.
- Prompt ringkas:
  - Memeriksa struktur kelas Latihan, BankSoal, HasilBelajar, dan PenyimpananProgresRepository.
  - Merancang penghubung antar-komponen untuk mendukung tingkat kesulitan Easy, Medium, dan Hard.
  - Membantu menyusun unit test untuk memeriksa pemilihan tingkat kesulitan, validasi sesi, dan penyimpanan progres.
- Bagian bantuan yang dipakai:
  - Menganalisis struktur dan tanggung jawab masing-masing kelas.
  - Merancang alur integrasi latihan dengan penyimpanan progres.
  - Menyusun implementasi PengelolaLatihan.
  - Menyusun unit test PengelolaLatihan.
- Berkas yang ditambahkan:
  - `src/Aplikasi/Services/PengelolaLatihan.cs`: menghubungkan BankSoal, Latihan, dan PenyimpananProgresRepository, termasuk pengelolaan tingkat kesulitan dan penyimpanan hasil latihan.
  - `tests/Aplikasi.Tests/PengelolaLatihanTests.cs`: menguji pemilihan tingkat kesulitan, validasi sesi latihan, dan penyimpanan progres.
- Verifikasi: Seluruh 32 unit test pada solution berhasil dijalankan menggunakan perintah `dotnet test .\ProyekAkhir.sln`, dengan 32 berhasil, 0 gagal, dan 0 dilewati. Implementasi telah di-commit dan di-merge melalui Pull Request #6.

## 4. Pengujian dan Persiapan Rilis Aplikasi

- AI: ChatGPT.
- Tanggal: 14 Desember 2026.
- Tujuan: Membantu memeriksa kesiapan aplikasi sebelum didistribusikan.
- Prompt ringkas: Membantu menjalankan dan memahami hasil unit test, build Release, pengujian penyimpanan progres, serta menyiapkan paket aplikasi Windows.
- Bantuan yang digunakan:
  - Memberikan perintah untuk menjalankan unit test dan build Release.
  - Membantu menyusun perintah publish dengan konfigurasi self-contained dan single-file.
  - Membantu menentukan langkah pengujian penyimpanan progres dan menjalankan aplikasi hasil publish.
- Hasil dan verifikasi:
  - Seluruh 50 unit test berhasil dijalankan.
  - Build Release berhasil.
  - Penyimpanan progres berhasil diuji setelah satu level diselesaikan, aplikasi ditutup, lalu dibuka kembali.
  - Paket Windows berhasil dibuat dan aplikasi dapat dijalankan dari hasil publish.
- Perubahan dari bantuan AI: Seluruh perintah dijalankan dan hasilnya diperiksa langsung oleh anggota melalui PowerShell.

## 5. Publikasi Aplikasi dan Pembaruan Dokumentasi

- AI: ChatGPT.
- Tanggal: 14 Desember 2026.
- Tujuan: Membantu memublikasikan aplikasi dan memperbarui dokumentasi berdasarkan perkembangan proyek.
- Prompt ringkas: Membantu menyiapkan GitHub Release, menyusun deskripsi rilis, memperbarui README, serta memberikan panduan commit dan push.
- Bantuan yang digunakan:
  - Menyusun deskripsi GitHub Release dan petunjuk penggunaan aplikasi.
  - Membantu memperbarui README, termasuk tautan rilis, hasil pengujian, dan status persyaratan.
  - Memberikan panduan Git agar paket hasil publish tidak ikut masuk ke branch utama.
- Hasil dan verifikasi:
  - GitHub Release `v1.0.0` berhasil diterbitkan dengan paket `AljaLearn-Windows-x64.zip`.
  - Paket berhasil diunduh, diekstrak, dan dijalankan kembali.
  - README berhasil diperbarui dan di-push ke branch `main`.
  - Commit dokumentasi: `67e2ce5`.
- Tautan: https://github.com/erlingrangga/FP07/releases/tag/v1.0.0
- Perubahan dari bantuan AI: Draf deskripsi rilis dan README disesuaikan dengan kondisi proyek serta hasil pekerjaan yang benar-benar dilakukan anggota.

## 6. Batas Penggunaan AI

- AI digunakan untuk membantu analisis, penyusunan dokumentasi, pemberian perintah terminal, dan penjelasan hasil pengujian.
- Pengujian, build, publish, pembuatan paket, publikasi release, pengujian hasil unduhan, serta commit dan push dilakukan langsung oleh anggota.
- AI tidak melakukan validasi soal dengan guru atau uji coba pengguna nyata.
- Validasi 30 soal, uji coba minimal tiga pengguna, dan minimal tiga perbaikan berdasarkan hasil uji coba masih perlu dilakukan.
- Pengujian pada resolusi 1366 x 768 dan komputer Windows lain belum dikonfirmasi.

## Anggota 2 (akun GitHub: 687fayyadh-cell)

### Pembaruan antarmuka AljaLearn dengan bantuan Claude
- AI: Claude.
- Tanggal: 14 Desember 2026.

#### 1. Konsistensi visual dan tata letak
- Prompt ringkas: Memperbarui gaya visual form agar warna, ukuran huruf, jarak, dan lebar konten konsisten.
- Bagian bantuan yang dipakai:
  - Menambahkan palet warna dan ukuran huruf yang digunakan bersama.
  - Menyesuaikan latar, lebar konten, padding, dan posisi konten agar tampilan lebih rapi.
- Berkas yang diubah:
  - `src/Aplikasi/FormUtama.cs`.

#### 2. Halaman utama dan informasi progres
- Prompt ringkas: Menata halaman utama agar petunjuk penggunaan dan progres belajar mudah dibaca.
- Bagian bantuan yang dipakai:
  - Menyusun petunjuk penggunaan menjadi langkah-langkah.
  - Menampilkan progres terakhir dalam kartu atau ringkasan statistik.
  - Membuat pesan kondisi progres gagal dibaca lebih jelas.
- Berkas yang diubah:
  - `src/Aplikasi/FormUtama.cs`.

#### 3. Pemilihan level dan tampilan soal
- Prompt ringkas: Memperjelas pemilihan tingkat kesulitan dan penyajian soal latihan.
- Bagian bantuan yang dipakai:
  - Menata tombol pilihan tingkat kesulitan dengan penanda warna.
  - Menambahkan indikator progres soal.
  - Menata pertanyaan dan pilihan jawaban agar lebih mudah dibaca.
- Berkas yang diubah:
  - `src/Aplikasi/FormUtama.cs`.

#### 4. Umpan balik, pembahasan, dan hasil latihan
- Prompt ringkas: Memperbarui tampilan jawaban, pembahasan, dan ringkasan hasil latihan.
- Bagian bantuan yang dipakai:
  - Memberi penanda visual untuk jawaban benar dan belum tepat.
  - Menampilkan pembahasan dalam kartu.
  - Merapikan ringkasan skor dan jawaban benar setelah latihan selesai.
- Berkas yang diubah:
  - `src/Aplikasi/FormUtama.cs`.

#### 5. Komponen visual pendukung
- Prompt ringkas: Membuat komponen visual yang dapat digunakan ulang untuk kartu, tombol, lencana, dan indikator progres.
- Bagian bantuan yang dipakai:
  - Menambahkan komponen kartu dan tombol dengan sudut membulat serta efek hover dan tekan.
  - Menambahkan helper untuk menggambar sudut membulat dan mengambil font dari cache.
- Berkas yang diubah:
  - `src/Aplikasi/FormUtama.cs`.

- Verifikasi dan batasan:
  - Patch v2 diterapkan; perubahan pada `FormUtama.cs` mencakup 382 baris ditambahkan dan 54 dihapus.
  - `git diff --check` tidak menemukan masalah format.
  - Build awal menemukan 11 error `WFO1000` pada properti komponen WinForms khusus. Perbaikannya dicatat terpisah pada entri ChatGPT di bawah.
  - Setelah perbaikan analyzer, build aplikasi berhasil dengan 0 warning dan 0 error. Tes otomatis belum berhasil dijalankan karena restore paket NuGet gagal mengakses `api.nuget.org` (`NU1301`).
  - UI belum dijalankan langsung karena lingkungan pemeriksaan menggunakan macOS, sedangkan aplikasi memakai Windows Forms.

#### 6. Perbaikan analyzer serialisasi WinForms
- AI: ChatGPT.
- Prompt ringkas: Memperbaiki error build `WFO1000` tanpa mengubah perilaku inti atau alur UI.
- Bagian bantuan yang dipakai:
  - Menentukan properti custom control yang hanya digunakan saat runtime dan tidak perlu diserialisasi designer.
  - Menambahkan `DesignerSerializationVisibility.Hidden` pada properti tersebut agar aturan serialisasi dinyatakan eksplisit.
- Berkas yang diubah:
  - `src/Aplikasi/FormUtama.cs`: menambahkan atribut pada 11 properti di `KartuBulat` dan `TombolBulat`; tidak mengubah perilaku runtime komponen.
- Verifikasi dan batasan:
  - `dotnet build src/Aplikasi/Aplikasi.csproj --no-restore -m:1 -p:EnableWindowsTargeting=true -p:UseSharedCompilation=false --verbosity:minimal` berhasil dengan 0 warning dan 0 error.
  - `git diff --check` berhasil.
  - Tes otomatis belum dijalankan karena restore paket NuGet gagal mengakses `api.nuget.org` (`NU1301`). UI tetap perlu diuji di Windows.


## Anggota 3 (akun GitHub: rafidalfatin)

### 1. Penyusunan bank soal AljaLearn
- AI: ChatGPT
- Prompt ringkas: Memeriksa kerangka proyek berdasarkan proposal AljaLearn, lalu membantu menyusun sedikitnya 30 soal aljabar kelas VII dalam tiga tingkat kesulitan dengan pilihan jawaban, kunci jawaban, dan pembahasan langkah demi langkah.
- Bagian bantuan yang dipakai:
  - Menyusun draf 30 soal aljabar: 10 mudah, 10 sedang, dan 10 sulit.
  - Menyusun pilihan jawaban, kunci jawaban, serta pembahasan untuk setiap soal.
  - Menentukan struktur data soal dan cara memuat serta memvalidasi bank soal.
- Berkas yang ditambahkan atau diubah:
  - `src/Aplikasi/Content/BankSoal.json`: isi 30 soal draf beserta tingkat kesulitan, topik, pertanyaan, empat pilihan, jawaban benar, pembahasan, sumber, dan status validasi.
  - `src/Aplikasi/Services/SoalData.cs`: model data untuk membaca satu butir soal dari JSON.
  - `src/Aplikasi/Services/BankSoal.cs`: pembaca, pemeriksa kelengkapan data, dan pembentuk objek `SoalMudah`, `SoalSedang`, atau `SoalSulit`.
  - `src/Aplikasi/Aplikasi.csproj`: mengatur agar `BankSoal.json` disalin ke folder hasil build dan publish.
  - `tests/Aplikasi.Tests/BankSoalTests.cs`: pengujian jumlah soal, distribusi level, dan pembentukan tipe soal.
- Batasan/verifikasi: Draf soal belum dianggap sebagai materi final. Edisi dan halaman buku Matematika SMP/MTs Kelas VII dari Kemendikbud harus dicocokkan dengan buku yang benar-benar digunakan. Guru matematika harus memeriksa ketepatan jawaban, pembahasan, dan kesesuaian tingkat kelas sebelum rilis.

### 2. Model hasil belajar dan penyimpanan progres
- AI: ChatGPT
- Prompt ringkas: Meninjau rancangan `HasilBelajar`, `IPenyimpanan`, dan penyimpanan progres berdasarkan proposal, lalu memperbaiki model, penyimpanan JSON, penanganan kesalahan, dan pengujian.
- Bagian bantuan yang dipakai:
  - Menyusun model progres yang menyimpan skor terakhir, daftar level yang selesai, dan tanggal pengerjaan.
  - Mempertahankan abstraksi penyimpanan agar logika tidak bergantung pada cara penyimpanan tertentu.
  - Menyediakan penyimpanan sementara di memori dan penyimpanan permanen melalui JSON lokal.
  - Menambahkan penghubung antara `HasilBelajar` dan `IPenyimpanan`.
  - Menambahkan penanganan kesalahan penyimpanan dan pengelolaan umur objek penyimpanan.
- Berkas yang ditambahkan atau diubah:
  - `src/Logika/HasilBelajar.cs`: validasi skor, pencatatan level selesai, tanggal, dan metode pembaruan progres.
  - `src/Logika/IPenyimpanan.cs`: kontrak `Muat` dan `Simpan`.
  - `src/Logika/PenyimpananMemori.cs`: implementasi penyimpanan sementara.
  - `src/Logika/PenyimpananProgresException.cs`: exception khusus untuk kesalahan penyimpanan progres.
  - `src/Aplikasi/Services/PenyimpananJson.cs`: implementasi `IPenyimpanan` yang membaca dan menulis JSON di folder data aplikasi pengguna (`%AppData%\\AljaLearn\\progres.json`), serta menerapkan `IDisposable`.
  - `src/Aplikasi/Services/HasilBelajarData.cs`: bentuk data untuk serialisasi JSON.
  - `src/Aplikasi/Services/PenyimpananProgresRepository.cs`: mengubah `HasilBelajar` menjadi JSON dan memuatnya kembali melalui `IPenyimpanan`.
  - `src/Aplikasi/Program.cs`: membuat objek penyimpanan saat aplikasi dimulai dan mengakhiri masa pakainya saat aplikasi ditutup.
  - `src/Aplikasi/FormUtama.cs`: menerima `IPenyimpanan` melalui konstruktor.
  - `src/Aplikasi/Services/PenyimpananBerkas.cs`: berkas kerangka penyimpanan yang sudah disediakan tetap dipertahankan; implementasi `PenyimpananJson` yang digunakan berada di `src/Aplikasi/Services/PenyimpananJson.cs`.
- Berkas pengujian yang ditambahkan atau diubah:
  - `tests/Logika.Tests/HasilBelajarTests.cs`.
  - `tests/Logika.Tests/PenyimpananMemoriTests.cs`.
  - `tests/Aplikasi.Tests/PenyimpananJsonTests.cs`.
  - `tests/Aplikasi.Tests/PenyimpananProgresRepositoryTests.cs`.
  - `tests/Aplikasi.Tests/Aplikasi.Tests.csproj`.
  - `ProyekAkhir.sln`: mendaftarkan proyek pengujian aplikasi.
- Batasan/verifikasi: Pengujian tersebut sudah ditulis, tetapi harus dijalankan pada komputer pengembangan. Alur `Latihan` ketika satu level selesai masih perlu dihubungkan dengan `PenyimpananProgresRepository` oleh anggota yang mengintegrasikan logika latihan. Keberhasilan menyimpan dan memuat progres dalam aplikasi lengkap belum boleh dinyatakan sebelum alur tersebut diuji dari antarmuka.

### 3. Migrasi target framework proyek dari .NET 8 ke .NET 10
- AI: ChatGPT
- Tanggal: 13 Desember 2026.
- Prompt ringkas: Memeriksa ZIP proyek terbaru, lalu mengganti seluruh target framework aktif, petunjuk pengembangan, perintah build/run/publish, dan dokumentasi proyek dari .NET 8 ke .NET 10. Semua perubahan diminta tetap menggunakan bahasa asli dokumen proyek.
- Alasan: Kelompok memilih menggunakan .NET 10, yang masih termasuk dalam ketentuan proposal ".NET 8 atau lebih baru". Migrasi ini adalah pilihan target teknis kelompok, bukan perubahan terhadap isi proposal asli yang dikumpulkan.
- Berkas yang diubah:
  - `src/Logika/Logika.csproj`: target `net8.0` diganti menjadi `net10.0`.
  - `src/Aplikasi/Aplikasi.csproj`: target `net8.0-windows` diganti menjadi `net10.0-windows`.
  - `tests/Logika.Tests/Logika.Tests.csproj`: target `net8.0` diganti menjadi `net10.0`.
  - `tests/Aplikasi.Tests/Aplikasi.Tests.csproj`: target `net8.0-windows` diganti menjadi `net10.0-windows`.
  - `tests/Logika.Tests/Logika.Tests.csproj`: `Microsoft.NET.Test.Sdk` diperbarui dari `17.14.1` menjadi `18.13.0`, dan `xunit.runner.visualstudio` dari `3.1.4` menjadi `4.0.2`.
  - `tests/Aplikasi.Tests/Aplikasi.Tests.csproj`: `Microsoft.NET.Test.Sdk` diperbarui dari `17.14.1` menjadi `18.13.0`, dan `xunit.runner.visualstudio` dari `3.1.4` menjadi `4.0.2`.
  - `global.json` (berkas baru): memilih .NET 10 SDK stabil dengan versi dasar `10.0.100`, `rollForward` `latestFeature`, dan `allowPrerelease` `false`.
  - `README.md`: menambahkan target framework .NET 10, kebutuhan SDK stabil .NET 10, dan memperbarui perintah menjalankan serta publish agar menyebut berkas `.csproj` dan target `net10.0-windows` secara eksplisit. Petunjuk publish tetap menggunakan `--self-contained true` untuk paket Windows.
  - `SOAL.md`: bagian teknologi yang digunakan kelompok, ketentuan teknis, dan contoh perintah lokal/publish diperbarui untuk mencatat pilihan target kelompok .NET 10. Ketentuan proposal asli adalah .NET 8 atau lebih baru; perubahan ini mencatat pilihan implementasi kelompok dan tidak mengubah PDF proposal asli.
- Berkas yang diperiksa: seluruh berkas proyek `.csproj`, perintah framework di `README.md` dan `SOAL.md`, serta target framework pada proyek logika, aplikasi, dan tes.
- Pembersihan: direktori hasil build `bin/` dan `obj/` yang ada dalam arsip sumber dibersihkan agar artefak hasil kompilasi lama tidak tercampur dengan target framework baru. Riwayat Git tidak ditulis ulang; tidak dilakukan force push, rebase, atau pengubahan commit lama.
- Verifikasi: target framework aktif dan referensi proyek diperiksa secara statis; berkas `.csproj` diperiksa sebagai XML; ZIP diperiksa integritasnya. Build dan tes menggunakan .NET 10 SDK belum dijalankan pada saat catatan ini dibuat. Anggota harus menjalankan `dotnet restore`, `dotnet build`, dan `dotnet test` di komputer pengembangan serta memperbaiki error yang muncul sebelum migrasi dianggap terverifikasi.

### 4. Catatan pemahaman dan pemeriksaan anggota
- Semua hasil bantuan AI merupakan draf perubahan yang harus dibaca, diperiksa, dan dipahami oleh anggota sebelum di-commit atau dikumpulkan.
- AI tidak digunakan untuk membuat atau mengarang jawaban wawancara maupun persona.
- Jangan menyatakan tes lulus sebelum perintah tes benar-benar dijalankan dan hasilnya diperiksa.

### 5. Penyesuaian arsitektur K4/K5/K6 dan integrasi antarmuka (14 Desember 2026)
- AI: ChatGPT.
- Prompt ringkas: Membandingkan ZIP terbaru dengan proposal AljaLearn, memperbaiki masalah yang ditemukan pada integrasi `PengelolaLatihan`, dependency injection `IPenyimpanan`, exception jawaban, event antarmuka, implementasi penyimpanan lama, dan dokumentasi. Semua perubahan diminta dicatat dalam bahasa Indonesia pada AI-LOG.md.
- Acuan proposal: Bagian E1-E2 halaman 6–7, khususnya `Latihan` menggunakan `IPenyimpanan` melalui dependency injection (K4), `JawabanTidakValidException` dan `PenyimpananProgresException` (K5), event `SoalSelesai` yang ditangani form latihan (K6), serta pemisahan logika dari Windows Forms (K7).
- Keputusan rancangan:
  - `IPenyimpanan` diubah menjadi kontrak bertipe `Muat(): HasilBelajar?` dan `Simpan(HasilBelajar)` agar `Latihan` dapat menerima interface tersebut secara langsung.
  - `Latihan` menerima `IPenyimpanan` dan nomor level melalui constructor injection. Setelah seluruh soal selesai, `Latihan` membuat/memperbarui `HasilBelajar` dan menyimpannya melalui interface.
  - `PenyimpananJson` dan `PenyimpananMemori` menjadi dua implementasi dari kontrak bertipe yang sama. File I/O dan serialisasi tetap berada di proyek `Aplikasi`, bukan di proyek `Logika`.
  - `PengelolaLatihan` menerima `IPenyimpanan` lalu meneruskannya ke `Latihan`; dengan demikian dependency injection benar-benar diterapkan pada `Latihan` sesuai rancangan proposal.
  - `FormUtama` dibuat sebagai antarmuka awal yang menggunakan `PengelolaLatihan` dan berlangganan event `SoalSelesai`. Ini merupakan integrasi awal agar alur belajar dapat dicoba, bukan klaim bahwa desain UI akhir sudah lolos uji pengguna.
- Berkas yang diubah:
  - `AI-LOG.md`: menambahkan catatan penggunaan AI ini, daftar berkas yang diubah/ditambahkan/dihapus, alasan perubahan, dan batas verifikasi.
  - `src/Logika/IPenyimpanan.cs`: mengganti kontrak key-value menjadi operasi bertipe untuk memuat dan menyimpan `HasilBelajar`.
  - `src/Logika/Latihan.cs`: menambahkan dependency `IPenyimpanan` dan nomor level pada konstruktor, menggunakan `JawabanTidakValidException` untuk jawaban kosong/tidak tersedia, serta menyimpan progres setelah seluruh soal selesai. Ditambahkan status `ProgresSudahDisimpan` dan metode `SimpanProgres()` agar penyimpanan dapat dicoba ulang bila gagal.
  - `src/Logika/PenyimpananMemori.cs`: menyesuaikan implementasi penyimpanan sementara dengan kontrak `HasilBelajar`.
  - `src/Aplikasi/Services/PenyimpananJson.cs`: menyesuaikan penyimpanan JSON dengan kontrak bertipe, mempertahankan file I/O di proyek `Aplikasi`, menggunakan file sementara sebelum mengganti file progres, menangani file rusak tanpa menghapus file asli, dan tetap menerapkan `IDisposable`.
  - `src/Aplikasi/Services/PengelolaLatihan.cs`: mengganti ketergantungan pada `PenyimpananProgresRepository` menjadi `IPenyimpanan`, meneruskan dependency tersebut ke konstruktor `Latihan`, dan mencegah latihan baru dimulai bila progres latihan sebelumnya belum berhasil disimpan.
  - `src/Aplikasi/Program.cs`: menjadi composition root yang memuat bank soal, membuat `PenyimpananJson`, membangun `PengelolaLatihan`, dan membuka `FormUtama`.
  - `src/Aplikasi/FormUtama.cs`: mengganti form contoh penghitung dengan alur antarmuka awal berbahasa Indonesia: halaman utama/petunjuk, pemilihan level, soal dan pilihan jawaban, umpan balik serta pembahasan melalui event `SoalSelesai`, halaman hasil, dan percobaan ulang penyimpanan bila penyimpanan progres gagal. Tombol memulai latihan baru ditahan sampai progres yang gagal disimpan berhasil dicoba ulang.
  - `README.md`: memperbarui alur pemakaian, hubungan kelas, dependency injection, status P2-P4 dan K1-K7, serta daftar pekerjaan tersisa agar sesuai dengan implementasi saat ini.
- Berkas yang ditambahkan:
  - `src/Logika/JawabanTidakValidException.cs`: exception khusus untuk jawaban yang kosong atau tidak tersedia dalam pilihan.
  - `tests/Logika.Tests/PenyimpananProgresExceptionTests.cs`: menguji bahwa exception penyimpanan dapat mempertahankan penyebab kesalahan asli (`InnerException`).
- Berkas pengujian yang diubah:
  - `tests/Logika.Tests/LatihanTests.cs`: menyesuaikan pembuatan `Latihan` dengan constructor injection; menguji jawaban tidak valid, event `SoalSelesai`, penyimpanan progres saat level selesai, dan pemeliharaan level sebelumnya.
  - `tests/Logika.Tests/PenyimpananMemoriTests.cs`: menguji pemuatan dan penyimpanan objek `HasilBelajar`.
  - `tests/Aplikasi.Tests/PengelolaLatihanTests.cs`: menyesuaikan pengujian dengan interface bertipe, menguji progres setelah penyimpanan JSON dibuka ulang, dan memastikan latihan baru ditolak bila penyimpanan progres sebelumnya gagal.
  - `tests/Aplikasi.Tests/PenyimpananJsonTests.cs`: menyesuaikan pengujian untuk objek `HasilBelajar`, file progres kosong/rusak, `IDisposable`, dan kompatibilitas format JSON lama.
- Berkas yang dihapus karena tidak lagi digunakan:
  - `src/Aplikasi/Services/PenyimpananProgresRepository.cs`: perannya tidak diperlukan lagi karena `Latihan` sekarang memakai `IPenyimpanan` secara langsung sesuai rancangan K4.
  - `tests/Aplikasi.Tests/PenyimpananProgresRepositoryTests.cs`: pengujian khusus repository dihapus bersama kelas repository; pengujian penyimpanan progres dipindahkan ke tes `Latihan`, `PengelolaLatihan`, dan `PenyimpananJson`.
  - `src/Aplikasi/Services/PenyimpananBerkas.cs`: adapter kerangka lama dihapus karena implementasi aplikasi sekarang menggunakan `PenyimpananJson`.
  - `src/Logika/Contoh/Penghitung.cs`: contoh penghitung lama dihapus karena `FormUtama` tidak lagi menggunakannya dan kontrak `IPenyimpanan` sekarang menyimpan objek progres.
- Verifikasi dan batasan:
  - Pemeriksaan referensi kode dilakukan untuk memastikan tidak ada pemanggilan tersisa ke `PenyimpananProgresRepository`, `PenyimpananBerkas`, atau `Penghitung` pada kode aplikasi dan tes.
  - Tes otomatis diperbarui/ditambahkan, tetapi pada saat perubahan ini dicatat belum dijalankan dengan .NET 10 SDK. Anggota perlu menjalankan `dotnet restore`, `dotnet build`, dan `dotnet test` pada komputer Windows pengembangan.
  - Form awal sudah terhubung ke `PengelolaLatihan` dan event `SoalSelesai`, tetapi ukuran layar 1366 x 768, alur interaksi, penyimpanan setelah aplikasi ditutup/dibuka, dan paket rilis tetap harus diuji secara manual.
  - Bank soal tetap memerlukan validasi guru matematika dan pencocokan edisi/halaman sumber yang benar. Uji coba minimal tiga pengguna sasaran dan minimal tiga perbaikan belum boleh dianggap selesai tanpa bukti nyata.
- Tinjauan anggota: Perubahan lintas bagian ini harus ditinjau bersama Earlang dan Fayyadh sebelum digabungkan ke pekerjaan mereka. Anggota yang mengumpulkan kode harus mampu menjelaskan constructor injection pada `Latihan`, alur penyimpanan progres, exception jawaban, dan event `SoalSelesai` saat ujian lisan.
