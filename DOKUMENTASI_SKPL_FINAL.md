# DOKUMEN MASTER SKPL - Ninja Runner Game

Dokumen ini adalah satu kesatuan Spesifikasi Kebutuhan Perangkat Lunak (SKPL) yang merefleksikan arsitektur sistem asli. Anda dapat menyalin seluruh konten ini ke laporan akhir Anda.

---

## BAB 1: PENDAHULUAN
### 1.1 Tujuan
Menspesifikasikan kebutuhan sistem untuk platformer edukatif "Ninja Runner".

### 1.2 Ruang Lingkup
Mencakup mekanik pergerakan, sistem jebakan dinamis, tantangan matematika real-time, dan manajemen progres level.

---

## BAB 2: DIAGRAM SISTEM (TEKNIS)

### 2.1 Context Diagram (Level 0)
```mermaid
graph LR
    User((Human Player)) -- "Input Kontrol & Jawaban" --> System[Sistem Ninja Runner Game]
    System -- "Feedback Visual (UI Soal)" --> User
    System -- "Status Mati/Menang" --> User
    System -- "Request Simpan" --> Storage[(PlayerPrefs)]
    Storage -- "Status Level" --> System
```

### 2.2 DFD Level 0
```mermaid
graph TD
    User((Player)) -- "Input Key" --> P1[Proses 1: Input Handling]
    P1 -- "moveX, jump" --> P2[Proses 2: Game Logic & Physics]
    P2 -- "Trigger Math" --> P3[Proses 3: Verifikasi Matematika]
    P3 -- "Answer" --> UI((UI Soal))
    P3 -- "Result" --> P2
    P2 -- "Die/Win" --> P4[Proses 4: Manajemen Progres]
    P4 -- "LevelID" --> Storage[(PlayerPrefs)]
```

### 2.3 Use Case Diagram
```mermaid
graph TD
    Player((Human Player)) --> UC1(Navigasi Menu)
    Player --> UC2(Mengontrol Ninja)
    Player --> UC3(Menjawab Soal Matematika)
    Player --> UC4(Menyelesaikan Level)
    UC3 -.-> |Include| UC5(Membekukan Kontrol)
```

---

## BAB 3: KEBUTUHAN FUNGSIONAL (FUNCTIONAL REQUIREMENTS)

| ID | Kebutuhan Fungsional | Deskripsi Teknis |
| :--- | :--- | :--- |
| **FR-01** | Penguncian Kontrol | Sistem mengabaikan input horizontal saat UI soal aktif (`inputEnabled = false`). |
| **FR-02** | Efek Slow Motion | Nilai `gravityScale` turun menjadi `slowFallGravity` (0.2) saat tantangan mtk. |
| **FR-03** | Reset Dunia | Semua rintangan kembali ke posisi `default` melalui fungsi `ResetAllTraps()`. |
| **FR-04** | Jembatan Lenyap | Player mamicu fungsi `TriggerBridge()` untuk menghilangkan renderer jembatan. |
| **FR-05** | Double Jump | Player diizinkan melompat kembali di udara (`canDoubleJump = true`) setelah lompat pertama. |
| **FR-06** | Ground Snapping | Player tetap menempel pada lantai miring (slope) menggunakan Raycast deteksi tanah. |
| **FR-07** | Persistence | Level tertinggi yang terbuka disimpan otomatis menggunakan `PlayerPrefs.Save()`. |
| **FR-08** | UI Dinamis | Sistem meng-generate UI Canvas secara otomatis jika belum ada di scene. |

---

## BAB 4: KEBUTUHAN NON-FUNGSIONAL (NFR)
| Parameter | Kebutuhan |
| :--- | :--- |
| **Reliability** | Sistem harus memastikan `rb.simulated = true` saat respawn agar player tidak beku. |
| **Availability** | Game harus dapat dijalankan tanpa koneksi internet (Offline Mode). |
| **Performance** | Waktu pemuatan level baru (Level Transition) tidak boleh lebih dari 1 detik. |
| **Security** | Integritas nilai `CurrentLevel` harus tetap terjaga meskipun aplikasi ditutup paksa. |

---

## BAB 5: DFD LEVEL 1 (DETAIL PROSES MATEMATIKA)
*Menjelaskan detail aliran data di dalam Proses 3 (Verifikasi Matematika).*

```mermaid
graph TD
    Coin[AdvancedMathCoin] -- "Trigger(answer, questionText)" --> Mgr[MathTrapManager]
    Mgr -- "Display UI" --> User((Player))
    User -- "Input Jawaban" --> Input[Parse Integer]
    Input -- "PlayerAnswer" --> Logic{Validasi Jawaban}
    Logic -- "Sesuai == True" --> Success[Callback Success -> Reset Obstacles]
    Logic -- "Sesuai == False" --> Fail[Callback Fail -> Die()]
```

---

## BAB 6: KAMUS DATA (DATA DICTIONARY)
| Nama Data | Tipe | Deskripsi |
| :--- | :--- | :--- |
| `moveX` | Float | Nilai input horizontal dari Keyboard atau Joystick (-1 s/d 1). |
| `expectedAnswer` | Int | Nilai jawaban benar yang dihasilkan secara acak oleh koin. |
| `currentLevel` | Int | Index level yang sedang dimainkan oleh user. |
| `isGravityInverted`| Bool | Status orientasi gravitasi player (Normal atau Terbalik). |

---

## BAB 7: PANDUAN SCREENSHOT (UI INTERFACE)
*Dosen/Penguji butuh bukti visual bahwa fitur di atas benar-benar ada. Silakan ambil screenshot berikut dan letakkan di bawah deskripsi masing-masing:*

### 4.1 Screenshot Menu Utama & Pilih Level
- **Deskripsi**: Menunjukkan entitas luar (User) memilih level.
- **Instruksi SS**: Ambil gambar saat berada di layar pemilihan Level 1-10.
- **[TEMPATKAN GAMBAR DI SINI]**

### 4.2 Screenshot Gameplay & Trap Trigger
- **Deskripsi**: Menunjukkan sistem yang sedang berjalan dan rintangan yang aktif.
- **Instruksi SS**: Ambil gambar saat player berada di dekat duri atau `MovingObstacle`.
- **[TEMPATKAN GAMBAR DI SINI]**

### 4.3 Screenshot Tantangan Matematika (Advanced Math)
- **Deskripsi**: Menunjukkan implementasi **FR-01** dan **FR-02** (Layar soal muncul).
- **Instruksi SS**: Ambil gambar saat Ninja sedang melayang pelan (SlowMo) dan kotak soal `AxB+C` muncul di layar.
- **[TEMPATKAN GAMBAR DI SINI]**

### 4.4 Screenshot Jembatan Menghilang (Disappearing Bridge)
- **Deskripsi**: Menunjukkan implementasi **FR-04**.
- **Instruksi SS**: Ambil gambar sesaat setelah player menginjak trigger jembatan dan jembatannya tidak ada.
- **[TEMPATKAN GAMBAR DI SINI]**

---

## BAB 5: DOKUMEN PENDUKUNG (FLOWCHART LOGIK)
```mermaid
graph TD
    A[Start] --> B[Gameplay]
    B --> C{Trigger Math?}
    C -- Ya --> D[Lock Input & SlowMo]
    D --> E[Show Question]
    E --> F{Cek Jawaban}
    F -- Benar --> G[Reset Obstacle & Resume]
    F -- Salah --> H[Die & Respawn]
    G --> B
    H --> B
```

---

**Dokumen ini telah disimpan secara lokal di root proyek Anda.**
