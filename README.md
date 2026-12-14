# AljaLearn

> Baca `SOAL.md` terlebih dahulu. Proposal dan Laporan Akhir dikumpulkan melalui Classroom, bukan di repository. Pastikan seluruh bagian dokumentasi yang menjadi tanggung jawab kelompok sudah diisi sebelum pengumpulan.

## Teknologi dan target framework

- Bahasa pemrograman: C#.
- Framework yang digunakan: .NET 10.
- Proyek `Logika` dan `Logika.Tests`: `net10.0`.
- Proyek `Aplikasi` dan `Aplikasi.Tests`: `net10.0-windows` dengan Windows Forms.
- Untuk pengembangan dan pengujian, gunakan .NET 10 SDK versi stabil. Versi SDK minimum proyek diatur melalui `global.json`.
- Paket rilis Windows dibuat secara *self-contained*, sehingga pengguna tidak perlu memasang .NET Runtime secara terpisah.

## Tautan

- **Paket rilis Windows:** [AljaLearn v1.0.0](https://github.com/erlingrangga/FP07/releases/tag/v1.0.0)
- Versi rilis: `v1.0.0`
- Target platform: Windows x64.

## Kelompok

| Nama | NRP | Akun GitHub |
|---|---|---|
| Earlang Rangga Purwanto | 5025251054 | erlingrangga |
| Fayyadh Ahmad Zuhri | 5025251225 | 687fayyadh-cell |
| M. Al Fatin Rafid Dinulloh | 5025251029 | rafidalfatin |

## Ide dan pembeda

- Ide dalam satu kalimat: AljaLearn merupakan aplikasi pembelajaran desktop yang membantu siswa SMP kelas 7 memahami materi aljabar melalui latihan soal bertahap yang dilengkapi penjelasan langkah demi langkah.
- Apa yang membuatnya berbeda dari aplikasi serupa lain: Berfokus pada pembelajaran aljabar untuk siswa SMP kelas 7 melalui latihan soal pilihan ganda dalam tiga tingkat kesulitan (mudah, sedang, dan sulit), disertai umpan balik dan pembahasan langkah demi langkah.

## Untuk guru

- Mata pelajaran dan jenjang: Matematika, SMP kelas 7 — materi aljabar dasar.
- Tujuan belajar: Siswa dapat mengenali variabel dan menyelesaikan operasi dasar aljabar; mengerjakan soal dengan tingkat kesulitan bertahap; serta memahami kesalahan dan proses penyelesaian melalui pembahasan.
- Cakupan materi (dan sumber rujukannya): Konsep dasar aljabar, variabel, operasi bentuk aljabar, penyederhanaan, dan soal cerita. Sumber rujukan: Buku Matematika SMP/MTs Kelas VII dari Kemendikbud dan materi bentuk aljabar kelas VII.
- Cara menjalankan dan memakai: Jalankan aplikasi pada komputer Windows. Pilih **Mulai Belajar**, tentukan tingkat kesulitan, baca soal, lalu pilih satu jawaban. Setelah menjawab, baca umpan balik dan pembahasan. Tekan **Soal Berikutnya** sampai latihan selesai untuk melihat skor dan menyimpan progres.

## Materi soal dan sumber

Bank soal berada di `src/Aplikasi/Content/BankSoal.json` dan berisi 30 soal draf: 10 mudah, 10 sedang, dan 10 sulit. Setiap soal memiliki empat pilihan jawaban, kunci jawaban, serta pembahasan langkah demi langkah.

Topik mencakup variabel, koefisien, suku sejenis, substitusi, operasi bentuk aljabar, persamaan sederhana, dan soal cerita.

Sumber rujukan yang direncanakan sesuai proposal adalah **Buku Matematika SMP/MTs Kelas VII dari Kemendikbud**, khususnya materi bentuk aljabar kelas VII. Edisi dan nomor halaman masih perlu dicocokkan dengan buku yang benar-benar digunakan kelompok. Seluruh butir pada bank soal masih perlu divalidasi oleh guru matematika sebelum rilis akhir.

## Penyimpanan progres

Progres disimpan secara lokal melalui `IPenyimpanan`. Implementasi JSON berada di proyek `Aplikasi` agar proyek `Logika` tidak bergantung pada sistem berkas (K7). Lokasi default berkas adalah `%AppData%\AljaLearn\progres.json`.

Data yang disimpan adalah skor terakhir, daftar level yang telah diselesaikan, dan tanggal pengerjaan. Tidak ada nama, akun, atau data pribadi yang disimpan.

`Latihan` menerima `IPenyimpanan` melalui constructor injection. Setelah seluruh soal pada satu level selesai, `Latihan` membuat atau memperbarui `HasilBelajar`, lalu menyimpannya melalui interface tersebut. `PenyimpananJson` menyimpan progres ke berkas lokal, sedangkan `PenyimpananMemori` digunakan untuk pengujian atau penyimpanan sementara.

Pengujian penyimpanan telah dilakukan dengan menyelesaikan seluruh soal pada satu level, menutup aplikasi, kemudian membuka aplikasi kembali. Progres level yang telah diselesaikan berhasil ditampilkan kembali.

## Rancangan

AljaLearn menggunakan pemrograman berorientasi objek dengan pemisahan logika pembelajaran, antarmuka Windows Forms, dan penyimpanan progres. `Soal` merupakan abstract class yang diwarisi oleh `SoalMudah`, `SoalSedang`, dan `SoalSulit`. `Latihan` mengelola kumpulan soal dan proses pengerjaan. `HasilBelajar` menyimpan skor dan progres.

Interface `IPenyimpanan` memiliki implementasi `PenyimpananJson` dan `PenyimpananMemori`, yang digunakan melalui dependency injection. Polimorfisme diterapkan melalui method `TampilkanPenjelasan()`, sedangkan event `SoalSelesai` menghubungkan proses latihan dengan antarmuka.

```mermaid
classDiagram
    class Soal {
        <<abstract>>
        pertanyaan
        pilihanJawaban
        kunciJawaban
        pembahasan
        TampilkanPenjelasan()
    }

    Soal <|-- SoalMudah
    Soal <|-- SoalSedang
    Soal <|-- SoalSulit

    class Latihan {
        kumpulanSoal
        IPenyimpanan
        levelAktif
        SoalSelesai
        Jawab()
        Lanjutkan()
        SimpanProgres()
    }

    class HasilBelajar {
        skor
        progres
    }

    class IPenyimpanan {
        <<interface>>
        Muat()
        Simpan(HasilBelajar)
    }

    IPenyimpanan <|.. PenyimpananJson
    IPenyimpanan <|.. PenyimpananMemori

    Latihan o-- Soal
    Latihan --> HasilBelajar
    Latihan --> IPenyimpanan

    class PengelolaLatihan
    PengelolaLatihan --> BankSoal
    PengelolaLatihan --> Latihan
    PengelolaLatihan --> IPenyimpanan

    class FormUtama
    FormUtama --> PengelolaLatihan
    FormUtama ..> SoalSelesaiEventArgs
```

## Cara menjalankan (untuk pengembang)

Pastikan .NET 10 SDK sudah terpasang, kemudian jalankan perintah berikut dari direktori utama repository:

```bash
dotnet run --project src/Aplikasi/Aplikasi.csproj -f net10.0-windows
```

## Pengujian

Pengujian dilakukan menggunakan perintah:

```bash
dotnet test ProyekAkhir.sln --no-restore -m:1 -p:UseSharedCompilation=false --verbosity:minimal
```

Hasil pengujian terakhir:

| Keterangan | Hasil |
|---|---:|
| Total test | 50 |
| Berhasil | 50 |
| Gagal | 0 |
| Dilewati | 0 |
| Status | Berhasil |

Seluruh unit test berhasil dijalankan.

## Build Release

Build Release berhasil dijalankan menggunakan perintah:

```bash
dotnet build ProyekAkhir.sln -c Release --no-restore -m:1 -p:UseSharedCompilation=false
```

Seluruh proyek berhasil dibangun dalam konfigurasi Release.

## Paket rilis Windows

Paket Windows dibuat dengan konfigurasi *self-contained*, target `win-x64`, dan *single-file publish*:

```bash
dotnet publish src/Aplikasi/Aplikasi.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o .\publish\win-x64
```

Setelah proses publish berhasil, kompres seluruh isi folder hasil publish:

```powershell
Compress-Archive -Path .\publish\win-x64\* -DestinationPath .\publish\AljaLearn-Windows-x64.zip -Force
```

Struktur hasil publish:

```text
publish/
├── win-x64/
│   ├── Aplikasi.exe
│   └── Content/
│       └── BankSoal.json
└── AljaLearn-Windows-x64.zip
```

Paket rilis telah diunggah ke GitHub Releases dengan nama **AljaLearn v1.0.0**.

Pengujian distribusi telah dilakukan dengan mengunduh ZIP dari GitHub Releases, mengekstraknya, dan menjalankan `Aplikasi.exe`. Aplikasi berhasil dibuka dari paket hasil unduhan.

Untuk mengunduh aplikasi, buka:

**[AljaLearn v1.0.0 — GitHub Releases](https://github.com/erlingrangga/FP07/releases/tag/v1.0.0)**

Cara menjalankan:
1. Unduh `AljaLearn-Windows-x64.zip`.
2. Ekstrak ZIP.
3. Jalankan `Aplikasi.exe`.

## Status persyaratan

Gunakan status `selesai`, `sebagian`, atau `belum`.

| ID | Persyaratan | Status | Catatan |
|---|---|---|---|
| P1 | Isi pembelajaran | sebagian | Sudah tersedia 30 soal draf dalam tiga level. Validasi guru dan pencocokan edisi/halaman sumber masih diperlukan. |
| P2 | Umpan balik dan progres terlihat | sebagian | Aplikasi sudah menampilkan benar/salah, pembahasan, skor, dan informasi penyelesaian level. Uji coba pada pengguna sasaran masih diperlukan. |
| P3 | Dapat dijalankan dan mudah dipakai | sebagian | Aplikasi berhasil dijalankan melalui paket hasil unduhan GitHub Releases. Pengujian pada komputer lain dan resolusi 1366 x 768 masih diperlukan. |
| P4 | Progres tersimpan | selesai | Pengujian menyelesaikan satu level, menutup aplikasi, dan membukanya kembali berhasil menampilkan progres yang tersimpan. |
| P5 | Privasi dan etika | sebagian | Penyimpanan dilakukan secara lokal dan tidak meminta identitas pengguna. Pemeriksaan akhir seluruh produk masih diperlukan. |
| P6 | Uji coba pengguna nyata | belum | Uji coba minimal tiga pengguna sasaran dan penerapan minimal tiga perbaikan masih perlu dilakukan. |
| P7 | Panduan singkat | sebagian | README sudah memuat cakupan materi, cara menggunakan, dan cara mengunduh serta menjalankan aplikasi. Panduan perlu ditinjau setelah pengujian pengguna. |
| K1 | Enkapsulasi | sebagian | `Soal` dan `HasilBelajar` menggunakan data privat serta akses melalui properti. Perlu ditinjau kembali saat demo kode. |
| K2 | Komposisi dan pewarisan | sebagian | `Latihan` memiliki kumpulan `Soal`; tiga kelas tingkat kesulitan mewarisi `Soal`. |
| K3 | Polimorfisme | sebagian | Kelas turunan meng-override `TampilkanPenjelasan()`. Perbedaan isi penjelasan perlu ditinjau saat demo. |
| K4 | Abstract class, interface, dan DI | sebagian | `Latihan` menerima `IPenyimpanan` melalui constructor injection; kedua implementasi interface tersedia. |
| K5 | Exception dan life cycle | sebagian | `JawabanTidakValidException`, `PenyimpananProgresException`, `IDisposable`, dan constructor chaining tersedia. Pengujian kasus tepi tetap diperlukan. |
| K6 | Event | sebagian | `FormUtama` berlangganan event `SoalSelesai` untuk menampilkan umpan balik. |
| K7 | Logika murni | sebagian | File I/O dan serialisasi berada di proyek `Aplikasi`; proyek `Logika` menggunakan interface agar tidak bergantung pada sistem berkas. |

## Yang belum selesai

- Memvalidasi 30 soal beserta pembahasannya dengan guru matematika dan mencocokkan edisi serta halaman sumber.
- Melakukan pengujian tampilan pada resolusi 1366 x 768.
- Menguji paket rilis pada komputer Windows lain.
- Melakukan uji coba dengan minimal tiga pengguna sasaran.
- Mencatat hasil uji coba dan menerapkan minimal tiga perbaikan berdasarkan temuan.
- Memperbarui dokumentasi dan status persyaratan berdasarkan hasil validasi serta uji coba.