# AI-LOG

Satu bagian per anggota. Catat setiap penggunaan AI, termasuk untuk memikirkan ide: prompt (ringkas), bagian yang dipakai, dan apa yang
diubah dari hasil AI. Tulis "tidak memakai AI" bila memang tidak. Log yang jujur tidak mengurangi nilai.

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

## Anggota 2 (akun GitHub: 687fayyadh-cell)

- Bagian penggunaan AI anggota ini belum diisi. Anggota yang bersangkutan perlu mencatat penggunaan AI sendiri, atau menulis "tidak memakai AI" bila memang tidak memakai.

## Anggota 3 (akun GitHub: rafidalfatin)

### 1. Penyusunan bank soal AljaLearn
- AI: ChatGPT
- Prompt ringkas: Memeriksa kerangka proyek terbaru berdasarkan proposal AljaLearn, lalu membantu menyusun sedikitnya 30 soal aljabar kelas VII dalam tiga tingkat kesulitan dengan pilihan jawaban, kunci, dan pembahasan langkah demi langkah.
- Bagian yang dipakai: Draf 30 soal pada `src/Aplikasi/Content/BankSoal.json`, pembagian 10 soal per tingkat, struktur data `SoalData`, dan pembaca/validator `BankSoal`.
- Perubahan oleh anggota: Draf dimasukkan ke format JSON aplikasi; jawaban dan pembahasan perlu diperiksa kembali; sumber buku dan halaman harus dicocokkan dengan edisi buku yang dipakai; isi wajib divalidasi oleh guru matematika sebelum dianggap final.

### 2. Penyimpanan progres
- AI: ChatGPT
- Prompt ringkas: Meninjau `HasilBelajar.cs`, `IPenyimpanan.cs`, dan penyimpanan JSON agar sesuai dengan P4, K1, K4, K5, dan K7 pada requirement proyek.
- Bagian yang dipakai: Pengembangan `HasilBelajar`, validasi `PenyimpananMemori`, exception penyimpanan, implementasi `PenyimpananJson`, repository progres, integrasi dependency injection awal, dan rancangan tes.
- Perubahan oleh anggota: Kelas yang berhubungan dengan file ditempatkan di proyek `Aplikasi`, sedangkan proyek `Logika` hanya mengenal `IPenyimpanan`. Penyimpanan menggunakan file sementara sebelum mengganti file progres. Data progres berisi skor, daftar level selesai, dan tanggal pengerjaan.
- Batasan/verifikasi: Tes otomatis sudah ditambahkan tetapi belum dijalankan di lingkungan ini karena .NET SDK tidak tersedia. Penyambungan hasil `Latihan` ke repository progres masih perlu dikoordinasikan dengan pengembang Logika dan UI.
