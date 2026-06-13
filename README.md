# 🥷 Ninja Runner Game - Unity 2D & Web Gyro Prototype

Proyek ini adalah game edukasi platformer 2D bernama **"Ninja Runner Game"** yang dibuat menggunakan Unity. Proyek ini juga dilengkapi dengan sub-proyek web interaktif bernama **"Ninja Gyro"** yang mendemonstrasikan pergerakan karakter menggunakan sensor gyroscope handphone pada halaman web.

Dokumen ini ditulis secara rinci agar Anda dapat mencopot (uninstall) Unity sekarang dan menginstalnya kembali di masa depan dengan mudah tanpa kehilangan progres atau merusak proyek.

---

## 📋 Detail Spesifikasi Proyek

*   **Nama Proyek:** Ninja Runner Game (Proyek Eko/Kornel)
*   **Engine Game:** Unity
*   **Versi Unity Editor:** `2021.3.45f2` (Sangat disarankan menggunakan versi yang sama agar tidak ada error kompatibilitas)
*   **Template Proyek:** Unity 2D (Universal Render Pipeline / URP)
*   **Bahasa Pemrograman:** C# (untuk game Unity) dan HTML/CSS/JS (untuk prototipe Web Gyro)
*   **Repositori GitHub:** [https://github.com/Azima28/Final-Game.git](https://github.com/Azima28/Final-Game.git)

---

## 🚀 Panduan Membuka Kembali Proyek Setelah Uninstall Unity

Jika Anda ingin membuka proyek ini lagi di masa depan setelah melakukan uninstall Unity secara penuh, ikuti langkah-langkah mudah berikut:

### Langkah 1: Instalasi Ulang Unity Hub & Editor
1.  Unduh dan instal **[Unity Hub](https://unity.com/download)**.
2.  Buka Unity Hub, masuk ke akun Unity Anda.
3.  Pergi ke tab **Installs** -> klik **Install Editor**.
4.  Cari atau unduh versi **`2021.3.45f2`** (LTS). Jika tidak muncul di daftar utama, Anda bisa mencarinya di **Unity Download Archive** lewat browser dan klik tombol *Unity Hub* di samping versi `2021.3.45f2`.
5.  Saat instalasi editor, pastikan mencentang modul berikut jika ingin melakukan build:
    *   **WebGL Build Support** (jika ingin mengekspor game ke web).
    *   **Windows Build Support** (untuk build ke aplikasi desktop PC).

### Langkah 2: Mengunduh / Menyiapkan Folder Proyek
*   Karena proyek ini sudah didorong (push) ke GitHub, Anda bisa mengunduhnya kapan saja dengan melakukan **Git Clone** menggunakan perintah:
    ```bash
    git clone https://github.com/Azima28/Final-Game.git
    ```
    *Atau* dengan mengunduh file ZIP dari halaman GitHub repositori tersebut dan mengekstraknya di komputer Anda.

### Langkah 3: Membuka Proyek di Unity Hub
1.  Buka **Unity Hub**.
2.  Di tab **Projects**, klik tombol **Add** (atau tombol panah kecil di sampingnya -> **Add project from disk**).
3.  Arahkan ke folder proyek ini (folder tempat file `Assets`, `Packages`, dan `ProjectSettings` berada).
4.  Pilih folder tersebut dan klik **Add Project**.
5.  Klik proyek tersebut untuk membukanya.
6.  **PENTING:** Proses membuka proyek pertama kali setelah folder `Library` dihapus/diabaikan oleh Git akan memakan waktu beberapa menit (sekitar 3-10 menit tergantung spesifikasi PC). Unity sedang merekonstruksi file temporary (`Library/`) yang dibutuhkan untuk menjalankan editor. Ini sangat normal dan aman.

---

## 📁 Struktur Penting Folder Proyek

*   **`Assets/`**: Berisi semua aset game (Script C#, Scene, Gambar/Sprite, Animasi, Audio, dll.).
    *   **`Assets/Scenes/`**: Berisi level-level game dan menu utama.
    *   **`Assets/Scripts/`**: Berisi seluruh logika C# game.
        *   `PlayerMovement.cs`: Kontrol pergerakan, lompatan, double jump, dan snapping tanah miring.
        *   `MathTrapManager.cs` & `AdvancedMathCoin.cs`: Logika tantangan matematika (soal, UI input, slow-motion effect, freeze input).
        *   `LevelManager.cs`: Pengaturan perpindahan level, checkpoint, dan save progress player (`PlayerPrefs`).
        *   `GravityTrigger.cs`: Logika membalik arah gravitasi player di area tertentu.
        *   `DisappearingBridge.cs`: Jembatan yang menghilang saat dipicu oleh player.
*   **`ProjectSettings/`**: Menyimpan semua pengaturan proyek (Input Manager, Tag/Layer, URP Render Quality, dll.). **JANGAN dihapus.**
*   **`Packages/`**: File `manifest.json` yang menyimpan daftar package Unity yang diinstal (seperti TextMeshPro, Universal RP, dll.).
*   **`ninja-gyro/`**: Sub-proyek prototipe web independen.
    *   Halaman web HTML5 interaktif yang memvisualisasikan pergerakan ninja menggunakan sensor gyroscope smartphone.
    *   **Cara menjalankannya:** Cukup buka file `ninja-gyro/index.html` menggunakan browser (jika di HP/tablet, miringkan perangkat Anda. Jika di desktop/PC, Anda bisa menggunakan mouse untuk menggerakkan ninja).

---

## 🎮 Fitur Utama Game (Ninja Runner)

1.  **Mekanik Platformer Modern:** Responsif, mendukung double jump, serta pergerakan mulus di permukaan tanah miring.
2.  **Tantangan Matematika Edukatif:** Saat menyentuh koin matematika, game akan melambat (slow-motion), input pergerakan dikunci, dan muncul popup soal matematika acak. Jika jawaban benar, tantangan terlewati; jika salah, player akan mati.
3.  **Mekanik Dinamis:** Rintangan duri bergerak, jembatan jebakan menghilang, trampolin pelontar, dan teleporter antar area.
4.  **Save System:** Menyimpan progress level tertinggi yang berhasil diselesaikan secara lokal di komputer/device melalui `PlayerPrefs`.

---

*Proyek ini telah terdokumentasi dengan baik di GitHub. Anda aman untuk menghapus Unity sekarang!*
