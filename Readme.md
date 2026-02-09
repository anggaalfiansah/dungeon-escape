# Dungeon Escape (C# Console Game)

Game petualangan berbasis konsol untuk mencari kunci dan keluar dari dungeon. Pemain harus mengelola skor/energi, menavigasi labirin, dan mencapai pintu keluar sebelum skor habis.

## Fitur Utama
- Pilihan tingkat kesulitan: **EASY**, **MEDIUM**, **HARD**
- Map dungeon acak dengan jalur yang dijamin bisa dilewati
- Sistem skor/energi dan log aktivitas
- Inventory sederhana (tas)
- Menu **Info & Cara Main** serta **About & Credits**
- Tampilan emoji untuk aset game

## Cara Bermain Singkat
1. Mulai game dari **Menu Utama**.
2. Ambil **Kunci (🔑)** terlebih dahulu.
3. Setelah membawa kunci, menuju **Pintu (🚪)** untuk menang.
4. Setiap langkah mengurangi skor. Jika skor **0**, game berakhir.

## Kontrol
- Gerak: **Panah** (⬅️ ⬆️ ⬇️ ➡️) atau **W/A/S/D**
- Keluar dari permainan saat bermain: **X**

## Aturan Skor
- Setiap langkah: **-5 poin**
- Menabrak tembok: **tidak berkurang**
- Dapat kunci: **+300 poin**
- Menang: bonus skor **+500 poin**

## Prasyarat
- .NET SDK 6.0 atau lebih baru

## Menjalankan Program
Dari folder proyek:
- Jalankan perintah: `dotnet run`

## Struktur Proyek
- **Program.cs**: Seluruh logika game (menu, map, kontrol, skor, tampilan)
- **dungeon.csproj** / **dungeon.sln**: Konfigurasi proyek

## Tentang
Nama game: **Dungeon Escape**

Aplikasi ini dibuat sebagai tugas mata kuliah **Pemrograman Lanjut**.

### Informasi Akademik
- Dosen Pengampu: **Agung Riyadi, S.Kom., M.Kom**
- Universitas: **Universitas Siber Asia**
- Semester: **Ganjil 2025/2026**

### Tim Pengembang
1. **Angga Alfiansah** (NIM: 240101010032)
2. **Rissqi Agung Rahmadani** (NIM: 240101010038)
3. **Ainul Hayati** (NIM: 240101010199)

---

Jika ingin menyesuaikan kredit atau informasi akademik, silakan ubah di menu **About & Credits** pada program.