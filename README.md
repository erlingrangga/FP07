
# AljaLearn

> Baca `SOAL.md` dulu. Proposal dan Laporan Akhir dikumpulkan di Classroom (bukan di repo). Pastikan seluruh bagian dokumentasi yang menjadi tanggung jawab kelompok sudah diisi sebelum pengumpulan.

## Teknologi dan target framework

- Bahasa pemrograman: C#.
- Framework yang digunakan: .NET 10.
- Proyek `Logika` dan `Logika.Tests`: `net10.0`.
- Proyek `Aplikasi` dan `Aplikasi.Tests`: `net10.0-windows` dengan Windows Forms.
- Untuk pengembangan dan pengujian, gunakan .NET 10 SDK versi stabil. Versi SDK minimum proyek diatur melalui `global.json`.
- Paket rilis Windows dibuat secara *self-contained* sesuai arahan proposal(sepemahaman kami).

## Tautan

- Paket rilis (GitHub Releases, zip yang dapat langsung dijalankan): Belum tersedia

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
- Cara menjalankan dan memakai: Jalankan aplikasi pada komputer Windows. Pilih **Mulai Belajar**, tentukan tingkat kesulitan, baca soal, lalu pilih satu jawaban. Setelah menjawab, baca umpan balik dan pembahasan. Tekan **Soal Berikutnya** sampai latihan selesai untuk melihat skor dan menyimpan progres. Implementasi antarmuka awal sudah terhubung dengan `PengelolaLatihan`; pengujian tampilan pada komputer pengguna masih perlu dilakukan.

## Materi soal dan sumber

Bank soal berada di `src/Aplikasi/Content/BankSoal.json` dan berisi 30 soal draf: 10 mudah, 10 sedang, dan 10 sulit. Setiap soal memiliki empat pilihan jawaban, kunci jawaban, serta pembahasan langkah demi langkah. Topik mencakup variabel, koefisien, suku sejenis, substitusi, operasi bentuk aljabar, persamaan sederhana, dan soal cerita.

Sumber rujukan yang direncanakan sesuai proposal adalah **Buku Matematika SMP/MTs Kelas VII dari Kemendikbud**, khususnya materi bentuk aljabar kelas VII. Edisi dan nomor halaman belum dicantumkan karena harus dicocokkan dengan buku yang benar-benar digunakan kelompok. Seluruh butir pada bank soal masih perlu divalidasi oleh guru matematika sebelum rilis akhir.

## Penyimpanan progres

Progres disimpan secara lokal melalui `IPenyimpanan`. Implementasi JSON berada di proyek `Aplikasi` agar proyek `Logika` tidak bergantung pada sistem berkas (K7). Lokasi default berkas adalah `%AppData%\AljaLearn\progres.json`. Data yang disimpan adalah skor terakhir, daftar level yang telah diselesaikan, dan tanggal pengerjaan. Tidak ada nama, akun, atau data pribadi yang disimpan.

`Latihan` menerima `IPenyimpanan` melalui constructor injection. Setelah seluruh soal pada satu level selesai, `Latihan` membuat atau memperbarui `HasilBelajar`, lalu menyimpannya melalui interface tersebut. `PenyimpananJson` menyimpan progres ke berkas lokal, sedangkan `PenyimpananMemori` digunakan untuk pengujian atau penyimpanan sementara. Implementasi file dan serialisasi berada di proyek `Aplikasi`, bukan di proyek `Logika`.

## Rancangan

AljaLearn menggunakan pemrograman berorientasi objek dengan pemisahan logika pembelajaran, antarmuka Windows Forms, dan penyimpanan progres. `Soal` merupakan abstract class yang diwarisi oleh `SoalMudah`, `SoalSedang`, dan `SoalSulit`. `Latihan` mengelola kumpulan soal dan proses pengerjaan. `HasilBelajar` menyimpan skor dan progres. Interface `IPenyimpanan` memiliki implementasi `PenyimpananJson` dan `PenyimpananMemori`, yang digunakan melalui dependency injection. Polimorfisme diterapkan melalui method `TampilkanPenjelasan()`, sedangkan event `SoalSelesai` menghubungkan proses latihan dengan antarmuka.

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

