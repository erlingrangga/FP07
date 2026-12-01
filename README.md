
# AljaLearn

> Baca `SOAL.md` dulu. Proposal dan Laporan Akhir dikumpulkan di Classroom (bukan di repo). Ganti semua `TULIS_DI_SINI` di berkas ini dan berkas catatan lain. Berkas yang masih memuat
> `TULIS_DI_SINI` dianggap belum diisi.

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
- Cara menjalankan dan memakai: Jalankan aplikasi pada komputer Windows. Pilih mulai belajar, tentukan tingkat kesulitan, baca soal, lalu pilih jawaban. Pelajari umpan balik dan pembahasan langkah demi langkah. Setelah latihan selesai, lihat skor dan perkembangan belajar.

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
        SoalSelesai
    }

    class HasilBelajar {
        skor
        progres
    }

    class IPenyimpanan {
        <<interface>>
    }

    IPenyimpanan <|.. PenyimpananJson
    IPenyimpanan <|.. PenyimpananMemori

    Latihan o-- Soal
    Latihan --> HasilBelajar
    Latihan --> IPenyimpanan

    class FormLatihan
    FormLatihan --> Latihan
```

## Cara menjalankan (untuk pengembang)

```bash
dotnet run --project src/Aplikasi     # menjalankan aplikasi
```

## Membuat paket rilis

```bash
dotnet publish src/Aplikasi -c Release -r win-x64 --self-contained true -o terbit
```

Kompres folder `terbit` menjadi zip, lalu unggah ke GitHub Releases di repo ini (tab Releases > Draft a new release).
Salin tautannya ke bagian **Tautan** di atas. Uji paket itu di komputer lain sebelum pos berikutnya.

## Status persyaratan

Isi dengan `selesai`, `sebagian`, atau `belum`.

| ID | Persyaratan | Status | Catatan |
|---|---|---|---|
| P1-P7 | Produk (ide, pedagogi, dapat dijalankan, progres, etika, uji coba, panduan) | belum | Implementasi dan pengujian belum diverifikasi. |
| K1-K5 | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | belum | Rancangan OOP sudah ditentukan dalam proposal; implementasi belum diverifikasi. |
| K6 | Event | belum | Event `SoalSelesai` direncanakan; implementasi belum diverifikasi. |
| K7 | Logika murni | belum | Logika direncanakan terpisah dari Windows Forms; implementasi belum diverifikasi. |

## Yang belum selesai

- Memeriksa implementasi kode terhadap persyaratan K1-K7.
- Memastikan aplikasi dapat dijalankan.
- Menyelesaikan minimal 30 soal dalam tiga tingkat kesulitan beserta pembahasannya.
- Memastikan progres tersimpan secara lokal dan tetap tersedia setelah aplikasi ditutup.
- Melakukan uji coba dengan minimal tiga pengguna sasaran dan menerapkan minimal tiga perbaikan.
- Membuat paket rilis Windows dan mengunggahnya ke GitHub Releases.
- Memperbarui status persyaratan setelah implementasi diverifikasi.
