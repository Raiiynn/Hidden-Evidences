# Hidden-Evidences

**Hidden-Evidences** — game petualangan noir top-down dengan mekanik **puzzle** dan **point-and-click**. Pemain berperan sebagai detektif yang menyelidiki lokasi kejahatan, mengumpulkan bukti, memecahkan teka-teki lingkungan, dan menyusun kesimpulan untuk mengungkap kasus.

---

# 📌 Ringkasan
Hidden-Evidences adalah prototype game investigasi bergaya noir dengan estetika **pixel-art 16×16 (top-down)**. Fokus utama permainan: eksplorasi, pengamatan, dan pemecahan teka-teki berbasis objek (point-and-click). Cocok sebagai demo mekanik gameplay investigasi dan storytelling.

---

# 🎯 Fitur Utama
- Mekanik **point-and-click**: klik untuk bergerak, inspeksi, dan interaksi.
- Puzzle berbasis objek dan lingkungan (gabungkan item, gunakan petunjuk).
- UI minimalis untuk investigasi (highlight objek penting saat hover).
---

# 🕹️ Cara Bermain (Gameplay)
1. **Eksplorasi & Perhatikan**  
   - Arahkan kursor ke area/objek untuk melihat deskripsi singkat.  
   - Klik kiri pada titik valid untuk memindahkan karakter (point-and-click movement).

2. **Inspeksi & Interaksi**  
   - Klik kanan (atau tombol Interact) pada objek untuk *inspect* (melihat lebih detail).  
   - Jika objek dapat dikumpulkan, gunakan opsi **Collect / Take** untuk memasukkannya ke inventory.

3. **Menyusun Kesimpulan**  
   - Setelah cukup bukti, pemain dapat membuat deduksi pada bagian kasus untuk menyelesaikan level/episode.

---

# ⌨️ Kontrol
- **Gerak (point-and-click):** Klik kiri pada area kosong / nav-point.   

---

# 🧩 Contoh Mekanik Puzzle
- **Puzzle Kunci & Kode:** Temukan kertas berisi petunjuk, gunakan kombinasi dari bukti lain untuk mendapatkan kode membuka lemari.  
- **Puzzle Penggabungan:** Gabungkan `pin` + `karet` = `alat pembuka` untuk membuka ventilasi.  
- **Puzzle Urut & Logika:** Susun foto bukti berdasarkan urutan waktu untuk mengetahui kronologi kejadian.

---

# 📁 Struktur Repository 
```bash
Assets
/Art
/Sprites
/Tiles
/Audio
/Scenes
/Scripts
/Core
/UI
/Gameplay
/Prefabs
/ProjectSettings
/Packages
README.md
LICENSE
.gitignore
```
---

# 🛠️ Persyaratan & Setup
- **Unity**: Disarankan menggunakan **Unity LTS** (mis. 2021.3 LTS atau 2022.3 LTS).  
- **Git** untuk clone & versioning.  
- (Opsional) Unity **Input System** package untuk kontrol modern.

**Cara membuka project:**
```bash
git clone https://github.com/Raiiynn/Hidden-Evidences.git
cd Hidden-Evidences
```