```bash
dotnet run --project src/Aplikasi/Aplikasi.csproj -f net10.0-windows     # menjalankan aplikasi
```

## Membuat paket rilis

```bash
dotnet publish src/Aplikasi/Aplikasi.csproj -c Release -f net10.0-windows -r win-x64 --self-contained true -o terbit
```

Kompres folder `terbit` menjadi zip, lalu unggah ke GitHub Releases di repo ini (tab Releases > Draft a new release).
Salin tautannya ke bagian **Tautan** di atas. Uji paket itu di komputer lain sebelum pos berikutnya.

## Status persyaratan

Isi dengan `selesai`, `sebagian`, atau `belum`.

| ID | Persyaratan | Status | Catatan |
|---|---|---|---|
| P1 | Isi pembelajaran | sebagian | Sudah ada 30 soal draf dalam tiga level; validasi guru dan pencocokan edisi/halaman sumber masih diperlukan. |
| P2 | Umpan balik dan progres terlihat | sebagian | Form awal menampilkan benar/salah, pembahasan, skor, dan level selesai; perlu uji tampilan serta alur pada pengguna sasaran. |
| P3 | Dapat dijalankan dan mudah dipakai | sebagian | Form awal sudah terhubung dengan `PengelolaLatihan`; uji resolusi 1366 x 768 dan paket rilis mandiri masih diperlukan. |
| P4 | Progres tersimpan | sebagian | `Latihan` menerima `IPenyimpanan` dan menyimpan hasil ketika level selesai; uji tutup-buka aplikasi pada paket rilis masih diperlukan. |
| P5 | Privasi dan etika | sebagian | Penyimpanan lokal tidak meminta identitas; pemeriksaan akhir seluruh produk belum dilakukan. |
| P6 | Uji coba pengguna nyata | belum | Bukti uji coba tiga pengguna dan minimal tiga perbaikan belum tersedia di repo. |
| P7 | Panduan singkat | sebagian | README memuat cakupan materi dan cara memakai secara ringkas; perlu diperbarui setelah UI/rilis final. |
| K1 | Enkapsulasi | sebagian | `Soal` dan `HasilBelajar` memakai data privat serta akses melalui properti; perlu ditinjau saat demo kode. |
| K2 | Komposisi dan pewarisan | sebagian | `Latihan` memiliki kumpulan `Soal`; tiga kelas tingkat kesulitan mewarisi `Soal`. |
| K3 | Polimorfisme | sebagian | Kelas turunan meng-override `TampilkanPenjelasan()`; perbedaan isi penjelasan tetap perlu ditinjau. |
| K4 | Abstract class, interface, dan DI | sebagian | `Latihan` menerima `IPenyimpanan` melalui constructor injection; kedua implementasi interface tersedia. Perlu verifikasi penjelasan saat ujian lisan. |
| K5 | Exception dan life cycle | sebagian | `JawabanTidakValidException`, `PenyimpananProgresException`, `IDisposable`, dan constructor chaining tersedia; pengujian kasus tepi tetap diperlukan. |
| K6 | Event | sebagian | `FormUtama` berlangganan event `SoalSelesai` untuk menampilkan umpan balik. |
| K7 | Logika murni | sebagian | File I/O dan serialisasi berada di proyek `Aplikasi`; proyek `Logika` menggunakan interface. Perlu pemeriksaan akhir. |

## Yang belum selesai

- Menjalankan ulang build dan seluruh tes setelah integrasi K4/K5/K6.
- Memeriksa UI awal dan ukuran layar 1366 x 768 pada Windows.
- Memvalidasi 30 soal dan pembahasan dengan guru matematika serta mencocokkan edisi/halaman sumber.
- Menguji progres tersimpan dengan menutup dan membuka kembali aplikasi.
- Melakukan uji coba dengan minimal tiga pengguna sasaran dan menerapkan minimal tiga perbaikan.
- Membuat paket rilis Windows dan mengunggahnya ke GitHub Releases.
- Memperbarui status persyaratan setelah implementasi diverifikasi.
